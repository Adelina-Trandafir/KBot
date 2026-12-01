Imports System.Runtime.InteropServices
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' The modal windows over the main window (slices 0113-01, 0114-20) and, slice 0113-02, what of the main window stays
' usable while one is open: the right end of the ribbon -- the window's own buttons (IViewRibbon) and «Inchide».
'
' How: ShowDialog stays (the callers wait for the window and read it afterwards, as before). Once the window is up, the
' main window is enabled again and every child of it except the ribbon is disabled instead (Windows' own flag, so nothing
' is repainted dimmed, and a window of another process docked inside a page is covered too); the ribbon answers only at
' its right end (KBotRibbon.RightEndOnly). The main window is not activated by a click, a key that reaches it anyway is
' dropped, and it cannot be closed, moved or resized.
' Slice 0113-05: while the modal window on top is maximised, the application's caption bar works too, and the main window
' can be moved and maximised from it (AvacontMain.Maximized.vb).
Partial Public Class AvacontMain

    Private Const WmMouseActivate As Integer = &H21
    Private Const WmNcHitTest As Integer = &H84
    Private Const WmSysCommand As Integer = &H112
    Private Const WmKeyFirst As Integer = &H100
    Private Const WmKeyLast As Integer = &H109
    Private Const MaNoActivate As Integer = 3
    Private Const HtClient As Integer = 1
    Private Const ScMask As Long = &HFFF0&
    Private Const ScSize As Long = &HF000&
    Private Const ScMove As Long = &HF010&
    Private Const ScMaximize As Long = &HF030&
    Private Const ScClose As Long = &HF060&

    Private ReadOnly _modals As New List(Of KBotModalForm)()   ' the open modal windows, the one on top LAST
    Private ReadOnly _lockedChildren As New List(Of IntPtr)()  ' the children of this window disabled while a modal is open
    Private _modalKeys As ModalKeyFilter
    Private _modalUnfolded As Boolean     ' the ribbon was folded and is unfolded for the buttons of a modal window
    Private _foldingForModal As Boolean   ' that unfolding / folding back is not the operator's choice: it is not saved

    <DllImport("user32.dll", EntryPoint:="EnableWindow")>
    Private Shared Function NativeEnableWindow(hWnd As IntPtr, <MarshalAs(UnmanagedType.Bool)> bEnable As Boolean) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("user32.dll", EntryPoint:="IsWindowEnabled")>
    Private Shared Function NativeIsWindowEnabled(hWnd As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>The modal window on top; Nothing when none is open.</summary>
    Private ReadOnly Property TopModal As KBotModalForm
        Get
            If _modals.Count = 0 Then Return Nothing
            Dim k_last As KBotModalForm = _modals(_modals.Count - 1)
            Return If(k_last.IsDisposed, Nothing, k_last)
        End Get
    End Property

    ' ---- Opening and closing ---------------------------------------------------------------------------

    ''' <summary>
    ''' For code that opens a window the operator must answer before going on (the DDF / ORD editors, the reception links, the
    ''' uncorrelated operations, the reservations chart, the groups, the message catalog): a window of its own, with its own
    ''' caption bar, smaller than the work area, centred on the main window (it may cover the side panel), and returns when
    ''' it closed. While it is open the right end of the ribbon works: «Inchide» closes it, and a window that implements
    ''' <see cref="IViewRibbon"/> has its buttons there. With no main window (the Debug bench) it is the dialog it always was.
    ''' </summary>
    Friend Shared Function ShowModalAsync(k_owner As Control, k_form As KBotModalForm, k_ref As MachetaRef) As Task(Of Boolean)
        Dim k_main As AvacontMain = Current
        If k_main Is Nothing OrElse k_main.IsDisposed Then
            k_form.ShowDialog(If(k_owner Is Nothing, Nothing, k_owner.FindForm()))
            Return Task.FromResult(True)
        End If
        Return Task.FromResult(k_main.ShowModal(k_form, k_ref))
    End Function

    ' The page or shell on screen is put away first (its Adobe closed: the editors bring their own, and all the viewers
    ' share one Acrobat broker); the window then does not touch the pages, so they are as they were when it closes.
    Private Function ShowModal(k_form As KBotModalForm, k_ref As MachetaRef) As Boolean
        Try
            ArgumentNullException.ThrowIfNull(k_form)
            ' The two history lists belong to the main window: neither stays open over a modal window.
            FinishNavigationSwitch(False)
            If _historyPopup IsNot Nothing AndAlso Not _historyPopup.IsDisposed Then _historyPopup.Close()
            PutAwayFront()
            BeginModal(k_form)
            Try
                FitModal(k_form)   ' after BeginModal: it may have unfolded the ribbon, which moves the area of the pages
                k_form.ShowDialog(Me)   ' not recorded: a modal window is answered and gone, it is not a macheta to come back to
            Finally
                EndModal(k_form)
            End Try
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.ShowModal", ex)
            Throw
        End Try
    End Function

    Private Sub BeginModal(k_form As KBotModalForm)
        If _modalKeys Is Nothing Then
            _modalKeys = New ModalKeyFilter(Me)
            Application.AddMessageFilter(_modalKeys)
        End If
        _modals.Add(k_form)
        SyncMaximizedModal()   ' slice 0113-05: the new window is on top, whatever was under it lets go of the caption bar
        AddHandler k_form.SizeChanged, AddressOf Modal_StateMayHaveChanged
        AddHandler k_form.LocationChanged, AddressOf Modal_StateMayHaveChanged
        AddHandler k_form.Shown, AddressOf Modal_FrontChanged
        AddHandler k_form.Activated, AddressOf Modal_FrontChanged
        Dim k_partners As ParteneriForm = TryCast(k_form, ParteneriForm)
        If k_partners IsNot Nothing Then AddHandler k_partners.AnafModeChanged, AddressOf Modal_AnafModeChanged
        Dim k_ribbonForm As IViewRibbon = TryCast(k_form, IViewRibbon)
        If k_ribbonForm Is Nothing Then Return
        AddHandler k_ribbonForm.RibbonStateChanged, AddressOf Modal_RibbonStateChanged
        ' The view group is not drawn on a folded ribbon: it is unfolded for as long as a modal window is open.
        If ribbon.Collapsed Then
            _modalUnfolded = True
            SetRibbonFolded(False)
            PerformLayout()
        End If
    End Sub

    Private Sub EndModal(k_form As KBotModalForm)
        RemoveHandler k_form.SizeChanged, AddressOf Modal_StateMayHaveChanged
        RemoveHandler k_form.LocationChanged, AddressOf Modal_StateMayHaveChanged
        RemoveHandler k_form.Shown, AddressOf Modal_FrontChanged
        RemoveHandler k_form.Activated, AddressOf Modal_FrontChanged
        Dim k_partners As ParteneriForm = TryCast(k_form, ParteneriForm)
        If k_partners IsNot Nothing Then RemoveHandler k_partners.AnafModeChanged, AddressOf Modal_AnafModeChanged
        Dim k_ribbonForm As IViewRibbon = TryCast(k_form, IViewRibbon)
        If k_ribbonForm IsNot Nothing Then RemoveHandler k_ribbonForm.RibbonStateChanged, AddressOf Modal_RibbonStateChanged
        _modals.Remove(k_form)
        ForgetModalPlace(k_form)
        SyncMaximizedModal()   ' before UnlockMain, which gives back every child it holds, the caption bar included
        If TopModal Is Nothing Then UnlockMain()
        If Not IsDisposed Then UpdateCloseButton()   ' the ribbon goes back to the window under it
    End Sub

    ' Smaller than the work area (a margin all round, narrower above and below); a window the designer made bigger is cut down.
    ' Slice 0113-03: always centred in the space under the ribbon (across the whole width of this window). Called with the
    ' ribbon already as it stays while the popup is open (BeginModal unfolds it).
    ' Maximised, the window fills the area of the pages (under the ribbon, beside the side panel; over the side panel too
    ' when that area is narrower than the window), not the whole screen (SetMaximizedPlace). SLICE-AV10-02: a window marked IKeepsMinimumWidth is cut down in height only, never below its
    ' minimum width.
    Private Sub FitModal(k_form As KBotModalForm)
        Dim k_margin As Integer = LogicalToDeviceUnits(16)
        Dim k_marginV As Integer = LogicalToDeviceUnits(8)   ' under the ribbon and above the bottom edge
        Dim k_host As Rectangle = PagesScreenArea()
        Dim k_cap As New Size(Math.Max(k_margin, k_host.Width - 2 * k_margin),
                              Math.Max(k_margin, k_host.Height - 2 * k_marginV))
        k_form.SetOpeningPlace(FreeAreaUnderRibbon())
        Dim k_max As Size = k_form.MaximumSize   ' 0 = no limit on that axis
        _ownLimits(k_form) = k_max
        _ownWidths(k_form) = k_form.Width   ' slice 0113-06: before any cut -- maximised, it covers the side panel if short of this
        k_cap = New Size(If(k_max.Width > 0, Math.Min(k_max.Width, k_cap.Width), k_cap.Width),
                         If(k_max.Height > 0, Math.Min(k_max.Height, k_cap.Height), k_cap.Height))
        ' SLICE-AV10-02: these keep their minimum width even when the room is narrower.
        If TypeOf k_form Is IKeepsMinimumWidth Then k_cap.Width = Math.Max(k_cap.Width, k_form.MinimumSize.Width)
        k_form.MinimumSize = New Size(Math.Min(k_form.MinimumSize.Width, k_cap.Width), Math.Min(k_form.MinimumSize.Height, k_cap.Height))
        SetMaximizedPlace(k_form)
        k_form.Size = New Size(Math.Min(k_form.Width, k_cap.Width), Math.Min(k_form.Height, k_cap.Height))
    End Sub

    ' ---- What stays usable (slice 0113-02) -------------------------------------------------------------

    ' False while the window has a dialog of its own on top (a message, a file picker): Windows disabled it, and nothing
    ' of the ribbon may act on it then.
    Private Shared Function ModalIsFree(k_form As KBotModalForm) As Boolean
        Return k_form IsNot Nothing AndAlso Not k_form.IsDisposed AndAlso k_form.IsHandleCreated AndAlso
               NativeIsWindowEnabled(k_form.Handle)
    End Function

    ' UI boundary (events of the modal window): shown, or back on top after a dialog of its own.
    Private Sub Modal_FrontChanged(sender As Object, e As EventArgs)
        Try
            Dim k_form As KBotModalForm = TryCast(sender, KBotModalForm)
            If IsDisposed OrElse Not ReferenceEquals(k_form, TopModal) OrElse Not ModalIsFree(k_form) Then Return
            UpdateCloseButton()   ' first: it settles which parts of the window are shown
            LockAllButRightEnd()
            SyncMaximizedModal()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Modal_FrontChanged", ex)
        End Try
    End Sub

    ' UI boundary (event of a modal window that has ribbon buttons).
    Private Sub Modal_RibbonStateChanged(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not ReferenceEquals(sender, TopModal) Then Return
            UpdateViewGroup()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Modal_RibbonStateChanged", ex)
        End Try
    End Sub

    ' Slice 0093-02 / 0093-06: the «Parteneri» window started or ended the choosing of the partners to synchronise with ANAF:
    ' the form group follows. UI boundary (event): log and swallow.
    Private Sub Modal_AnafModeChanged(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Not ReferenceEquals(sender, TopModal) Then Return
            UpdateFormGroup()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Modal_AnafModeChanged", ex)
        End Try
    End Sub

    Private Sub LockAllButRightEnd()
        ribbon.RightEndOnly = True
        SetHistoryButtonEnabled(False)
        For Each k_child As Control In Controls
            If ReferenceEquals(k_child, ribbon) OrElse Not k_child.IsHandleCreated Then Continue For
            If _captionOwner IsNot Nothing AndAlso ReferenceEquals(k_child, _kbot.capBar) Then Continue For   ' slice 0113-05
            If Not NativeIsWindowEnabled(k_child.Handle) Then Continue For
            NativeEnableWindow(k_child.Handle, False)
            _lockedChildren.Add(k_child.Handle)
        Next
        NativeEnableWindow(Handle, True)   ' last: the children are already out of reach
    End Sub

    ' The last modal window closed: the main window is whole again.
    Private Sub UnlockMain()
        For Each k_handle As IntPtr In _lockedChildren
            NativeEnableWindow(k_handle, True)
        Next
        _lockedChildren.Clear()
        If _modalKeys IsNot Nothing Then Application.RemoveMessageFilter(_modalKeys)
        _modalKeys = Nothing
        If IsDisposed Then Return
        ribbon.RightEndOnly = False
        SetHistoryButtonEnabled(True)
        If _modalUnfolded Then
            _modalUnfolded = False
            SetRibbonFolded(True)
        End If
    End Sub

    ' «Istoric» is pinned at the right end but changes the page under the modal window: dimmed while one is open.
    Private Sub SetHistoryButtonEnabled(k_enabled As Boolean)
        Dim k_button As KBotRibbonButton = ribbon.FindButton(KeyNavigationHistory)
        If k_button Is Nothing OrElse k_button.Enabled = k_enabled Then Return
        k_button.Enabled = k_enabled
        ribbon.InvalidateLayout()
    End Sub

    Private Sub SetRibbonFolded(k_folded As Boolean)
        _foldingForModal = True
        Try
            ribbon.Collapsed = k_folded
        Finally
            _foldingForModal = False
        End Try
    End Sub

    ' True = a modal window is open, so the click was for it (or is not allowed now) and goes no further.
    Private Function HandleModalRibbonClick(k_key As String) As Boolean
        Dim k_modal As KBotModalForm = TopModal
        If k_modal Is Nothing Then Return False
        If Not ModalIsFree(k_modal) Then Return True
        If String.Equals(k_key, "pagina_inchide", StringComparison.Ordinal) Then
            k_modal.Close()   ' as its X does: the window keeps its own question about unsaved changes
        ElseIf String.Equals(k_key, KeyPopupRestore, StringComparison.Ordinal) Then
            k_modal.WindowState = FormWindowState.Normal   ' slice 0113-05: its caption bar comes back with it
        Else
            Dim k_view As IViewRibbon = TryCast(k_modal, IViewRibbon)
            If k_view IsNot Nothing AndAlso k_view.RibbonKeys.Contains(k_key) Then
                k_view.RunRibbonButton(k_key)
            ElseIf TypeOf k_modal Is ParteneriForm Then
                RunPartnersFormButton(k_key)
            End If
        End If
        ' Slice 000T-14: a tutorial waits for a button of the modal window too; raised once the command has run.
        RaiseEvent TutorialSignal(SignalRibbonPrefix & k_key)
        Return True
    End Function

    ' Slice 0093-06: the buttons of the form group of the «Parteneri» window (the shell holds the window and does the call).
    Private Sub RunPartnersFormButton(k_key As String)
        Select Case k_key
            Case KeyParteneriAnafSelecteaza, KeyParteneriAnafSincronizeaza
                _kbot.RunParteneriAnaf(String.Equals(k_key, KeyParteneriAnafSincronizeaza, StringComparison.Ordinal))
        End Select
    End Sub

    ' ---- The main window under a modal one: not activated, not closed, no keys ---------------------------

    Protected Overrides Sub WndProc(ByRef m As Message)
        If TopModal IsNot Nothing Then
            Select Case m.Msg
                Case WmMouseActivate
                    ' The click is delivered, but the keyboard stays with the modal window.
                    m.Result = New IntPtr(MaNoActivate)
                    QueueModalActivation()
                    Return
                Case WmNcHitTest
                    m.Result = New IntPtr(HtClient)   ' no resize band
                    Return
                Case WmSysCommand
                    Select Case m.WParam.ToInt64() And ScMask
                        Case ScClose, ScSize
                            Return   ' Alt+F4, «Close window» on the taskbar, the system menu
                        Case ScMove, ScMaximize
                            If _captionOwner Is Nothing Then Return   ' slice 0113-05: allowed while the caption bar works
                    End Select
            End Select
        End If
        MyBase.WndProc(m)
    End Sub

    Protected Overrides Sub OnActivated(e As EventArgs)
        MyBase.OnActivated(e)
        Try
            If TopModal IsNot Nothing Then QueueModalActivation()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.OnActivated", ex)
        End Try
    End Sub

    Private Sub QueueModalActivation()
        If IsHandleCreated AndAlso Not IsDisposed Then BeginInvoke(New Action(AddressOf ActivateTopModal))
    End Sub

    ' UI boundary (deferred call): the application came forward on this window, or from the background.
    Private Sub ActivateTopModal()
        Try
            Dim k_modal As KBotModalForm = TopModal
            If _draggingUnderModal OrElse Not ModalIsFree(k_modal) OrElse Not k_modal.Visible Then Return
            Dim k_active As Form = Form.ActiveForm
            If k_active Is Nothing OrElse ReferenceEquals(k_active, Me) Then k_modal.Activate()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.ActivateTopModal", ex)
        End Try
    End Sub

    ' A key aimed at this window or anything in it (Alt+F4, Ctrl+Tab, Escape, a shortcut of a page) is dropped.
    Private Function FilterModalKey(ByRef k_message As Message) As Boolean
        If k_message.Msg < WmKeyFirst OrElse k_message.Msg > WmKeyLast Then Return False
        Dim k_modal As KBotModalForm = TopModal
        If k_modal Is Nothing OrElse Not OwnsNavigationKey(k_message.HWnd) Then Return False
        If ModalIsFree(k_modal) Then k_modal.Activate()
        Return True
    End Function

    ''' <summary>
    ''' The control F1 asks help for: <paramref name="k_origin"/>, unless it is in the main window while a modal window is
    ''' open over it -- then the control in use in that modal window.
    ''' </summary>
    Friend Shared Function HelpOrigin(k_origin As Control) As Control
        Dim k_main As AvacontMain = Current
        Dim k_modal As KBotModalForm = k_main?.TopModal
        If k_modal Is Nothing Then Return k_origin
        Dim k_walk As Control = k_origin
        Do While k_walk IsNot Nothing AndAlso Not ReferenceEquals(k_walk, k_main)
            k_walk = k_walk.Parent
        Loop
        If k_walk Is Nothing Then Return k_origin
        Dim k_deep As Control = k_modal
        Do
            Dim k_container As ContainerControl = TryCast(k_deep, ContainerControl)
            If k_container Is Nothing OrElse k_container.ActiveControl Is Nothing Then Return k_deep
            k_deep = k_container.ActiveControl
        Loop
    End Function

    Private NotInheritable Class ModalKeyFilter
        Implements IMessageFilter
        Private ReadOnly _main As AvacontMain

        Public Sub New(k_main As AvacontMain)
            _main = k_main
        End Sub

        Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            Try
                Return _main.FilterModalKey(m)
            Catch ex As Exception
                ' UI boundary (message pump): log and let the key through.
                GlobalErrorLog.Write("AvacontMain.ModalKeyFilter", ex)
                Return False
            End Try
        End Function
    End Class
End Class
