Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' SLICE-ME23-04 - suggestions under the caret of an editor (a <see cref="KBotSqlBox"/> or any <see cref="RichTextBox"/>). The component knows nothing about the language: it asks its host
''' (<see cref="SenseRequested"/>) which rows to show and which part of the text they replace, shows them in a window that never takes the focus, and writes the chosen row.
''' <para>Opens by itself a moment after typing (when the host answers with rows) and with Ctrl+Space. With the list open: Up / Down / PageUp / PageDown move, Enter or Tab or a click choose,
''' Esc closes. Left / Right / Home / End, any other Ctrl or Alt key, a click in the editor, losing the focus and moving the form close it (scrolling the editor moves the list along); every other key reaches the editor
''' and the list filters as you type. A row is written with <see cref="KBotSqlBox.ReplaceSelectionAsEdit"/>: one step of Ctrl+Z.</para>
''' </summary>
<ToolboxItem(True)>
<DesignerCategory("Code")>
<DefaultEvent("SenseRequested")>
<DefaultProperty("Editor")>
Public Class KBotSense
    Inherits Component

    ''' <summary>Longer texts are not checked: reading them on every pause in typing would slow the editor down.</summary>
    Private Const MaxTextLength As Integer = 200000

    Private _editor As RichTextBox
    Private _host As Form
    Private _window As KBotSenseWindow
    Private ReadOnly _timer As New Timer()
    Private _delay As Integer = 120
    Private _maxRows As Integer = 10
    Private _minimumWidth As Integer = 220
    Private _maximumWidth As Integer = 520
    Private _seenText As String = String.Empty
    Private _snapshot As String = String.Empty
    Private _forced As Boolean
    Private _replaceStart As Integer
    Private _replaceLength As Integer
    Private _accepting As Boolean
    Private _scrollCheckQueued As Boolean

    ''' <summary>The host is asked which rows to show for the caret in <see cref="KBotSenseRequestEventArgs.Text"/>; it fills <see cref="KBotSenseRequestEventArgs.Items"/> and the range to replace.</summary>
    Public Event SenseRequested As EventHandler(Of KBotSenseRequestEventArgs)

    Public Sub New()
        _timer.Interval = _delay
        AddHandler _timer.Tick, AddressOf Timer_Tick
    End Sub

    Public Sub New(k_container As IContainer)
        Me.New()
        ArgumentNullException.ThrowIfNull(k_container)
        k_container.Add(Me)
    End Sub

    ''' <summary>The editor the suggestions belong to.</summary>
    <Category("K-BOT")>
    <Description("Editorul sub al cărui cursor apare lista de sugestii.")>
    <DefaultValue(CType(Nothing, Object))>
    Public Property Editor As RichTextBox
        Get
            Return _editor
        End Get
        Set(k_value As RichTextBox)
            If ReferenceEquals(_editor, k_value) Then Return
            Detach()
            _editor = k_value
            Attach()
        End Set
    End Property

    ''' <summary>Pause after the last key before the automatic check, in milliseconds.</summary>
    <Category("K-BOT")>
    <Description("Pauza după ultima tastă, în milisecunde, înainte ca lista să se deschidă singură.")>
    <DefaultValue(120)>
    Public Property Delay As Integer
        Get
            Return _delay
        End Get
        Set(k_value As Integer)
            _delay = Math.Max(20, k_value)
            _timer.Interval = _delay
        End Set
    End Property

    ''' <summary>Rows in view at once; more rows scroll.</summary>
    <Category("K-BOT")>
    <Description("Câte rânduri se văd odată; restul se derulează.")>
    <DefaultValue(10)>
    Public Property MaxRows As Integer
        Get
            Return _maxRows
        End Get
        Set(k_value As Integer)
            _maxRows = Math.Max(3, k_value)
        End Set
    End Property

    ''' <summary>Narrowest width of the list, logical pixels (96 dpi).</summary>
    <Category("K-BOT")>
    <Description("Lățimea minimă a listei, în pixeli logici (96 dpi).")>
    <DefaultValue(220)>
    Public Property MinimumWidth As Integer
        Get
            Return _minimumWidth
        End Get
        Set(k_value As Integer)
            _minimumWidth = Math.Max(80, k_value)
            _maximumWidth = Math.Max(_maximumWidth, _minimumWidth)
        End Set
    End Property

    ''' <summary>Widest width of the list, logical pixels (96 dpi).</summary>
    <Category("K-BOT")>
    <Description("Lățimea maximă a listei, în pixeli logici (96 dpi).")>
    <DefaultValue(520)>
    Public Property MaximumWidth As Integer
        Get
            Return _maximumWidth
        End Get
        Set(k_value As Integer)
            _maximumWidth = Math.Max(_minimumWidth, k_value)
        End Set
    End Property

    ''' <summary>True while the list is on screen.</summary>
    <Browsable(False)>
    Public ReadOnly Property IsOpen As Boolean
        Get
            Return _window IsNot Nothing AndAlso Not _window.IsDisposed
        End Get
    End Property

    ' ── Wiring ─────────────────────────────────────────────────────────────────

    Private Sub Attach()
        If _editor Is Nothing Then Return
        AddHandler _editor.KeyDown, AddressOf Editor_KeyDown
        AddHandler _editor.TextChanged, AddressOf Editor_TextChanged
        AddHandler _editor.MouseDown, AddressOf Editor_Dismiss
        AddHandler _editor.LostFocus, AddressOf Editor_Dismiss
        AddHandler _editor.VisibleChanged, AddressOf Editor_Closing
        AddHandler _editor.VScroll, AddressOf Editor_Scrolled
        AddHandler _editor.HScroll, AddressOf Editor_Scrolled
        AddHandler _editor.Disposed, AddressOf Editor_Disposed
        AddHandler _editor.ParentChanged, AddressOf Editor_ParentChanged
        _seenText = _editor.Text
        HookHost()
    End Sub

    Private Sub Detach()
        _timer.Stop()
        Close()
        UnhookHost()
        If _editor Is Nothing Then Return
        RemoveHandler _editor.KeyDown, AddressOf Editor_KeyDown
        RemoveHandler _editor.TextChanged, AddressOf Editor_TextChanged
        RemoveHandler _editor.MouseDown, AddressOf Editor_Dismiss
        RemoveHandler _editor.LostFocus, AddressOf Editor_Dismiss
        RemoveHandler _editor.VisibleChanged, AddressOf Editor_Closing
        RemoveHandler _editor.VScroll, AddressOf Editor_Scrolled
        RemoveHandler _editor.HScroll, AddressOf Editor_Scrolled
        RemoveHandler _editor.Disposed, AddressOf Editor_Disposed
        RemoveHandler _editor.ParentChanged, AddressOf Editor_ParentChanged
    End Sub

    ''' <summary>The form that holds the editor: moving it, resizing it or switching to another window closes the list (the list is a window of its own and would stay behind).</summary>
    Private Sub HookHost()
        UnhookHost()
        If _editor Is Nothing Then Return
        _host = _editor.FindForm()
        If _host Is Nothing Then Return
        AddHandler _host.Deactivate, AddressOf Editor_Closing
        AddHandler _host.LocationChanged, AddressOf Editor_Closing
        AddHandler _host.SizeChanged, AddressOf Editor_Closing
    End Sub

    Private Sub UnhookHost()
        If _host Is Nothing Then Return
        RemoveHandler _host.Deactivate, AddressOf Editor_Closing
        RemoveHandler _host.LocationChanged, AddressOf Editor_Closing
        RemoveHandler _host.SizeChanged, AddressOf Editor_Closing
        _host = Nothing
    End Sub

    Private Sub Editor_ParentChanged(k_sender As Object, k_e As EventArgs)
        Close()
        HookHost()
    End Sub

    Private Sub Editor_Closing(k_sender As Object, k_e As EventArgs)
        Close()
    End Sub

    ''' <summary>
    ''' The editor scrolled (the operator, or the colouring of a <see cref="KBotSqlBox"/> a moment after the list opened): the list follows the word it is for, and closes only when that place is no longer in view.
    ''' </summary>
    Private Sub Editor_Scrolled(k_sender As Object, k_e As EventArgs)
        If Not IsOpen OrElse _editor Is Nothing OrElse _scrollCheckQueued OrElse Not _editor.IsHandleCreated Then Return
        ' Not now: the colouring selects the whole text, RichEdit scrolls to the selection and scrolls back, and the events come in between, when the word seems out of view.
        ' The check runs when the message in progress is done, with the editor back where it was.
        _scrollCheckQueued = True
        _editor.BeginInvoke(New Action(AddressOf FollowScroll))
    End Sub

    Private Sub FollowScroll()
        _scrollCheckQueued = False
        Try
            If Not IsOpen OrElse _editor Is Nothing OrElse _editor.IsDisposed Then Return
            If _replaceStart > _editor.TextLength Then
                Close()
                Return
            End If
            Dim k_point As Point = _editor.GetPositionFromCharIndex(_replaceStart)
            If Not _editor.ClientRectangle.Contains(k_point) Then
                Close()
                Return
            End If
            _window.ShowAt(_editor.PointToScreen(k_point), _editor.Font.Height + 2, _editor.FindForm())
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSense.FollowScroll", ex)
        End Try
    End Sub

    ''' <summary>A click in the editor or leaving it: the list closes and the pause that was running is dropped, so it does not open again at the new place.</summary>
    Private Sub Editor_Dismiss(k_sender As Object, k_e As EventArgs)
        _timer.Stop()
        Close()
    End Sub

    Private Sub Editor_Disposed(k_sender As Object, k_e As EventArgs)
        Detach()
        _editor = Nothing
    End Sub

    Protected Overrides Sub Dispose(k_disposing As Boolean)
        If k_disposing Then
            Detach()
            _editor = Nothing
            _timer.Dispose()
        End If
        MyBase.Dispose(k_disposing)
    End Sub

    ' ── Keys and typing ────────────────────────────────────────────────────────

    Private Sub Editor_KeyDown(k_sender As Object, k_e As KeyEventArgs)
        Try
            If k_e.Control AndAlso Not k_e.Alt AndAlso Not k_e.Shift AndAlso k_e.KeyCode = Keys.Space Then
                k_e.Handled = True
                k_e.SuppressKeyPress = True
                Request(True)
                Return
            End If
            If Not IsOpen Then Return
            If k_e.Control OrElse k_e.Alt Then
                Close()
                Return
            End If
            If k_e.Shift Then Return   ' capitals and the like keep filtering
            Select Case k_e.KeyCode
                Case Keys.Down
                    _window.MoveSelection(1)
                    Swallow(k_e)
                Case Keys.Up
                    _window.MoveSelection(-1)
                    Swallow(k_e)
                Case Keys.PageDown
                    _window.MoveSelection(_window.PageRows)
                    Swallow(k_e)
                Case Keys.PageUp
                    _window.MoveSelection(-_window.PageRows)
                    Swallow(k_e)
                Case Keys.Enter, Keys.Tab
                    Swallow(k_e)
                    Accept()
                Case Keys.Escape
                    Swallow(k_e)
                    Close()
                Case Keys.Left, Keys.Right, Keys.Home, Keys.End
                    Close()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSense.Editor_KeyDown", ex)
        End Try
    End Sub

    Private Shared Sub Swallow(k_e As KeyEventArgs)
        k_e.Handled = True
        k_e.SuppressKeyPress = True
    End Sub

    ''' <summary>Typing (or any change of the text that is not a change of colour) restarts the pause; the colouring of a <see cref="KBotSqlBox"/> raises the event too but leaves the text as it was.</summary>
    Private Sub Editor_TextChanged(k_sender As Object, k_e As EventArgs)
        Try
            If _accepting OrElse _editor Is Nothing Then Return
            Dim k_now As String = _editor.Text
            If String.Equals(k_now, _seenText, StringComparison.Ordinal) Then Return
            _seenText = k_now
            _timer.Stop()
            If k_now.Length = 0 OrElse k_now.Length > MaxTextLength Then
                Close()
                Return
            End If
            _timer.Start()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSense.Editor_TextChanged", ex)
        End Try
    End Sub

    Private Sub Timer_Tick(k_sender As Object, k_e As EventArgs)
        Try
            _timer.Stop()
            If _editor Is Nothing OrElse Not _editor.Focused Then
                Close()
                Return
            End If
            Request(False)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSense.Timer_Tick", ex)
        End Try
    End Sub

    ' ── Open / refresh / close ─────────────────────────────────────────────────

    ''' <summary>Opens the list now (the same as Ctrl+Space), or closes it when the host has no rows for the caret.</summary>
    Public Sub Open()
        Request(True)
    End Sub

    Private Sub Request(k_forced As Boolean)
        If _editor Is Nothing OrElse Not _editor.IsHandleCreated OrElse _editor.TextLength > MaxTextLength OrElse _editor.ReadOnly Then
            Close()
            Return
        End If
        If _editor.SelectionLength > 0 Then
            Close()
            Return
        End If
        Dim k_text As String = _editor.Text
        Dim k_args As New KBotSenseRequestEventArgs(k_text, _editor.SelectionStart, k_forced)
        RaiseEvent SenseRequested(Me, k_args)
        If k_args.Items.Count = 0 OrElse k_args.ReplaceStart < 0 OrElse k_args.ReplaceLength < 0 OrElse k_args.ReplaceStart + k_args.ReplaceLength > k_text.Length Then
            Close()
            Return
        End If
        _snapshot = k_text
        _forced = k_forced
        _replaceStart = k_args.ReplaceStart
        _replaceLength = k_args.ReplaceLength

        Dim k_keep As String = If(IsOpen AndAlso _window.SelectedItem IsNot Nothing, _window.SelectedItem.Text, String.Empty)
        If Not IsOpen Then
            _window = New KBotSenseWindow(_editor, _maxRows, _minimumWidth, _maximumWidth)
            AddHandler _window.ItemChosen, AddressOf Window_ItemChosen
        End If
        _window.SetItems(k_args.Items, k_keep)
        Dim k_point As Point = _editor.GetPositionFromCharIndex(_replaceStart)
        Dim k_screen As Point = _editor.PointToScreen(k_point)
        _window.ShowAt(k_screen, _editor.Font.Height + 2, _editor.FindForm())
    End Sub

    Private Sub Window_ItemChosen(k_sender As Object, k_e As EventArgs)
        Try
            Accept()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSense.Window_ItemChosen", ex)
        End Try
    End Sub

    ''' <summary>Writes the chosen row in place of the word being typed, as one step of Ctrl+Z. If the text changed since the list was made, the list is made again first.</summary>
    Private Sub Accept()
        If Not IsOpen OrElse _editor Is Nothing Then Return
        If Not String.Equals(_editor.Text, _snapshot, StringComparison.Ordinal) Then
            Request(_forced)
            If Not IsOpen Then Return
        End If
        Dim k_item As KBotSenseItem = _window.SelectedItem
        Dim k_start As Integer = _replaceStart
        Dim k_length As Integer = _replaceLength
        Close()
        If k_item Is Nothing OrElse k_start < 0 OrElse k_start + k_length > _editor.TextLength Then Return
        _accepting = True
        Try
            _editor.Focus()
            _editor.Select(k_start, k_length)
            Dim k_box As KBotSqlBox = TryCast(_editor, KBotSqlBox)
            If k_box IsNot Nothing Then
                k_box.ReplaceSelectionAsEdit(k_item.Inserted)
            Else
                _editor.SelectedText = k_item.Inserted
            End If
            _seenText = _editor.Text
        Finally
            _accepting = False
        End Try
    End Sub

    ''' <summary>Closes the list (nothing happens when it is closed).</summary>
    Public Sub Close()
        Dim k_window As KBotSenseWindow = _window
        _window = Nothing
        If k_window Is Nothing Then Return
        RemoveHandler k_window.ItemChosen, AddressOf Window_ItemChosen
        If Not k_window.IsDisposed Then k_window.Close()
        k_window.Dispose()
    End Sub

End Class
