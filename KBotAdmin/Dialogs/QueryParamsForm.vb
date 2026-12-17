Option Strict On
Imports System.Globalization

''' <summary>
''' The window that opens before a query with parameters runs (tree group «_Interogari» of the page «Tabele», page «SQL aplicatii»):
''' what the query does, the database it runs on, and a grid with one row per parameter -- name, MariaDB type, value (text, list or
''' date) and explanation (SLICE-ME23-15). «Ruleaza» checks every value against its type (<see cref="QueryParamDef.Parse"/>); the
''' values are then read from <see cref="Values"/>. A query without parameters still opens this window, so the operator reads what it
''' does before it runs.
''' </summary>
Public Class QueryParamsForm

    Private Const NameColumn As String = "name"
    Private Const TypeColumn As String = "type"
    Private Const ValueColumn As String = "value"
    Private Const ExplainColumn As String = "explain"
    ''' <summary>The rows the designer size was drawn for; the window grows or shrinks by the difference.</summary>
    Private Const DesignedRows As Integer = 6
    Private Const YesText As String = "Da"
    Private Const NoText As String = "Nu"

    Private ReadOnly _query As QueryDef
    Private ReadOnly _values As New Dictionary(Of String, Object)(StringComparer.Ordinal)
    ''' <summary>Per parameter: the type the value is checked against (the declared one, or the one of its column).</summary>
    Private ReadOnly _types As QueryParamType()
    ''' <summary>Per parameter: the fixed list of its cell (yes / no, the values of an enum column); Nothing = no fixed list.</summary>
    Private ReadOnly _fixedChoices As List(Of Object)()
    Private _typesClient As AdminClient
    Private _typesDatabase As String

    ''' <param name="k_query">The query to ask the values of.</param>
    ''' <param name="k_db">The database it will run on (only shown here).</param>
    ''' <param name="k_previous">The values typed the last time this query ran (name -> text), or Nothing.</param>
    Public Sub New(k_query As QueryDef, k_db As String, k_previous As IDictionary(Of String, String),
                   Optional p_targetCaption As String = Nothing)
        InitializeComponent()
        Icon = AdminIcon.Value
        _query = k_query
        _types = k_query.Params.Select(Function(k_param) k_param.ParamType).ToArray()
        _fixedChoices = New List(Of Object)(k_query.Params.Count - 1) {}
        Text = "Interogare: " & k_query.Title
        lblDescription.Text = k_query.Description
        lblDatabase.Text = If(p_targetCaption, "Rulează pe baza " & k_db & " (doar citește, nu schimbă nimic).")
        dgvParams.Column(ValueColumn).ValueFormatter = AddressOf ShownValue

        For k_i As Integer = 0 To k_query.Params.Count - 1
            Dim k_param As QueryParamDef = k_query.Params(k_i)
            Dim k_row As KBotDataRow = dgvParams.AddRow()
            k_row(NameColumn) = k_param.Label & If(k_param.Required, String.Empty, " (opțional)")
            k_row(TypeColumn) = DeclaredTypeName(k_param.ParamType)
            k_row(ExplainColumn) = k_param.Explanation
            Dim k_text As String = Nothing
            If k_previous IsNot Nothing Then k_previous.TryGetValue(k_param.Name, k_text)
            k_row(ValueColumn) = If(k_text, String.Empty)
            SetKind(k_i, k_param.ParamType)
        Next

        ' The window is authored for DesignedRows parameters: it gives back or asks for the rows of this query.
        Dim k_rows As Integer = Math.Max(3, Math.Min(12, k_query.Params.Count))
        ClientSize = New Size(ClientSize.Width,
                              ClientSize.Height + CInt(Math.Round((k_rows - DesignedRows) * dgvParams.RowHeight * AppScaling.FactorFor(Me))))
    End Sub

    ''' <summary>SLICE-ME23-15: the window reads from <paramref name="k_database"/> the column behind each parameter, once it is shown.</summary>
    Friend Sub UseColumnTypes(k_client As AdminClient, k_database As String)
        _typesClient = k_client
        _typesDatabase = k_database
    End Sub

    ''' <summary>The values checked and typed (parameter name -> value; Nothing = an optional field left empty). Read after the window closed with OK.</summary>
    Public ReadOnly Property Values As IDictionary(Of String, Object)
        Get
            Return _values
        End Get
    End Property

    ''' <summary>What the operator typed or picked (parameter name -> text), to offer again the next time the same query opens.</summary>
    Public Function TypedTexts() As Dictionary(Of String, String)
        Dim k_texts As New Dictionary(Of String, String)(StringComparer.Ordinal)
        For k_i As Integer = 0 To _query.Params.Count - 1
            If p_catalogRows.ContainsKey(k_i) Then
                Dim k_choice As ApplicationSqlChoice = TryCast(Cell(k_i), ApplicationSqlChoice)
                k_texts(_query.Params(k_i).Name) = ApplicationSqlSelectorLookup.InvariantKey(k_choice?.p_key)
            Else
                k_texts(_query.Params(k_i).Name) = ShownValue(Cell(k_i))
            End If
        Next
        Return k_texts
    End Function

    Private Function Cell(k_index As Integer) As Object
        Return dgvParams.Rows(k_index)(ValueColumn)
    End Function

    Private Sub SetCell(k_index As Integer, k_column As String, k_value As Object)
        dgvParams.Rows(k_index)(k_column) = k_value
        dgvParams.Invalidate()
    End Sub

    Private Shared Function ShownValue(k_value As Object) As String
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Return If(k_value?.ToString(), String.Empty)
    End Function

    ''' <summary>How the value cell of a parameter is edited: a date gets the calendar, yes / no a list, the rest is typed.</summary>
    Private Sub SetKind(k_index As Integer, k_type As QueryParamType)
        Dim k_row As KBotDataRow = dgvParams.Rows(k_index)
        If k_type = QueryParamType.Date Then
            k_row.SetCellKind(ValueColumn, KBotColumnType.Text, KBotValueType.DateTime)
        ElseIf k_type = QueryParamType.BooleanValue Then
            _fixedChoices(k_index) = New List(Of Object) From {YesText, NoText}
            k_row.SetCellKind(ValueColumn, KBotColumnType.Combo)
        Else
            k_row.SetCellKind(ValueColumn, KBotColumnType.Text)
        End If
    End Sub

    Private Shared Function DeclaredTypeName(k_type As QueryParamType) As String
        Select Case k_type
            Case QueryParamType.WholeNumber : Return "int"
            Case QueryParamType.Number : Return "decimal"
            Case QueryParamType.Date : Return "date"
            Case QueryParamType.BooleanValue : Return "boolean"
            Case QueryParamType.BinaryHex : Return "binary"
            Case QueryParamType.Text : Return "text"
            Case Else : Return "necunoscut"
        End Select
    End Function

    ' ------------------------------------------------------------------
    ' The column behind each parameter (SLICE-ME23-15)
    ' ------------------------------------------------------------------

    Private Async Function ReadColumnTypesAsync() As Task
        If _typesClient Is Nothing OrElse _query.Params.Count = 0 Then Return
        Try
            Dim k_targets As Dictionary(Of Integer, SqlParamColumn) = ApplicationSqlColumnTypes.Find(_query.Sql, _query.Params)
            Await ApplicationSqlColumnTypes.ReadAsync(_typesClient, _typesDatabase, k_targets)
            If IsDisposed Then Return
            For Each k_pair As KeyValuePair(Of Integer, SqlParamColumn) In k_targets
                Apply(k_pair.Key, k_pair.Value)
            Next
            NameTheEnds(k_targets)
        Catch ex As Exception
            ' The window stays usable with the declared types.
            GlobalErrorLog.Write("QueryParamsForm.ReadColumnTypesAsync", ex)
        End Try
    End Function

    Private Sub Apply(k_index As Integer, k_target As SqlParamColumn)
        Dim k_param As QueryParamDef = _query.Params(k_index)
        Dim k_selector As Boolean = p_catalogRows.ContainsKey(k_index)
        If k_target.p_usage = "limit" OrElse k_target.p_usage = "offset" Then
            SetCell(k_index, NameColumn, If(k_target.p_usage = "limit", "LIMIT", "OFFSET"))
            SetCell(k_index, TypeColumn, "int")
            _types(k_index) = QueryParamType.WholeNumber
            If Not k_selector Then SetCell(k_index, ExplainColumn, If(k_target.p_usage = "limit",
                "Câte rânduri se aduc cel mult.", "Câte rânduri se sar de la început."))
            Return
        End If
        If k_target.p_dataType.Length = 0 Then Return

        Dim k_column As String = k_target.p_table & "." & k_target.p_column
        SetCell(k_index, NameColumn, k_target.p_column & If(k_param.Required, String.Empty, " (opțional)"))
        Dim k_type As QueryParamType = _types(k_index)
        Dim k_shownType As String = k_target.p_columnType
        Select Case k_target.p_function
            Case "YEAR", "MONTH", "DAY"
                k_type = QueryParamType.WholeNumber
                k_shownType = "int"
            Case "DATE"
                k_type = QueryParamType.Date
                k_shownType = "date"
            Case Else
                If k_type = QueryParamType.CatalogValue OrElse k_type = QueryParamType.Text Then k_type = TypeOfColumn(k_target.p_dataType)
        End Select
        SetCell(k_index, TypeColumn, k_shownType)
        _types(k_index) = k_type

        If Not k_selector Then
            If k_target.p_dataType = "enum" Then
                _fixedChoices(k_index) = System.Text.RegularExpressions.Regex.Matches(k_target.p_columnType, "'((?:[^']|'')*)'").
                    Cast(Of System.Text.RegularExpressions.Match)().Select(Function(k_m) CObj(k_m.Groups(1).Value.Replace("''", "'"))).ToList()
                dgvParams.Rows(k_index).SetCellKind(ValueColumn, KBotColumnType.Combo)
            Else
                SetKind(k_index, k_type)
            End If
            Dim k_role As String = If(String.IsNullOrWhiteSpace(k_param.p_role), String.Empty, k_param.p_role.Trim().TrimEnd("."c) & ". ")
            SetCell(k_index, ExplainColumn, k_role & Sentence(k_target, k_column) &
                    If(k_target.p_comment.Length = 0, String.Empty, " Despre coloană: " & k_target.p_comment))
        End If
        dgvParams.Invalidate()
    End Sub

    ''' <summary>Two values for the same column (a period, a range) are told apart: «de la» and «pana la».</summary>
    Private Sub NameTheEnds(k_targets As Dictionary(Of Integer, SqlParamColumn))
        For Each k_group In k_targets.Where(Function(k_pair) k_pair.Value.p_dataType.Length > 0).
                GroupBy(Function(k_pair) k_pair.Value.p_table & "." & k_pair.Value.p_column).Where(Function(k_same) k_same.Count() > 1)
            For Each k_pair As KeyValuePair(Of Integer, SqlParamColumn) In k_group
                Dim k_end As String = If(k_pair.Value.p_usage.StartsWith(">"c), " (de la)", If(k_pair.Value.p_usage.StartsWith("<"c), " (până la)", String.Empty))
                If k_end.Length > 0 Then SetCell(k_pair.Key, NameColumn, CStr(dgvParams.Rows(k_pair.Key)(NameColumn)) & k_end)
            Next
        Next
    End Sub

    Private Shared Function Sentence(k_target As SqlParamColumn, k_column As String) As String
        Dim k_subject As String = If(k_target.p_function.Length = 0, k_column, k_target.p_function & "(" & k_column & ")")
        Select Case k_target.p_usage
            Case "scrie" : Return "Valoarea care se scrie în " & k_column & "."
            Case "=", "<=>", "functie" : Return "Rândurile în care " & k_subject & " este egal cu valoarea."
            Case "<>", "!=" : Return "Rândurile în care " & k_subject & " este diferit de valoare."
            Case ">" : Return "Rândurile în care " & k_subject & " este mai mare decât valoarea."
            Case ">=" : Return "Rândurile în care " & k_subject & " este cel puțin valoarea."
            Case "<" : Return "Rândurile în care " & k_subject & " este mai mic decât valoarea."
            Case "<=" : Return "Rândurile în care " & k_subject & " este cel mult valoarea."
            Case "LIKE" : Return "Rândurile în care " & k_subject & " seamănă cu valoarea (% ține loc de orice text)."
            Case "NOT LIKE" : Return "Rândurile în care " & k_subject & " nu seamănă cu valoarea (% ține loc de orice text)."
            Case "IN" : Return "Una dintre valorile acceptate pentru " & k_subject & "."
            Case "NOT IN" : Return "Una dintre valorile excluse pentru " & k_subject & "."
            Case "BETWEEN" : Return "Una dintre limitele intervalului pentru " & k_subject & "."
            Case Else : Return "Se folosește cu " & k_subject & "."
        End Select
    End Function

    Private Shared Function TypeOfColumn(k_dataType As String) As QueryParamType
        Select Case k_dataType
            Case "tinyint", "smallint", "mediumint", "int", "bigint", "year" : Return QueryParamType.WholeNumber
            Case "decimal", "float", "double" : Return QueryParamType.Number
            Case "date", "datetime", "timestamp" : Return QueryParamType.Date
            Case "binary", "varbinary", "tinyblob", "blob", "mediumblob", "longblob" : Return QueryParamType.CatalogValue
            Case Else : Return QueryParamType.Text
        End Select
    End Function

    ' ------------------------------------------------------------------
    ' The window
    ' ------------------------------------------------------------------

    Private Sub DgvParams_ComboItemsRequested(k_sender As Object, e As KBotComboItemsEventArgs) Handles dgvParams.ComboItemsRequested
        Try
            If e.ColumnKey <> ValueColumn Then Return
            Dim k_row As CatalogChoiceRow = Nothing
            If p_catalogRows.TryGetValue(e.RowIndex, k_row) Then
                e.Items = k_row.p_items.Cast(Of Object)().ToList()
                If k_row.p_failed Then RetryCatalogChoice(k_row)
            ElseIf _fixedChoices(e.RowIndex) IsNot Nothing Then
                e.Items = _fixedChoices(e.RowIndex)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("QueryParamsForm.DgvParams_ComboItemsRequested", ex)
        End Try
    End Sub

    ''' <summary>Text typed in a list cell must name one of its rows.</summary>
    Private Sub DgvParams_CellValidating(k_sender As Object, e As KBotCellValidatingEventArgs) Handles dgvParams.CellValidating
        Try
            If e.ColumnKey <> ValueColumn Then Return
            Dim k_typed As String = TryCast(e.ProposedValue, String)
            If k_typed Is Nothing OrElse k_typed.Trim().Length = 0 Then Return
            Dim k_items As IEnumerable(Of Object) = Nothing
            Dim k_row As CatalogChoiceRow = Nothing
            If p_catalogRows.TryGetValue(e.RowIndex, k_row) Then
                k_items = k_row.p_items.Cast(Of Object)()
            Else
                k_items = _fixedChoices(e.RowIndex)
            End If
            If k_items Is Nothing Then Return
            Dim k_compare As CompareInfo = CultureInfo.GetCultureInfo("ro-RO").CompareInfo
            Const k_options As CompareOptions = CompareOptions.IgnoreCase Or CompareOptions.IgnoreNonSpace
            Dim k_hits As List(Of Object) = k_items.Where(Function(k_item) k_compare.Compare(k_item.ToString(), k_typed.Trim(), k_options) = 0).ToList()
            If k_hits.Count = 0 Then k_hits = k_items.Where(Function(k_item) k_compare.IsPrefix(k_item.ToString(), k_typed.Trim(), k_options)).ToList()
            If k_hits.Count = 1 Then
                e.ProposedValue = k_hits(0)
                Return
            End If
            e.Cancel = True
            KBotMessage.Show(Me, "«" & k_typed & "» nu este o valoare din listă. Alegeți una din listă.", "Interogare",
                             MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            GlobalErrorLog.Write("QueryParamsForm.DgvParams_CellValidating", ex)
        End Try
    End Sub

    Private Sub DgvParams_CellValueChanged(k_sender As Object, e As KBotCellValueEventArgs) Handles dgvParams.CellValueChanged
        CatalogContextChanged(k_sender, e)
    End Sub

    Private Async Sub QueryParamsForm_Shown(k_sender As Object, e As EventArgs) Handles Me.Shown
        Try
            If _query.Params.Count = 0 Then
                btnOk.Focus()
                Return
            End If
            dgvParams.Focus()
            Await ReadColumnTypesAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("QueryParamsForm.QueryParamsForm_Shown", ex)
        End Try
    End Sub

    Private Sub BtnOk_Click(k_sender As Object, e As EventArgs) Handles btnOk.Click
        If p_catalogBusy Then Return
        Try
            If Not dgvParams.CommitPendingEdit() Then Return
            _values.Clear()
            For k_i As Integer = 0 To _query.Params.Count - 1
                Dim k_problem As String = String.Empty
                Dim k_value As Object = ParamValue(k_i, k_problem)
                If k_problem <> String.Empty Then
                    KBotMessage.Show(Me, k_problem, "Interogare", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    dgvParams.EditCell(ValueColumn, k_i)
                    Return
                End If
                _values(_query.Params(k_i).Name) = k_value
            Next
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("QueryParamsForm.BtnOk_Click", ex)
        End Try
    End Sub

    ''' <summary>The value of one row, checked against its type; <paramref name="k_problem"/> says what is wrong with it.</summary>
    Private Function ParamValue(k_index As Integer, ByRef k_problem As String) As Object
        Dim k_param As QueryParamDef = _query.Params(k_index)
        k_problem = String.Empty
        If p_catalogRows.ContainsKey(k_index) Then Return SelectorValue(k_index, k_problem)
        Dim k_text As String = ShownValue(Cell(k_index))
        If _types(k_index) = QueryParamType.BooleanValue Then
            If k_text = YesText Then k_text = "1"
            If k_text = NoText Then k_text = "0"
        End If
        Dim k_name As String = CStr(dgvParams.Rows(k_index)(NameColumn))
        Dim k_checked As New QueryParamDef(k_param.Name, k_name, _types(k_index), k_param.Required, k_param.Explanation, k_param.p_catalogInput)
        Return k_checked.Parse(k_text, k_problem)
    End Function

End Class
