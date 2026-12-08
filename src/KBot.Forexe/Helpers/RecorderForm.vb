Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming
Imports WorkflowModels
Imports KBot.Domain

' =============================================================================
'  RecorderForm - the K-BOT recorder bench.
'
'  The browser is reparented INTO pnlBrowser (WorkflowExecutor.Docking.vb): while docked
'  the Chromium window is a child control of that panel, so it moves and clips with the
'  form and cannot fall behind it. It also dies with the panel, which is why FormClosing
'  undocks before anything else is disposed - and since slice 0070 that undock HIDES the
'  browser, so closing this form is the same as «Ascunde browserul».
'
'  Two modes (slice 0070, reshaped in 0073). This is also the only window the page is ever
'  seen in: a free Chromium window can be closed by the operator, and that closes the
'  session. So the console's «Arată browserul» opens THIS form with ViewOnly = True - the
'  browser docks into pnlBrowser on Shown and the whole right hand panel (docking,
'  recording, steps, preview) is COLLAPSED, so the page has the window to itself.
'  «Recorder» opens it with ViewOnly = False and the panel unfolds. Either way the browser
'  docks itself as soon as the form is shown.
'
'  In both modes the page carries the floating K-BOT menu (ForexeWatch.js, slice 0073):
'  zoom in / out and the watcher that reports the operator's own operations - a new
'  angajament, a reservation row, a reception - back to the runner. It is installed the
'  moment the browser is docked here (StartWatchingAsync); the form only hosts it.
'
'  Every button on the right hand panel wears the theme's DEFAULT button dress
'  (ButtonStyles.ApplyDefault), re-applied on every theme change - the generic rule
'  would leave them native under a scheme that keeps system colours.
'
'  Every operator edit (a different candidate, a per step WaitFor, a deletion, a
'  reorder, a global option) regenerates the preview through RecorderCompactor and
'  WflWriter. Deleting is logical, so the raw trail keeps its numbering.
'
'  Controls are declared in RecorderForm.Designer.vb.
' =============================================================================
Public Class RecorderForm

    Private _executor As WorkflowExecutor = Nothing
    ' The Wicket monitor window. Its own FormClosing hides instead of closing, so it is
    ' created once and only ever disposed from here.
    Private _monitor As WicketMonitorForm = Nothing
    Private ReadOnly _steps As New List(Of RecordedStep)
    Private _updatingDetail As Boolean = False
    Private _closingDown As Boolean = False
    Private _themeHooked As Boolean = False
    Private _strikeFont As Font = Nothing
    Private _viewOnly As Boolean = False
    ' A dock in flight. Shown and the runner's ShowBrowserAsync can both ask for the dock
    ' within the same few milliseconds; the executor's own guard is checked before its first
    ' await, so without this the second request would reparent a window already reparented.
    Private _docking As Boolean = False

    ''' <summary>Window title in each mode - what the operator reads in the caption.</summary>
    Private Const TitleRecorder As String = "K-BOT Recorder"
    Private Const TitleViewer As String = "K-BOT Browser FOREXE"

    ''' <summary>
    ''' True when the form was opened only to LOOK at the browser («Arată browserul»):
    ''' the right hand panel is collapsed and the caption says so. Can be set at any time;
    ''' switching to view mode stops a recording in progress. Default False = recorder.
    ''' </summary>
    Public Property ViewOnly As Boolean
        Get
            Return _viewOnly
        End Get
        Set(value As Boolean)
            _viewOnly = value
            ApplyMode()
        End Set
    End Property

    ' =========================================================================
    '  Theme aware semantic colours
    ' =========================================================================
    Private ReadOnly Property ClrSters As Color
        Get
            Return If(KBotTheme.IsDark,
                      Color.FromArgb(120, 120, 120),
                      Color.FromArgb(150, 150, 150))
        End Get
    End Property

    Private ReadOnly Property ClrFragil As Color
        Get
            Return If(KBotTheme.IsDark,
                      Color.FromArgb(230, 170, 70),
                      Color.FromArgb(170, 95, 0))
        End Get
    End Property

    Private ReadOnly Property ClrEroare As Color
        Get
            Return If(KBotTheme.IsDark,
                      Color.FromArgb(240, 110, 110),
                      Color.FromArgb(180, 0, 0))
        End Get
    End Property

    ' =========================================================================
    '  Constructor / Load
    ' =========================================================================
    Public Sub New()
        InitializeComponent()
        KBotTheme.ApplyTheme(Me)
    End Sub

    Private Sub RecorderForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            KBotTheme.ApplyTheme(Me)
            _strikeFont = New Font(lvPasi.Font, FontStyle.Strikeout)
            AddHandler ThemeManager.ThemeChanged, AddressOf HandleThemeChanged
            _themeHooked = True
            ApplyListColors()
            ApplyPanelButtonStyles()
            ApplyMode()
            UpdateButtons()
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.RecorderForm_Load", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The browser docks itself the moment the form is on screen. Shown, not Load: the host
    ''' panel must have a handle and a real size, and Shown is the first event where both are
    ''' certain. A failure is told to the operator - an empty panel with no explanation is
    ''' exactly the «nothing happened» the console button was not allowed to produce.
    ''' </summary>
    Private Async Sub RecorderForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Await EnsureDockedAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.RecorderForm_Shown", ex)
            KBotMessage.Show(Me, "Browserul nu a putut fi andocat: " & ex.Message,
                             Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Docks the browser into pnlBrowser unless it already is, or a dock is in flight.
    ''' Public so the runner can call it on a form that is already open - the operator may
    ''' have detached the browser in the meantime. Throws (after logging) when the executor
    ''' refuses; the caller decides what to tell the operator.
    ''' </summary>
    Public Async Function EnsureDockedAsync() As Task
        If _executor Is Nothing OrElse Me.IsDisposed Then Return
        If _docking Then Return
        If _executor.IsDocked AndAlso _executor.DockHost Is pnlBrowser Then Return
        _docking = True
        Try
            ' Docked in another host - the shell's «Browser FOREXE» view (slice 0074). This
            ' window was asked for, so it takes the browser over; the view sees the dock
            ' state change and offers to take it back.
            If _executor.IsDocked Then Await _executor.UndockBrowserAsync()
            Await _executor.DockBrowserToAsync(pnlBrowser)
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.EnsureDockedAsync", ex)
            Throw
        Finally
            _docking = False
            UpdateButtons()
        End Try
        Await StartWatchAsync()
    End Function

    ''' <summary>
    ''' Puts the floating K-BOT menu into the docked page (slice 0073). Separate from the
    ''' dock itself on purpose: a page that would not take the script is still a page the
    ''' operator can look at, so the failure is told and logged, never allowed to undo the
    ''' dock that just succeeded.
    ''' </summary>
    Private Async Function StartWatchAsync() As Task
        If _executor Is Nothing OrElse Me.IsDisposed Then Return
        If Not DockedHere Then Return
        Try
            Await _executor.StartWatchingAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.StartWatchAsync", ex)
            KBotMessage.Show(Me, "Meniul K-BOT nu a putut fi pus în pagină: " & ex.Message,
                             Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    ''' <summary>
    ''' Puts the form in the mode ViewOnly asks for. Everything on the right of the splitter
    ''' is one panel, so collapsing it hides docking, recording, options, steps and preview
    ''' in one move and gives the page the whole window; the browser panel on the left is
    ''' never touched. Safe before the handle exists.
    ''' </summary>
    Private Sub ApplyMode()
        Try
            Me.Text = If(_viewOnly, TitleViewer, TitleRecorder)
            splitMain.Panel2Collapsed = _viewOnly
            ' A recording cannot go on behind a disabled panel: the operator could not stop it.
            If _viewOnly AndAlso _executor IsNot Nothing AndAlso _executor.RecordingActive Then
                _executor.StopRecording()
            End If
            UpdateButtons()
            ' Folding or unfolding the panel resizes the browser host without a SplitterMoved.
            ScheduleResync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.ApplyMode", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Every Button on the right hand panel, at any depth, in the theme's default dress.
    ''' Called after the theme engine has run (Load, and each ThemeChanged), so it is the
    ''' last word on how those buttons look.
    ''' </summary>
    Private Sub ApplyPanelButtonStyles()
        Try
            Dim scheme As ThemeScheme = ThemeManager.Current
            For Each b As Button In ButtonsUnder(splitMain.Panel2)
                ButtonStyles.ApplyDefault(b, scheme)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.ApplyPanelButtonStyles", ex)
        End Try
    End Sub

    Private Shared Iterator Function ButtonsUnder(root As Control) As IEnumerable(Of Button)
        If root Is Nothing Then Return
        For Each child As Control In root.Controls
            Dim b As Button = TryCast(child, Button)
            If b IsNot Nothing Then Yield b
            Dim sc As SplitContainer = TryCast(child, SplitContainer)
            If sc IsNot Nothing Then
                For Each inner As Button In ButtonsUnder(sc.Panel1)
                    Yield inner
                Next
                For Each inner As Button In ButtonsUnder(sc.Panel2)
                    Yield inner
                Next
            ElseIf child.HasChildren Then
                For Each inner As Button In ButtonsUnder(child)
                    Yield inner
                Next
            End If
        Next
    End Function

    ' =========================================================================
    '  ListView theming - ThemeManager does not cover ListView, so the rows and
    '  the header are painted here from the active palette. No literal colours.
    ' =========================================================================
    Private Sub HandleThemeChanged(sender As Object, e As EventArgs)
        Try
            If Me.IsDisposed Then Return
            ApplyListColors()
            ApplyPanelButtonStyles()
            RefreshPreview()
            lvPasi.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.HandleThemeChanged", ex)
        End Try
    End Sub

    Private Sub ApplyListColors()
        Dim palette = ThemeManager.Current.Palette
        lvPasi.BackColor = palette.InputBackColor
        lvPasi.ForeColor = palette.InputTextColor
        For k As Integer = 0 To Math.Min(lvPasi.Items.Count, _steps.Count) - 1
            ApplyRowLook(lvPasi.Items(k), _steps(k))
        Next
    End Sub

    Private Sub LvPasi_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs) _
        Handles lvPasi.DrawColumnHeader
        Try
            Dim palette = ThemeManager.Current.Palette
            Using back As New SolidBrush(palette.ButtonBackColor)
                e.Graphics.FillRectangle(back, e.Bounds)
            End Using
            Using border As New Pen(palette.BorderColor)
                e.Graphics.DrawLine(border, e.Bounds.Right - 1, e.Bounds.Top,
                                    e.Bounds.Right - 1, e.Bounds.Bottom - 1)
                e.Graphics.DrawLine(border, e.Bounds.Left, e.Bounds.Bottom - 1,
                                    e.Bounds.Right - 1, e.Bounds.Bottom - 1)
            End Using
            TextRenderer.DrawText(e.Graphics, e.Header.Text, lvPasi.Font, e.Bounds,
                                  palette.ButtonTextColor,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.EndEllipsis Or TextFormatFlags.LeftAndRightPadding)
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.LvPasi_DrawColumnHeader", ex)
        End Try
    End Sub

    Private Sub LvPasi_DrawItem(sender As Object, e As DrawListViewItemEventArgs) Handles lvPasi.DrawItem
        ' Details view: every cell is painted by DrawSubItem.
        e.DrawDefault = False
    End Sub

    Private Sub LvPasi_DrawSubItem(sender As Object, e As DrawListViewSubItemEventArgs) _
        Handles lvPasi.DrawSubItem
        Try
            Dim palette = ThemeManager.Current.Palette
            Dim selected As Boolean = e.Item.Selected
            Dim backColor As Color = If(selected, palette.AccentColor, lvPasi.BackColor)
            Dim foreColor As Color = If(selected, palette.AccentTextColor, e.Item.ForeColor)

            Using back As New SolidBrush(backColor)
                e.Graphics.FillRectangle(back, e.Bounds)
            End Using

            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.Item.Font, e.Bounds, foreColor,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or
                                  TextFormatFlags.EndEllipsis Or TextFormatFlags.LeftAndRightPadding)
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.LvPasi_DrawSubItem", ex)
        End Try
    End Sub

    ' =========================================================================
    '  AttachExecutor / DetachExecutor
    ' =========================================================================
    Public Sub AttachExecutor(executor As WorkflowExecutor)
        ' The same executor again (the runner re-attaches on every open): nothing to swap,
        ' and detaching would undock the browser the operator is looking at.
        If executor IsNot Nothing AndAlso executor Is _executor Then
            UpdateButtons()
            Return
        End If
        DetachExecutor()
        _executor = executor
        If executor Is Nothing Then Return
        AddHandler executor.OnRecordedStep, AddressOf HandleRecordedStep
        AddHandler executor.OnDockStateChanged, AddressOf HandleDockStateChanged
        ' The monitor window listens to the same executor - it must follow the swap.
        _monitor?.AttachExecutor(executor)
        UpdateButtons()
    End Sub

    ''' <summary>
    ''' Lets go of the executor. If the browser is still docked here it is undocked FIRST:
    ''' the executor is usually about to be closed (a reconnect), and a Chromium window that
    ''' dies while it is a child of pnlBrowser leaves the panel holding a dead handle.
    ''' UndockBrowserAsync completes synchronously, and this runs from Dispose too, so it is
    ''' waited on rather than awaited.
    ''' </summary>
    Public Sub DetachExecutor()
        If _executor Is Nothing Then Return
        Try
            If DockedHere Then _executor.UndockBrowserAsync().GetAwaiter().GetResult()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.DetachExecutor", ex)
        End Try
        RemoveHandler _executor.OnRecordedStep, AddressOf HandleRecordedStep
        RemoveHandler _executor.OnDockStateChanged, AddressOf HandleDockStateChanged
        _monitor?.DetachExecutor()
        _executor = Nothing
        UpdateButtons()
    End Sub

    ''' <summary>
    ''' The browser was docked or undocked - here or by somebody else («Ascunde browserul» in
    ''' the console undocks it from under this form). Raised on any thread.
    ''' </summary>
    Private Sub HandleDockStateChanged(docked As Boolean)
        Try
            If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Return
            If Me.InvokeRequired Then
                Me.BeginInvoke(Sub() UpdateButtons())
            Else
                UpdateButtons()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.HandleDockStateChanged", ex)
        End Try
    End Sub

    ' =========================================================================
    '  Step arrival - raised on the Playwright thread
    ' =========================================================================
    Private Sub HandleRecordedStep(recordedStep As RecordedStep)
        If Me.IsDisposed OrElse recordedStep Is Nothing Then Return
        If Me.InvokeRequired Then
            Me.Invoke(Sub() HandleRecordedStep(recordedStep))
            Return
        End If

        Try
            _steps.Add(recordedStep)
            lvPasi.Items.Add(BuildRow(recordedStep, _steps.Count - 1))
            lvPasi.EnsureVisible(lvPasi.Items.Count - 1)
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.HandleRecordedStep", ex)
        End Try
    End Sub

    Private Function BuildRow(s As RecordedStep, position As Integer) As ListViewItem
        Dim row As New ListViewItem((position + 1).ToString(Globalization.CultureInfo.InvariantCulture))
        row.SubItems.Add(DescribeKind(s))
        row.SubItems.Add(s.ChosenSelector)
        row.SubItems.Add(If(String.IsNullOrEmpty(s.Value), s.Text, s.Value))
        row.SubItems.Add(If(s.TriggeredAjax, "da", ""))
        ApplyRowLook(row, s)
        Return row
    End Function

    Private Sub ApplyRowLook(row As ListViewItem, s As RecordedStep)
        If s.Deleted Then
            row.ForeColor = ClrSters
            If _strikeFont IsNot Nothing Then row.Font = _strikeFont
            Return
        End If

        row.Font = lvPasi.Font
        Dim chosen As SelectorCandidate = CurrentCandidate(s)
        If chosen IsNot Nothing AndAlso chosen.Fragile Then
            row.ForeColor = ClrFragil
        Else
            row.ForeColor = lvPasi.ForeColor
        End If
    End Sub

    Private Shared Function DescribeKind(s As RecordedStep) As String
        If String.Equals(s.Widget, "none", StringComparison.Ordinal) Then Return s.Kind
        Return $"{s.Kind}/{s.Widget}"
    End Function

    Private Shared Function CurrentCandidate(s As RecordedStep) As SelectorCandidate
        If s.Candidates Is Nothing OrElse s.Candidates.Count = 0 Then Return Nothing
        Dim i As Integer = s.SelectedCandidateIndex
        If i < 0 OrElse i >= s.Candidates.Count Then i = 0
        Return s.Candidates(i)
    End Function

    ' =========================================================================
    '  Docking toolbar
    ' =========================================================================
    Private Async Sub BtnAndocheaza_Click(sender As Object, e As EventArgs) Handles btnAndocheaza.Click
        Try
            If _executor Is Nothing Then
                KBotMessage.Show("Nu există o sesiune de browser atașată.", MsgBoxStyle.Exclamation, "K-BOT Recorder")
                Return
            End If
            ' Through EnsureDockedAsync, which also takes the browser over from the shell's
            ' view (slice 0074); it docks, refreshes the buttons and installs the menu.
            Await EnsureDockedAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnAndocheaza_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    Private Async Sub BtnDetaseaza_Click(sender As Object, e As EventArgs) Handles btnDetaseaza.Click
        Try
            If _executor Is Nothing Then Return
            Await _executor.UndockBrowserAsync()
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnDetaseaza_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    Private Async Sub BtnResincronizeaza_Click(sender As Object, e As EventArgs) Handles btnResincronizeaza.Click
        Try
            If _executor Is Nothing Then Return
            Await _executor.SyncDockedBoundsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnResincronizeaza_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    ' =========================================================================
    '  Recording toolbar
    ' =========================================================================
    Private Async Sub BtnPornesteInreg_Click(sender As Object, e As EventArgs) Handles btnPornesteInreg.Click
        Try
            If _executor Is Nothing Then
                KBotMessage.Show("Nu există o sesiune de browser atașată.", MsgBoxStyle.Exclamation, "K-BOT Recorder")
                Return
            End If
            ' Recording a browser the operator cannot see is pointless.
            If Not DockedHere Then
                KBotMessage.Show("Andochează browserul înainte de a începe înregistrarea.",
                       MsgBoxStyle.Exclamation, "K-BOT Recorder")
                Return
            End If
            Await _executor.StartRecordingAsync()
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnPornesteInreg_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    Private Sub BtnOpresteInreg_Click(sender As Object, e As EventArgs) Handles btnOpresteInreg.Click
        Try
            _executor?.StopRecording()
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnOpresteInreg_Click", ex)
        End Try
    End Sub

    Private Sub BtnCurata_Click(sender As Object, e As EventArgs) Handles btnCurata.Click
        Try
            _steps.Clear()
            _executor?.ClearRecordedSteps()
            lvPasi.Items.Clear()
            pnlDetaliu.Visible = False
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnCurata_Click", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Opens the Wicket monitor beside the recorder. The monitor is fed by
    ''' OnWicketStateChange, so the executor side monitor has to be running first -
    ''' otherwise the window would sit there empty and look broken.
    ''' </summary>
    Private Async Sub BtnMonitor_Click(sender As Object, e As EventArgs) Handles btnMonitor.Click
        Try
            If _executor Is Nothing Then
                KBotMessage.Show("Nu există o sesiune de browser atașată.", MsgBoxStyle.Exclamation, "K-BOT Recorder")
                Return
            End If

            If Not _executor.WicketMonitoringActive Then
                Await _executor.StartWicketMonitoringAsync()
            End If

            If _monitor Is Nothing OrElse _monitor.IsDisposed Then
                _monitor = New WicketMonitorForm()
                _monitor.AttachExecutor(_executor)
            End If

            If _monitor.Visible Then
                If _monitor.WindowState = FormWindowState.Minimized Then
                    _monitor.WindowState = FormWindowState.Normal
                End If
                _monitor.Activate()
            Else
                _monitor.Show(Me)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnMonitor_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    ' =========================================================================
    '  Options
    ' =========================================================================
    Private Sub Optiuni_CheckedChanged(sender As Object, e As EventArgs) _
        Handles chkWaitForAutomat.CheckedChanged, chkBlocReset.CheckedChanged
        Try
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.Optiuni_CheckedChanged", ex)
        End Try
    End Sub

    ' =========================================================================
    '  Step list and detail panel
    ' =========================================================================
    Private Sub LvPasi_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles lvPasi.SelectedIndexChanged
        Try
            LoadDetail()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.LvPasi_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Function SelectedIndex() As Integer
        If lvPasi.SelectedIndices.Count = 0 Then Return -1
        Return lvPasi.SelectedIndices(0)
    End Function

    Private Function SelectedStep() As RecordedStep
        Dim i As Integer = SelectedIndex()
        If i < 0 OrElse i >= _steps.Count Then Return Nothing
        Return _steps(i)
    End Function

    Private Sub LoadDetail()
        Dim s As RecordedStep = SelectedStep()
        If s Is Nothing Then
            pnlDetaliu.Visible = False
            Return
        End If

        _updatingDetail = True
        Try
            cmbCandidati.Items.Clear()
            If s.Candidates IsNot Nothing Then
                For Each c As SelectorCandidate In s.Candidates
                    Dim prefix As String = If(c.Fragile, "⚠ ", "")
                    cmbCandidati.Items.Add(
                        $"{prefix}{c.Selector}  ({c.Strategy}, {c.MatchCount} potriviri)")
                Next
            End If
            If cmbCandidati.Items.Count > 0 Then
                Dim i As Integer = s.SelectedCandidateIndex
                If i < 0 OrElse i >= cmbCandidati.Items.Count Then i = 0
                cmbCandidati.SelectedIndex = i
            End If

            chkWaitForPas.Checked = s.InsertWaitFor
            txtLogValue.Text = s.LogValue
            btnStergePas.Text = If(s.Deleted, "Reactivează pasul", "Șterge pasul")
            pnlDetaliu.Visible = True
        Finally
            _updatingDetail = False
        End Try
    End Sub

    Private Sub CmbCandidati_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbCandidati.SelectedIndexChanged
        Try
            If _updatingDetail Then Return
            Dim s As RecordedStep = SelectedStep()
            If s Is Nothing OrElse cmbCandidati.SelectedIndex < 0 Then Return
            s.SelectedCandidateIndex = cmbCandidati.SelectedIndex
            RefreshRow(SelectedIndex())
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.CmbCandidati_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub ChkWaitForPas_CheckedChanged(sender As Object, e As EventArgs) _
        Handles chkWaitForPas.CheckedChanged
        Try
            If _updatingDetail Then Return
            Dim s As RecordedStep = SelectedStep()
            If s Is Nothing Then Return
            s.InsertWaitFor = chkWaitForPas.Checked
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.ChkWaitForPas_CheckedChanged", ex)
        End Try
    End Sub

    Private Sub TxtLogValue_TextChanged(sender As Object, e As EventArgs) Handles txtLogValue.TextChanged
        Try
            If _updatingDetail Then Return
            Dim s As RecordedStep = SelectedStep()
            If s Is Nothing Then Return
            s.LogValue = txtLogValue.Text
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.TxtLogValue_TextChanged", ex)
        End Try
    End Sub

    Private Sub BtnStergePas_Click(sender As Object, e As EventArgs) Handles btnStergePas.Click
        Try
            Dim s As RecordedStep = SelectedStep()
            If s Is Nothing Then Return
            ' Logical delete: the row stays so the numbering of the raw trail holds.
            s.Deleted = Not s.Deleted
            btnStergePas.Text = If(s.Deleted, "Reactivează pasul", "Șterge pasul")
            RefreshRow(SelectedIndex())
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnStergePas_Click", ex)
        End Try
    End Sub

    Private Sub BtnSus_Click(sender As Object, e As EventArgs) Handles btnSus.Click
        MoveSelected(-1)
    End Sub

    Private Sub BtnJos_Click(sender As Object, e As EventArgs) Handles btnJos.Click
        MoveSelected(1)
    End Sub

    Private Sub MoveSelected(delta As Integer)
        Try
            Dim i As Integer = SelectedIndex()
            Dim target As Integer = i + delta
            If i < 0 OrElse target < 0 OrElse target >= _steps.Count Then Return

            Dim moved As RecordedStep = _steps(i)
            _steps.RemoveAt(i)
            _steps.Insert(target, moved)

            RebuildList()
            lvPasi.Items(target).Selected = True
            lvPasi.EnsureVisible(target)
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.MoveSelected", ex)
        End Try
    End Sub

    Private Sub RefreshRow(position As Integer)
        If position < 0 OrElse position >= lvPasi.Items.Count Then Return
        Dim s As RecordedStep = _steps(position)
        Dim row As ListViewItem = lvPasi.Items(position)
        row.SubItems(1).Text = DescribeKind(s)
        row.SubItems(2).Text = s.ChosenSelector
        row.SubItems(3).Text = If(String.IsNullOrEmpty(s.Value), s.Text, s.Value)
        row.SubItems(4).Text = If(s.TriggeredAjax, "da", "")
        ApplyRowLook(row, s)
    End Sub

    Private Sub RebuildList()
        lvPasi.BeginUpdate()
        Try
            lvPasi.Items.Clear()
            For k As Integer = 0 To _steps.Count - 1
                lvPasi.Items.Add(BuildRow(_steps(k), k))
            Next
        Finally
            lvPasi.EndUpdate()
        End Try
    End Sub

    ' =========================================================================
    '  Generation toolbar
    ' =========================================================================
    Private Sub BtnGenereaza_Click(sender As Object, e As EventArgs) Handles btnGenereaza.Click
        Try
            RefreshPreview()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnGenereaza_Click", ex)
        End Try
    End Sub

    Private Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _steps.Count = 0 Then
                KBotMessage.Show("Nu există niciun pas înregistrat.", MsgBoxStyle.Information, "K-BOT Recorder")
                Return
            End If

            Using dialog As New SaveFileDialog()
                dialog.Filter = "Fișiere workflow (*.wfl)|*.wfl"
                dialog.DefaultExt = "wfl"
                dialog.FileName = "inregistrare.wfl"
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                dialog.FileName = AsciiNames.FilePath(dialog.FileName)

                Dim numeWorkflow As String = Path.GetFileNameWithoutExtension(dialog.FileName)
                Dim xml As String = BuildWfl(numeWorkflow)
                File.WriteAllText(dialog.FileName, xml, New UTF8Encoding(True))
                KBotMessage.Show($"Fișierul a fost salvat: {dialog.FileName}",
                       MsgBoxStyle.Information, "K-BOT Recorder")
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.BtnSalveaza_Click", ex)
            KBotMessage.Show(ex.Message, MsgBoxStyle.Critical, "K-BOT Recorder")
        End Try
    End Sub

    ' =========================================================================
    '  Preview
    ' =========================================================================
    Private Function BuildWfl(numeWorkflow As String) As String
        Dim options As New CompactorOptions With {
            .InsertWaitForAutomatically = chkWaitForAutomat.Checked,
            .AddResetBlock = chkBlocReset.Checked
        }
        Dim actions As List(Of IWorkflowAction) = RecorderCompactor.Compact(_steps, options)
        Return WflWriter.Write(actions, numeWorkflow, "current", FirstUrl())
    End Function

    Private Function FirstUrl() As String
        For Each s As RecordedStep In _steps
            If Not String.IsNullOrEmpty(s.Url) Then Return s.Url
        Next
        Return String.Empty
    End Function

    Private Sub RefreshPreview()
        Try
            rtbPreview.ForeColor = If(KBotTheme.IsDark, KBotTheme.CLR_FG, SystemColors.WindowText)
            rtbPreview.Text = BuildWfl("Înregistrare K-BOT")
        Catch ex As Exception
            ' A broken selector must be visible in the preview, not only in the log.
            GlobalErrorLog.Write("RecorderForm.RefreshPreview", ex)
            rtbPreview.ForeColor = ClrEroare
            rtbPreview.Text = "Nu pot genera fișierul: " & ex.Message
        End Try
    End Sub

    ''' <summary>The browser is docked into THIS window's panel (slice 0074: it may also live in the shell's view).</summary>
    Private ReadOnly Property DockedHere As Boolean
        Get
            Return _executor IsNot Nothing AndAlso _executor.IsDocked AndAlso _executor.DockHost Is pnlBrowser
        End Get
    End Property

    Private Sub UpdateButtons()
        If Me.IsDisposed Then Return
        Dim hasExecutor As Boolean = _executor IsNot Nothing
        ' Docked HERE: docked into the shell's «Browser» view (slice 0074) counts as not
        ' docked for this window - the dock button must be able to bring it over.
        Dim docked As Boolean = DockedHere
        Dim recording As Boolean = hasExecutor AndAlso _executor.RecordingActive

        btnAndocheaza.Enabled = hasExecutor AndAlso Not docked
        btnDetaseaza.Enabled = docked
        btnResincronizeaza.Enabled = docked
        btnPornesteInreg.Enabled = docked AndAlso Not recording
        btnOpresteInreg.Enabled = recording
        ' The monitor only needs a live executor - it works undocked too.
        btnMonitor.Enabled = hasExecutor
    End Sub

    ' =========================================================================
    '  Keeping the docked browser glued to the panel
    ' =========================================================================
    Private Sub RecorderForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        ScheduleResync()
    End Sub

    Private Sub RecorderForm_Move(sender As Object, e As EventArgs) Handles Me.Move
        ScheduleResync()
    End Sub

    Private Sub RecorderForm_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        ScheduleResync()
    End Sub

    Private Sub SplitMain_SplitterMoved(sender As Object, e As SplitterEventArgs) _
        Handles splitMain.SplitterMoved
        ScheduleResync()
    End Sub

    ''' <summary>Debounce: a drag fires hundreds of events, one move is enough.</summary>
    Private Sub ScheduleResync()
        Try
            ' Undocked there is nothing to keep in place: the browser is off screen.
            If Not DockedHere Then Return
            tmrResync.Stop()
            tmrResync.Start()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.ScheduleResync", ex)
        End Try
    End Sub

    Private Async Sub TmrResync_Tick(sender As Object, e As EventArgs) Handles tmrResync.Tick
        tmrResync.Stop()
        Try
            If Not DockedHere Then Return
            Await _executor.SyncDockedBoundsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.TmrResync_Tick", ex)
        End Try
    End Sub

    ' =========================================================================
    '  Teardown - stop recording first, then undock
    ' =========================================================================
    Private Async Sub RecorderForm_FormClosing(sender As Object, e As FormClosingEventArgs) _
        Handles Me.FormClosing
        If _closingDown Then Return

        e.Cancel = True
        _closingDown = True
        Try
            tmrResync.Stop()
            _executor?.StopRecording()
            ' Only a browser docked HERE: one the shell's view holds (slice 0074) is not
            ' this window's to hide.
            If DockedHere Then
                Await _executor.UndockBrowserAsync()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("RecorderForm.RecorderForm_FormClosing", ex)
        End Try

        Me.Close()
    End Sub

    ' =========================================================================
    '  Dispose - same order as FormClosing
    ' =========================================================================
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            Try
                _executor?.StopRecording()
            Catch ex As Exception
                GlobalErrorLog.Write("RecorderForm.Dispose", ex)
            End Try
            DetachExecutor()
            ' The monitor cancels a user close and hides instead, so nothing but this
            ' disposes it. Dispose bypasses FormClosing, which is exactly what is wanted.
            If _monitor IsNot Nothing Then
                _monitor.Dispose()
                _monitor = Nothing
            End If
            If _themeHooked Then
                RemoveHandler ThemeManager.ThemeChanged, AddressOf HandleThemeChanged
                _themeHooked = False
            End If
            If _strikeFont IsNot Nothing Then
                _strikeFont.Dispose()
                _strikeFont = Nothing
            End If
            If components IsNot Nothing Then components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
