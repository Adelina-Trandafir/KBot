Option Strict On
Imports System.Globalization
Imports System.Text.Json
Imports System.Text.RegularExpressions

''' <summary>
''' SLICE-ME23-08, what a script answers on screen. A script may hold many statements, and the bar of statements does not wrap, so it does not get one
''' button per statement: the first entry, «Execuție», is a table with one row per database and statement (rows affected, or the error), and only the
''' statements that RETURNED rows get an entry of their own. A single statement that returned rows everywhere shows just its rows.
''' </summary>
Partial Public Class MultiQueryView

    Private Const SummaryCaption As String = "Execuție"
    ''' <summary>How much of a statement the summary shows.</summary>
    Private Const SummarySqlLength As Integer = 200

    ''' <summary>Turns the answers of a script (one per database and statement) into the entries of the bar and their answers.</summary>
    Private Sub BuildScriptViews(k_all As IReadOnlyList(Of String))
        Dim k_raw As List(Of MultiQueryResult) = _results.ToList()
        Dim k_withRows As List(Of Integer) = k_raw.Where(Function(k_r) k_r.ReturnedRows).Select(Function(k_r) k_r.Statement).Distinct().OrderBy(Function(k_i) k_i).ToList()
        _results.Clear()
        _statements = New List(Of String)()
        _captions = New List(Of String)()
        _summaryShown = k_raw.Count > 0 AndAlso
                        Not (k_all.Count = 1 AndAlso k_withRows.Count = 1 AndAlso k_raw.All(Function(k_r) k_r.ErrorText.Length = 0 AndAlso k_r.Note.Length = 0))
        If _summaryShown Then
            _statements.Add(String.Empty)
            _captions.Add(SummaryCaption)
            For Each k_db As String In k_raw.Select(Function(k_r) k_r.Db).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                Dim k_mine As List(Of MultiQueryResult) = k_raw.Where(Function(k_r) String.Equals(k_r.Db, k_db, StringComparison.OrdinalIgnoreCase)).
                                                                 OrderBy(Function(k_r) k_r.Statement).ToList()
                ' The first error of the database marks it red in the tree of the answer.
                Dim k_failed As MultiQueryResult = k_mine.FirstOrDefault(Function(k_r) k_r.ErrorText.Length > 0)
                _results.Add(New MultiQueryResult(k_db, 0, SummaryTable(k_db, k_mine, k_all), If(k_failed Is Nothing, String.Empty, k_failed.ErrorText)))
            Next
        End If
        For Each k_index As Integer In k_withRows
            Dim k_entry As Integer = _statements.Count
            _statements.Add(k_all(k_index))
            _captions.Add(StatementCaption(k_index))
            For Each k_one As MultiQueryResult In k_raw.Where(Function(k_r) k_r.Statement = k_index AndAlso (k_r.ReturnedRows OrElse k_r.ErrorText.Length > 0))
                _results.Add(New MultiQueryResult(k_one.Db, k_entry, k_one.Table, k_one.ErrorText, k_one.ReturnedRows, k_one.Note))
            Next
        Next
    End Sub

    ''' <summary>The rows of the summary for one database: the number of the statement, its text, the rows affected and what happened.</summary>
    Private Shared Function SummaryTable(k_db As String, k_items As IReadOnlyList(Of MultiQueryResult), k_all As IReadOnlyList(Of String)) As DbTableResult
        Dim k_table As New DbTableResult With {.Db = k_db}
        k_table.Columns.Add(New DbColumnInfo With {.Name = "Nr", .DataType = "int"})
        k_table.Columns.Add(New DbColumnInfo With {.Name = "Instrucțiunea", .DataType = "varchar"})
        k_table.Columns.Add(New DbColumnInfo With {.Name = "Rânduri afectate", .DataType = "bigint"})
        k_table.Columns.Add(New DbColumnInfo With {.Name = "Rezultat", .DataType = "varchar"})
        For Each k_item As MultiQueryResult In k_items
            Dim k_sql As String = If(k_item.Statement < k_all.Count, Regex.Replace(k_all(k_item.Statement), "\s+", " ").Trim(), String.Empty)
            If k_sql.Length > SummarySqlLength Then k_sql = k_sql.Substring(0, SummarySqlLength) & " ..."
            Dim k_affected As Long? = Nothing
            Dim k_outcome As String
            If k_item.ErrorText.Length > 0 Then
                k_outcome = k_item.ErrorText
            ElseIf k_item.ReturnedRows Then
                k_outcome = k_item.RowCount.ToString("N0", CultureInfo.CurrentCulture) & " rânduri (vezi " & StatementCaption(k_item.Statement) & ")"
            Else
                k_affected = k_item.AffectedRows
                k_outcome = "OK"
            End If
            If k_item.Note.Length > 0 Then k_outcome &= " " & k_item.Note
            k_table.Page.Rows.Add(New List(Of JsonElement) From {
                JsonSerializer.SerializeToElement(k_item.Statement + 1),
                JsonSerializer.SerializeToElement(k_sql),
                JsonSerializer.SerializeToElement(k_affected),
                JsonSerializer.SerializeToElement(k_outcome)})
        Next
        Return k_table
    End Function

End Class
