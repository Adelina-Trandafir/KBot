Option Strict On
Imports System.Text.Json
Imports System.Threading

Partial Public Class QueryParamsForm
    Private NotInheritable Class CatalogChoiceRow
        Friend p_combo As KBotComboBox
        Friend p_contextKey As String
        Friend p_loaded As Boolean
        Friend p_failed As Boolean
        Friend p_initialValue As String
    End Class

    Private ReadOnly p_catalogRows As New Dictionary(Of Integer, CatalogChoiceRow)
    Private ReadOnly p_indexes As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
    Private ReadOnly p_choiceCache As New Dictionary(Of String, List(Of ApplicationSqlChoice))(StringComparer.Ordinal)
    Private p_client As AdminClient
    Private p_database As String
    Private p_previousCatalogValues As IDictionary(Of String, String)
    Private p_cancelCatalog As CancellationTokenSource
    Private p_catalogBusy As Boolean
    Private p_updatePending As Boolean
    Private p_settingChoice As Boolean
    Private p_catalogClosed As Boolean

    Friend Sub UseCatalogSelectors(p_client As AdminClient, p_database As String, p_previous As IDictionary(Of String, String))
        Me.p_client = p_client
        Me.p_database = p_database
        p_previousCatalogValues = p_previous
        p_cancelCatalog = New CancellationTokenSource()
        For p_position As Integer = 0 To _query.Params.Count - 1
            Dim p_param As QueryParamDef = _query.Params(p_position)
            p_indexes.Add(p_param.Name, p_position)
            If p_param.p_selector Is Nothing Then
                AddHandler _fields(p_position).Leave, AddressOf CatalogContextChanged
                Continue For
            End If
            Dim p_old As KBotTextBox = _fields(p_position)
            Dim p_combo As New KBotComboBox With {
                .Anchor = p_old.Anchor,
                .Margin = p_old.Margin,
                .Size = p_old.Size,
                .TabIndex = p_old.TabIndex,
                .Editable = True,
                .LimitToList = True,
                .RequireExplicitSelection = True,
                .FindAsYouType = True,
                .FindInItemOrder = True,
                .FitDropDownToWorkingArea = True,
                .DropDownWidth = 440,
                .PlaceholderText = "Alegeți din listă"
            }
            tlyParams.Controls.Remove(p_old)
            p_old.Dispose()
            tlyParams.Controls.Add(p_combo, 1, p_position)
            Dim p_remembered As String = Nothing
            If p_previous IsNot Nothing Then p_previous.TryGetValue(p_param.Name, p_remembered)
            p_catalogRows(p_position) = New CatalogChoiceRow With {.p_combo = p_combo, .p_initialValue = p_remembered}
            tips.SetToolTipHeader(p_combo, p_param.p_selector.p_definition.p_label)
            tips.SetToolTipText(p_combo, p_param.Explanation)
            AddHandler p_combo.SelectedIndexChanged, AddressOf CatalogContextChanged
            AddHandler p_combo.DropDown, AddressOf RetryCatalogChoice
            AddHandler p_combo.Enter, AddressOf RetryCatalogChoice
        Next
        AddHandler Shown, AddressOf CatalogContextChanged
        AddHandler FormClosed, AddressOf CancelCatalogChoices
    End Sub

    Private Function ParamEditor(p_index As Integer) As Control
        Dim p_row As CatalogChoiceRow = Nothing
        If p_catalogRows.TryGetValue(p_index, p_row) Then Return p_row.p_combo
        Return _fields(p_index)
    End Function

    Private Function ParamValue(p_index As Integer, p_commit As Boolean, ByRef p_problem As String) As Object
        Dim p_param As QueryParamDef = _query.Params(p_index)
        Dim p_row As CatalogChoiceRow = Nothing
        If Not p_catalogRows.TryGetValue(p_index, p_row) Then Return p_param.Parse(_fields(p_index).Text, p_problem)
        p_problem = String.Empty
        If p_commit Then p_row.p_combo.CommitText()
        Dim p_choice As ApplicationSqlChoice = TryCast(p_row.p_combo.SelectedItem, ApplicationSqlChoice)
        If p_choice IsNot Nothing AndAlso p_row.p_loaded AndAlso
           String.Equals(p_row.p_contextKey, ContextKey(ContextValues(p_param.p_selector)), StringComparison.Ordinal) Then Return p_choice.p_key
        If p_param.Required Then p_problem = "Alegeți o valoare pentru «" & p_param.Label & "» din baza indicată."
        Return Nothing
    End Function

    Private Function ContextValues(p_plan As ApplicationSqlSelectorPlan) As Dictionary(Of String, Object)
        Dim p_values As New Dictionary(Of String, Object)(StringComparer.Ordinal)
        For Each p_dependency As ApplicationSqlSelectorDependency In p_plan.p_definition.p_dependencies
            Dim p_field As String = Nothing
            Dim p_index As Integer
            If Not p_plan.p_dependencyFields.TryGetValue(p_dependency.p_key, p_field) OrElse Not p_indexes.TryGetValue(p_field, p_index) Then Continue For
            Dim p_problem As String = String.Empty
            Dim p_value As Object = ParamValue(p_index, False, p_problem)
            If p_value IsNot Nothing AndAlso p_problem.Length = 0 Then p_values.Add(p_dependency.p_key, p_value)
        Next
        Return p_values
    End Function

    Private Shared Function ContextKey(p_values As Dictionary(Of String, Object)) As String
        Return JsonSerializer.Serialize(p_values)
    End Function

    Private Async Sub CatalogContextChanged(p_sender As Object, p_event As EventArgs)
        If Not p_settingChoice Then Await RefreshCatalogChoicesAsync()
    End Sub

    Private Async Sub RetryCatalogChoice(p_sender As Object, p_event As EventArgs)
        Dim p_row As CatalogChoiceRow = p_catalogRows.Values.FirstOrDefault(Function(p_candidate) p_candidate.p_combo Is p_sender)
        If p_row IsNot Nothing AndAlso p_row.p_failed Then
            p_row.p_contextKey = Nothing
            Await RefreshCatalogChoicesAsync()
        End If
    End Sub

    Private Sub CancelCatalogChoices(p_sender As Object, p_event As FormClosedEventArgs)
        p_catalogClosed = True
        p_cancelCatalog.Cancel()
        p_cancelCatalog.Dispose()
    End Sub

    Private Async Function RefreshCatalogChoicesAsync() As Task
        If p_catalogClosed OrElse p_cancelCatalog Is Nothing OrElse IsDisposed Then Return
        If p_catalogBusy Then
            p_updatePending = True
            Return
        End If
        Dim p_token As CancellationToken = p_cancelCatalog.Token
        p_catalogBusy = True
        btnOk.Enabled = False
        Try
            Do
                p_updatePending = False
                For Each p_item As KeyValuePair(Of Integer, CatalogChoiceRow) In p_catalogRows.OrderBy(Function(p_pair) p_pair.Key)
                    p_token.ThrowIfCancellationRequested()
                    Await RefreshCatalogRowAsync(p_item.Key, p_item.Value, p_token)
                Next
            Loop While p_updatePending
        Catch p_cancelled As OperationCanceledException When p_token.IsCancellationRequested
        Catch p_problem As Exception
            GlobalErrorLog.Write("QueryParamsForm.RefreshCatalogChoicesAsync", p_problem)
            If Not IsDisposed AndAlso Not p_token.IsCancellationRequested Then KBotMessage.Show(Me, p_problem.Message, "Selectoare SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            p_catalogBusy = False
            If Not IsDisposed AndAlso Not p_token.IsCancellationRequested Then btnOk.Enabled = True
        End Try
    End Function

    Private Async Function RefreshCatalogRowAsync(p_index As Integer, p_row As CatalogChoiceRow, p_token As CancellationToken) As Task
        Dim p_plan As ApplicationSqlSelectorPlan = _query.Params(p_index).p_selector
        Dim p_context As Dictionary(Of String, Object) = ContextValues(p_plan)
        Dim p_contextKey As String = ContextKey(p_context)
        If String.Equals(p_contextKey, p_row.p_contextKey, StringComparison.Ordinal) Then Return
        p_row.p_contextKey = p_contextKey
        p_row.p_loaded = False
        p_row.p_failed = False
        FillCombo(p_row, New List(Of ApplicationSqlChoice), Nothing)
        Dim p_missing As ApplicationSqlSelectorDependency = p_plan.p_definition.p_dependencies.
            FirstOrDefault(Function(p_dep) p_dep.p_required AndAlso Not p_context.ContainsKey(p_dep.p_key))
        If p_missing IsNot Nothing Then
            Dim p_field As String = Nothing
            Dim p_dependencyIndex As Integer
            Dim p_label As String = p_missing.p_key
            If p_plan.p_dependencyFields.TryGetValue(p_missing.p_key, p_field) AndAlso p_indexes.TryGetValue(p_field, p_dependencyIndex) Then
                p_label = _query.Params(p_dependencyIndex).Label
            End If
            _explanations(p_index).Text = "Completați mai întâi «" & p_label & "»."
            Return
        End If
        _explanations(p_index).Text = "Se citesc opțiunile din bază…"
        Dim p_cacheKey As String = p_plan.p_ref & ChrW(0) & p_plan.p_ownerColumn & ChrW(0) & p_contextKey
        Dim p_options As List(Of ApplicationSqlChoice) = Nothing
        Try
            If Not p_choiceCache.TryGetValue(p_cacheKey, p_options) Then
                p_options = Await ApplicationSqlSelectorLookup.ReadAsync(p_client, p_database, p_plan, p_context, p_token)
                p_choiceCache(p_cacheKey) = p_options
            End If
        Catch p_problem As Exception When Not p_token.IsCancellationRequested
            p_row.p_failed = True
            _explanations(p_index).Text = p_problem.Message & " Reveniți în câmp pentru reîncercare."
            tips.SetToolTipText(p_row.p_combo, _explanations(p_index).Text)
            Return
        End Try
        p_token.ThrowIfCancellationRequested()
        If Not String.Equals(p_contextKey, ContextKey(ContextValues(p_plan)), StringComparison.Ordinal) Then
            p_updatePending = True
            Return
        End If
        Dim p_initial As String = If(CanRestoreInitial(p_plan, p_context), p_row.p_initialValue, Nothing)
        p_row.p_loaded = True
        FillCombo(p_row, p_options, p_initial)
        p_row.p_initialValue = Nothing
        Dim p_from As String = If(p_plan.p_definition.p_database = "selected_unit", p_database, p_plan.p_definition.p_database)
        _explanations(p_index).Text = If(p_options.Count = 0, "Lista nu are valori în contextul ales.", p_plan.p_definition.p_label & " · " & p_from)
        tips.SetToolTipText(p_row.p_combo, _explanations(p_index).Text)
    End Function

    Private Function CanRestoreInitial(p_plan As ApplicationSqlSelectorPlan, p_values As IReadOnlyDictionary(Of String, Object)) As Boolean
        If p_previousCatalogValues Is Nothing Then Return False
        For Each p_dep As KeyValuePair(Of String, String) In p_plan.p_dependencyFields
            Dim p_previous As String = Nothing
            Dim p_current As Object = Nothing
            p_previousCatalogValues.TryGetValue(p_dep.Value, p_previous)
            p_values.TryGetValue(p_dep.Key, p_current)
            If Not String.Equals(If(p_previous, String.Empty), ApplicationSqlSelectorLookup.InvariantKey(p_current), StringComparison.Ordinal) Then Return False
        Next
        Return True
    End Function

    Private Sub FillCombo(p_row As CatalogChoiceRow, p_items As IReadOnlyList(Of ApplicationSqlChoice), p_selectedKey As String)
        Dim p_combo As KBotComboBox = p_row.p_combo
        p_settingChoice = True
        p_combo.BeginUpdate()
        Try
            p_combo.Items.Clear()
            p_combo.Text = String.Empty
            Dim p_selected As ApplicationSqlChoice = Nothing
            For Each p_choice As ApplicationSqlChoice In p_items
                p_combo.Items.Add(p_choice)
                If p_selectedKey IsNot Nothing AndAlso String.Equals(ApplicationSqlSelectorLookup.InvariantKey(p_choice.p_key), p_selectedKey, StringComparison.Ordinal) Then p_selected = p_choice
            Next
            If p_selected IsNot Nothing Then p_combo.SelectedItem = p_selected
        Finally
            p_combo.EndUpdate()
            p_settingChoice = False
        End Try
    End Sub
End Class
