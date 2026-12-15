Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common

' Slice DISP-03: what the Access tables Disp2020_H, Disp2020_S and Disp2020_T of the ticked units hold, read into memory (plan
' PLAN_AV_DISPOZITII_BUGETARE.md, section 7). One Access row = one target row: nothing is skipped, merged or invented. A row that cannot go whole (an empty
' mandatory cell, a text too long, an amount that is not an amount) is noted in BadRows and stops the migration.

''' <summary>One budget credit order (Access Disp2020_H).</summary>
Friend NotInheritable Class AvcDispHeaderRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property OrderNumber As String = String.Empty
    Public Property OrderDate As Date?
    Public Property Chapter As String = String.Empty
    Public Property Account As String = String.Empty
    Public Property CreatedAt As Date?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>The total of one title of an order (Access Disp2020_S).</summary>
Friend NotInheritable Class AvcDispTitleRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdHeader As Integer?
    Public Property Title As String = String.Empty
    Public Property Amount As Decimal
    Public Property Explanation As String = String.Empty
    Public Property CreatedAt As Date?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>The amount of one classification under a title (Access Disp2020_T).</summary>
Friend NotInheritable Class AvcDispLineRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdTitle As Integer?
    Public Property IdClsfAccess As Integer?
    Public Property Classification As String = String.Empty
    Public Property Amount As Decimal
    Public Property Explanation As String = String.Empty
    Public Property CreatedAt As Date?
    Public Property SourceRow As AvcSourceRow
End Class

Friend NotInheritable Class AvcDispSet
    Public ReadOnly Property Headers As New List(Of AvcDispHeaderRow)()
    Public ReadOnly Property Titles As New List(Of AvcDispTitleRow)()
    Public ReadOnly Property Lines As New List(Of AvcDispLineRow)()
    ''' <summary>What cannot be taken from Access as it is. Anything here stops the migration.</summary>
    Public ReadOnly Property BadRows As New List(Of AvcBadRow)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
    ''' <summary>The units whose file has Disp2020_H (even empty).</summary>
    Public ReadOnly Property UnitsWithTable As New List(Of Integer)()
End Class

''' <summary>Reads the three Disp2020 tables of every ticked unit's file.</summary>
Friend NotInheritable Class AvcDispReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "Disp2020_H"
    Private Const TitleTable As String = "Disp2020_S"
    Private Const LineTable As String = "Disp2020_T"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcDispSet
        Try
            Dim k_result As New AvcDispSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_headers As String = AccessSchema.ResolveTableName(k_cn, AccessTable)
                    If k_headers Is Nothing Then Continue For
                    k_result.UnitsWithTable.Add(k_unit.IdUnitate)
                    Dim k_titles As String = AccessSchema.ResolveTableName(k_cn, TitleTable)
                    Dim k_lines As String = AccessSchema.ResolveTableName(k_cn, LineTable)
                    If k_titles Is Nothing OrElse k_lines Is Nothing Then
                        k_result.BadRows.Add(New AvcBadRow() With {
                            .IdUnitate = k_unit.IdUnitate, .Reason = "Fișiere Access cu Disp2020_H, dar fără titluri sau desfășurare",
                            .What = "lipsesc " & String.Join(", ", {If(k_titles Is Nothing, TitleTable, Nothing), If(k_lines Is Nothing, LineTable, Nothing)}.Where(Function(k_n) k_n IsNot Nothing))})
                        Continue For
                    End If
                    ReadHeaders(k_context.ReadLog, k_cn, k_headers, k_unit.IdUnitate, k_result)
                    ReadTitles(k_context.ReadLog, k_cn, k_titles, k_unit.IdUnitate, k_result)
                    ReadLines(k_context.ReadLog, k_cn, k_lines, k_unit.IdUnitate, k_result)
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Sub ReadHeaders(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcDispSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, AccessTable, {"IdDisp", "Numar", "Data", "Cap", "CCB", "DTQ"}, k_result)
            While k_reader.Read()
                Dim k_id = Number(k_reader.ValueOrMissing("IdDisp"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "Disp2020_H: rând fără IdDisp", k_reader.Row())
                    Continue While
                End If
                Dim k_row As New AvcDispHeaderRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .OrderNumber = AvcSql.AsText(k_reader.ValueOrMissing("Numar")),
                    .OrderDate = DayOf(k_reader.ValueOrMissing("Data")), .Chapter = AvcSql.AsText(k_reader.ValueOrMissing("Cap")),
                    .Account = AvcSql.AsText(k_reader.ValueOrMissing("CCB")), .CreatedAt = DayOf(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()}
                Dim k_wrong As New List(Of String)()
                If k_row.OrderNumber.Length = 0 Then k_wrong.Add("Numar (gol)")
                If k_row.OrderNumber.Length > 255 Then k_wrong.Add("Numar (peste 255 de caractere)")
                If Not k_row.OrderDate.HasValue Then k_wrong.Add("Data")
                If k_row.Chapter.Length = 0 OrElse k_row.Chapter.Length > 5 Then k_wrong.Add("Cap (gol sau peste 5 caractere)")
                If k_row.Account.Length = 0 OrElse k_row.Account.Length > 3 Then k_wrong.Add("CCB (gol sau peste 3 caractere)")
                WrongCells(k_result, k_unit, $"dispoziția cu IdDisp {Text(k_id.Value)}", k_wrong, k_row.SourceRow)
                k_result.Headers.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadTitles(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcDispSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, TitleTable, {"IDDispTitlu", "IDDisp", "Titlu", "Suma", "Explicatie", "DTQ"}, k_result)
            While k_reader.Read()
                Dim k_id = Number(k_reader.ValueOrMissing("IDDispTitlu"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "Disp2020_S: rând fără IDDispTitlu", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcDispTitleRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdHeader = Number(k_reader.ValueOrMissing("IDDisp")),
                    .Title = AvcSql.AsText(k_reader.ValueOrMissing("Titlu")), .Amount = Needed(k_reader, "Suma", k_wrong),
                    .Explanation = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .CreatedAt = DayOf(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()}
                If k_row.Title.Length = 0 OrElse k_row.Title.Length > 2 Then k_wrong.Add("Titlu (gol sau peste 2 caractere)")
                If k_row.Explanation.Length > 255 Then k_wrong.Add("Explicatie (peste 255 de caractere)")
                WrongCells(k_result, k_unit, $"titlul cu IDDispTitlu {Text(k_id.Value)}", k_wrong, k_row.SourceRow)
                k_result.Titles.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadLines(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcDispSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, LineTable, {"IDDispSub", "IdDispTitlu", "IdClsf", "Clsf", "Valoare", "Explicatie", "DTQ"}, k_result)
            While k_reader.Read()
                Dim k_id = Number(k_reader.ValueOrMissing("IDDispSub"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "Disp2020_T: rând fără IDDispSub", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcDispLineRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdTitle = Number(k_reader.ValueOrMissing("IdDispTitlu")),
                    .IdClsfAccess = Number(k_reader.ValueOrMissing("IdClsf")), .Classification = AvcSql.AsText(k_reader.ValueOrMissing("Clsf")),
                    .Amount = Needed(k_reader, "Valoare", k_wrong), .Explanation = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                    .CreatedAt = DayOf(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()}
                If k_row.Classification.Length > 255 Then k_wrong.Add("Clsf (peste 255 de caractere)")
                If k_row.Explanation.Length > 255 Then k_wrong.Add("Explicatie (peste 255 de caractere)")
                WrongCells(k_result, k_unit, $"rândul cu IDDispSub {Text(k_id.Value)}", k_wrong, k_row.SourceRow)
                k_result.Lines.Add(k_row)
            End While
        End Using
    End Sub

    ' ── what cannot go as it is ────────────────────────────────────────────────

    Private Shared Function Text(k_number As Integer) As String
        Return k_number.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Sub NoNumber(k_result As AvcDispSet, k_unit As Integer, k_what As String, k_source As AvcSourceRow)
        k_result.BadRows.Add(New AvcBadRow() With {.IdUnitate = k_unit, .Reason = "Rânduri fără număr de identificare", .What = k_what, .Source = k_source})
    End Sub

    Private Shared Sub WrongCells(k_result As AvcDispSet, k_unit As Integer, k_what As String, k_wrong As List(Of String), k_source As AvcSourceRow)
        If k_wrong.Count = 0 Then Return
        k_result.BadRows.Add(New AvcBadRow() With {
            .IdUnitate = k_unit, .Reason = "Câmp obligatoriu gol sau care nu se poate aduce exact", .What = $"{k_what}: {String.Join(", ", k_wrong)}", .Source = k_source})
    End Sub

    Private Shared Sub CheckMissing(k_reader As AvcAccessReader, k_table As String, k_columns As String(), k_result As AvcDispSet)
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) Then
                Dim k_label As String = k_table & "." & k_column
                If Not k_result.MissingColumns.Contains(k_label) Then k_result.MissingColumns.Add(k_label)
            End If
        Next
    End Sub

    ' ── cell values ─────────────────────────────────────────────────────────────

    ' An amount that must be there; empty or unreadable is named in k_wrong.
    Private Shared Function Needed(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Decimal
        Dim k_bad As Boolean = False
        Dim k_value As Decimal? = AvcCells.Amount(k_reader.ValueOrMissing(k_column), k_bad)
        If k_bad OrElse Not k_value.HasValue Then k_wrong.Add(k_column)
        Return k_value.GetValueOrDefault()
    End Function

    Private Shared Function Number(k_value As Object) As Integer?
        Dim k_parsed As Integer
        If Integer.TryParse(AvcSql.AsText(k_value), NumberStyles.Integer, CultureInfo.InvariantCulture, k_parsed) Then Return k_parsed
        Return Nothing
    End Function

    ' The Access date as it is; Nothing when the cell is empty or is not a date.
    Private Shared Function DayOf(k_value As Object) As Date?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date)
        Dim k_date As Date
        If Date.TryParse(AvcSql.AsText(k_value), CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
        Return Nothing
    End Function

End Class
