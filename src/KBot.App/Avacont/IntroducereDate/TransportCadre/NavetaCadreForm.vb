Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>«Transport cadre»: the months, the attendance and the settlements of a subunit (slices SC01-02 / SC01-06 / SC01-07). Slice SC01-13: a
''' simple view (a page of the main window, not a popup); its dialogs stay modal over it.</summary>
Partial Friend Class NavetaCadreForm

    Private Const PrezentaKey As String = "prezenta"
    Private Const DeconturiKey As String = "deconturi"

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private _sid As Integer
    Private ReadOnly _year As Integer
    Private ReadOnly _closed As New Dictionary(Of Integer, String)   ' month number -> board decision
    Private ReadOnly _months As New SortedSet(Of Integer)            ' the months added to the year (slice SC01-07)
    Private _monthsLoaded As Boolean
    Private ReadOnly _roots As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)
    Private _month As Date
    Private _group As String = ""
    Private _data As NavetaLuna
    Private _busy As Boolean
    Private _dirty As Boolean

    ' Slice AV02-16 / SC01-13: opened on «Toate» (no subunit): the view warns, drops the application's subunit list down and shows no values until one is picked there.
    Private ReadOnly _mainBar As KBotCaptionBar
    Private ReadOnly _session As SessionContext
    Private ReadOnly _robotReport As RobotWorkReport   ' slice SC01-09: the progress bar of the shell, for the download of the nomenclatures
    Private _mustPick As Boolean

    ''' <param name="k_sid">The subunit; Nothing = the application is on «Toate» and the operator picks it in the title bar of this window.</param>
    ''' <param name="k_mainBar">The application's caption bar (needed only when <paramref name="k_sid"/> is Nothing).</param>
    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer?, k_year As Integer,
                   Optional k_mainBar As KBotCaptionBar = Nothing, Optional k_session As SessionContext = Nothing,
                   Optional k_robotReport As RobotWorkReport = Nothing)
        InitializeComponent()
        _robotReport = k_robotReport
        _api = k_api
        _gate = k_gate
        _sid = k_sid.GetValueOrDefault()
        If Not k_sid.HasValue AndAlso k_mainBar IsNot Nothing AndAlso k_session IsNot Nothing Then
            _mainBar = k_mainBar
            _session = k_session
            _mustPick = True
            AddHandler _mainBar.SelectorChanged, AddressOf MainBar_SelectorChanged
        End If
        _year = k_year
        _month = New Date(k_year, If(k_year = Date.Today.Year, Date.Today.Month, 12), 1)
        AddHandler tree.NodeMouseUp, AddressOf Tree_NodeMouseUp
        AddHandler tree.RightIconClicked, AddressOf Tree_RightIconClicked
        AddHandler navPagini.SelectionChanged, AddressOf Nav_SelectionChanged
        EnableActions()
    End Sub

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            If _mustPick Then
                KBotMessage.Show(Me, "Alegeți o subunitate în bara de titlu: transportul cadrelor se lucrează pe o subunitate.", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                If Not IsDisposed Then BeginInvoke(New Action(AddressOf DropSubunitList))
                Return
            End If
            Await LoadMonthAsync(_month, "", True)
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.OnShown", ex)
        End Try
    End Sub

    ' UI boundary: the application's subunit list, dropped down so the place to pick from is plain.
    Private Sub DropSubunitList()
        Try
            If IsDisposed OrElse Not _mustPick Then Return
            _mainBar.OpenSelector(KBotCaptionBar.SelectorSubunit)
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.DropSubunitList", ex)
        End Try
    End Sub

    ' UI boundary (event of the application's bar): read after the application took the pick as its own.
    Private Sub MainBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs)
        Try
            If Not _mustPick OrElse IsDisposed OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            BeginInvoke(New Action(AddressOf SubunitPickedAsync))
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.MainBar_SelectorChanged", ex)
        End Try
    End Sub

    ' UI boundary (posted): the months and the month on screen are read for the subunit picked.
    Private Async Sub SubunitPickedAsync()
        Try
            If IsDisposed OrElse Not _mustPick Then Return
            Dim k_picked As Integer? = _session.IdSubunitate
            If Not k_picked.HasValue Then Return
            _sid = k_picked.Value
            _mustPick = False
            _monthsLoaded = False
            EnableActions()
            Await LoadMonthAsync(_month, "", True)
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.SubunitPickedAsync", ex)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If _mainBar IsNot Nothing Then RemoveHandler _mainBar.SelectorChanged, AddressOf MainBar_SelectorChanged
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If e.CloseReason = CloseReason.UserClosing AndAlso (_busy OrElse Not DiscardChanges()) Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    ' ── The tree ────────────────────────────────────────────────────────────────

    Private Shared Function GroupLabel(k_group As String) As String
        Select Case k_group
            Case "abonament" : Return "Abonamente"
            Case "auto" : Return "Autoturism"
            Case Else : Return "Bilete"
        End Select
    End Function

    Private Shared Function RowGroup(k_mode As String) As String
        Return If(k_mode = "bilet" OrElse k_mode = "auto", k_mode, "abonament")
    End Function

    Private Shared Function MonthLabel(k_month As Date) As String
        Return Ro.TextInfo.ToTitleCase(k_month.ToString("MMMM yyyy", Ro))
    End Function

    Private Sub BuildTree()
        tree.Clear()
        _roots.Clear()
        For Each k_number As Integer In _months.Reverse()
            Dim k_month As New Date(_year, k_number, 1)
            Dim k_decision As String = Nothing
            Dim k_isClosed = _closed.TryGetValue(k_number, k_decision)
            Dim k_key = k_month.ToString("yyyy-MM", Ro)
            Dim k_node = tree.AddItem(k_key, MonthLabel(k_month) & If(k_isClosed, " · închisă", ""), Nothing,
                                      My.Resources.Resources.folder_open, My.Resources.Resources.folder_open)
            If k_isClosed Then k_node.Tooltip = "Hotărârea CA: " & k_decision
            k_node.ShowRightIconOnHover = True
            k_node.RightIcon = My.Resources.Resources.menu
            k_node.Expanded = k_number = _month.Month
            k_node.Tag = (k_month, "")
            _roots.Add(k_number, k_node)
            For Each k_group As String In {"abonament", "auto", "bilet"}
                Dim k_child = tree.AddItem(k_key & "/" & k_group, GroupLabel(k_group), k_node)
                k_child.Tag = (k_month, k_group)
            Next
        Next
        RestoreTreeSelection()
    End Sub

    Private Sub RestoreTreeSelection()
        Dim k_root As AdvancedTreeControl.TreeItem = Nothing
        If Not _roots.TryGetValue(_month.Month, k_root) Then Return
        Dim k_node = k_root.Children.Find(Function(k_child) k_child.Key.EndsWith("/" & _group, StringComparison.Ordinal))
        tree.SelectAndReveal(If(k_node, k_root))
    End Sub

    ' UI boundary.
    Private Async Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs)
        Try
            If k_node Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            Dim k_target = DirectCast(k_node.Tag, ValueTuple(Of Date, String))
            Await LoadMonthAsync(k_target.Item1, k_target.Item2, False)
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.Tree_NodeMouseUp")
        End Try
    End Sub

    ' UI boundary.
    Private Sub Tree_RightIconClicked(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs)
        Try
            If _busy OrElse k_node Is Nothing OrElse k_node.Parent IsNot Nothing OrElse CustomPopup.ClosedJustNow Then Return
            Dim k_month = DirectCast(k_node.Tag, ValueTuple(Of Date, String)).Item1
            Dim k_rows As New List(Of CustomPopupItem) From {New CustomPopupItem("reload", "Reîncarcă luna", My.Resources.Resources.refresh)}
            If Not _closed.ContainsKey(k_month.Month) Then k_rows.Add(New CustomPopupItem("close", "Închide luna", My.Resources.Resources.save_32))
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, Sub(k_sender, k_args) MonthMenu_ItemClicked(k_month, k_args.Item.Key)
            k_menu.ShowAtCursor(tree)
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.Tree_RightIconClicked")
        End Try
    End Sub

    ' UI boundary (event of the menu).
    Private Async Sub MonthMenu_ItemClicked(k_month As Date, k_key As String)
        Try
            Await LoadMonthAsync(k_month, "", k_key = "reload")
            If k_key <> "close" OrElse Not Editable() OrElse k_month <> _month Then Return
            Using k_box As New NavetaApprovalForm()
                Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                If Not IsDisposed AndAlso k_box.DialogResult = DialogResult.OK Then Await SaveAsync(k_box.Approval)
            End Using
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.MonthMenu_ItemClicked")
        End Try
    End Sub

    ' ── Loading and saving ──────────────────────────────────────────────────────

    ' What is on screen changes only when the new data arrived: a failed call loses nothing.
    Private Async Function LoadMonthAsync(k_target As Date, k_group As String, k_reload As Boolean) As Task
        If _busy Then
            RestoreTreeSelection()
            Return
        End If
        If _data IsNot Nothing AndAlso k_target = _month AndAlso Not k_reload Then
            _group = k_group
            If k_group <> "" Then navPagini.SelectedKey = DeconturiKey
            RefreshGrids()
            Return
        End If
        If Not DiscardChanges() Then
            RestoreTreeSelection()
            Return
        End If
        StartWork()
        Try
            If k_reload OrElse Not _monthsLoaded Then
                Dim k_months = Await _gate.RunAsync(Function() _api.GetNavetaLuniAsync(_sid, _year, CancellationToken.None))
                If IsDisposed Then Return
                _months.Clear()
                _closed.Clear()
                For Each k_item In k_months
                    _months.Add(k_item.Luna)
                    If k_item.Inchisa Then _closed(k_item.Luna) = k_item.HotarareCA
                Next
                _monthsLoaded = True
            End If
            ' Only added months are shown: a target that is not one of them gives way to the last added month.
            If Not _months.Contains(k_target.Month) Then
                If _months.Count = 0 Then
                    ShowNoMonth()
                    Return
                End If
                k_target = New Date(_year, _months.Max, 1)
                k_group = ""
            End If
            Dim k_result = Await _gate.RunAsync(Function() _api.GetNavetaLunaAsync(_sid, k_target, CancellationToken.None))
            If IsDisposed Then Return
            If k_reload OrElse _people Is Nothing Then Await LoadPeopleAsync()
            If IsDisposed Then Return
            _data = k_result
            _dirty = False
            _month = k_target
            _group = k_group
            If k_result.Inchisa Then _closed(_month.Month) = k_result.HotarareCA
            If k_group <> "" Then navPagini.SelectedKey = DeconturiKey
            BuildTree()
            RefreshGrids()
        Catch ex As Exception
            If Not IsDisposed Then
                RestoreTreeSelection()
                ArataEroarea(Me, ex, "NavetaCadreForm.LoadMonthAsync")
            End If
        Finally
            FinishWork()
        End Try
    End Function

    ' The year has no month yet: an empty tree and empty grids until «Adaugă lună».
    Private Sub ShowNoMonth()
        _data = Nothing
        _dirty = False
        _group = ""
        BuildTree()
        RefreshGrids()
    End Sub

    ' The next month after the last added one; the operator types it only when the year has none (slice SC01-07).
    Private Async Function AddMonthAsync() As Task
        If Not CanAddMonth() Then Return
        Dim k_number As Integer
        If _months.Count = 0 Then
            Using k_box As New NavetaNewMonthForm(_year)
                Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                If IsDisposed OrElse k_box.DialogResult <> DialogResult.OK Then Return
                k_number = k_box.MonthNumber
            End Using
        Else
            k_number = _months.Max + 1
        End If
        If Not DiscardChanges() Then Return
        Dim k_added As New Date(_year, k_number, 1)
        StartWork()
        Try
            ' An empty save at version 0 makes the month; the server refuses it when the month already exists.
            Dim k_reply = Await _gate.RunAsync(Function() _api.SaveNavetaLunaAsync(_sid, k_added, New NavetaLuna(), CancellationToken.None))
            If IsDisposed Then Return
            If _people Is Nothing Then Await LoadPeopleAsync()
            If IsDisposed Then Return
            _data = k_reply
            _dirty = False
            _month = k_added
            _group = ""
            _months.Add(k_number)
            BuildTree()
            RefreshGrids()
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaCadreForm.AddMonthAsync")
        Finally
            FinishWork()
        End Try
    End Function

    Private Function CanAddMonth() As Boolean
        Return Not _busy AndAlso _monthsLoaded AndAlso (_months.Count = 0 OrElse _months.Max < 12)
    End Function

    Private Async Function SaveAsync(k_approval As String) As Task
        If Not Editable() Then Return
        Dim k_request As New NavetaLuna With {.Versiune = _data.Versiune, .Prezenta = _data.Prezenta, .Deconturi = _data.Deconturi,
            .Inchisa = k_approval.Length > 0, .HotarareCA = k_approval}
        StartWork()
        Try
            Dim k_reply = Await _gate.RunAsync(Function() _api.SaveNavetaLunaAsync(_sid, _month, k_request, CancellationToken.None))
            If IsDisposed Then Return
            _data = k_reply
            _dirty = False
            If k_reply.Inchisa Then
                _closed(_month.Month) = k_reply.HotarareCA
                BuildTree()
            End If
            RefreshGrids()
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaCadreForm.SaveAsync")
        Finally
            FinishWork()
        End Try
    End Function

    ' ── State of the window ─────────────────────────────────────────────────────

    Private Function Editable() As Boolean
        Return Not _busy AndAlso _data IsNot Nothing AndAlso Not _data.Inchisa
    End Function

    Private Function DiscardChanges() As Boolean
        Return Not _dirty OrElse KBotMessage.Show(Me, "Renunțați la modificările nesalvate ale lunii?", Titlu,
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes
    End Function

    Private Sub EnableActions()
        tree.Enabled = Not _busy
        gridPrezenta.Visible = navPagini.SelectedKey = PrezentaKey
        gridDeconturi.Visible = navPagini.SelectedKey = DeconturiKey
        gridPrezenta.Enabled = Not _busy
        gridDeconturi.Enabled = Not _busy
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub StartWork()
        _busy = True
        UseWaitCursor = True
        EnableActions()
    End Sub

    Private Sub FinishWork()
        If IsDisposed Then Return
        _busy = False
        UseWaitCursor = False
        EnableActions()
    End Sub

    ' UI boundary.
    Private Sub Nav_SelectionChanged(k_key As String)
        Try
            EnableActions()
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.Nav_SelectionChanged", ex)
        End Try
    End Sub

    ' UI boundary (ribbon «Salvare», slice SC01-13).
    Private Async Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            If Not gridPrezenta.CommitPendingEdit() OrElse Not Editable() Then Return
            Dim k_missing = _data.Prezenta.FirstOrDefault(Function(k_item) k_item.ZileProgram < 1)
            If k_missing IsNot Nothing Then
                Avertizeaza(Me, $"{k_missing.Nume}: completați zilele din program.")
                Return
            End If
            Await SaveAsync("")
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.Actions_Save")
        End Try
    End Sub
End Class
