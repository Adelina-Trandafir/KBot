Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common

' The viewer's side of the hub (slice PDFV-01): replaces BOTH watches of the original (the small LightWatch and the big
' ACTIVEX-CHECK one) with one subscription to <see cref="PdfV2Events"/>. It feeds the same three fixes through the same
' three calls (NotePageView, NudgeIfAdobeWindowEmpty, ReadModeOnEvent).
'
' WHAT IS WRITTEN (operator, 10.12.2026): the viewer keeps a COLLECTION of the windows inside the control (hwnd -> caption,
' size, shown) and updates it from the events. A line is written ONLY when the collection changes -- a window added («W+»),
' removed («W-»), shown or hidden («Wshow» / «Whide»), its title changed, or one of the four layout windows resized
' («Wsize») -- and only for the window that changed, never the whole list. An event that changes nothing (a SHOW of a window
' already shown) is only counted. Windows with no caption (scroll bars, edit boxes) are counted, not listed.
' At the moments that matter the collection is compared with a real walk of the control (CheckDrift): that is also the test
' of whether the events miss anything; nothing is written when they agree.
'
' The viewer stays subscribed from the load until the document is closed or replaced (geometry events off once its fixes are
' done), so what Adobe does AFTER Read Mode was verified (the signature panel coming back) is in the log too.
Partial Public NotInheritable Class PdfV2Viewer
    Implements IPdfV2EventSink

    Private Const PageViewTitle As String = "AVPageView"
    Private Const PanelViewTitle As String = "AVPanelView"
    Private Const PrimaryHostTitle As String = "PrimaryHostView"

    ''' <summary>One window of the collection.</summary>
    Private NotInheritable Class WinRecord
        Public Title As String
        Public Size As Size
        ''' <summary>Its OWN visible bit (the one Read Mode is judged on).</summary>
        Public Shown As Boolean
        ''' <summary>One of the four windows that carry the layout: its size is followed too.</summary>
        Public Layout As Boolean
    End Class

    Private _eventsOn As Boolean
    Private _seenPageView As Boolean
    Private _formEnabled As Boolean = True
    ' hwnd -> the window as last seen. Only windows WITH a caption.
    Private ReadOnly _controlWindows As New Dictionary(Of IntPtr, WinRecord)()

    Public ReadOnly Property SinkName As String Implements IPdfV2EventSink.SinkName
        Get
            Return $"Viewer#{_id}"
        End Get
    End Property

    Private Sub StartEvents()
        _seenPageView = False
        Dim k_form As Form = _panel.TopLevelForm()
        _formEnabled = k_form Is Nothing OrElse Not k_form.IsHandleCreated OrElse AdobeNativeMethods.IsWindowEnabled(k_form.Handle)
        SeedControlWindows()
        If Not _eventsOn Then
            PdfV2Events.Subscribe(Me, k_wantGeometry:=True)
            _eventsOn = True
        Else
            PdfV2Events.SetGeometry(Me, True)
        End If
        V($"events ON; form enabled={_formEnabled}")
    End Sub

    Private Sub StopEvents()
        If Not _eventsOn Then Return
        PdfV2Events.Unsubscribe(Me)
        _eventsOn = False
        _controlWindows.Clear()
        V("events OFF")
    End Sub

    ' The fixes are done: the geometry events (thousands) are no longer needed, but the viewer STAYS on the hub for the window
    ' changes, until the document is closed or replaced. Called from posted code, never inside the hub callback.
    Private Sub FixesDone()
        V($"+{Elapsed()} ms all fixes done -> watching window changes only (geometry events off)")
        If _eventsOn Then PdfV2Events.SetGeometry(Me, False)
    End Sub

    ' The windows already in the control when watching starts: the starting point, not written one by one.
    Private Sub SeedControlWindows()
        _controlWindows.Clear()
        If _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
        For Each k_h As IntPtr In AdobeNativeMethods.Descendants(_host.Handle)
            Dim k_rec As WinRecord = ReadWindow(k_h)
            If k_rec IsNot Nothing Then _controlWindows(k_h) = k_rec
        Next
        V($"collection seeded with {_controlWindows.Count} captioned window(s) already in the control (not written one by one)")
    End Sub

    ' The window as it is now, or Nothing when it has no caption.
    Private Shared Function ReadWindow(k_hwnd As IntPtr) As WinRecord
        Dim k_title As String = AdobeNativeMethods.GetTitle(k_hwnd)
        If k_title.Length = 0 Then Return Nothing
        Return New WinRecord With {
            .Title = k_title,
            .Size = AdobeNativeMethods.RectInParent(k_hwnd).Size,
            .Shown = AdobeNativeMethods.IsVisibleStyleSet(k_hwnd),
            .Layout = IsLayoutTitle(k_title)}
    End Function

    Private Shared Function IsLayoutTitle(k_title As String) As Boolean
        Return k_title = PageViewTitle OrElse k_title = TaskPaneTitle OrElse k_title = TabStripTitle OrElse k_title = HeaderTitle
    End Function

    ' From the hub, inside the hook callback (UI thread). Boundary: log and swallow.
    Public Sub OnPdfV2Event(k_event As PdfV2WinEvent) Implements IPdfV2EventSink.OnPdfV2Event
        Try
            If k_event.Hwnd = IntPtr.Zero OrElse _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
            If k_event.Kind = PdfV2EventKind.Foreground Then
                PdfV2Log.Count("viewer.foreground")
                ReadModeOnEvent()
                Return
            End If
            If k_event.Kind = PdfV2EventKind.DialogStart OrElse k_event.Kind = PdfV2EventKind.DialogEnd Then Return

            Dim k_hwnd As IntPtr = k_event.Hwnd
            Dim k_form As Form = _panel.TopLevelForm()
            If k_form IsNot Nothing AndAlso k_form.IsHandleCreated AndAlso k_hwnd = k_form.Handle Then
                OnFormEvent(k_event, k_form)
                Return
            End If

            ' Adobe menus of the process we wait for (they stop its first initialization while open).
            If k_event.Kind = PdfV2EventKind.ObjectCreate Then NoteMenuOpened(k_hwnd)
            ' A menu / dialog counts when it is SHOWN (at CREATE it is not visible yet and would look closed: 10.12, 15:23).
            If k_event.Kind = PdfV2EventKind.ObjectShow Then NoteMenuPopup(k_hwnd)
            If k_event.Kind = PdfV2EventKind.ObjectDestroy Then NoteMenuClosed(k_hwnd)
            ' A menu or dialog we follow may be gone with this window: the real state is read (its own close event may never come).
            If (k_event.Kind = PdfV2EventKind.ObjectDestroy OrElse k_event.Kind = PdfV2EventKind.ObjectHide) AndAlso _menuPopups.Count > 0 Then ReadModeOnEvent()

            ' The last event of Adobe's first initialization (its web view), outside the control.
            If k_event.Kind = PdfV2EventKind.ObjectCreate AndAlso _firstInitWaiting AndAlso IsFirstInitEnd(k_hwnd) Then
                FirstInitDone($"event: {FirstInitEndClass} created")
                Return
            End If

            ' The document-ready marker: a window of the Acrobat broker, outside the control.
            If k_event.Kind = PdfV2EventKind.ObjectCreate AndAlso Not _docReady AndAlso IsDocumentMarker(k_hwnd) Then
                NoteDocumentReady($"marker: {DocumentMarkerClass} «{AdobeNativeMethods.GetTitle(k_hwnd)}» created")
                Return
            End If

            If k_event.Kind = PdfV2EventKind.ObjectDestroy Then
                ' The window can no longer be read: what the collection knows is what is written.
                Dim k_gone As WinRecord = Nothing
                If _controlWindows.TryGetValue(k_hwnd, k_gone) Then
                    _controlWindows.Remove(k_hwnd)
                    V($"+{Elapsed()} W- {PdfV2Log.Hex(k_hwnd)} «{k_gone.Title}»")
                    PdfV2Log.Count("viewer.win.removed")
                    NoteStateWindowChange(k_gone.Title, "removed")
                Else
                    PdfV2Log.Count("viewer.win.DESTROY.unlisted")
                End If
                Return
            End If

            If k_hwnd <> _host.Handle AndAlso Not AdobeNativeMethods.IsChild(_host.Handle, k_hwnd) Then Return
            If k_event.Kind = PdfV2EventKind.StateChange OrElse k_event.Kind = PdfV2EventKind.LocationChange Then
                ' Geometry: only the layout windows are followed (a lookup; no call to Windows for the others).
                PdfV2Log.Count("viewer.geometry-event")
                Dim k_known As WinRecord = Nothing
                If _controlWindows.TryGetValue(k_hwnd, k_known) AndAlso k_known.Layout Then TrackWindow(k_hwnd, k_event.KindName)
            Else
                PdfV2Log.Count("viewer.win." & k_event.KindName)
                TrackWindow(k_hwnd, k_event.KindName)
            End If
            If NotePageView(k_hwnd) Then
                V($"+{Elapsed()} ms MILESTONE: page view («{PageViewTitle}») visible with a size")
            End If
            NudgeIfAdobeWindowEmpty()
            ReadModeOnEvent()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.OnPdfV2Event", ex)
        End Try
    End Sub

    ' Brings one window of the collection up to date with Windows and writes ONLY the difference. Reached from the hub
    ' callback (wrapped there).
    Private Sub TrackWindow(k_hwnd As IntPtr, k_via As String)
        Dim k_now As WinRecord = ReadWindow(k_hwnd)
        Dim k_before As WinRecord = Nothing
        Dim k_known As Boolean = _controlWindows.TryGetValue(k_hwnd, k_before)
        If k_now Is Nothing Then
            PdfV2Log.Count("viewer.win.untitled")
            Return
        End If
        If Not k_known Then
            _controlWindows(k_hwnd) = k_now
            PdfV2Log.Count("viewer.win.added")
            V($"+{Elapsed()} W+ {PdfV2Log.Hex(k_hwnd)} «{k_now.Title}» {k_now.Size.Width}x{k_now.Size.Height}{If(k_now.Shown, "", " hidden")} ({k_via})")
            NoteStateWindowChange(k_now.Title, "added")
            Return
        End If
        Dim k_changed As Boolean = False
        If k_before.Title <> k_now.Title Then
            k_changed = True
            V($"+{Elapsed()} Wtitle {PdfV2Log.Hex(k_hwnd)} «{k_before.Title}» -> «{k_now.Title}»")
            k_before.Title = k_now.Title
            k_before.Layout = k_now.Layout
        End If
        If k_before.Shown <> k_now.Shown Then
            k_changed = True
            k_before.Shown = k_now.Shown
            V($"+{Elapsed()} {If(k_now.Shown, "Wshow", "Whide")} {PdfV2Log.Hex(k_hwnd)} «{k_now.Title}» {k_now.Size.Width}x{k_now.Size.Height}")
        End If
        If k_before.Layout AndAlso k_before.Size <> k_now.Size Then
            k_changed = True
            V($"+{Elapsed()} Wsize {PdfV2Log.Hex(k_hwnd)} «{k_now.Title}» {k_before.Size.Width}x{k_before.Size.Height} -> {k_now.Size.Width}x{k_now.Size.Height}")
        End If
        k_before.Size = k_now.Size
        If k_changed Then
            PdfV2Log.Count("viewer.win.changed")
            NoteStateWindowChange(k_now.Title, "changed")
        Else
            PdfV2Log.Count("viewer.win.no-change")
        End If
    End Sub

    ' The windows whose change can bring Read Mode back: after Read Mode was verified, a change of one of them is checked.
    Private Sub NoteStateWindowChange(k_title As String, k_what As String)
        If IsLayoutTitle(k_title) OrElse k_title = PanelViewTitle OrElse k_title = PrimaryHostTitle Then
            CheckReadModeHeld($"«{k_title}» {k_what}")
        End If
    End Sub

    ''' <summary>
    ''' The collection against a real walk of the control. Nothing is written when they agree; when the events missed something
    ''' the differences are written (and the collection is corrected), which is the answer to «do the events miss windows?».
    ''' </summary>
    Private Sub CheckDrift(k_label As String)
        Try
            If _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
            Dim k_real As New Dictionary(Of IntPtr, WinRecord)()
            For Each k_h As IntPtr In AdobeNativeMethods.Descendants(_host.Handle)
                Dim k_rec As WinRecord = ReadWindow(k_h)
                If k_rec IsNot Nothing Then k_real(k_h) = k_rec
            Next
            Dim k_lines As New List(Of String)()
            For Each k_pair As KeyValuePair(Of IntPtr, WinRecord) In k_real
                Dim k_mine As WinRecord = Nothing
                If Not _controlWindows.TryGetValue(k_pair.Key, k_mine) Then
                    k_lines.Add($"missing {PdfV2Log.Hex(k_pair.Key)} «{k_pair.Value.Title}» {If(k_pair.Value.Shown, "shown", "hidden")}")
                ElseIf k_mine.Shown <> k_pair.Value.Shown Then
                    k_lines.Add($"state {PdfV2Log.Hex(k_pair.Key)} «{k_pair.Value.Title}» collection={If(k_mine.Shown, "shown", "hidden")} real={If(k_pair.Value.Shown, "shown", "hidden")}")
                End If
            Next
            For Each k_pair As KeyValuePair(Of IntPtr, WinRecord) In _controlWindows
                If Not k_real.ContainsKey(k_pair.Key) Then k_lines.Add($"stale {PdfV2Log.Hex(k_pair.Key)} «{k_pair.Value.Title}»")
            Next
            PdfV2Log.Count("viewer.drift-check")
            If k_lines.Count = 0 Then Return
            PdfV2Log.Count("viewer.drift")
            PdfV2Log.WriteBlock($"Viewer#{_id}", $"+{Elapsed()} DRIFT at «{k_label}» {HostDocText()}: the events missed {k_lines.Count} change(s); collection corrected", k_lines.Take(15))
            _controlWindows.Clear()
            For Each k_pair As KeyValuePair(Of IntPtr, WinRecord) In k_real
                _controlWindows(k_pair.Key) = k_pair.Value
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.CheckDrift", ex)
        End Try
    End Sub

    ' One line for a moment of the document's life: the read-mode facts and how many windows the collection holds, plus the
    ' drift check. Never throws.
    Private Sub LogMoment(k_label As String)
        Try
            If _host Is Nothing OrElse Not _host.IsHandleCreated Then Return
            V($"+{Elapsed()} MOMENT «{k_label}» {HostDocText()}: {LayoutFacts(ReadLayout())}; {_controlWindows.Count} captioned windows")
            CheckDrift(k_label)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Viewer.LogMoment", ex)
        End Try
    End Sub

    ' Our own form: disabled while a modal box of Adobe is up, enabled again when it closes (that re-checks Read Mode).
    Private Sub OnFormEvent(k_event As PdfV2WinEvent, k_form As Form)
        If k_event.Kind <> PdfV2EventKind.StateChange Then Return
        Dim k_enabled As Boolean = AdobeNativeMethods.IsWindowEnabled(k_form.Handle)
        If k_enabled = _formEnabled Then Return
        _formEnabled = k_enabled
        V($"+{Elapsed()} ms FORM {If(k_enabled, "ENABLED again", "DISABLED (a modal box is up)")} (lag {k_event.LagMs} ms)")
        If k_enabled Then ReadModeOnEvent()
    End Sub

    ''' <summary>
    ''' Adobe's page view visible with a size: the moment Read Mode may go. True the first time (the caller writes the milestone).
    ''' </summary>
    Private Function NotePageView(k_hwnd As IntPtr) As Boolean
        If _seenPageView Then Return False
        If Not String.Equals(AdobeNativeMethods.GetTitle(k_hwnd), PageViewTitle, StringComparison.Ordinal) Then Return False
        If Not AdobeNativeMethods.IsWindowVisible(k_hwnd) Then Return False
        Dim k_rect As Rectangle = AdobeNativeMethods.RectInParent(k_hwnd)
        If k_rect.Width <= 0 OrElse k_rect.Height <= 0 Then Return False
        _seenPageView = True
        Return True
    End Function

End Class
