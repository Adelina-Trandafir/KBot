Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

Partial Friend NotInheritable Class NavetaCadreForm
    Inherits KBotModalForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _year As Integer
    Private ReadOnly _closed As New HashSet(Of Integer)
    Private ReadOnly _roots As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)
    Private _month As Date
    Private _group As String = ""
    Private _data As NavetaLuna
    Private _busy As Boolean
    Private _dirty As Boolean
    Private _connected As Boolean

    Public Sub New(p_api As ApiClient, p_gate As ReauthGate, p_sid As Integer, p_year As Integer)
        _api = p_api
        _gate = p_gate
        _sid = p_sid
        _year = p_year
        _month = New Date(_year, If(_year = Date.Today.Year, Date.Today.Month, 12), 1)
        BuildLayout()
        AddHandler _tree.NodeMouseUp, AddressOf SelectMonth
        AddHandler _tree.RightIconClicked, AddressOf MonthMenu
        AddHandler _nav.SelectionChanged, AddressOf ChangeView
        AddHandler _presence.ButtonClick, AddressOf EditRow
        AddHandler _expenses.ButtonClick, AddressOf EditRow
        AddHandler _add.Click, Async Sub(p_sender, p_event) Await OpenRowAsync(_nav.SelectedKey = PrezentaKey, Nothing)
        AddHandler _remove.Click, AddressOf RemoveRow
        AddHandler _save.Click, Async Sub(p_sender, p_event) Await SaveAsync("")
        AddHandler _reload.Click, Async Sub(p_sender, p_event) Await LoadMonthAsync(_month, _group, True)
        EnableActions()
    End Sub

    Protected Overrides Async Sub OnShown(p_event As EventArgs)
        MyBase.OnShown(p_event)
        Await LoadMonthAsync(_month, "", True)
    End Sub

    Protected Overrides Sub OnFormClosing(p_event As FormClosingEventArgs)
        If p_event.CloseReason = CloseReason.UserClosing AndAlso (_busy OrElse Not DiscardChanges()) Then p_event.Cancel = True
        MyBase.OnFormClosing(p_event)
    End Sub

    Private Shared Function ModeLabel(p_mode As String) As String
        Select Case p_mode
            Case "auto" : Return "Autoturism propriu"
            Case "bilet" : Return "Bilete"
            Case "tren" : Return "Tren clasa a II-a"
            Case "tren-alternativ" : Return "Tren alternativ clasa a II-a"
            Case Else : Return "Abonament auto/naval"
        End Select
    End Function

    Private Shared Function GroupLabel(p_group As String) As String
        Select Case p_group
            Case "abonament" : Return "Abonamente"
            Case "auto" : Return "Autoturism"
            Case Else : Return "Bilete"
        End Select
    End Function

    Private Shared Function RowGroup(p_mode As String) As String
        Return If(p_mode = "bilet" OrElse p_mode = "auto", p_mode, "abonament")
    End Function

    Private Sub BuildTree()
        _tree.Clear()
        _roots.Clear()
        For number As Integer = 12 To 1 Step -1
            Dim month As New Date(_year, number, 1)
            Dim label As String = MonthLabel(month) & If(_closed.Contains(number), " · închisă", "")
            Dim key As String = month.ToString("yyyy-MM", Ro)
            Dim node = _tree.AddItem(key, label, Nothing, My.Resources.Resources.folder_open, My.Resources.Resources.folder_open)
            node.ShowRightIconOnHover = True
            node.RightIcon = My.Resources.Resources.menu
            node.Expanded = number = _month.Month
            node.Tag = (month, "")
            _roots.Add(number, node)
            For Each group As String In {"abonament", "auto", "bilet"}
                Dim child = _tree.AddItem(key & "/" & group, GroupLabel(group), node)
                child.Tag = (month, group)
            Next
        Next
        RestoreTreeSelection()
    End Sub

    Private Sub RestoreTreeSelection()
        Dim root As AdvancedTreeControl.TreeItem = Nothing
        If Not _roots.TryGetValue(_month.Month, root) Then Return
        Dim node = root.Children.Find(Function(p_child) p_child.Key.EndsWith("/" & _group, StringComparison.Ordinal))
        _tree.SelectAndReveal(If(node, root))
    End Sub

    Private Async Sub SelectMonth(p_node As AdvancedTreeControl.TreeItem, p_event As MouseEventArgs)
        If p_node Is Nothing OrElse p_event.Button <> MouseButtons.Left Then Return
        Dim selected = DirectCast(p_node.Tag, ValueTuple(Of Date, String))
        Await LoadMonthAsync(selected.Item1, selected.Item2, False)
    End Sub

    Private Async Function LoadMonthAsync(p_target As Date, p_group As String, p_reload As Boolean) As Task
        If _busy Then
            RestoreTreeSelection()
            Return
        End If
        If _connected AndAlso _data IsNot Nothing AndAlso p_target = _month AndAlso Not p_reload Then
            _group = p_group
            If p_group <> "" Then _nav.SelectedKey = DeconturiKey
            RefreshGrids()
            Return
        End If
        If Not DiscardChanges() Then
            RestoreTreeSelection()
            Return
        End If
        StartWork("Se încarcă luna…")
        Try
            If p_reload OrElse _roots.Count = 0 Then
                Dim months = Await _gate.RunAsync(Function() _api.GetNavetaLuniAsync(_sid, _year, CancellationToken.None))
                _closed.Clear()
                _closed.UnionWith(months.Where(Function(p_item) p_item.Inchisa).Select(Function(p_item) p_item.Luna))
            End If
            Dim result = Await _gate.RunAsync(Function() _api.GetNavetaLunaAsync(_sid, p_target, CancellationToken.None))
            If IsDisposed Then Return
            _data = result
            _dirty = False
            _connected = True
            _month = p_target
            _group = p_group
            If result.Inchisa Then _closed.Add(_month.Month)
            If p_group <> "" Then _nav.SelectedKey = DeconturiKey
            BuildTree()
            RefreshGrids()
        Catch ex As Exception
            If Not IsDisposed Then
                _connected = False
                RestoreTreeSelection()
                ShowError(ex)
            End If
        Finally
            FinishWork()
        End Try
    End Function

    Private Sub MonthMenu(p_node As AdvancedTreeControl.TreeItem, p_event As MouseEventArgs)
        If _busy OrElse p_node Is Nothing OrElse p_node.Parent IsNot Nothing OrElse CustomPopup.ClosedJustNow Then Return
        Dim month = DirectCast(p_node.Tag, ValueTuple(Of Date, String)).Item1
        Dim options As New List(Of CustomPopupItem) From {New CustomPopupItem("reload", "Reîncarcă luna", My.Resources.Resources.refresh)}
        If _connected AndAlso Not _closed.Contains(month.Month) Then options.Add(New CustomPopupItem("close", "Închide luna", My.Resources.Resources.save_32))
        Dim menu As New CustomPopup(options)
        AddHandler menu.ItemClicked, Async Sub(p_sender, p_eventArgs)
                                         Await LoadMonthAsync(month, "", p_eventArgs.Item.Key = "reload")
                                         If p_eventArgs.Item.Key <> "close" OrElse Not Editable() OrElse month <> _month Then Return
                                         Using dialogue As New NavetaApprovalDialog
                                             If dialogue.ShowDialog(Me) = DialogResult.OK Then Await SaveAsync(dialogue.Approval)
                                         End Using
                                     End Sub
        menu.ShowAtCursor(_tree)
    End Sub

    Private Sub ChangeView(p_key As String)
        EnableActions()
    End Sub

    Private Sub RefreshGrids()
        _presence.BeginUpdate()
        _expenses.BeginUpdate()
        Try
            _presence.ClearRows()
            _expenses.ClearRows()
            If _data Is Nothing Then Return
            For Each person In _data.Prezenta.OrderBy(Function(p_person) p_person.Nume, Alfabetic)
                Dim row = _presence.AddRow()
                row.Tag = person
                row("nume") = person.Nume
                row("program") = person.ZileProgram
                row("prezente") = person.ZilePrezente
                row("concediu") = person.ZileConcediu
                row("suspendate") = person.ZileSuspendate
                row("absente") = person.ZileProgram - person.ZilePrezente - person.ZileConcediu - person.ZileSuspendate
            Next
            Dim names = _data.Prezenta.ToDictionary(Function(p_person) p_person.IdOm, Function(p_person) p_person.Nume)
            For Each expense In _data.Deconturi.Where(Function(p_expense) _group = "" OrElse RowGroup(p_expense.[Mod]) = _group).
                OrderBy(Function(p_expense) names(p_expense.IdOm), Alfabetic).ThenBy(Function(p_expense) p_expense.Ruta, Alfabetic)
                Dim row = _expenses.AddRow()
                row.Tag = expense
                row("nume") = names(expense.IdOm)
                row("mod") = ModeLabel(expense.[Mod])
                row("ruta") = expense.Ruta
                row("document") = expense.Document
                row("zile") = expense.Zile
                row("suma") = CDec(expense.SumaBani) / 100D
                If expense.Tarif IsNot Nothing Then row("sursa") = $"{expense.Tarif.Pdf} · pag. {expense.Tarif.Pagina}"
            Next
            If Not _data.Inchisa Then
                _presence.AddRow().IsDraft = True
                _expenses.AddRow().IsDraft = True
            End If
            Dim visibility = If(_data.Inchisa, KBotColumnVisibility.Hidden, KBotColumnVisibility.Visible)
            _presence.Column("edit").Visible = visibility
            _expenses.Column("edit").Visible = visibility
        Finally
            _presence.EndUpdate()
            _expenses.EndUpdate()
        End Try
        ShowStatus()
    End Sub

    Private Async Sub EditRow(p_sender As Object, p_event As KBotButtonClickEventArgs)
        If Not Editable() Then Return
        Dim grid = DirectCast(p_sender, KBotDataView)
        Await OpenRowAsync(grid Is _presence, grid.Rows(p_event.RowIndex).Tag)
    End Sub

    Private Async Function OpenRowAsync(p_presence As Boolean, p_item As Object) As Task
        If Not Await ConfirmOnlineAsync() Then Return
        Try
            If p_presence Then
                Dim before = TryCast(p_item, NavetaPrezenta)
                Using dialogue As New NavetaPresenceDialog(_api, _gate, _sid, _month, _data.Prezenta, before)
                    If dialogue.ShowDialog(Me) <> DialogResult.OK Then Return
                    If Not Await ConfirmOnlineAsync() Then Return
                    If before IsNot Nothing Then _data.Prezenta.Remove(before)
                    _data.Prezenta.Add(dialogue.Result)
                End Using
            Else
                If _data.Prezenta.Count = 0 Then
                    KBotMessage.Show(Me, "Completați întâi pontajul beneficiarului.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
                Dim before = TryCast(p_item, NavetaDecont)
                Using dialogue As New NavetaExpenseDialog(_api, _gate, _sid, _month, _data.Prezenta, before, _group)
                    If dialogue.ShowDialog(Me) <> DialogResult.OK Then Return
                    If Not Await ConfirmOnlineAsync() Then Return
                    If before IsNot Nothing Then _data.Deconturi.Remove(before)
                    _data.Deconturi.Add(dialogue.Result)
                    If _group <> "" AndAlso RowGroup(dialogue.Result.[Mod]) <> _group Then
                        _group = ""
                        RestoreTreeSelection()
                    End If
                End Using
            End If
            _dirty = True
            RefreshGrids()
            EnableActions()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Function

    Private Async Sub RemoveRow(p_sender As Object, p_event As EventArgs)
        If Not Editable() Then Return
        Dim row = If(_nav.SelectedKey = PrezentaKey, _presence.CurrentRow, _expenses.CurrentRow)
        If row Is Nothing OrElse row.Tag Is Nothing Then Return
        Dim person = TryCast(row.Tag, NavetaPrezenta)
        If person IsNot Nothing AndAlso _data.Deconturi.Any(Function(p_expense) p_expense.IdOm = person.IdOm) Then
            KBotMessage.Show(Me, "Eliminați întâi deconturile persoanei.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If KBotMessage.Show(Me, "Eliminați rândul selectat?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        If Not Await ConfirmOnlineAsync() Then Return
        If person IsNot Nothing Then
            _data.Prezenta.Remove(person)
        Else
            _data.Deconturi.Remove(DirectCast(row.Tag, NavetaDecont))
        End If
        _dirty = True
        RefreshGrids()
        EnableActions()
    End Sub

    Private Async Function SaveAsync(p_approval As String) As Task
        If Not Editable() Then Return
        Dim close As Boolean = p_approval.Length > 0
        Dim request As New NavetaLuna With {.Versiune = _data.Versiune, .Prezenta = _data.Prezenta, .Deconturi = _data.Deconturi,
            .Inchisa = close, .HotarareCA = p_approval}
        StartWork(If(close, "Se închide luna…", "Se salvează luna…"))
        Try
            Dim reply = Await _gate.RunAsync(Function() _api.SaveNavetaLunaAsync(_sid, _month, request, CancellationToken.None))
            If IsDisposed Then Return
            _data = reply
            _dirty = False
            If reply.Inchisa Then
                _closed.Add(_month.Month)
                BuildTree()
            End If
            RefreshGrids()
        Catch ex As Exception
            If Not IsDisposed Then
                Dim failure = TryCast(ex, ApiException)
                If failure Is Nothing OrElse Not failure.StatusCode.HasValue OrElse failure.StatusCode.Value <> 400 Then _connected = False
                ShowError(ex)
            End If
        Finally
            FinishWork()
        End Try
    End Function

    Private Function Editable() As Boolean
        Return _connected AndAlso Not _busy AndAlso _data IsNot Nothing AndAlso Not _data.Inchisa
    End Function

    Private Async Function ConfirmOnlineAsync() As Task(Of Boolean)
        If Not Editable() Then Return False
        StartWork("Se verifică sesiunea KBOT…")
        Try
            Dim state = Await _gate.RunAsync(Function() _api.GetNavetaStareAsync(_sid, _month, CancellationToken.None))
            If IsDisposed Then Return False
            If state.Inchisa OrElse state.Versiune <> _data.Versiune Then
                Throw New ApiException("Luna a fost modificată sau închisă între timp. Reîncărcați datele.", 409)
            End If
            Return True
        Catch ex As Exception
            If Not IsDisposed Then
                _connected = False
                ShowError(ex)
            End If
            Return False
        Finally
            FinishWork()
        End Try
    End Function

    Private Function DiscardChanges() As Boolean
        Return Not _dirty OrElse KBotMessage.Show(Me, "Renunțați la modificările nesalvate ale lunii?", Text,
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    Private Sub EnableActions()
        _add.Enabled = Editable()
        _save.Enabled = Editable() AndAlso _dirty
        _remove.Enabled = Editable()
        _reload.Enabled = Not _busy
        _tree.Enabled = Not _busy
        _presence.Visible = _connected AndAlso _nav.SelectedKey = PrezentaKey
        _expenses.Visible = _connected AndAlso _nav.SelectedKey = DeconturiKey
        _presence.Enabled = _connected AndAlso Not _busy
        _expenses.Enabled = _connected AndAlso Not _busy
    End Sub

    Private Sub StartWork(p_message As String)
        _busy = True
        _status.Text = p_message
        EnableActions()
    End Sub

    Private Sub FinishWork()
        If IsDisposed Then Return
        _busy = False
        EnableActions()
        ShowStatus()
    End Sub

    Private Sub ShowStatus()
        If Not _connected Then
            _status.Text = "Reîncărcați datele pentru a continua prin KBOT."
        ElseIf _data.Inchisa Then
            _status.Text = $"{MonthLabel(_month)} · Închisă · Hotărâre CA {_data.HotarareCA}"
        Else
            Dim total = _data.Deconturi.Sum(Function(p_decont) CLng(p_decont.SumaBani)) / 100D
            _status.Text = $"{MonthLabel(_month)} · Total deconturi {total.ToString("N2", Ro)} lei" & If(_dirty, " · Modificări nesalvate", "")
        End If
    End Sub

    Private Sub ShowError(p_exception As Exception)
        GlobalErrorLog.Write("NavetaCadreForm", p_exception)
        KBotMessage.Show(Me, If(TypeOf p_exception Is ApiException, p_exception.Message, "Operația nu a putut fi efectuată prin KBOT."),
                         Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Class
