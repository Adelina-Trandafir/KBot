Imports System.Globalization
Imports System.IO
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Step «E-Factura»: the e-invoice data of the unit moves from Access into the unit database -- the issuer, the customers, the issued invoices with their lines, the received invoices with
''' their lines, notes and messages (the messages of the unit's tax code), the links of the received invoices to their accounting operations (EFT_O), and the links to receptions.
''' Ticking ONLY this step is «doar e-facturi»: it can be run at any time to bring what is new.
''' </summary>
''' <remarks>
''' <para>
''' The work is done by <see cref="EfImporter"/> (moved here from the E-Factura tab of the old Migrator); this step only builds its options and writes on the runner's connection and
''' transaction (<see cref="EfImportOptions.ExternalConnection"/>), so a failure rolls back with the other steps.
''' </para>
''' <para>
''' Existing rows are left as they are, so what the operators did in K-BOT is never overwritten and the run can be repeated: only what is new in Access is added. The ONE exception is the
''' links to the accounting operations (EFT_O): the links that came from Access are deleted and read again every time, so an operation deleted in Access leaves no link. Each link gets
''' <c>IdOperatie</c> = <c>TZ_Oper.IdOper</c> when the operations are migrated; otherwise the step «Operații» sets it.
''' </para>
''' <para>
''' Files: the unit file (the first ticked unit that has one) for the issuer, customers and issued invoices; the store <c>ef_&lt;year&gt;.accdb</c> for the received ones, found at
''' <c>&lt;folder of cale.accdb&gt;\EFACTURA\ef_&lt;year&gt;.accdb</c> or at the path set in <c>avc-migrator-settings.json</c> (<c>EfReceivedFile</c>). Needs <c>sql/00EF_66_primite_operatii_id_access.sql</c>.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcEFacturaStep
    Inherits AvcStep

    Private Shared ReadOnly Tables As String() = {"EF_Clienti", "EF_Facturi", "EF_FacturiLinii", "EF_Mesaje", "EF_Primite", "EF_PrimiteLinii", "EF_PrimiteOperatii", "EF_PrimiteNote", "EF_PrimiteMesaje"}

    Private _issuedFile As String = String.Empty
    ' Slice ME01-42: the Access operations, to tell an evidence operation from a payment one
    Private _operations As AvcOperatiiSet
    ' Slice ME01-44: the Access links invoice - operation, to see that none is lost
    Private _eftLinks As List(Of AvcEftLinkRow)

    Public Overrides ReadOnly Property Key As String
        Get
            Return "EFactura"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 3 - E-Factura"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "E-Factura (facturi emise și primite, mesaje, legături cu operațiile)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return "EFT"
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return Tables
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _issuedFile = String.Empty
        _operations = Nothing
        _eftLinks = Nothing
    End Sub

    ' ── the options ─────────────────────────────────────────────────────────────

    Private Shared Function FirstUnitFile(k_context As AvcContext) As String
        Dim k_unit = k_context.Units.FirstOrDefault(Function(k_u) k_u.HasUnitFile)
        Return If(k_unit Is Nothing, String.Empty, k_unit.UnitFilePath)
    End Function

    Private Function BuildOptions(k_context As AvcContext) As EfImportOptions
        If k_context.IsRestoredRead Then
            Dim missing = k_context.Units.Where(Function(p_unit) Not p_unit.HasUnitFile).
                Select(Function(p_unit) AvcContext.LabelOf(p_unit, p_unit.IdUnitate)).ToList()
            If missing.Count > 0 Then
                Throw New FileNotFoundException("E-Factura are nevoie de fișierele Access ale unităților: " & String.Join(", ", missing))
            End If
            If Not File.Exists(k_context.EfReceivedFile) Then
                Throw New FileNotFoundException("E-Factura are nevoie de fișierul Access de facturi primite.", k_context.EfReceivedFile)
            End If
        End If
        Dim k_options As New EfImportOptions(k_context.Server, k_context.TargetDatabase, k_context.CommonDatabase) With {
            .AccessPassword = k_context.AccessPassword,
            .IssuedFile = _issuedFile,
            .ReceivedFile = k_context.EfReceivedFile,
            .UnitCui = k_context.SourceCui,
            .TargetUnitCui = If(k_context.Codes.Differ, k_context.CodFiscal, String.Empty),
            .DoFurnizor = True, .DoClienti = True, .DoEmise = True, .DoPrimite = True
        }
        ' every ticked unit with a file: the Access ids of the classifications belong to the unit file they are read from (slice ME01-34)
        For Each k_unit In k_context.Units.Where(Function(k_u) k_u.HasUnitFile)
            k_options.ClassificationFiles.Add((k_unit.IdUnitate, k_unit.UnitFilePath))
        Next
        ' the source of a unit (cale.accdb, column Sursa) tells the unit of an EFT_O row that has none (EFT_O.Sursa)
        For Each k_unit In k_context.Units.Where(Function(k_u) k_u.Sursa IsNot Nothing AndAlso k_u.Sursa.Trim().Length > 0)
            Dim k_list As List(Of Integer) = Nothing
            Dim k_sursa As String = k_unit.Sursa.Trim()
            If Not k_options.UnitBySursa.TryGetValue(k_sursa, k_list) Then
                k_list = New List(Of Integer)()
                k_options.UnitBySursa(k_sursa) = k_list
            End If
            If Not k_list.Contains(k_unit.IdUnitate) Then k_list.Add(k_unit.IdUnitate)
        Next
        Return k_options
    End Function

    ' ── read ────────────────────────────────────────────────────────────────────

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_issuedFile), _issuedFile)
        p_state.Value(NameOf(_operations), _operations)
        p_state.Value(NameOf(_eftLinks), _eftLinks)
    End Sub

    ''' <summary>Checks that both Access files exist and counts the received invoices; the rows themselves are read by the importer, in the verification and in the write.</summary>
    Public Overrides Sub ReadAccess(k_context As AvcContext)
        Try
            _issuedFile = FirstUnitFile(k_context)
            If _issuedFile.Length = 0 Then Throw New FileNotFoundException("Nicio unitate bifată nu are fișier de unitate (baza<an>.accdb).")
            If k_context.EfReceivedFile.Length = 0 OrElse Not File.Exists(k_context.EfReceivedFile) Then
                Throw New FileNotFoundException("Fișierul de facturi primite (ef_" & k_context.Year.ToString(CultureInfo.InvariantCulture) & ".accdb) nu a fost găsit la «" &
                                                k_context.EfReceivedFile & "». Puneți fișierul acolo sau scrieți calea în avc-migrator-settings.json (EfReceivedFile).")
            End If
            Using k_cn = AccessProvider.Open(k_context.EfReceivedFile, k_context.AccessPassword)
                Dim k_table As String = AccessSchema.ResolveTableName(k_cn, "EFT")
                Dim k_rows As Integer = 0
                If k_table IsNot Nothing Then
                    Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, 0, k_table)
                        While k_reader.Read()
                            k_rows += 1
                        End While
                    End Using
                End If
                AccessRows = k_rows
                RowsToWrite = k_rows
                _eftLinks = AvcEftLinks.Read(k_context.ReadLog, k_cn)
            End Using
            _operations = AvcOperatiiReader.Read(k_context)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEFacturaStep.ReadAccess", ex)
            Throw
        End Try
    End Sub

    ' ── the operator's choice of the link (slice ME01-61) ──────────────────────────

    ''' <summary>
    ''' The evidence operations that Access links to more than one received invoice, for the window «Legături e-factură»: from what «Citește» read (the links and the operations),
    ''' with the choices already recorded in the target. Reads the invoice file for the numbers, dates, suppliers and amounts. Access I/O: logs and rethrows.
    ''' </summary>
    Friend Function ChoiceSituations(k_context As AvcContext, k_excluded As ICollection(Of String)) As List(Of AvcEfSituation)
        Try
            If _eftLinks Is Nothing OrElse _operations Is Nothing Then
                Throw New InvalidOperationException("«E-Factura» nu a fost citit din Access. Apăsați întâi «Citește unitățile bifate».")
            End If
            Return AvcEfLinkChoices.Build(k_context, _eftLinks, _operations, k_excluded)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEFacturaStep.ChoiceSituations", ex)
            Throw
        End Try
    End Function

    ' ── verify ──────────────────────────────────────────────────────────────────

    ' Slice ME01-41: a finding about a table starts with its names, «Access ▸ MariaDB» (the importer's text often names neither).
    Private Shared Function ToFinding(k_finding As EfFinding, k_tables As IEnumerable(Of EfTablePlan)) As Finding
        Dim k_severity As FindingClass = If(k_finding.Severity = EfSeverity.Blocking, FindingClass.Blocant, If(k_finding.Severity = EfSeverity.Warning, FindingClass.Atentie, FindingClass.Informativ))
        Dim k_table = k_tables.FirstOrDefault(Function(k_t) String.Equals(k_t.TargetTable, k_finding.Area, StringComparison.OrdinalIgnoreCase))
        Dim k_text As String = If(k_table Is Nothing, k_finding.Text, $"{k_table.Label}: {k_finding.Text}")
        Return New Finding(AvcKinds.EFACTURA, k_severity, k_finding.Area, String.Empty, k_text)
    End Function

    ' The verification reports through the findings, not through the console.
    Private Shared Sub IgnoreText(k_text As String)
    End Sub

    Private Shared Sub IgnoreStep(k_done As Integer, k_total As Integer, k_label As String)
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _issuedFile.Length = 0 OrElse _operations Is Nothing OrElse _eftLinks Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«E-Factura» nu a fost citit din Access."))
                Return k_findings
            End If
            Dim k_codeProblem As String = AvcUnitCodes.Problem(k_context)
            If k_codeProblem.Length > 0 Then
                k_findings.Add(New Finding(AvcKinds.EFACTURA, FindingClass.Blocant, "EF_Mesaje", String.Empty, k_codeProblem))
                Return k_findings
            End If
            Dim k_verifyOptions As EfImportOptions = BuildOptions(k_context)
            ' slice ME01-61: the links the operator left out («Legături e-factură») are not brought
            Dim k_excluded = AvcEfLinkChoices.ReadExcluded(k_cn)
            For Each k_key In k_excluded.Keys
                k_verifyOptions.ExcludedLinks.Add(k_key)
            Next
            k_verifyOptions.KeepRows = True   ' slice ME01-41: «Detalii E-Factura» shows every row and what was decided about it
            Dim k_importer As New EfImporter(k_verifyOptions, AddressOf IgnoreText, AddressOf IgnoreStep)
            Dim k_report As EfImportReport = k_importer.Verify(CancellationToken.None)
            k_context.EfTables.AddRange(k_report.Tables)
            k_context.EfTables.AddRange(k_report.DetailTables)
            For Each k_item In k_report.Findings
                k_findings.Add(ToFinding(k_item, k_report.Tables))
            Next
            If k_context.Codes.Differ Then
                ' slice ME01-45: how many new messages are written with the target unit's code
                Dim k_messages As Long = k_report.Tables.Where(Function(k_t) k_t.TargetTable = "EF_Mesaje").Sum(Function(k_t) k_t.RowsSelected)
                k_findings.Add(New Finding(AvcKinds.EFACTURA, FindingClass.Informativ, "EF_Mesaje", "CuiUnitate",
                                           k_context.Codes.RewrittenText(k_messages, "mesaje noi"), CInt(Math.Min(k_messages, Integer.MaxValue))))
            End If
            k_findings.AddRange(AvcFacturaPrimita.CheckAccess(k_context, _eftLinks, _operations, k_excluded.Keys))
            k_findings.AddRange(AvcEftLinks.Check(k_context, _eftLinks, k_report.Links, _operations, k_verifyOptions.UnitBySursa, k_excluded.Keys))
            k_findings.AddRange(AvcEfLinkChoices.Findings(k_cn))
            Dim k_toWrite As Long = k_report.Tables.Sum(Function(k_t) k_t.RowsSelected)
            RowsToWrite = CInt(Math.Min(k_toWrite, Integer.MaxValue))
            For Each k_plan In k_report.Tables
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, k_plan.TargetTable, String.Empty, k_plan.Describe(), CInt(Math.Min(k_plan.RowsSelected, Integer.MaxValue))))
            Next
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEFacturaStep.Verify", ex)
            Throw
        End Try
    End Function

    ' ── write ───────────────────────────────────────────────────────────────────

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _issuedFile.Length = 0 Then Throw New InvalidOperationException("«E-Factura» nu a fost citit din Access.")
            k_dump.WriteComment("EF_Primite", "E-Factura: scrisă de EfImporter pe conexiunea și tranzacția migrării (instrucțiunile nu se jurnalizează rând cu rând). " &
                                "Rândurile existente rămân; legăturile din Access (EF_PrimiteOperatii) se rescriu complet.")
            Dim k_options As EfImportOptions = BuildOptions(k_context)
            ' slice ME01-61: the links the operator left out are not brought (read on the runner's own connection, before the transaction writes)
            For Each k_key In AvcEfLinkChoices.ReadExcluded(k_cn, k_transaction).Keys
                k_options.ExcludedLinks.Add(k_key)
            Next
            k_options.ExternalConnection = k_cn
            k_options.ExternalTransaction = k_transaction
            Dim k_importer As New EfImporter(k_options, Sub(k_text) k_progress.Report(k_text), Sub(k_done, k_total, k_label) k_context.Tick(k_done, k_total, "«" & k_label & "»"))
            Dim k_result As EfImportResult = k_importer.Run(k_cancel)
            ' slice ME01-42: the links are written now, so the payments get their e-invoice through the evidence operation
            AvcFacturaPrimita.Complete(k_cn, k_transaction, k_dump, k_progress)
            Return k_result.Tables.Select(Function(k_t) New AvcWritten(k_t.Label, CInt(Math.Min(k_t.RowsAdded, Integer.MaxValue)))).ToList()
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEFacturaStep.Write", ex)
            Throw
        End Try
    End Function

End Class
