Imports System.Globalization
Imports System.Runtime.InteropServices
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Slice 0113-05 -- a modal window maximised. It fills the area of the pages (under the ribbon, beside the side panel; since
' slice 0113-06 over the side panel too, when that area is narrower than the window came) and gives up its own caption bar; the caption bar of the application becomes usable instead and speaks for it:
'   - the title of the window, bold, after everything else on the bar;
'   - the selectors of the window in place of the application's (the ones of its own caption bar can be picked, the pick
'     goes to the window; what it says through IPopupCaptionContext is shown only);
'   - every other selector, the history button and the X are dimmed: nothing changes under a window that cannot follow.
' The ribbon shows «Restaureaza» left of «Inchide». What is borrowed is drawn over the application's own choices, never
' written into them, so they come back by themselves when the window is restored, closes, or another one comes on top.
' The maximised window follows the main window when that is moved or resized from its caption bar.
Partial Public Class AvacontMain

    Private Const KeyPopupRestore As String = "popup_restore"
    Private Const PopupTitlePrefix As String = "K-BOT — "   ' the application's bar already says whose window it is
    Private Const SwpNoZOrder As UInteger = &H4UI
    Private Const SwpNoActivate As UInteger = &H10UI

    Private Shared ReadOnly CaptionSelectorNames As String() = {KBotCaptionBar.SelectorUnit, KBotCaptionBar.SelectorYear,
        KBotCaptionBar.SelectorSubunit, KBotCaptionBar.SelectorSector, KBotCaptionBar.SelectorKind}

    Private ReadOnly _ownLimits As New Dictionary(Of KBotModalForm, Size)()        ' the MaximumSize each modal window came with
    Private ReadOnly _maximizedAt As New Dictionary(Of KBotModalForm, Rectangle)() ' maximised modal window -> area of the pages then
    Private ReadOnly _normalMinimum As New Dictionary(Of KBotModalForm, Size)()    ' maximised modal window -> its MinimumSize before
    Private ReadOnly _ownWidths As New Dictionary(Of KBotModalForm, Integer)()     ' the width each modal window came with
    Private _captionOwner As KBotModalForm      ' the window the application's caption bar speaks for; Nothing = none
    Private _captionSource As KBotCaptionBar    ' the hidden caption bar of that window; Nothing = it has none
    Private _draggingUnderModal As Boolean      ' the main window is in Windows' move loop with a modal window open

    <DllImport("user32.dll", EntryPoint:="SetWindowPos", SetLastError:=True)>
    Private Shared Function NativeSetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr, x As Integer, y As Integer,
                                               cx As Integer, cy As Integer, uFlags As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ' ---- Where ------------------------------------------------------------------------------------------

    ' Screen: the area of the pages -- where a maximised modal window goes.
    Private Function PagesScreenArea() As Rectangle
        Return pnlHost.RectangleToScreen(pnlHost.ClientRectangle)
    End Function

    ' Screen: the space under the ribbon, across the whole width of this window -- where a modal window is centred.
    Private Function FreeAreaUnderRibbon() As Rectangle
        Dim k_host As Rectangle = PagesScreenArea()
        Dim k_client As Rectangle = RectangleToScreen(ClientRectangle)
        Return Rectangle.FromLTRB(k_client.Left, k_host.Top, k_client.Right, k_host.Bottom)
    End Function

    ' Screen: where this window goes when maximised -- the area of the pages. Slice 0113-06: when that is narrower than
    ' the width the window came with, the window goes over the side panel too.
    Private Function MaximizedArea(k_form As KBotModalForm) As Rectangle
        Dim k_pages As Rectangle = PagesScreenArea()
        Dim k_width As Integer = 0
        If Not _ownWidths.TryGetValue(k_form, k_width) OrElse k_pages.Width >= k_width OrElse Not sidebar.Visible Then Return k_pages
        Dim k_panel As Rectangle = sidebar.RectangleToScreen(sidebar.ClientRectangle)
        Return Rectangle.FromLTRB(Math.Min(k_pages.Left, k_panel.Left), k_pages.Top,
                                  Math.Max(k_pages.Right, k_panel.Right), k_pages.Bottom)
    End Function

    ' The limits of a window that is NOT maximised, and where it goes when it is (MaximizedArea).
    ' MaximumSize is the area of the pages, so Windows does not cut the maximised size back down to the opening size; a window that
    ' keeps its minimum width (SLICE-AV10-02) may still be that wide, while not maximised, in a narrower area. A smaller
    ' MaximumSize of the window itself wins.
    Private Sub SetMaximizedPlace(k_form As KBotModalForm)
        Dim k_own As Size = Nothing
        If Not _ownLimits.TryGetValue(k_form, k_own) Then Return
        Dim k_area As Rectangle = PagesScreenArea()
        Dim k_width As Integer = k_area.Width
        If TypeOf k_form Is IKeepsMinimumWidth Then k_width = Math.Max(k_width, k_form.MinimumSize.Width)
        k_form.MaximumSize = WithinOwnLimits(k_own, New Size(k_width, k_area.Height))
        SetMaximizedBoundsTo(k_form, MaximizedArea(k_form))
    End Sub

    ' Slice 0113-06: a maximised window is put exactly on its maximised area, whatever its minimum size. The limits
    ' are lifted around the move and Windows writes the size directly: a limit that resizes a maximised window through
    ' WinForms would make that size the one it is restored to.
    Private Sub FillMaximizedArea(k_form As KBotModalForm)
        Dim k_own As Size = Nothing
        Dim k_minimum As Size = Nothing
        If Not _ownLimits.TryGetValue(k_form, k_own) OrElse Not _normalMinimum.TryGetValue(k_form, k_minimum) Then Return
        Dim k_area As Rectangle = MaximizedArea(k_form)
        Dim k_target As Size = WithinOwnLimits(k_own, k_area.Size)
        k_form.MinimumSize = Size.Empty
        k_form.MaximumSize = Size.Empty
        SetMaximizedBoundsTo(k_form, k_area)
        NativeSetWindowPos(k_form.Handle, IntPtr.Zero, k_area.X, k_area.Y, k_target.Width, k_target.Height,
                           SwpNoZOrder Or SwpNoActivate)
        k_form.MaximumSize = k_target
        k_form.MinimumSize = New Size(Math.Min(k_minimum.Width, k_target.Width), Math.Min(k_minimum.Height, k_target.Height))
    End Sub

    ' MaximizedBounds is relative to the monitor, as WM_GETMINMAXINFO wants it.
    Private Sub SetMaximizedBoundsTo(k_form As KBotModalForm, k_area As Rectangle)
        Dim k_origin As Point = Screen.FromControl(Me).Bounds.Location
        k_form.SetMaximizedBounds(New Rectangle(k_area.X - k_origin.X, k_area.Y - k_origin.Y, k_area.Width, k_area.Height))
    End Sub

    ' The room cut to the MaximumSize the window came with (0 = no limit on that axis).
    Private Shared Function WithinOwnLimits(k_own As Size, k_room As Size) As Size
        Return New Size(If(k_own.Width > 0, Math.Min(k_own.Width, k_room.Width), k_room.Width),
                        If(k_own.Height > 0, Math.Min(k_own.Height, k_room.Height), k_room.Height))
    End Function

    ' UI boundary (layout events): the main window moved or changed size under an open modal window.
    Private Sub PagesArea_Changed(sender As Object, e As EventArgs) Handles pnlHost.SizeChanged, pnlHost.LocationChanged, MyBase.LocationChanged
        Try
            If _modals.Count = 0 OrElse IsDisposed OrElse WindowState = FormWindowState.Minimized Then Return
            Dim k_host As Rectangle = PagesScreenArea()
            If k_host.Width <= 0 OrElse k_host.Height <= 0 Then Return
            For Each k_form As KBotModalForm In _modals.ToArray()
                If k_form.IsDisposed OrElse Not k_form.IsHandleCreated Then Continue For
                If _maximizedAt.ContainsKey(k_form) Then
                    FillMaximizedArea(k_form)
                Else
                    SetMaximizedPlace(k_form)
                End If
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.PagesArea_Changed", ex)
        End Try
    End Sub

    ' While the main window is being dragged by its caption bar the modal window is not activated again (that would end
    ' the drag); it gets the keyboard back when the drag ends.
    Protected Overrides Sub OnResizeBegin(e As EventArgs)
        MyBase.OnResizeBegin(e)
        _draggingUnderModal = TopModal IsNot Nothing
    End Sub

    Protected Overrides Sub OnResizeEnd(e As EventArgs)
        MyBase.OnResizeEnd(e)
        Try
            _draggingUnderModal = False
            If TopModal IsNot Nothing Then QueueModalActivation()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.OnResizeEnd", ex)
        End Try
    End Sub

    ' ---- Maximised / restored ---------------------------------------------------------------------------

    ' UI boundary (event of a modal window): it may have been maximised or restored.
    Private Sub Modal_StateMayHaveChanged(sender As Object, e As EventArgs)
        Try
            Dim k_form As KBotModalForm = TryCast(sender, KBotModalForm)
            If k_form Is Nothing OrElse k_form.IsDisposed OrElse IsDisposed OrElse k_form.WindowState = FormWindowState.Minimized Then Return
            Dim k_isMaximized As Boolean = k_form.WindowState = FormWindowState.Maximized
            If k_isMaximized = _maximizedAt.ContainsKey(k_form) Then Return
            If k_isMaximized Then
                _maximizedAt(k_form) = PagesScreenArea()
                _normalMinimum(k_form) = k_form.MinimumSize
                SetOwnCaptionShown(k_form, False)
                FillMaximizedArea(k_form)
            Else
                Dim k_before As Rectangle = _maximizedAt(k_form)
                _maximizedAt.Remove(k_form)
                Dim k_minimum As Size = Nothing
                If _normalMinimum.TryGetValue(k_form, k_minimum) Then
                    _normalMinimum.Remove(k_form)
                    k_form.MaximumSize = Size.Empty   ' first: the minimum may be wider than the maximised limit
                    k_form.MinimumSize = k_minimum
                End If
                SetMaximizedPlace(k_form)
                SetOwnCaptionShown(k_form, True)
                ' The main window moved or changed size meanwhile: the place the window had may not be under the ribbon any more.
                If k_before <> PagesScreenArea() Then k_form.CentreIn(FreeAreaUnderRibbon())
            End If
            SyncMaximizedModal()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Modal_StateMayHaveChanged", ex)
        End Try
    End Sub

    ' The window's own caption bar. In a table, an AutoSize row collapses with the hidden bar; a fixed row is collapsed.
    Private Shared Sub SetOwnCaptionShown(k_form As KBotModalForm, k_shown As Boolean)
        For Each k_found As Control In k_form.Controls.Find("capBar", True)
            Dim k_bar As KBotCaptionBar = TryCast(k_found, KBotCaptionBar)
            If k_bar Is Nothing Then Continue For
            k_bar.Visible = k_shown
            Dim k_table As KBotTableLayoutPanel = TryCast(k_bar.Parent, KBotTableLayoutPanel)
            If k_table Is Nothing Then Continue For
            Dim k_row As Integer = k_table.GetRow(k_bar)
            If k_row >= 0 AndAlso k_row < k_table.RowStyles.Count AndAlso k_table.RowStyles(k_row).SizeType = SizeType.Absolute Then
                k_table.SetRowCollapsed(k_row, Not k_shown)
            End If
        Next
    End Sub

    ' A modal window is gone: nothing is kept about it.
    Private Sub ForgetModalPlace(k_form As KBotModalForm)
        If _maximizedAt.Remove(k_form) AndAlso Not k_form.IsDisposed Then SetOwnCaptionShown(k_form, True)
        _ownLimits.Remove(k_form)
        _normalMinimum.Remove(k_form)
        _ownWidths.Remove(k_form)
    End Sub

    ' ---- The application's caption bar and the ribbon ----------------------------------------------------

    ' Settles the caption bar and «Restaureaza» on the window on top: they speak for it only while it is maximised.
    Private Sub SyncMaximizedModal()
        If IsDisposed OrElse _kbot.IsDisposed Then Return
        Dim k_top As KBotModalForm = TopModal
        Dim k_owner As KBotModalForm = If(k_top IsNot Nothing AndAlso _maximizedAt.ContainsKey(k_top), k_top, Nothing)
        If k_owner IsNot _captionOwner Then
            LetGoOfCaption()
            If k_owner IsNot Nothing Then TakeCaption(k_owner)
        End If
        SetCaptionBarReachable()
        Dim k_button As KBotRibbonButton = ribbon.FindButton(KeyPopupRestore)
        Dim k_show As Boolean = _captionOwner IsNot Nothing
        If k_button Is Nothing OrElse k_button.Visible = k_show Then Return
        k_button.Visible = k_show
        ribbon.InvalidateLayout()
    End Sub

    Private Sub TakeCaption(k_form As KBotModalForm)
        _captionOwner = k_form
        _captionSource = k_form.Controls.Find("capBar", True).OfType(Of KBotCaptionBar)().FirstOrDefault()
        Dim k_bar As KBotCaptionBar = _kbot.capBar
        k_bar.SelectorsLocked = True
        k_bar.CloseButtonEnabled = False
        k_bar.HistoryButtonEnabled = False   ' it changes the page under the window, as «Istoric» of the ribbon would
        AddHandler k_bar.BorrowedSelectorChanged, AddressOf Borrowed_SelectorChanged
        If _captionSource IsNot Nothing Then
            AddHandler _captionSource.TextChanged, AddressOf PopupCaption_Changed
            AddHandler _captionSource.SelectorsStateChanged, AddressOf PopupCaption_Changed
        End If
        ShowPopupOnCaption()
    End Sub

    Private Sub LetGoOfCaption()
        If _captionOwner Is Nothing Then Return
        Dim k_bar As KBotCaptionBar = _kbot.capBar
        RemoveHandler k_bar.BorrowedSelectorChanged, AddressOf Borrowed_SelectorChanged
        If _captionSource IsNot Nothing Then
            RemoveHandler _captionSource.TextChanged, AddressOf PopupCaption_Changed
            RemoveHandler _captionSource.SelectorsStateChanged, AddressOf PopupCaption_Changed
        End If
        k_bar.ClearBorrowedSelectors()
        k_bar.PopupWindowTitle = String.Empty
        k_bar.SelectorsLocked = False
        k_bar.CloseButtonEnabled = True
        k_bar.HistoryButtonEnabled = True
        _captionOwner = Nothing
        _captionSource = Nothing
    End Sub

    ' The title and the selectors of the window, written on the application's bar (again whenever the window changes them).
    Private Sub ShowPopupOnCaption()
        If _captionOwner Is Nothing Then Return
        Dim k_bar As KBotCaptionBar = _kbot.capBar
        Dim k_title As String = If(_captionSource IsNot Nothing AndAlso _captionSource.Text.Length > 0, _captionSource.Text, _captionOwner.Text)
        If k_title.StartsWith(PopupTitlePrefix, StringComparison.Ordinal) Then k_title = k_title.Substring(PopupTitlePrefix.Length)
        k_bar.PopupWindowTitle = k_title
        k_bar.ClearBorrowedSelectors()
        BorrowContext(TryCast(_captionOwner, IPopupCaptionContext))
        If _captionSource Is Nothing Then Return
        For Each k_name As String In CaptionSelectorNames   ' the window's own selectors win and can be picked
            If _captionSource.IsSelectorOffered(k_name) Then
                k_bar.BorrowSelector(k_name, _captionSource.GetSelectorItems(k_name), _captionSource.GetSelectorKey(k_name), True)
            End If
        Next
    End Sub

    ' Year, source and subunit the window says it works on: shown only.
    Private Sub BorrowContext(k_context As IPopupCaptionContext)
        If k_context Is Nothing Then Return
        Dim k_bar As KBotCaptionBar = _kbot.capBar
        Dim k_year As Integer? = k_context.CaptionYear
        If k_year.HasValue Then BorrowOne(k_bar, KBotCaptionBar.SelectorYear, k_year.Value.ToString(CultureInfo.InvariantCulture))
        Dim k_subunit As Integer? = k_context.CaptionSubunitId
        Dim k_ss As String = k_context.CaptionSs
        If String.IsNullOrEmpty(k_ss) AndAlso k_subunit.HasValue Then k_ss = _kbot.SubunitSourceOf(k_subunit.Value)
        If String.IsNullOrEmpty(k_ss) Then Return
        BorrowOne(k_bar, KBotCaptionBar.SelectorSector, k_ss)
        ' As on the application's own bar (slice 0113-07: the source is never drawn there, the subunit stands for it): every subunit of
        ' the year, drawn only with two or more.
        Dim k_choices As List(Of KeyValuePair(Of String, String)) = _kbot.SubunitChoices()
        Dim k_key As String = If(k_subunit.HasValue, k_subunit.Value.ToString(CultureInfo.InvariantCulture), Nothing)
        If Not k_choices.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then k_key = Nothing
        k_bar.BorrowSelector(KBotCaptionBar.SelectorSubunit, k_choices, k_key, False)
    End Sub

    Private Shared Sub BorrowOne(k_bar As KBotCaptionBar, k_selector As String, k_value As String)
        k_bar.BorrowSelector(k_selector, {New KeyValuePair(Of String, String)(k_value, k_value)}, k_value, False)
    End Sub

    ' The application's caption bar answers only while it speaks for a maximised window.
    Private Sub SetCaptionBarReachable()
        Dim k_bar As KBotCaptionBar = _kbot.capBar
        If Not k_bar.IsHandleCreated Then Return
        If _captionOwner IsNot Nothing Then
            NativeEnableWindow(k_bar.Handle, True)
            _lockedChildren.Remove(k_bar.Handle)
        ElseIf ribbon.RightEndOnly AndAlso NativeIsWindowEnabled(k_bar.Handle) Then
            NativeEnableWindow(k_bar.Handle, False)
            _lockedChildren.Add(k_bar.Handle)
        End If
    End Sub

    ' UI boundary (event of the window's caption bar): its title or one of its selectors changed.
    Private Sub PopupCaption_Changed(sender As Object, e As EventArgs)
        Try
            If IsDisposed Then Return
            ShowPopupOnCaption()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.PopupCaption_Changed", ex)
        End Try
    End Sub

    ' UI boundary (pick on the application's bar in a selector of the window): the window does the work, as for its own bar.
    Private Sub Borrowed_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs)
        Try
            If Not ModalIsFree(_captionOwner) Then Return
            _captionSource?.PickSelector(e.Selector, e.Key)
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Borrowed_SelectorChanged", ex)
        End Try
    End Sub

End Class
