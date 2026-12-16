Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' The probe window of the DPI report (slice 0066-04): the header band of «Dispozitii bugetare»
''' plus a matrix of fields. <c>InitializeComponent</c> writes every pixel number at 144 dpi -- the
''' dpi the real window was saved at -- through the helpers below (<see cref="Sz"/>, <see cref="Pt"/>,
''' <see cref="Pd"/>, <see cref="RowAbs"/>, <see cref="S"/>), which multiply it by stamp / 144, and
''' writes <c>AutoScaleDimensions = stamp</c>. The result is the window Visual Studio would have
''' saved on a 96, 120 or 144 dpi screen: the same tree, the same order of lines, the stamp and the
''' numbers together. (An earlier version restamped AFTER <c>InitializeComponent</c>; by then the
''' platform had already autoscaled, which made the "authored" numbers wrong.)
'''
''' <para>The authored values are captured by <see cref="CaptureAuthored"/>, called from the
''' designer just before the form takes the tree -- the last moment nothing has been scaled. The
''' probe then opens modal, waits two turns of the message loop (theme fit, text size and the table
''' passes have run) and hands itself to <see cref="DpiMeasure"/>; the lines it produced are in
''' <see cref="MeasuredLines"/>. Closes by itself.</para>
''' </summary>
Public NotInheritable Class DpiProbeForm

    Private ReadOnly _stamp As Integer
    Private ReadOnly _ratio As Double

    ''' <summary>The size every control had when the designer finished, in pixels of the stamp (the "authored" size).</summary>
    Friend ReadOnly AuthoredSize As New Dictionary(Of Control, Size)()

    ''' <summary>The font size in points of every control whose font the designer wrote.</summary>
    Friend ReadOnly AuthoredFont As New Dictionary(Of Control, Single)()

    ''' <summary>The Absolute row heights of every table, authored (pixels of the stamp); Percent and AutoSize rows hold -1.</summary>
    Friend ReadOnly AuthoredRows As New Dictionary(Of KBotTableLayoutPanel, List(Of Single))()

    ''' <summary>The Absolute column widths of every table, authored (pixels of the stamp); other columns hold -1.</summary>
    Friend ReadOnly AuthoredCols As New Dictionary(Of KBotTableLayoutPanel, List(Of Single))()

    ''' <summary>The padding of every table, authored (pixels of the stamp).</summary>
    Friend ReadOnly AuthoredPadding As New Dictionary(Of KBotTableLayoutPanel, Padding)()

    ''' <summary>The splitter distance, authored (pixels of the stamp).</summary>
    Friend AuthoredSplitter As Integer

    ''' <summary>The client size of the window, authored (pixels of the stamp).</summary>
    Friend AuthoredClient As Size

    ''' <summary>The report lines of this probe; empty until the probe has measured itself.</summary>
    Friend MeasuredLines As New List(Of String)()

    ''' <summary>When set, the probe saves a picture of itself to this file after measuring (photo mode).</summary>
    Friend CaptureTo As String

    ''' <param name="k_stamp">The dpi the window pretends to have been saved at: 96, 120 or 144.</param>
    Public Sub New(k_stamp As Integer)
        If k_stamp <> 96 AndAlso k_stamp <> 120 AndAlso k_stamp <> 144 Then
            Throw New ArgumentException("Stamp must be 96, 120 or 144.", NameOf(k_stamp))
        End If
        ' Both BEFORE InitializeComponent: the designer reads them while it writes.
        _stamp = k_stamp
        _ratio = k_stamp / 144.0
        InitializeComponent()
        FillNavs()
    End Sub

    Private _navIcon As Bitmap

    ' The captions of the bars: lengths from short to as long as a 189 px (144 dpi) bar can barely
    ' hold, with diacritics, one with an icon, one with a badge, one selected (drawn semibold).
    ' Items are content, not layout: they are added here, after the designer, like the real windows do.
    Private Sub FillNavs()
        Try
            _navIcon = New Bitmap(20, 20)
            Using k_g As Graphics = Graphics.FromImage(_navIcon)
                k_g.Clear(Color.SteelBlue)
            End Using
            navVert.AddItem("date", "Date generale")
            navVert.AddItem("sal", "Situația salarială")
            navVert.AddItem("doc", "Încărcare documente")
            navVert.AddItem("plati", "Plăți și încasări")
            navVert.AddItem("part", "Parteneri")
            navVert.AddItem("set", "Setări")
            navVert.Items(0).Image = _navIcon
            navVert.SetBadge("plati", 3)
            navVert.SelectedKey = "sal"

            navHoriz.AddItem("a", "Date generale")
            navHoriz.AddItem("b", "Salarii")
            navHoriz.AddItem("c", "Documente anexe")
            navHoriz.AddItem("d", "Plăți")
            navHoriz.SelectedKey = "b"
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.FillNavs", ex)
            Throw
        End Try
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso _navIcon IsNot Nothing Then _navIcon.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    ''' <summary>The stamp this probe was built at.</summary>
    Friend ReadOnly Property Stamp As Integer
        Get
            Return _stamp
        End Get
    End Property

    ' ── Designer helpers: a number authored at 144 dpi, written for the stamp ─────

    Private Function S(k_v As Integer) As Integer
        Return CInt(Math.Round(k_v * _ratio))
    End Function

    Private Function Sz(k_w As Integer, k_h As Integer) As Size
        Return New Size(S(k_w), S(k_h))
    End Function

    Private Function Pt(k_x As Integer, k_y As Integer) As Point
        Return New Point(S(k_x), S(k_y))
    End Function

    Private Function Pd(k_all As Integer) As Padding
        Return New Padding(S(k_all))
    End Function

    Private Function Pd(k_l As Integer, k_t As Integer, k_r As Integer, k_b As Integer) As Padding
        Return New Padding(S(k_l), S(k_t), S(k_r), S(k_b))
    End Function

    Private Function RowAbs(k_height As Single) As RowStyle
        Return New RowStyle(SizeType.Absolute, CSng(Math.Round(k_height * _ratio)))
    End Function

    ' ── What was authored ────────────────────────────────────────────────────────

    ''' <summary>
    ''' Called by the designer after the last authored number and before the form takes the tree:
    ''' nothing is parented to the form, nothing is scaled. Records sizes, explicit fonts, fixed rows
    ''' and columns, paddings, the splitter.
    ''' </summary>
    Private Sub CaptureAuthored()
        Try
            CaptureControl(tlyMain)
            AuthoredSplitter = splitPagina.SplitterDistance
            AuthoredClient = ClientSize
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.CaptureAuthored", ex)
            Throw
        End Try
    End Sub

    Private Sub CaptureControl(k_c As Control)
        AuthoredSize(k_c) = k_c.Size
        ' A font nobody wrote is the framework default; the theme decides what shows then.
        If Not k_c.Font.Equals(Control.DefaultFont) Then AuthoredFont(k_c) = k_c.Font.SizeInPoints

        Dim k_t As KBotTableLayoutPanel = TryCast(k_c, KBotTableLayoutPanel)
        If k_t IsNot Nothing Then
            Dim k_rows As New List(Of Single)()
            For Each k_rs As RowStyle In k_t.RowStyles
                k_rows.Add(If(k_rs.SizeType = SizeType.Absolute, k_rs.Height, -1.0F))
            Next
            Dim k_cols As New List(Of Single)()
            For Each k_cs As ColumnStyle In k_t.ColumnStyles
                k_cols.Add(If(k_cs.SizeType = SizeType.Absolute, k_cs.Width, -1.0F))
            Next
            AuthoredRows(k_t) = k_rows
            AuthoredCols(k_t) = k_cols
            AuthoredPadding(k_t) = k_t.Padding
        End If

        ' Only the containers of the layout: what a custom control builds inside itself is its own.
        If IsLayoutContainer(k_c) Then
            For Each k_inner As Control In k_c.Controls
                CaptureControl(k_inner)
            Next
        End If
    End Sub

    ''' <summary>True for the controls whose children are part of the form's layout (not the insides of a field or a grid).</summary>
    Friend Shared Function IsLayoutContainer(k_c As Control) As Boolean
        Return TypeOf k_c Is Panel OrElse TypeOf k_c Is SplitContainer OrElse TypeOf k_c Is SplitterPanel OrElse
               TypeOf k_c Is TableLayoutPanel OrElse TypeOf k_c Is Form
    End Function

    ' ── Measure ──────────────────────────────────────────────────────────────────

    ' Shown: two turns of the message loop later the theme fit, the text size and every table pass
    ' have run, so the numbers read are the ones the operator would see.
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            BeginInvoke(Sub() BeginInvoke(Sub() Finish()))
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.OnShown", ex)
            DialogResult = DialogResult.Abort
        End Try
    End Sub

    ' UI boundary: a failed measurement is written into the report as a line, and the window closes.
    Private Sub Finish()
        Try
            PerformLayout()
            MeasuredLines = DpiMeasure.Run(Me, _stamp)
            If Not String.IsNullOrEmpty(CaptureTo) Then DpiShotRunner.SavePicture(Me, CaptureTo)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.Finish", ex)
            MeasuredLines = New List(Of String)() From {"", "=== stamp " & _stamp & ": MEASUREMENT FAILED: " & ex.GetType().Name & " - " & ex.Message}
        Finally
            DialogResult = DialogResult.OK
        End Try
    End Sub

End Class
