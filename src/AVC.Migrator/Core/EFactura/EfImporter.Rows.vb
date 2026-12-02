Imports KBot.Common
Imports MySqlConnector

' Slice ME01-41: the rows behind the numbers of a verification (EfImportOptions.KeepRows). Nothing here decides what is written.
Partial Public Class EfImporter

    ''' <summary>Shown for a value the provider could not hand over; the details are in the error log.</summary>
    Private Const UnreadableValue As String = "(valoare necitibilă)"

    ' The Access row as read, in the order of the columns of the plan. A column the import does not use must not stop the verification.
    Private Shared Function ValuesOf(k_row As AccessTableReader, k_columns As IReadOnlyList(Of String)) As Object()
        Dim k_values(k_columns.Count - 1) As Object
        For k_index = 0 To k_columns.Count - 1
            Try
                k_values(k_index) = k_row.ValueOrMissing(k_columns(k_index))
            Catch ex As Exception
                GlobalErrorLog.Write("EfImporter.ValuesOf." & k_columns(k_index), ex)
                k_values(k_index) = UnreadableValue
            End Try
        Next
        Return k_values
    End Function

    Private Sub TraceRow(k_plan As EfTablePlan, k_row As AccessTableReader, k_fate As EfRowFate, k_reason As String)
        If Not _options.KeepRows Then Return
        k_plan.Rows.Add(New EfTracedRow(ValuesOf(k_row, k_plan.Columns), k_fate, k_reason))
    End Sub

    ' The issued side is not matched while it is read: a row whose key is in the target is simply left as it is by the INSERT. The keys the
    ' target holds say which rows those are. The received side decides it row by row (EfTargetMatch).
    Private Function ExistingKeys(k_spec As EfTableSpec, k_cn As MySqlConnection, k_tx As MySqlTransaction, k_targetExists As Boolean) As HashSet(Of Integer)
        If Not _options.KeepRows OrElse Not k_targetExists OrElse IsReceivedTable(k_spec) Then Return New HashSet(Of Integer)()
        Return LoadTargetIntKeys(k_cn, k_tx, k_spec.TargetTable, k_spec.KeyColumn)
    End Function

    ' A row that passed every check: new, or already there under its key; with its new number and the rounded values, when it has them.
    Private Sub TraceSelected(k_spec As EfTableSpec, k_plan As EfTablePlan, k_row As AccessTableReader, k_keyBefore As Object, k_keyAfter As Object,
                              k_existingKeys As HashSet(Of Integer), k_notes As List(Of String))
        If Not _options.KeepRows Then Return
        Dim k_fate As EfRowFate = EfRowFate.Brought
        Dim k_words As New List(Of String)()
        If TypeOf k_keyBefore Is Integer AndAlso k_existingKeys.Contains(DirectCast(k_keyBefore, Integer)) Then
            k_fate = EfRowFate.Exists
            k_words.Add("în MariaDB există deja un rând cu aceeași cheie: rămâne cum este")
        Else
            k_words.Add(If(k_spec.BroughtNote.Length > 0, k_spec.BroughtNote, "rând nou"))
            If Not Object.Equals(k_keyBefore, k_keyAfter) Then
                k_words.Add($"primește în MariaDB numărul {k_keyAfter} (cel din Access, {k_keyBefore}, este folosit de alt rând)")
            End If
        End If
        k_words.AddRange(k_notes)
        TraceRow(k_plan, k_row, k_fate, String.Join("; ", k_words))
    End Sub

    ' UNIT: the first row is the issuer; the others are not used.
    Private Sub TraceIssuer(k_plan As EfTablePlan, k_rows As List(Of Object()), k_ok As Boolean, k_notes As List(Of String))
        If Not _options.KeepRows Then Return
        For k_index = 0 To k_rows.Count - 1
            Dim k_fate As EfRowFate = EfRowFate.LeftOut
            Dim k_reason As String = "se folosește numai primul rând din UNIT"
            If k_index = 0 Then
                If Not k_ok Then
                    k_fate = EfRowFate.Blocked
                    k_reason = String.Join("; ", k_notes)
                ElseIf k_plan.RowsBefore > 0 Then
                    k_fate = EfRowFate.Exists
                    k_reason = "datele furnizorului există deja: rămân cum sunt"
                Else
                    k_fate = EfRowFate.Brought
                    k_reason = String.Join("; ", New String() {"datele furnizorului se adaugă"}.Concat(k_notes))
                End If
            End If
            k_plan.Rows.Add(New EfTracedRow(k_rows(k_index), k_fate, k_reason))
        Next
    End Sub

    ' The links to receptions have no Access table: one row per new received invoice, linked or not, with the reason.
    Private Sub TraceReceptionLinks(k_plan As EfTablePlan, k_invoices As List(Of EfLinkInvoice), k_proposals As List(Of EfLinkProposal),
                                    k_reasons As Dictionary(Of Integer, String))
        If Not _options.KeepRows Then Return
        k_plan.Columns = New String() {"IdPrimita", "NrFact", "CUI", "DataFact", "Total", "CodAngajament", "IdReceptie", "IdClsf"}
        For Each k_invoice In k_invoices
            Dim k_link = k_proposals.FirstOrDefault(Function(k_p) k_p.IdPrimita = k_invoice.IdPrimita)
            Dim k_date As Object = If(k_invoice.DataFact.HasValue, CType(k_invoice.DataFact.Value, Object), Nothing)
            Dim k_values As Object() = {k_invoice.IdPrimita, k_invoice.NrFact, k_invoice.Cui, k_date, k_invoice.Total,
                                        k_link?.CodAngajament, If(k_link Is Nothing, Nothing, CType(k_link.IdReceptie, Object)),
                                        If(k_link Is Nothing, Nothing, CType(k_link.IdClsf, Object))}
            Dim k_reason As String = Nothing
            If k_link IsNot Nothing Then
                k_reason = "se leagă de recepție"
            ElseIf Not k_reasons.TryGetValue(k_invoice.IdPrimita, k_reason) Then
                k_reason = String.Empty
            End If
            k_plan.Rows.Add(New EfTracedRow(k_values, If(k_link Is Nothing, EfRowFate.LeftOut, EfRowFate.Brought), k_reason))
        Next
    End Sub

    ' The classifications the links need and Clasificatii does not have (slice ME01-34): created from Access, or why they cannot be.
    Private Sub AddClassificationRows(k_report As EfImportReport, k_cn As MySqlConnection, k_tx As MySqlTransaction)
        If Not _options.KeepRows OrElse (_classificationsPlanned.Count = 0 AndAlso _classificationNotCreated.Count = 0) Then Return
        Dim k_plan As New EfTablePlan("Clasificatii", _options.UnitDatabase) With {
            .SourceTable = "Clasificatii", .Columns = New String() {"IdClsf din Access", "Unitate", "Clsf", "Denumire", "Rânduri EFT_O"}}
        For Each k_pair In _classificationsPlanned.OrderBy(Function(p) p.Key.Item2).ThenBy(Function(p) p.Key.Item1)
            k_plan.Rows.Add(New EfTracedRow(New Object() {k_pair.Key.Item1, k_pair.Value.Unit, k_pair.Value.Code, k_pair.Value.Denumire, k_pair.Value.Rows},
                                            EfRowFate.Brought, "se creează din Access, pentru legăturile cu operațiile"))
        Next
        For Each k_pair In _classificationNotCreated.OrderBy(Function(p) p.Key.Item2).ThenBy(Function(p) p.Key.Item1)
            k_plan.Rows.Add(New EfTracedRow(New Object() {k_pair.Key.Item1, k_pair.Key.Item2, Nothing, Nothing, Nothing}, EfRowFate.Blocked, k_pair.Value))
        Next
        k_plan.RowsRead = k_plan.Rows.Count
        If k_cn IsNot Nothing AndAlso TableExists(k_cn, "Clasificatii", k_tx) Then k_plan.RowsBefore = CountRows(k_cn, "Clasificatii", k_tx)
        k_report.DetailTables.Add(k_plan)
    End Sub

End Class
