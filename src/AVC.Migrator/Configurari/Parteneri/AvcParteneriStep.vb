Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, step «Parteneri» (slices AV04-01, ME01-43, AV19-04): every partner of the Access <c>Parteneri</c> of each ticked unit that the
''' files USE (<see cref="AvcUsedPartners"/>) goes into <c>Parteneri</c>, as it is in Access, its client code included. A new row gets its
''' supplier (<c>IdFurnizor</c>); a scholarship beneficiary is written with <c>Tip</c> 3; a partner with a valid CNP points at its person
''' (<c>IdOm</c>, slice AV20-01, <see cref="AvcPersons"/>).
''' </summary>
''' <remarks>
''' <para>
''' The only key used is (<c>IdUnitate</c>, <c>CodPartener</c>) (operator): when the target already holds it, the partner is NOT migrated and
''' the differences are listed. The tax code links and moves nothing.
''' </para>
''' <para>
''' The account of a new partner goes to <c>Parteneri_Conturi</c> (<see cref="AvcPartnerAccounts"/>).
''' </para>
''' <para>
''' The one thing written on an existing row (slice ME01-43, operator): its client code (<c>CodClient</c>) when the cell is empty and
''' Access has one for the same key. A client code already there is never replaced.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcParteneriStep
    Inherits AvcStep

    Private Const Table As String = "Parteneri"
    Private Shared ReadOnly Columns As String() = {
        "IdUnitate", "CodPartener", "DenumirePartener", "CodFiscal", "CodClient", "Adresa", "Tip", "Ascuns", "Provenienta", "IdFurnizor"}
    ' What is read from an existing row: its key number, then the columns compared with it, in the order of Differences.
    Private Shared ReadOnly ComparedColumns As String() = {"IdPartener", "DenumirePartener", "CodFiscal", "CodClient", "Adresa", "Tip", "Ascuns"}
    Private Const IdField As Integer = 0
    Private Const FirstCompared As Integer = 1
    Private Const CodFiscalField As Integer = 2
    Private Const CodClientField As Integer = 3
    Private Const TypeField As Integer = 5

    ''' <summary>The Access rows against the target: the new ones, and the existing rows that get their client code.</summary>
    Private NotInheritable Class Sorted
        Public ReadOnly Property News As New List(Of AvcPartnerRow)()
        Public ReadOnly Property Fills As New List(Of (Row As AvcPartnerRow, IdPartener As Long))()
        Public ReadOnly Property Differ As New List(Of (Row As AvcPartnerRow, Text As String))()
        Public Property Same As Integer
    End Class

    ' The used partners (what the step writes) and the ones of Access that nothing uses.
    Private _rows As List(Of AvcPartnerRow)
    Private _unused As List(Of AvcPartnerRow)
    Private _used As AvcUsedPartners

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Parteneri"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Parteneri (cei folosiți, cu codul de client)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return "Parteneri"
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {Table, AvcPartnerAccounts.Table}
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _rows = Nothing
        _unused = Nothing
        _used = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_rows), _rows)
        p_state.Value(NameOf(_unused), _unused)
        If p_state.IsLoading Then
            _used = p_context.Used
            If _used Is Nothing Then Throw New System.IO.InvalidDataException("Lipsesc codurile partenerilor folosiți.")
        End If
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _used = AvcUsedPartners.Of(k_context)
        Dim k_all = AvcOperatiiReader.ReadAllPartners(k_context).Values.
            OrderBy(Function(k_r) k_r.IdUnitate).ThenBy(Function(k_r) k_r.CodPartener, StringComparer.OrdinalIgnoreCase).ToList()
        _rows = k_all.Where(Function(k_r) _used.IsUsed(k_r.IdUnitate, k_r.CodPartener)).ToList()
        _unused = k_all.Where(Function(k_r) Not _used.IsUsed(k_r.IdUnitate, k_r.CodPartener)).ToList()
        AccessRows = k_all.Count
        RowsToWrite = _rows.Count
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _rows Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Parteneri» nu a fost citit din Access."))
                Return k_findings
            End If
            Dim k_empty = k_context.Units.Where(Function(k_u) Not _rows.Concat(_unused).Any(Function(k_r) k_r.IdUnitate = k_u.IdUnitate)).ToList()
            If k_empty.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Atentie, AccessTable, String.Empty,
                                           "Fișierul Access nu are niciun partener la unitățile: " &
                                           String.Join(", ", k_empty.Select(Function(k_u) k_context.UnitLabel(k_u.IdUnitate))) & "."))
            End If
            AddUnusedFindings(k_context, k_findings)
            If _rows.Count = 0 Then Return k_findings

            Dim k_db = k_context.TargetDatabase
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, Table, Columns)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, k_column,
                                           $"Coloana «{k_column}» nu există în «{Table}» din «{k_db}»."))
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            ' Parteneri.IdUnitate is a foreign key to Unitati.
            Dim k_units As HashSet(Of Integer) = LoadUnits(k_cn)
            k_units.UnionWith(k_context.PlannedUnits)   ' slice ME01-46: the step «Unități și clasificații» of this run creates them before this one writes
            Dim k_noUnit = _rows.Where(Function(k_r) Not k_units.Contains(k_r.IdUnitate)).ToList()
            If k_noUnit.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, Table, "IdUnitate",
                                           "parteneri ai unor unități care nu sunt în «Unitati»: " &
                                           String.Join(", ", k_noUnit.Select(Function(k_r) k_context.UnitLabel(k_r.IdUnitate)).Distinct()), k_noUnit.Count),
                    k_noUnit.Select(Function(k_r) k_r.SourceRow)))
            End If

            Dim k_long = _rows.Where(Function(k_r) IsTooLong(k_r)).ToList()
            If k_long.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, Table, String.Empty,
                                           "parteneri cu o valoare mai lungă decât permite coloana (codul: 50 de caractere, celelalte: 255); nimic nu se scurtează", k_long.Count).
                    WithDetail(String.Join(vbLf, k_long.Select(Function(k_r) Who(k_context, k_r)))), k_long.Select(Function(k_r) k_r.SourceRow)))
            End If
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            Dim k_sorted As Sorted = Sort(k_context, k_cn, Nothing)
            AvcPartnerAccounts.AddBadFinding(k_findings, k_context, k_sorted.News)
            ' The rows the step touches: the new partners and the existing ones that get their client code.
            RowsToWrite = k_sorted.News.Count + k_sorted.Fills.Select(Function(k_f) k_f.IdPartener).Distinct().Count()
            Dim k_twice = TwoCodesForOneRow(k_sorted)
            If k_twice.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, Table, "CodClient",
                                           "parteneri din K-BOT pentru care Access dă două coduri de client diferite; nu se alege unul", k_twice.Count).
                    WithDetail(String.Join(vbLf, k_twice.Select(Function(k_g) String.Join(" / ", k_g.Select(Function(k_f) $"{Who(k_context, k_f.Row)}: «{k_f.Row.CodClient}»"))))),
                    k_twice.SelectMany(Function(k_g) k_g).Select(Function(k_f) k_f.Row.SourceRow)))
            End If
            If k_sorted.Fills.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "CodClient",
                                           "parteneri care există deja, fără cod de client: primesc codul din Access (restul rândului rămâne neschimbat)", k_sorted.Fills.Count).
                    WithDetail(String.Join(vbLf, k_sorted.Fills.Select(Function(k_f) $"{Who(k_context, k_f.Row)}: «{k_f.Row.CodClient}»"))),
                    k_sorted.Fills.Select(Function(k_f) k_f.Row.SourceRow)))
            End If
            If k_sorted.Differ.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Table, "CodPartener",
                                           "parteneri al căror cod există deja la unitatea lor, cu alte date: NU se migrează, datele din K-BOT rămân neschimbate", k_sorted.Differ.Count).
                    WithDetail(String.Join(vbLf, k_sorted.Differ.Select(Function(k_d) k_d.Text))), k_sorted.Differ.Select(Function(k_d) k_d.Row.SourceRow)))
            End If
            If k_sorted.Same > 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "CodPartener",
                                           "parteneri care există deja, cu aceleași date; nu se migrează", k_sorted.Same))
            End If
            AddSupplierFinding(k_context, k_cn, k_findings, k_sorted.News)
            ' Slice AV20-01: the persons of the new partners, and the ones that look like persons without a valid CNP (P9).
            AvcPersons.AddFindings(k_findings, k_context, Table,
                                   k_sorted.News.Select(Function(k_r) (Row:=k_r, Type:=_used.TypeFor(k_r.IdUnitate, k_r.CodPartener, k_r.Tip))))
            ' The steps after this one find them, also when this step is blocked (slice ME08-01: a blocker stops the whole write anyway).
            k_context.PlannedPartners.UnionWith(k_sorted.News.Select(Function(k_r) k_r.IdUnitate.ToString(CultureInfo.InvariantCulture) & "|" & k_r.CodPartener))
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty,
                                       $"{k_sorted.News.Count} parteneri noi ▸ «{Table}» (din {_rows.Count} rânduri Access); {k_sorted.Fills.Count} primesc codul de client.",
                                       k_sorted.News.Count))
            ' slice ME01-45: how many of the new partners are written with the target unit's code
            Dim k_codes As AvcUnitCodes = k_context.Codes
            Dim k_rewritten = k_sorted.News.Where(Function(k_r) k_codes.IsRewritten(k_r.CodFiscal)).ToList()
            If k_rewritten.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "CodFiscal",
                                           k_codes.RewrittenText(k_rewritten.Count, "parteneri noi"), k_rewritten.Count).
                    WithDetail(String.Join(vbLf, k_rewritten.Select(Function(k_r) Who(k_context, k_r)))), k_rewritten.Select(Function(k_r) k_r.SourceRow)))
            End If
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcParteneriStep.Verify", ex)
            Throw
        End Try
    End Function

    ' Slice AV19-04: what is not brought, and the source tables a file does not have.
    Private Sub AddUnusedFindings(k_context As AvcContext, k_findings As List(Of Finding))
        If _unused.Count > 0 Then
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "CodPartener",
                                       $"{_unused.Count} parteneri din Access nefolosiți: NU se aduc", _unused.Count).
                WithDetail(String.Join(vbLf, _unused.Select(Function(k_r) Who(k_context, k_r)))), _unused.Select(Function(k_r) k_r.SourceRow)))
        End If
        If _used.MissingTables.Count > 0 Then
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty,
                                       "tabele din care se iau codurile folosite și care lipsesc din fișiere (nu aduc niciun cod)", _used.MissingTables.Count).
                WithDetail(String.Join(vbLf, _used.MissingTables.GroupBy(Function(k_m) k_m.IdUnitate).
                    Select(Function(k_g) $"unitatea {k_context.UnitLabel(k_g.Key)}: {String.Join(", ", k_g.Select(Function(k_m) k_m.Table))}"))))
        End If
    End Sub

    ' Slice AV19-04: how many of the new partners get a supplier, and the suppliers still missing from «Furnizori».
    Private Sub AddSupplierFinding(k_context As AvcContext, k_cn As MySqlConnection, k_findings As List(Of Finding), k_news As List(Of AvcPartnerRow))
        If k_news.Count = 0 Then Return
        Dim k_link = AvcSupplierLink.Load(k_context, k_cn, Nothing)
        Dim k_linked As Integer = 0
        Dim k_without As New List(Of AvcPartnerRow)()
        For Each k_row In k_news
            Dim k_type As String = _used.TypeFor(k_row.IdUnitate, k_row.CodPartener, k_row.Tip)
            If k_link.IdFor(k_row.CodFiscal, k_type).HasValue Then
                k_linked += 1
            ElseIf k_link.CouldBeSupplier(k_row.CodFiscal, k_type) Then
                k_without.Add(k_row)
            End If
        Next
        k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "IdFurnizor",
                                   $"{k_linked} dintre partenerii noi primesc furnizorul din «Furnizori».", k_linked))
        If k_without.Count > 0 Then
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Table, "IdFurnizor",
                                       $"{k_without.Count} parteneri noi cu cod fiscal valid care nu este în «Furnizori»: intră fără furnizor " &
                                       "(dacă nu ați rulat «Pregătire furnizori», rulați-l întâi)", k_without.Count).
                WithDetail(String.Join(vbLf, k_without.Select(Function(k_r) $"{Who(k_context, k_r)}, cod fiscal «{k_r.CodFiscal}»"))),
                k_without.Select(Function(k_r) k_r.SourceRow)))
        End If
    End Sub

    ' Each Access row against the target row of (IdUnitate, CodPartener), the unique key of the target; the database compares them.
    Private Function Sort(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Sorted
        Dim k_result As New Sorted()
        Dim k_keys = _rows.Select(Function(k_r) (Unit:=k_r.IdUnitate, Code:=k_r.CodPartener)).ToList()
        Dim k_found = AvcKeyLookup.Partners(k_cn, k_transaction, k_keys, ComparedColumns)
        ' Slice AV19-01: an account of Access that the existing partner does not have is a difference too.
        Dim k_accounts = AvcPartnerAccounts.OfPartners(
            k_cn, k_transaction, k_found.Values.Select(Function(k_v) Long.Parse(k_v(IdField), CultureInfo.InvariantCulture)).Distinct().ToList())
        For k_index As Integer = 0 To _rows.Count - 1
            Dim k_row As AvcPartnerRow = _rows(k_index)
            Dim k_target As List(Of String) = Nothing
            If Not k_found.TryGetValue(k_index, k_target) Then
                k_result.News.Add(k_row)
                Continue For
            End If
            Dim k_fill As Boolean = k_target(CodClientField).Length = 0 AndAlso k_row.CodClient.Length > 0
            If k_fill Then k_result.Fills.Add((k_row, Long.Parse(k_target(IdField), CultureInfo.InvariantCulture)))
            Dim k_diff As List(Of String) = Differences(k_row, k_target, k_fill, k_context.Codes, _used.IsScholar(k_row.IdUnitate, k_row.CodPartener))
            Dim k_iban As String = PartnerAccounts.Compact(k_row.ContIBAN)
            Dim k_have As HashSet(Of String) = Nothing
            If k_iban.Length > 0 AndAlso Not (k_accounts.TryGetValue(Long.Parse(k_target(IdField), CultureInfo.InvariantCulture), k_have) AndAlso
                                               k_have.Contains(k_iban)) Then
                k_diff.Add($"IBAN: contul din Access «{k_row.ContIBAN}» nu este la partener în K-BOT")
            End If
            If k_diff.Count > 0 Then
                k_result.Differ.Add((k_row, $"{Who(k_context, k_row)}: {String.Join("; ", k_diff)}"))
            ElseIf Not k_fill Then
                k_result.Same += 1
            End If
        Next
        Return k_result
    End Function

    ' Two Access rows the database takes for the same partner, each with another client code.
    Private Shared Function TwoCodesForOneRow(k_sorted As Sorted) As List(Of List(Of (Row As AvcPartnerRow, IdPartener As Long)))
        Return k_sorted.Fills.GroupBy(Function(k_f) k_f.IdPartener).
            Where(Function(k_g) k_g.Select(Function(k_f) k_f.Row.CodClient).Distinct(StringComparer.Ordinal).Count() > 1).
            Select(Function(k_g) k_g.ToList()).ToList()
    End Function

    Private Shared Function LoadUnits(k_cn As MySqlConnection) As HashSet(Of Integer)
        Dim k_result As New HashSet(Of Integer)()
        Using k_cmd As New MySqlCommand("SELECT `IdUnitate` FROM `Unitati`", k_cn)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add(k_reader.GetInt32(0))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function IsTooLong(k_row As AvcPartnerRow) As Boolean
        Return k_row.CodPartener.Length > 50 OrElse
               {k_row.Denumire, k_row.CodFiscal, k_row.CodClient, k_row.ContIBAN, k_row.Banca, k_row.Adresa, k_row.Tip}.Any(Function(k_v) k_v.Length > 255)
    End Function

    Private Shared Function Who(k_context As AvcContext, k_row As AvcPartnerRow) As String
        Return $"unitatea {k_context.UnitLabel(k_row.IdUnitate)}, cod {k_row.CodPartener} «{k_row.Denumire}»"
    End Function

    ' The compared columns that differ; the client code that is about to be filled is not a difference.
    Private Shared Function Differences(k_row As AvcPartnerRow, k_target As List(Of String), k_filling As Boolean,
                                        k_codes As AvcUnitCodes, k_scholar As Boolean) As List(Of String)
        Dim k_access As String() = {k_row.Denumire, k_row.CodFiscal, k_row.CodClient, k_row.Adresa, k_row.Tip,
                                    If(k_row.Ascuns.HasValue, k_row.Ascuns.Value.ToString(CultureInfo.InvariantCulture), String.Empty)}
        Dim k_names As String() = {"denumire", "cod fiscal", "cod client", "adresa", "tip", "ascuns"}
        Dim k_result As New List(Of String)()
        For k_index As Integer = 0 To k_access.Length - 1
            Dim k_field As Integer = FirstCompared + k_index
            If k_filling AndAlso k_field = CodClientField Then Continue For
            ' slice AV19-04: the type of a scholarship beneficiary is the business of the step «Burse»
            If k_scholar AndAlso k_field = TypeField Then Continue For
            ' slice ME01-45: the source unit's code already written as the target's is not a difference
            If k_field = CodFiscalField AndAlso String.Equals(k_codes.ForTarget(k_row.CodFiscal), k_target(k_field), StringComparison.Ordinal) Then Continue For
            If Not String.Equals(k_access(k_index), k_target(k_field), StringComparison.Ordinal) Then
                If k_index = k_names.Length - 1 Then
                    ' slice AV20-02: the hidden flag in words, not as 1 / 0; empty and 0 are both «visible», not a difference
                    If Visibility(k_target(k_field)) = Visibility(k_access(k_index)) Then Continue For
                    k_result.Add($"în K-BOT partenerul este {Visibility(k_target(k_field))}, în Access este {Visibility(k_access(k_index))}")
                Else
                    k_result.Add($"{k_names(k_index)}: în K-BOT {Shown(k_target(k_field))}, în Access {Shown(k_access(k_index))}")
                End If
            End If
        Next
        Return k_result
    End Function

    ' Slice AV20-02: a compared value as the report writes it; an empty one is said, not shown as «».
    Private Shared Function Shown(k_value As String) As String
        Return If(String.IsNullOrWhiteSpace(k_value), "necompletat", $"«{k_value}»")
    End Function

    ' Slice AV20-02: Parteneri.Ascuns in words (empty or 0 = visible, anything else = hidden).
    Private Shared Function Visibility(k_value As String) As String
        Dim k_text As String = If(k_value, String.Empty).Trim()
        Return If(k_text.Length = 0 OrElse k_text = "0", "vizibil", "ascuns")
    End Function

    ' The accounts of the partners just inserted: each is found again by (unit, code), then its account is written.
    Private Shared Function WriteAccounts(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                          k_dump As SqlDumpWriter, k_news As List(Of AvcPartnerRow),
                                          k_cancel As CancellationToken) As Integer
        Dim k_with = k_news.Where(Function(k_r) PartnerAccounts.Compact(k_r.ContIBAN).Length > 0).ToList()
        If k_with.Count = 0 Then Return 0
        Dim k_keys = k_with.Select(Function(k_r) (Unit:=k_r.IdUnitate, Code:=k_r.CodPartener)).ToList()
        Dim k_found = AvcKeyLookup.Partners(k_cn, k_transaction, k_keys, {"IdPartener", "IdFurnizor"})
        Dim k_written As Integer = 0
        For k_index As Integer = 0 To k_with.Count - 1
            k_cancel.ThrowIfCancellationRequested()
            Dim k_values As List(Of String) = Nothing
            If Not k_found.TryGetValue(k_index, k_values) Then
                Throw New InvalidOperationException($"Partenerul {k_with(k_index).CodPartener} nu a fost găsit după scriere.")
            End If
            Dim k_supplier As Long? = Nothing
            If k_values(1).Length > 0 Then k_supplier = Long.Parse(k_values(1), CultureInfo.InvariantCulture)
            If AvcPartnerAccounts.Write(k_context, k_cn, k_transaction, k_dump, k_with(k_index),
                                        Long.Parse(k_values(0), CultureInfo.InvariantCulture), k_supplier) Then k_written += 1
        Next
        AvcPartnerAccounts.MarkSingle(k_cn, k_transaction, k_dump)
        Return k_written
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _rows Is Nothing Then Throw New InvalidOperationException("«Parteneri» nu a fost citit din Access.")
            k_dump.WriteComment(Table, "Partenerii folosiți din Access; cheia este (IdUnitate, CodPartener). Pe un rând existent se completează numai codul de client, când e gol.")
            k_cancel.ThrowIfCancellationRequested()
            Dim k_sorted As Sorted = Sort(k_context, k_cn, k_transaction)
            If TwoCodesForOneRow(k_sorted).Count > 0 Then
                Throw New InvalidOperationException("Access dă două coduri de client diferite pentru același partener. Verificați din nou.")
            End If
            Dim k_link = AvcSupplierLink.Load(k_context, k_cn, k_transaction)
            Dim k_new As New List(Of AvcBulkRow)()
            For Each k_row In k_sorted.News
                Dim k_type As String = _used.TypeFor(k_row.IdUnitate, k_row.CodPartener, k_row.Tip)
                Dim k_supplier As Long? = k_link.IdFor(k_row.CodFiscal, k_type)
                k_new.Add(New AvcBulkRow(Who(k_context, k_row), New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdUnitate", k_row.IdUnitate}, {"CodPartener", k_row.CodPartener},
                    {"DenumirePartener", AvcSql.NullIfEmpty(k_row.Denumire)}, {"CodFiscal", AvcSql.NullIfEmpty(k_context.Codes.ForTarget(k_row.CodFiscal))},
                    {"CodClient", AvcSql.NullIfEmpty(k_row.CodClient)}, {"Adresa", AvcSql.NullIfEmpty(k_row.Adresa)}, {"Tip", AvcSql.NullIfEmpty(k_type)},
                    {"Ascuns", If(k_row.Ascuns.HasValue, CObj(k_row.Ascuns.Value), Nothing)}, {"Provenienta", "avacont"},
                    {"IdFurnizor", If(k_supplier.HasValue, CObj(k_supplier.Value), Nothing)}}))
            Next
            Dim k_written As Integer = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, Table, Columns, k_new, "«Parteneri»: parteneri", k_cancel)
            Dim k_accounts As Integer = WriteAccounts(k_context, k_cn, k_transaction, k_dump, k_sorted.News, k_cancel)
            ' Slice AV20-01: every partner with a valid CNP points at its person; its accounts go to the person.
            Dim k_persons As Integer = AvcPersons.Link(k_cn, k_transaction, k_dump)
            Dim k_cells = k_sorted.Fills.GroupBy(Function(k_f) k_f.IdPartener).Select(Function(k_g) (Key:=k_g.Key, Value:=k_g.First().Row.CodClient)).ToList()
            Dim k_filled As Integer = AvcBulk.FillEmpty(k_context, k_cn, k_transaction, k_dump, Table, "IdPartener", "CodClient", k_cells,
                                                        "«Parteneri»: coduri de client", k_cancel)
            Dim k_left As Integer = _rows.Count - k_new.Count
            k_dump.FlushAll()
            If k_left > 0 Then k_progress.Report($"«{Table}»: {k_left} parteneri existau deja (unitate + cod); {k_filled} au primit codul de client.")
            k_progress.Report($"«{Table}»: {k_written} parteneri noi (confirmate la COMMIT).")
            k_progress.Report($"«{AvcPersons.Table}»: {k_persons} parteneri legați de persoana lor după CNP (confirmați la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten(Table, k_written), New AvcWritten(AvcPartnerAccounts.Table, k_accounts),
                                                 New AvcWritten(Table & " (cod client completat)", k_filled),
                                                 New AvcWritten(Table & " (legați de persoane)", k_persons)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcParteneriStep.Write", ex)
            Throw
        End Try
    End Function

End Class
