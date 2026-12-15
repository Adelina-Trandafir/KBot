Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' The list of <see cref="KBotSense"/> on screen (SLICE-ME23-04). It never takes the focus (<c>WS_EX_NOACTIVATE</c> + <c>MA_NOACTIVATE</c>): the editor keeps the caret and the keyboard,
''' and the keys reach the list through the component. Because it is a window of its own it is not cut by the panel that holds the editor.
''' Rows: a letter for the kind, the name, the detail dimmed on the right. More rows than fit: the wheel and the arrows scroll, a thin bar on the right shows where you are.
''' </summary>
<ToolboxItem(False)>
<DesignerCategory("Code")>
Friend NotInheritable Class KBotSenseWindow
    Inherits Form

    Private Const WS_EX_TOOLWINDOW As Integer = &H80
    Private Const WS_EX_NOACTIVATE As Integer = &H8000000
    Private Const CS_DROPSHADOW As Integer = &H20000
    Private Const WM_MOUSEACTIVATE As Integer = &H21
    Private Const MA_NOACTIVATE As Integer = 3

    ' Logical metrics (96 dpi).
    Private Const PadYLogical As Integer = 3
    Private Const RowPadLogical As Integer = 3
    Private Const KindBoxLogical As Integer = 20
    Private Const GapLogical As Integer = 10
    Private Const BarLogical As Integer = 4
    Private Const WheelRows As Integer = 3

    Private ReadOnly _editor As Control
    Private ReadOnly _items As New List(Of KBotSenseItem)()
    Private _maxRows As Integer
    Private _minWidth As Integer
    Private _maxWidth As Integer
    Private _selected As Integer
    Private _top As Integer
    Private _rowHeight As Integer
    Private _anchor As Point
    Private _anchorHeight As Integer
    Private _back As Color
    Private _fore As Color
    Private _dim As Color
    Private _border As Color
    Private _highlightBack As Color
    Private _highlightBorder As Color
    Private _tableColor As Color
    Private _columnColor As Color
    Private _keywordColor As Color
    Private _bold As Font
    Private _mouseAt As Point = New Point(-1, -1)

    ''' <summary>A row was clicked.</summary>
    Public Event ItemChosen As EventHandler

    Public Sub New(k_editor As Control, k_maxRows As Integer, k_minWidth As Integer, k_maxWidth As Integer)
        ArgumentNullException.ThrowIfNull(k_editor)
        _editor = k_editor
        _maxRows = Math.Max(3, k_maxRows)
        _minWidth = k_minWidth
        _maxWidth = Math.Max(k_minWidth, k_maxWidth)
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        ControlBox = False
        MinimizeBox = False
        MaximizeBox = False
        Text = String.Empty
        AutoScaleMode = AutoScaleMode.None
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        ResolveColors()
        Font = _editor.Font
        _bold = New Font(Font, FontStyle.Bold)
        MyBase.BackColor = _back
    End Sub

    Protected Overrides Sub Dispose(k_disposing As Boolean)
        If k_disposing AndAlso _bold IsNot Nothing Then
            _bold.Dispose()
            _bold = Nothing
        End If
        MyBase.Dispose(k_disposing)
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim k_cp As CreateParams = MyBase.CreateParams
            k_cp.ExStyle = k_cp.ExStyle Or WS_EX_TOOLWINDOW Or WS_EX_NOACTIVATE
            k_cp.ClassStyle = k_cp.ClassStyle Or CS_DROPSHADOW
            Return k_cp
        End Get
    End Property

    ' Left to Application.ThreadException, like every WndProc override in K-BOT (house rule).
    Protected Overrides Sub WndProc(ByRef k_m As Message)
        If k_m.Msg = WM_MOUSEACTIVATE Then
            k_m.Result = New IntPtr(MA_NOACTIVATE)
            Return
        End If
        MyBase.WndProc(k_m)
    End Sub

    Private Function S(k_logical As Integer) As Integer
        Return ThemeShapes.ScaleDpi(_editor, k_logical)
    End Function

    Private Sub ResolveColors()
        Dim k_pal As ThemePalette = ThemeManager.Current.Palette
        _back = k_pal.SurfaceAltColor
        _fore = k_pal.TextColor
        _dim = k_pal.TextDimColor
        _border = k_pal.BorderColor
        _highlightBack = ThemeShapes.Blend(k_pal.AccentColor, _back, 0.8)
        _highlightBorder = ThemeShapes.Blend(k_pal.AccentColor, _back, 0.35)
        _tableColor = k_pal.AccentColor
        _columnColor = k_pal.SuccessColor
        _keywordColor = k_pal.WarningColor
    End Sub

    ' ── Rows ───────────────────────────────────────────────────────────────────

    ''' <summary>The row that is chosen now, or Nothing when the list is empty.</summary>
    Friend ReadOnly Property SelectedItem As KBotSenseItem
        Get
            Return If(_selected >= 0 AndAlso _selected < _items.Count, _items(_selected), Nothing)
        End Get
    End Property

    ''' <summary>Replaces the rows; the row with the same text as <paramref name="k_keepText"/> stays chosen when it is still there, else the first one.</summary>
    Friend Sub SetItems(k_items As IReadOnlyList(Of KBotSenseItem), k_keepText As String)
        _items.Clear()
        _items.AddRange(k_items)
        _selected = 0
        If Not String.IsNullOrEmpty(k_keepText) Then
            For k_i As Integer = 0 To _items.Count - 1
                If String.Equals(_items(k_i).Text, k_keepText, StringComparison.OrdinalIgnoreCase) Then
                    _selected = k_i
                    Exit For
                End If
            Next
        End If
        _top = 0
        EnsureVisible()
        If IsHandleCreated Then
            ApplySize()
            Invalidate()
        End If
    End Sub

    ''' <summary>Moves the choice by <paramref name="k_delta"/> rows (no wrap-around).</summary>
    Friend Sub MoveSelection(k_delta As Integer)
        If _items.Count = 0 Then Return
        _selected = Math.Max(0, Math.Min(_items.Count - 1, _selected + k_delta))
        EnsureVisible()
        Invalidate()
    End Sub

    ''' <summary>How many rows are in view at most.</summary>
    Friend ReadOnly Property PageRows As Integer
        Get
            Return Math.Min(_maxRows, Math.Max(1, _items.Count))
        End Get
    End Property

    Private Sub EnsureVisible()
        Dim k_rows As Integer = PageRows
        If _selected < _top Then _top = _selected
        If _selected >= _top + k_rows Then _top = _selected - k_rows + 1
        _top = Math.Max(0, Math.Min(_top, Math.Max(0, _items.Count - k_rows)))
    End Sub

    ' ── Placement ──────────────────────────────────────────────────────────────

    ''' <summary>Shows the list under the point <paramref name="k_caret"/> (screen coordinates; <paramref name="k_lineHeight"/> = the height of the text line there), or above it when there is no room below.</summary>
    Friend Sub ShowAt(k_caret As Point, k_lineHeight As Integer, k_owner As Form)
        _anchor = k_caret
        _anchorHeight = k_lineHeight
        ' The handle must exist before sizing: the metrics are read from the DPI of the editor, not of this window.
        ApplySize()
        If Not Visible Then
            If k_owner IsNot Nothing AndAlso Not k_owner.IsDisposed Then
                Show(k_owner)
            Else
                Show()
            End If
        End If
    End Sub

    ''' <summary>Re-measures the window for the rows it has and puts it at its anchor.</summary>
    Friend Sub Reposition()
        ApplySize()
    End Sub

    Private Sub ApplySize()
        _rowHeight = Font.Height + 2 * S(RowPadLogical)
        Dim k_width As Integer = MeasureWidth()
        Dim k_height As Integer = 2 + 2 * S(PadYLogical) + PageRows * _rowHeight
        Dim k_area As Rectangle = Screen.FromPoint(_anchor).WorkingArea
        Dim k_x As Integer = _anchor.X
        If k_x + k_width > k_area.Right Then k_x = Math.Max(k_area.Left, k_area.Right - k_width)
        Dim k_y As Integer = _anchor.Y + _anchorHeight
        If k_y + k_height > k_area.Bottom Then k_y = _anchor.Y - k_height
        k_y = Math.Max(k_area.Top, Math.Min(k_y, k_area.Bottom - k_height))
        Bounds = New Rectangle(k_x, k_y, k_width, k_height)
    End Sub

    Private Function MeasureWidth() As Integer
        Dim k_name As Integer = 0
        Dim k_detail As Integer = 0
        For Each k_item As KBotSenseItem In _items
            k_name = Math.Max(k_name, TextRenderer.MeasureText(k_item.Text, Font, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding).Width)
            If k_item.Detail.Length > 0 Then
                k_detail = Math.Max(k_detail, TextRenderer.MeasureText(k_item.Detail, Font, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding).Width)
            End If
        Next
        Dim k_width As Integer = 2 + S(KindBoxLogical) + S(GapLogical) + k_name + If(k_detail > 0, S(GapLogical) * 2 + k_detail, 0) + S(GapLogical) + S(BarLogical)
        Return Math.Max(S(_minWidth), Math.Min(S(_maxWidth), k_width))
    End Function

    ' ── Painting ───────────────────────────────────────────────────────────────

    Private Function RowBounds(k_visibleIndex As Integer) As Rectangle
        Return New Rectangle(1, 1 + S(PadYLogical) + k_visibleIndex * _rowHeight, Width - 2, _rowHeight)
    End Function

    Protected Overrides Sub OnPaint(k_e As PaintEventArgs)
        Try
            Dim k_g As Graphics = k_e.Graphics
            k_g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Using k_brush As New SolidBrush(_back)
                k_g.FillRectangle(k_brush, ClientRectangle)
            End Using
            Dim k_rows As Integer = PageRows
            Dim k_flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine
            For k_v As Integer = 0 To k_rows - 1
                Dim k_index As Integer = _top + k_v
                If k_index >= _items.Count Then Exit For
                Dim k_item As KBotSenseItem = _items(k_index)
                Dim k_row As Rectangle = RowBounds(k_v)
                If k_index = _selected Then
                    Dim k_inner As Rectangle = Rectangle.Inflate(k_row, -S(2), 0)
                    Using k_brush As New SolidBrush(_highlightBack)
                        k_g.FillRectangle(k_brush, k_inner)
                    End Using
                    Using k_pen As New Pen(_highlightBorder)
                        k_g.DrawRectangle(k_pen, New Rectangle(k_inner.X, k_inner.Y, k_inner.Width - 1, k_inner.Height - 1))
                    End Using
                End If
                Dim k_kindBox As New Rectangle(k_row.X + S(4), k_row.Y, S(KindBoxLogical), k_row.Height)
                TextRenderer.DrawText(k_g, KindLetter(k_item.Kind), _bold, k_kindBox, KindColor(k_item.Kind), TextFormatFlags.NoPadding Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                Dim k_right As Integer = Width - 1 - S(GapLogical) - S(BarLogical)
                Dim k_textLeft As Integer = k_kindBox.Right + S(GapLogical) \ 2
                If k_item.Detail.Length > 0 Then
                    Dim k_detailWidth As Integer = Math.Min(TextRenderer.MeasureText(k_item.Detail, Font, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding).Width, (k_right - k_textLeft) \ 2)
                    Dim k_detailBox As New Rectangle(k_right - k_detailWidth, k_row.Y, k_detailWidth, k_row.Height)
                    TextRenderer.DrawText(k_g, k_item.Detail, Font, k_detailBox, _dim, k_flags Or TextFormatFlags.Right)
                    k_right = k_detailBox.Left - S(GapLogical)
                End If
                TextRenderer.DrawText(k_g, k_item.Text, Font, New Rectangle(k_textLeft, k_row.Y, Math.Max(0, k_right - k_textLeft), k_row.Height), _fore, k_flags)
            Next
            If _items.Count > k_rows Then PaintBar(k_g, k_rows)
            Using k_pen As New Pen(_border)
                k_g.DrawRectangle(k_pen, 0, 0, Width - 1, Height - 1)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSenseWindow.OnPaint", ex)
        End Try
    End Sub

    Private Sub PaintBar(k_g As Graphics, k_rows As Integer)
        Dim k_trackTop As Integer = 1 + S(PadYLogical)
        Dim k_trackHeight As Integer = k_rows * _rowHeight
        Dim k_thumbHeight As Integer = Math.Max(S(12), CInt(k_trackHeight * k_rows / _items.Count))
        Dim k_thumbTop As Integer = k_trackTop + CInt((k_trackHeight - k_thumbHeight) * _top / Math.Max(1, _items.Count - k_rows))
        Using k_brush As New SolidBrush(ThemeShapes.Blend(_border, _back, 0.6))
            k_g.FillRectangle(k_brush, Width - 1 - S(BarLogical) - 1, k_thumbTop, S(BarLogical), k_thumbHeight)
        End Using
    End Sub

    Private Function KindLetter(k_kind As KBotSenseKind) As String
        Select Case k_kind
            Case KBotSenseKind.Table : Return "T"
            Case KBotSenseKind.Column : Return "C"
            Case Else : Return "K"
        End Select
    End Function

    Private Function KindColor(k_kind As KBotSenseKind) As Color
        Select Case k_kind
            Case KBotSenseKind.Table : Return _tableColor
            Case KBotSenseKind.Column : Return _columnColor
            Case Else : Return _keywordColor
        End Select
    End Function

    ' ── Mouse ──────────────────────────────────────────────────────────────────

    Private Function IndexAt(k_point As Point) As Integer
        Dim k_v As Integer = (k_point.Y - 1 - S(PadYLogical)) \ Math.Max(1, _rowHeight)
        If k_point.Y < 1 + S(PadYLogical) OrElse k_v < 0 OrElse k_v >= PageRows Then Return -1
        Dim k_index As Integer = _top + k_v
        Return If(k_index < _items.Count, k_index, -1)
    End Function

    Protected Overrides Sub OnMouseMove(k_e As MouseEventArgs)
        MyBase.OnMouseMove(k_e)
        ' The first message comes when the list appears under a mouse that did not move: it must not change the choice.
        Dim k_first As Boolean = _mouseAt.X < 0
        Dim k_moved As Boolean = k_e.Location <> _mouseAt
        _mouseAt = k_e.Location
        If k_first OrElse Not k_moved Then Return
        Dim k_index As Integer = IndexAt(k_e.Location)
        If k_index >= 0 AndAlso k_index <> _selected Then
            _selected = k_index
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(k_e As MouseEventArgs)
        MyBase.OnMouseDown(k_e)
        If k_e.Button <> MouseButtons.Left Then Return
        Dim k_index As Integer = IndexAt(k_e.Location)
        If k_index < 0 Then Return
        _selected = k_index
        Invalidate()
        RaiseEvent ItemChosen(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub OnMouseWheel(k_e As MouseEventArgs)
        MyBase.OnMouseWheel(k_e)
        If _items.Count <= PageRows Then Return
        Dim k_steps As Integer = If(k_e.Delta > 0, -WheelRows, WheelRows)
        _top = Math.Max(0, Math.Min(_top + k_steps, _items.Count - PageRows))
        Invalidate()
    End Sub

End Class
