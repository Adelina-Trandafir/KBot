Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' The probe window of the DPI report (slice 0066-04): the header band of «Dispozitii bugetare»
''' plus a matrix of fields, built by <c>InitializeComponent</c> at 144 dpi -- the dpi the real
''' window was saved at -- and RESTAMPED here to the dpi it is asked to pretend it was saved at
''' (96, 120 or 144). Restamping is exactly what Visual Studio does when the same form is saved on
''' another screen: every authored pixel number (sizes, margins, paddings, fixed rows and columns,
''' the splitter) is multiplied, and <c>AutoScaleDimensions</c> carries the new stamp. It happens
''' BEFORE the first autoscale, so the tables see what a real window of that stamp would show them.
'''
''' <para>It captures what it authored (sizes, font points, fixed rows, paddings), opens modal,
''' waits two turns of the message loop (theme fit, text size and the table passes have run) and
''' hands itself to <see cref="DpiMeasure"/>; the lines it produced are in
''' <see cref="MeasuredLines"/>. Closes by itself.</para>
''' </summary>
Public NotInheritable Class DpiProbeForm

    Private ReadOnly _stamp As Integer

    ''' <summary>What every control holds after the restamp, in pixels of the stamp (the "authored" size).</summary>
    Friend ReadOnly AuthoredSize As New Dictionary(Of Control, Size)()

    ''' <summary>The font size in points every control carried after the restamp.</summary>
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

    ''' <param name="k_stamp">The dpi the window pretends to have been saved at: 96, 120 or 144.</param>
    Public Sub New(k_stamp As Integer)
        If k_stamp <> 96 AndAlso k_stamp <> 120 AndAlso k_stamp <> 144 Then
            Throw New ArgumentException("Stamp must be 96, 120 or 144.", NameOf(k_stamp))
        End If
        _stamp = k_stamp
        InitializeComponent()
        Restamp()
        CaptureControl(Me)
        AuthoredSplitter = splitPagina.SplitterDistance
        AuthoredClient = ClientSize
    End Sub

    ''' <summary>The stamp this probe was built at.</summary>
    Friend ReadOnly Property Stamp As Integer
        Get
            Return _stamp
        End Get
    End Property

    ' ── Restamp ──────────────────────────────────────────────────────────────────

    ' Multiplies every authored pixel number by stamp / 144 and writes the stamp. Nothing has been
    ' scaled yet (no handle, no parent), so what is read here is what the designer wrote.
    Private Sub Restamp()
        Try
            AutoScaleDimensions = New SizeF(_stamp, _stamp)
            If _stamp = 144 Then Return
            Dim k_f As Double = _stamp / 144.0
            SuspendLayout()
            MinimumSize = Size.Empty
            ClientSize = ScaleSize(ClientSize, k_f)
            MinimumSize = ScaleSize(New Size(1900, 1000), k_f)
            Padding = ScalePad(Padding, k_f)
            Margin = ScalePad(Margin, k_f)
            For Each k_child As Control In Controls
                RestampControl(k_child, k_f)
            Next
            ResumeLayout(False)
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.Restamp", ex)
            Throw
        End Try
    End Sub

    Private Sub RestampControl(k_c As Control, k_f As Double)
        If TypeOf k_c Is SplitterPanel Then
            For Each k_inner As Control In k_c.Controls
                RestampControl(k_inner, k_f)
            Next
            Return
        End If

        Dim k_sc As SplitContainer = TryCast(k_c, SplitContainer)
        If k_sc IsNot Nothing Then
            Dim k_dist As Integer = k_sc.SplitterDistance
            Dim k_wid As Integer = k_sc.SplitterWidth
            Dim k_m1 As Integer = k_sc.Panel1MinSize
            Dim k_m2 As Integer = k_sc.Panel2MinSize
            k_sc.Panel1MinSize = 0
            k_sc.Panel2MinSize = 0
            k_sc.Size = ScaleSize(k_sc.Size, k_f)
            k_sc.SplitterWidth = Math.Max(1, ScaleInt(k_wid, k_f))
            k_sc.SplitterDistance = ScaleInt(k_dist, k_f)
            k_sc.Panel1MinSize = ScaleInt(k_m1, k_f)
            k_sc.Panel2MinSize = ScaleInt(k_m2, k_f)
        Else
            k_c.Size = ScaleSize(k_c.Size, k_f)
            k_c.Location = New Point(ScaleInt(k_c.Left, k_f), ScaleInt(k_c.Top, k_f))
        End If
        If k_c.MinimumSize <> Size.Empty Then k_c.MinimumSize = ScaleSize(k_c.MinimumSize, k_f)
        k_c.Margin = ScalePad(k_c.Margin, k_f)

        Dim k_t As KBotTableLayoutPanel = TryCast(k_c, KBotTableLayoutPanel)
        If k_t IsNot Nothing Then
            ' The shadowing Padding is the AUTHORED value; Control.Padding would bypass it.
            k_t.Padding = ScalePad(k_t.Padding, k_f)
            For Each k_s As ColumnStyle In k_t.ColumnStyles
                If k_s.SizeType = SizeType.Absolute Then k_s.Width = CSng(Math.Round(k_s.Width * k_f))
            Next
            For Each k_s As RowStyle In k_t.RowStyles
                If k_s.SizeType = SizeType.Absolute Then k_s.Height = CSng(Math.Round(k_s.Height * k_f))
            Next
        ElseIf k_sc Is Nothing Then
            k_c.Padding = ScalePad(k_c.Padding, k_f)
        End If

        For Each k_inner As Control In k_c.Controls
            RestampControl(k_inner, k_f)
        Next
    End Sub

    Private Shared Function ScaleInt(k_v As Integer, k_f As Double) As Integer
        Return CInt(Math.Round(k_v * k_f))
    End Function

    Private Shared Function ScaleSize(k_s As Size, k_f As Double) As Size
        Return New Size(ScaleInt(k_s.Width, k_f), ScaleInt(k_s.Height, k_f))
    End Function

    Private Shared Function ScalePad(k_p As Padding, k_f As Double) As Padding
        Return New Padding(ScaleInt(k_p.Left, k_f), ScaleInt(k_p.Top, k_f), ScaleInt(k_p.Right, k_f), ScaleInt(k_p.Bottom, k_f))
    End Function

    ' ── What was authored ────────────────────────────────────────────────────────

    Private Sub CaptureControl(k_c As Control)
        If Not ReferenceEquals(k_c, Me) Then
            AuthoredSize(k_c) = k_c.Size
            AuthoredFont(k_c) = k_c.Font.SizeInPoints
        End If

        Dim k_t As KBotTableLayoutPanel = TryCast(k_c, KBotTableLayoutPanel)
        If k_t IsNot Nothing Then
            Dim k_rows As New List(Of Single)()
            For Each k_s As RowStyle In k_t.RowStyles
                k_rows.Add(If(k_s.SizeType = SizeType.Absolute, k_s.Height, -1.0F))
            Next
            Dim k_cols As New List(Of Single)()
            For Each k_s As ColumnStyle In k_t.ColumnStyles
                k_cols.Add(If(k_s.SizeType = SizeType.Absolute, k_s.Width, -1.0F))
            Next
            AuthoredRows(k_t) = k_rows
            AuthoredCols(k_t) = k_cols
            AuthoredPadding(k_t) = k_t.Padding
        End If

        For Each k_inner As Control In k_c.Controls
            CaptureControl(k_inner)
        Next
    End Sub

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
        Catch ex As Exception
            GlobalErrorLog.Write("DpiProbeForm.Finish", ex)
            MeasuredLines = New List(Of String)() From {"", "=== stamp " & _stamp & ": MEASUREMENT FAILED: " & ex.GetType().Name & " - " & ex.Message}
        Finally
            DialogResult = DialogResult.OK
        End Try
    End Sub

End Class
