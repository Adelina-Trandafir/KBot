Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, the step after «Subunități» (slice ME01-46 / 0133-05): the rows of a ticked unit's Access <c>Clasificatii</c> that the
''' target does not hold (by <c>IdUnitate</c> + <c>IdClsfAcc</c>) are added, and the unit's subunit gets the program code and the year it
''' does not have yet. The classifications point at the subunit (<c>TZ_Subunitati.IdUnitateAccess</c>), so a unit with no subunit gets none.
''' While the database still has the old table <c>Unitati</c>, a unit missing from it gets its row too.
''' </summary>
''' <remarks>
''' <para>
''' The same values KBot.Migrator wrote: <c>Detalii</c> = <c>UNIT.Detalii</c>, else the registry's <c>AlteDetalii</c>, else the unit name;
''' <c>SursaSector</c> = the registry's source; <c>An</c> = 2026; <c>CodProgram</c> = <c>UNIT.CodProgram</c>, and when the file leaves it empty
''' the rule of the operator: <c>0000002510</c> for every source of sector 01, <c>0000000000</c> for any other (slice ME01-53). A classification travels with its Access columns
''' (<c>Capitol</c>, <c>Subcapitol</c>, <c>Articol</c>, <c>Alineat</c>, <c>Denumire</c>); <c>Sector</c>, <c>Sursa</c> and <c>SS</c> come from
''' <see cref="ClasificatieDerived"/> as in KBot.Migrator. The budget columns (<c>TOTAL</c>, <c>Trim1..4</c>) are not brought.
''' </para>
''' <para>
''' A row that exists is never changed. A classification the target would refuse (a code the common nomenclators do not know) is left out
''' and named; the operations that use it are then named by their own steps.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcUnitatiStep
    Inherits AvcStep

    Private Const UnitTargetTable As String = "Unitati"
    Private Const ClassTargetTable As String = "Clasificatii"
    Private Const DefaultProgram As String = "0000000000"
    Private Const ProgramOfSector01 As String = "0000002510"
    Private Shared ReadOnly UnitColumns As String() = {"IdUnitate", "Detalii", "SursaSector", "An", "CodProgram", "Ascuns"}
    Private Shared ReadOnly ClassColumns As String() = {"IdClsfAcc", "IdUnitate", "Capitol", "Subcapitol", "Articol", "Alineat", "Denumire", "Sector", "Sursa", "SS"}

    Private NotInheritable Class NewUnit
        Public Property IdUnitate As Integer
        Public Property Label As String = String.Empty
        Public Property Detalii As String = String.Empty
        Public Property SursaSector As String = String.Empty
        Public Property CodProgram As String = String.Empty
    End Class

    Private NotInheritable Class UnitPlan
        Public ReadOnly Property NewUnits As New List(Of NewUnit)()
        Public ReadOnly Property ExistingUnits As New List(Of String)()
        Public ReadOnly Property BadUnits As New List(Of (Text As String, Source As AvcSourceRow))()
        Public ReadOnly Property NewClassifications As New List(Of AvcClasificatieRow)()
        Public ReadOnly Property LeftOut As New List(Of (Row As AvcClasificatieRow, Why As String))()
        Public Property AlreadyThere As Integer
        ''' <summary>The ticked units whose subunit gets a program code or a year, with the program.</summary>
        Public ReadOnly Property Programs As New List(Of (IdUnitate As Integer, Label As String, Program As String, SursaCont As String))()
        Public Property HasUnitTable As Boolean
    End Class

    Private _set As AvcUnitatiSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Unitati"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Clasificații și programul subunității"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcUnitatiReader.ClassificationTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {ClassTargetTable, "TZ_Subunitati"}
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcUnitatiReader.Read(k_context)
        AccessRows = _set.Classifications.Count
        RowsToWrite = 0
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Clasificatii» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, ClassTargetTable, String.Empty,
                                           "«Clasificatii» din Access nu are coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            If _set.UnitsWithoutUnitTable.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AvcUnitatiReader.UnitTable, String.Empty,
                                           "Fișierul Access nu are tabelul «UNIT» la unitățile: " & String.Join(", ", _set.UnitsWithoutUnitTable.Select(Function(k_uid) k_context.UnitLabel(k_uid))) &
                                           "; denumirea se ia din registru."))
            End If
            If _set.UnitsWithoutClassifications.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, ClassTargetTable, String.Empty,
                                           "Fișierul Access nu are tabelul «Clasificatii» la unitățile: " & String.Join(", ", _set.UnitsWithoutClassifications.Select(Function(k_uid) k_context.UnitLabel(k_uid))) & "."))
            End If

            Dim k_plan As UnitPlan = BuildPlan(k_context, k_cn, Nothing)

            If k_plan.BadUnits.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, UnitTargetTable, "SursaSector",
                                           "unități care nu se pot crea în «Unitati»", k_plan.BadUnits.Count).
                    WithDetail(String.Join(vbLf, k_plan.BadUnits.Select(Function(k_b) k_b.Text))),
                    k_plan.BadUnits.Where(Function(k_b) k_b.Source IsNot Nothing).Select(Function(k_b) k_b.Source)))
            End If
            If k_plan.NewUnits.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, UnitTargetTable, "IdUnitate",
                                           "unități care nu sunt în «Unitati»; se creează (cu ele se pot scrie partenerii și clasificațiile lor)", k_plan.NewUnits.Count).
                    WithDetail(String.Join(vbLf, k_plan.NewUnits.Select(Function(k_n) $"{k_n.Label} (IdUnitate {k_n.IdUnitate.ToString(CultureInfo.InvariantCulture)}): «{k_n.Detalii}», sursa {k_n.SursaSector}, cod program {k_n.CodProgram}"))))
            End If
            If k_plan.ExistingUnits.Count > 0 Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Informativ, UnitTargetTable, "IdUnitate",
                                           "unități care sunt deja în «Unitati»; rămân neschimbate: " & String.Join(", ", k_plan.ExistingUnits), k_plan.ExistingUnits.Count))
            End If
            If k_plan.LeftOut.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, ClassTargetTable, "IdClsfAcc",
                                           "clasificații lăsate pe dinafară (baza le-ar refuza); fiecare rând spune de ce", k_plan.LeftOut.Count).
                    WithDetail(String.Join(vbLf, k_plan.LeftOut.Select(Function(k_l) $"unitatea {k_context.UnitLabel(k_l.Row.IdUnitate)}, IDClsf {k_l.Row.IdClsfAcc.ToString(CultureInfo.InvariantCulture)} " &
                                                                                      $"({k_l.Row.Capitol}.{k_l.Row.Subcapitol}.{k_l.Row.Articol}.{k_l.Row.Alineat}): {k_l.Why}"))),
                    k_plan.LeftOut.Select(Function(k_l) k_l.Row.SourceRow)))
            End If
            If k_plan.AlreadyThere > 0 Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Informativ, ClassTargetTable, "IdClsfAcc",
                                           "clasificații care sunt deja în «Clasificatii» (aceeași unitate și același IDClsf); rămân neschimbate", k_plan.AlreadyThere))
            End If

            If k_plan.Programs.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "TZ_Subunitati", "CodProgram",
                                           $"{k_plan.Programs.Count} subunități primesc codul program, anul și codul de trezorerie (SursaCont), unde le lipsesc.", k_plan.Programs.Count).
                    WithDetail(String.Join(vbLf, k_plan.Programs.Select(Function(k_p) $"{k_p.Label}: cod program {k_p.Program}; SursaCont {If(k_p.SursaCont.Length = 0, "(Access nu are)", k_p.SursaCont)}"))))
            End If
            For Each k_class In k_plan.NewClassifications
                k_context.PlannedClassifications((k_class.IdUnitate, k_class.IdClsfAcc)) = (ClassKey(k_class), k_class.Subcapitol)
            Next
            RowsToWrite = k_plan.NewUnits.Count + k_plan.NewClassifications.Count + k_plan.Programs.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, ClassTargetTable, String.Empty,
                                       $"{k_plan.NewClassifications.Count} clasificații ▸ «Clasificatii» (din {_set.Classifications.Count} rânduri Access); {k_plan.NewUnits.Count} unități ▸ «Unitati».", RowsToWrite))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcUnitatiStep.Verify", ex)
            Throw
        End Try
    End Function

    ' The key of a classification as the target builds it: concat_ws('.', Capitol, 'XX.XX', Articol, Alineat).
    Private Shared Function ClassKey(k_row As AvcClasificatieRow) As String
        Return String.Join(".", {k_row.Capitol, "XX.XX", k_row.Articol, k_row.Alineat})
    End Function

    ' What would be written now: which ticked units the target lacks, and which Access classifications it lacks. k_transaction is Nothing at verification.
    Private Function BuildPlan(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As UnitPlan
        Dim k_plan As New UnitPlan()
        k_plan.HasUnitTable = HasUnitTable(k_context, k_cn, k_transaction)
        Dim k_have As HashSet(Of Integer) = If(k_plan.HasUnitTable, LoadUnits(k_cn, k_transaction), New HashSet(Of Integer)())
        ' The units that have a subunit, now or once the step before this one has written.
        Dim k_subunits = AvcProgramStore.ReadSubunits(k_cn, k_transaction)
        Dim k_withSubunit As New HashSet(Of Integer)(k_subunits.Keys)
        k_withSubunit.UnionWith(k_context.PlannedSubunits.Keys)
        Dim k_sectors As HashSet(Of String) = LoadCommon(k_context, k_cn, k_transaction, "DefaSursaSector", "SursaSector")
        Dim k_articles As HashSet(Of String) = LoadCommon(k_context, k_cn, k_transaction, "DefaArticol", "Articol")
        Dim k_forms As HashSet(Of String) = LoadCommon(k_context, k_cn, k_transaction, "DefaClsfF", "ClsfF")
        Dim k_titles As HashSet(Of String) = LoadCommon(k_context, k_cn, k_transaction, "DefaTitlu", "Titlu")

        For Each k_unit In k_context.Units
            Dim k_label As String = k_context.UnitLabel(k_unit.IdUnitate)
            Dim k_row As AvcUnitRow = _set.Units.FirstOrDefault(Function(k_u) k_u.IdUnitate = k_unit.IdUnitate)
            Dim k_sursa As String = If(k_unit.Sursa, String.Empty).Trim().ToUpperInvariant()
            Dim k_program As String = If(k_row Is Nothing, String.Empty, k_row.CodProgram)
            Dim k_sursaCont As String = If(k_row Is Nothing, String.Empty, k_row.SursaCont)   ' slice ME01-56
            If k_program.Length = 0 Then k_program = If(k_sursa.StartsWith("01", StringComparison.Ordinal), ProgramOfSector01, DefaultProgram)
            If k_withSubunit.Contains(k_unit.IdUnitate) Then
                Dim k_held As (Program As String, Year As Integer?, SursaCont As String) = Nothing
                If Not k_subunits.TryGetValue(k_unit.IdUnitate, k_held) OrElse k_held.Program.Length = 0 OrElse Not k_held.Year.HasValue OrElse
                   (k_held.SursaCont.Length = 0 AndAlso k_sursaCont.Length > 0) Then
                    k_plan.Programs.Add((k_unit.IdUnitate, k_label, k_program, k_sursaCont))
                End If
            End If
            If Not k_plan.HasUnitTable Then Continue For
            If k_have.Contains(k_unit.IdUnitate) Then
                k_plan.ExistingUnits.Add(k_label)
                Continue For
            End If
            Dim k_source As AvcSourceRow = If(k_row Is Nothing, Nothing, k_row.SourceRow)
            Dim k_detalii As String = If(k_row Is Nothing, String.Empty, k_row.Detalii)
            If String.IsNullOrWhiteSpace(k_detalii) Then k_detalii = If(k_unit.AlteDetalii, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(k_detalii) Then k_detalii = If(k_unit.NumeUnitate, String.Empty).Trim()
            If k_detalii.Length = 0 OrElse k_detalii.Length > 255 Then
                k_plan.BadUnits.Add(($"unitatea {k_label}: denumirea lipsește sau este mai lungă de 255 de caractere", k_source))
                Continue For
            End If
            If Not k_sectors.Contains(k_sursa) Then
                k_plan.BadUnits.Add(($"unitatea {k_label}: sursa-sector «{k_sursa}» din registru nu este în «DefaSursaSector»", k_source))
                Continue For
            End If
            k_plan.NewUnits.Add(New NewUnit() With {.IdUnitate = k_unit.IdUnitate, .Label = k_label, .Detalii = k_detalii, .SursaSector = k_sursa, .CodProgram = k_program})
        Next

        Dim k_known As HashSet(Of (IdUnitate As Integer, IdClsfAcc As Long)) = LoadClassificationKeys(k_cn, k_transaction)
        Dim k_seen As New HashSet(Of (IdUnitate As Integer, IdClsfAcc As Long))()
        For Each k_class In _set.Classifications
            Dim k_key = (k_class.IdUnitate, k_class.IdClsfAcc)
            If k_known.Contains(k_key) Then
                k_plan.AlreadyThere += 1
                Continue For
            End If
            If Not k_seen.Add(k_key) Then
                k_plan.LeftOut.Add((k_class, "același IDClsf apare a doua oară în fișierul unității; se ia primul rând"))
                Continue For
            End If
            If Not k_withSubunit.Contains(k_class.IdUnitate) Then
                k_plan.LeftOut.Add((k_class, "unitatea nu are subunitate; bifați și pasul «Subunități»"))
                Continue For
            End If
            Dim k_why As String = Refusal(k_class, k_sectors, k_articles, k_forms, k_titles)
            If k_why.Length > 0 Then
                k_plan.LeftOut.Add((k_class, k_why))
            Else
                k_plan.NewClassifications.Add(k_class)
            End If
        Next
        Return k_plan
    End Function

    ' Why the target would refuse the row (its columns are NOT NULL and point into the common nomenclators); empty = it takes it.
    Private Shared Function Refusal(k_row As AvcClasificatieRow, k_sectors As HashSet(Of String), k_articles As HashSet(Of String),
                                    k_forms As HashSet(Of String), k_titles As HashSet(Of String)) As String
        Dim k_why As New List(Of String)()
        If k_row.Capitol.Length = 0 OrElse k_row.Capitol.Length > 5 Then k_why.Add("capitolul lipsește sau are peste 5 caractere")
        If k_row.Subcapitol.Length = 0 OrElse k_row.Subcapitol.Length > 5 Then k_why.Add("subcapitolul lipsește sau are peste 5 caractere")
        If k_row.Articol.Length = 0 OrElse k_row.Articol.Length > 5 Then k_why.Add("articolul lipsește sau are peste 5 caractere")
        If k_row.Alineat.Length = 0 OrElse k_row.Alineat.Length > 2 Then k_why.Add("alineatul lipsește sau are peste 2 caractere")
        If k_row.Denumire.Length = 0 OrElse k_row.Denumire.Length > 255 Then k_why.Add("denumirea lipsește sau are peste 255 de caractere")
        If k_why.Count > 0 Then Return String.Join("; ", k_why)
        Dim k_derived As ClasificatieDerived = k_row.Derived()
        If k_derived.Sector.Length = 0 Then k_why.Add($"capitolul «{k_row.Capitol}» nu are un sector cunoscut")
        If Not k_articles.Contains(k_derived.Articol) Then k_why.Add($"articolul «{k_derived.Articol}» nu este în «DefaArticol»")
        If Not k_forms.Contains(k_derived.ClsfF) Then k_why.Add($"clasificația funcțională «{k_derived.ClsfF}» nu este în «DefaClsfF»")
        If Not k_titles.Contains(k_derived.Titlu) Then k_why.Add($"titlul «{k_derived.Titlu}» nu este în «DefaTitlu»")
        If Not k_sectors.Contains(k_derived.SS) Then k_why.Add($"sursa-sectorul «{k_derived.SS}» nu este în «DefaSursaSector»")
        Return String.Join("; ", k_why)
    End Function

    ' True while the database still has the old table of units (the plan's script 4 drops it).
    Private Shared Function HasUnitTable(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Boolean
        Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'Unitati'", k_cn, k_transaction)
            k_cmd.Parameters.AddWithValue("@db", k_context.TargetDatabase)
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
        End Using
    End Function

    Private Shared Function LoadUnits(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of Integer)
        Dim k_result As New HashSet(Of Integer)()
        Using k_cmd As New MySqlCommand("SELECT `IdUnitate` FROM `Unitati`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add(k_reader.GetInt32(0))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function LoadClassificationKeys(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of (IdUnitate As Integer, IdClsfAcc As Long))
        Dim k_result As New HashSet(Of (IdUnitate As Integer, IdClsfAcc As Long))()
        Using k_cmd As New MySqlCommand("SELECT `IdUnitate`, `IdClsfAcc` FROM `Clasificatii` WHERE `IdUnitate` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add((k_reader.GetInt32(0), k_reader.GetInt64(1)))
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' One text column of a table of the common database.
    Private Shared Function LoadCommon(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_table As String, k_column As String) As HashSet(Of String)
        Dim k_result As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand($"SELECT {AvcSql.Quote(k_column)} FROM {AvcSql.Quote(k_context.CommonDatabase)}.{AvcSql.Quote(k_table)}", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    If Not k_reader.IsDBNull(0) Then k_result.Add(Convert.ToString(k_reader.GetValue(0), CultureInfo.InvariantCulture).Trim())
                End While
            End Using
        End Using
        Return k_result
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«Clasificatii» nu a fost citit din Access.")
            Dim k_plan As UnitPlan = BuildPlan(k_context, k_cn, k_transaction)
            If k_plan.BadUnits.Count > 0 Then
                Throw New InvalidOperationException("Unitățile de mai jos nu se pot crea: " & String.Join("; ", k_plan.BadUnits.Select(Function(k_b) k_b.Text)))
            End If

            k_dump.WriteComment(UnitTargetTable, "Unitățile bifate care lipsesc; Detalii = UNIT.Detalii, apoi AlteDetalii din registru, apoi numele; CodProgram din UNIT, altfel 0000002510 la sectorul 01 și 0000000000 la rest.")
            Dim k_unitRows As New List(Of AvcBulkRow)()
            For Each k_new In k_plan.NewUnits
                k_unitRows.Add(New AvcBulkRow($"unitatea {k_new.Label} (IdUnitate {k_new.IdUnitate.ToString(CultureInfo.InvariantCulture)})",
                    New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                        {"IdUnitate", k_new.IdUnitate}, {"Detalii", k_new.Detalii}, {"SursaSector", k_new.SursaSector},
                        {"An", k_context.Year}, {"CodProgram", k_new.CodProgram}, {"Ascuns", 0}}))
            Next
            Dim k_writtenUnits As Integer = 0
            If k_unitRows.Count > 0 Then
                k_writtenUnits = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, UnitTargetTable, UnitColumns, k_unitRows, "«Unitati»: unități", k_cancel)
            End If

            For Each k_item In k_plan.Programs
                AvcProgramStore.Fill(k_cn, k_transaction, k_item.IdUnitate, k_item.Program, k_context.Year, k_item.SursaCont,
                                     Sub(k_sql, k_values) k_dump.WriteStatement("TZ_Subunitati", AvcSql.RenderStatement(k_sql, k_values)))
            Next

            k_dump.WriteComment(ClassTargetTable, "Clasificațiile din Access care lipsesc la unitate (cheia: IdUnitate + IdClsfAcc); Sector, Sursa și SS ca la KBot.Migrator; fără TOTAL și Trim1..4.")
            Dim k_classRows As New List(Of AvcBulkRow)()
            For Each k_class In k_plan.NewClassifications
                Dim k_derived As ClasificatieDerived = k_class.Derived()
                k_classRows.Add(New AvcBulkRow($"unitatea {k_context.UnitLabel(k_class.IdUnitate)}, clasificația {k_class.IdClsfAcc.ToString(CultureInfo.InvariantCulture)} ({k_derived.Clsf})",
                    New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                        {"IdClsfAcc", k_class.IdClsfAcc}, {"IdUnitate", k_class.IdUnitate}, {"Capitol", k_derived.Capitol}, {"Subcapitol", k_derived.Subcapitol},
                        {"Articol", k_derived.Articol}, {"Alineat", k_derived.Alineat}, {"Denumire", k_class.Denumire},
                        {"Sector", k_derived.Sector}, {"Sursa", k_derived.Sursa}, {"SS", k_derived.SS}}))
            Next
            Dim k_writtenClasses As Integer = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, ClassTargetTable, ClassColumns, k_classRows, "«Clasificatii»: clasificații", k_cancel)

            k_dump.FlushAll()
            k_progress.Report($"«{ClassTargetTable}»: {k_writtenClasses} clasificații; {k_plan.Programs.Count} subunități cu program și an; «{UnitTargetTable}»: {k_writtenUnits} rânduri (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten(ClassTargetTable, k_writtenClasses), New AvcWritten("TZ_Subunitati", k_plan.Programs.Count)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcUnitatiStep.Write", ex)
            Throw
        End Try
    End Function

End Class
