Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' Reads a <see cref="DpiProbeForm"/> once it is on screen and writes the report lines (slice
''' 0066-04). Plain ASCII, one fact per line, every check marked OK, WARN or FAIL with the measured
''' value next to the expected one -- so the report can be read without opening the window.
'''
''' <para><b>The one rule behind every expected value.</b> A number authored at stamp S (the dpi the
''' window was saved at) must come out on a screen of dpi D as <c>authored x D / S x zoom</c>, where
''' <c>zoom</c> is <see cref="AppScaling.ZoomFor"/> (the operator's text size; 1 by default). The
''' platform does it for every Bounds; <see cref="KBotTableLayoutPanel"/> does it for its fixed rows,
''' columns and padding. The two must agree to the pixel, and the report says where they do not.</para>
'''
''' <para>Levels: <b>FAIL</b> = geometry that disagrees with the rule or a control cut by its
''' parent; <b>WARN</b> = a style grown by the fit, text taller than its box, a table that never
''' took its snapshot; <b>OK</b> = as expected.</para>
''' </summary>
Friend NotInheritable Class DpiMeasure

    Private ReadOnly _probe As DpiProbeForm
    Private ReadOnly _stamp As Integer
    Private ReadOnly _lines As New List(Of String)()
    Private _fail As Integer
    Private _warn As Integer
    Private _ok As Integer
    Private _dpi As Integer
    Private _zoom As Double

    Private Sub New(k_probe As DpiProbeForm, k_stamp As Integer)
        _probe = k_probe
        _stamp = k_stamp
    End Sub

    ''' <summary>Measures the probe now and returns the report lines of this run.</summary>
    Friend Shared Function Run(k_probe As DpiProbeForm, k_stamp As Integer) As List(Of String)
        Try
            Dim k_m As New DpiMeasure(k_probe, k_stamp)
            k_m.Execute()
            Return k_m._lines
        Catch ex As Exception
            GlobalErrorLog.Write("DpiMeasure.Run", ex)
            Throw
        End Try
    End Function

    ' ── The run ──────────────────────────────────────────────────────────────────

    Private Sub Execute()
        _dpi = _probe.DeviceDpi
        _zoom = AppScaling.ZoomFor(_probe)
        Dim k_scr As Screen = Screen.FromHandle(_probe.Handle)

        _lines.Add("")
        _lines.Add("=== RUN " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) &
                   " | stamp " & _stamp & " dpi | DeviceDpi " & _dpi & " (" & CInt(Math.Round(_dpi / 96.0 * 100)) & "%)" &
                   " | screen " & k_scr.DeviceName & " " & k_scr.Bounds.Width & "x" & k_scr.Bounds.Height & " ===")
        _lines.Add("scaling mode " & AppScaling.Mode.ToString() & " | manual " & N(AppScaling.ManualFactor) &
                   " | text " & N(AppScaling.TextScale) & " | zoom " & N(_zoom) & " (applied " & N(AppScaling.AppliedZoomOf(_probe)) & ")" &
                   " | scheme " & ThemeManager.Current.Name)
        _lines.Add("form size " & SizeText(_probe.Size) & " client " & SizeText(_probe.ClientSize) &
                   " (authored client " & SizeText(_probe.AuthoredClient) & ") | AutoScaleDimensions now " &
                   N(_probe.AutoScaleDimensions.Width) & " | rule: authored x " & _dpi & " / " & _stamp & " x zoom " & N(_zoom) & " = x" & N(_dpi / CDbl(_stamp) * _zoom))

        Walk(_probe, 0)

        Dim k_verdict As String = If(_fail > 0, "FAIL", If(_warn > 0, "WARN", "OK"))
        _lines.Add("--- stamp " & _stamp & " @ " & _dpi & " dpi: " & k_verdict & " | " & _fail & " FAIL, " & _warn & " WARN, " & _ok & " OK ---")
    End Sub

    Private Sub Walk(k_c As Control, k_depth As Integer)
        ' Only the layout is walked: the insides of a field, a combo or a grid (inner edit boxes,
        ' scroll bars) belong to that control and are not part of the form's layout. The leaves of a
        ' table are reported by the table itself, next to its rows.
        Dim k_inTable As Boolean = TypeOf k_c Is KBotTableLayoutPanel
        For Each k_child As Control In k_c.Controls
            Dim k_t As KBotTableLayoutPanel = TryCast(k_child, KBotTableLayoutPanel)
            Dim k_container As Boolean = DpiProbeForm.IsLayoutContainer(k_child)
            If k_t IsNot Nothing Then
                ReportTable(k_t)
            ElseIf TypeOf k_child Is KBotNavList Then
                ReportNav(DirectCast(k_child, KBotNavList))
            ElseIf Not (TypeOf k_child Is SplitterPanel) AndAlso Not (k_inTable AndAlso Not k_container) Then
                ReportControl(k_child)
            End If
            If k_container Then Walk(k_child, k_depth + 1)
        Next
    End Sub

    ' ── Tables ───────────────────────────────────────────────────────────────────

    Private Sub ReportTable(k_t As KBotTableLayoutPanel)
        Dim k_rows As List(Of Single) = _probe.AuthoredRows(k_t)
        Dim k_cols As List(Of Single) = _probe.AuthoredCols(k_t)
        _lines.Add("")
        _lines.Add("[TLY] " & Pth(k_t) & " size " & SizeText(k_t.Size) & " dock " & k_t.Dock.ToString() &
                   " | designDpi " & N(k_t.DesignDpi) & " | dpiScale " & N(k_t.DpiScale) & " | baseline " & k_t.HasStyleBaseline.ToString() &
                   " | autofit " & k_t.AutoFitToTheme.ToString() & " | scaleStyles " & k_t.ScaleAbsoluteStyles.ToString())

        If Not k_t.HasStyleBaseline Then
            Mark("WARN", "SNAPSHOT", Pth(k_t) & " never took its style snapshot")
        ElseIf Math.Abs(k_t.DesignDpi - _stamp) > 0.5 Then
            Mark("FAIL", "DESIGN-DPI", Pth(k_t) & " read the design dpi as " & N(k_t.DesignDpi) & ", the window was saved at " & _stamp)
        Else
            Mark("OK", "DESIGN-DPI", Pth(k_t) & " design dpi " & N(k_t.DesignDpi))
        End If

        ' Padding
        Dim k_authPad As Padding = _probe.AuthoredPadding(k_t)
        Dim k_livePad As Padding = k_t.PaddingPx
        Dim k_wantPad As String = Expect(k_authPad.Left) & "," & Expect(k_authPad.Top) & "," & Expect(k_authPad.Right) & "," & Expect(k_authPad.Bottom)
        Dim k_havePad As String = k_livePad.Left & "," & k_livePad.Top & "," & k_livePad.Right & "," & k_livePad.Bottom
        Dim k_padOff As Boolean = Math.Abs(k_livePad.Left - ExpectD(k_authPad.Left)) > 1 OrElse Math.Abs(k_livePad.Top - ExpectD(k_authPad.Top)) > 1 OrElse
                                  Math.Abs(k_livePad.Right - ExpectD(k_authPad.Right)) > 1 OrElse Math.Abs(k_livePad.Bottom - ExpectD(k_authPad.Bottom)) > 1
        Mark(If(k_padOff, "FAIL", "OK"), "PADDING", Pth(k_t) & " padding L,T,R,B authored " & k_authPad.Left & "," & k_authPad.Top & "," & k_authPad.Right & "," & k_authPad.Bottom &
                                                  " | live " & k_havePad & " | expected " & k_wantPad)

        ' Rows
        Dim k_sumLive As Single = 0
        Dim k_allAbsolute As Boolean = True
        For k_i As Integer = 0 To k_t.RowStyles.Count - 1
            Dim k_rs As RowStyle = k_t.RowStyles(k_i)
            If k_rs.SizeType <> SizeType.Absolute Then
                k_allAbsolute = False
                _lines.Add("  row " & k_i & " " & k_rs.SizeType.ToString() & " " & N(k_rs.Height))
                Continue For
            End If
            k_sumLive += k_rs.Height
            Dim k_auth As Single = k_rows(k_i)
            Dim k_wantLogical As Double = k_auth * 96.0 / _stamp
            Dim k_gotLogical As Single = k_t.DebugAuthoredRow(k_i)
            Dim k_want As Double = ExpectD(k_auth)
            Dim k_text As String = Pth(k_t) & " row " & k_i & " authored " & N(k_auth) & " | logical captured " & N(k_gotLogical) & " (expected " & N(k_wantLogical) & ") | live " & N(k_rs.Height) & " | expected " & N(k_want)
            If Math.Abs(k_gotLogical - k_wantLogical) > 0.5 Then
                Mark("FAIL", "ROW-LOGICAL", k_text)
            ElseIf k_rs.Height < k_want - 1 Then
                Mark("FAIL", "ROW-SHRUNK", k_text)
            ElseIf k_rs.Height > k_want + 1 Then
                Mark(If(k_t.AutoFitToTheme, "WARN", "FAIL"), "ROW-GROWN", k_text & " | demand: " & RowDemand(k_t, k_i))
            Else
                Mark("OK", "ROW", k_text)
            End If
        Next

        ' Columns (only the fixed ones carry a rule; the others are echoed)
        For k_i As Integer = 0 To k_t.ColumnStyles.Count - 1
            Dim k_cs As ColumnStyle = k_t.ColumnStyles(k_i)
            If k_cs.SizeType <> SizeType.Absolute Then
                _lines.Add("  col " & k_i & " " & k_cs.SizeType.ToString() & " " & N(k_cs.Width))
                Continue For
            End If
            Dim k_auth As Single = k_cols(k_i)
            Dim k_want As Double = ExpectD(k_auth)
            Dim k_text As String = Pth(k_t) & " col " & k_i & " authored " & N(k_auth) & " | live " & N(k_cs.Width) & " | expected " & N(k_want)
            If k_cs.Width < k_want - 1 Then
                Mark("FAIL", "COL-SHRUNK", k_text)
            ElseIf k_cs.Width > k_want + 1 Then
                Mark(If(k_t.AutoFitToTheme, "WARN", "FAIL"), "COL-GROWN", k_text)
            Else
                Mark("OK", "COL", k_text)
            End If
        Next

        ' The band: a table docked Top or Bottom keeps the height the designer wrote (the platform
        ' scaled it); its rows were scaled by the table. They must still fit together.
        If k_t.Dock = DockStyle.Top OrElse k_t.Dock = DockStyle.Bottom Then
            Dim k_authH As Integer = _probe.AuthoredSize(k_t).Height
            Dim k_wantH As Double = ExpectD(k_authH)
            ' Shorter than the rule is a defect; longer is the band grown to its rows (FitBand), a
            ' deliberate WARN: the designer's number was too small for what the rows ask.
            Dim k_bandText As String = Pth(k_t) & " height authored " & k_authH & " | live " & k_t.Height & " | expected " & N(k_wantH)
            If k_t.Height < k_wantH - 1 Then
                Mark("FAIL", "BAND-HEIGHT", k_bandText)
            ElseIf k_t.Height > k_wantH + 1 Then
                Mark("WARN", "BAND-GROWN", k_bandText & " -> grown by " & N(k_t.Height - k_wantH) & " px to hold its rows")
            Else
                Mark("OK", "BAND-HEIGHT", k_bandText)
            End If
            If k_allAbsolute Then
                Dim k_need As Double = k_sumLive + k_livePad.Vertical
                Dim k_pref As Integer = k_t.GetPreferredSize(Size.Empty).Height
                Dim k_text As String = Pth(k_t) & " band " & k_t.Height & " | rows+padding need " & N(k_need) & " | preferred " & k_pref
                If k_need > k_t.Height + 0.5 Then
                    Mark("FAIL", "BAND-FIT", k_text & " -> rows overflow the band by " & N(k_need - k_t.Height) & " px")
                Else
                    Mark("OK", "BAND-FIT", k_text)
                End If
            End If
        End If

        ' Children: cut by the table? text taller than its box?
        For Each k_child As Control In k_t.Controls
            Dim k_cut As Integer = Math.Max(k_child.Bottom - k_t.ClientSize.Height, 0)
            Dim k_cutX As Integer = Math.Max(k_child.Right - k_t.ClientSize.Width, 0)
            Dim k_line As String = Pth(k_child) & " (" & k_child.GetType().Name & ") cell(" & k_t.GetColumn(k_child) & "," & k_t.GetRow(k_child) & ") at " & k_child.Left & "," & k_child.Top & " size " & SizeText(k_child.Size) & " margin " & k_child.Margin.Top & "/" & k_child.Margin.Bottom
            If k_cut > 0 OrElse k_cutX > 0 Then
                Mark("FAIL", "CLIPPED", k_line & " -> cut by " & k_cutX & " px right, " & k_cut & " px bottom")
            Else
                Mark("OK", "INSIDE", k_line)
            End If
            TextFit(k_child)
        Next

        ReportFieldRows(k_t)
    End Sub

    ' The fields of one row must be as tall as each other, whatever their kind (FieldMetrics): the
    ' place gives the height. More than 1 px between the lowest and the tallest is a defect.
    Private Sub ReportFieldRows(k_t As KBotTableLayoutPanel)
        For k_row As Integer = 0 To k_t.RowStyles.Count - 1
            Dim k_min As Integer = Integer.MaxValue
            Dim k_max As Integer = 0
            Dim k_count As Integer = 0
            Dim k_sb As New StringBuilder()
            For Each k_child As Control In k_t.Controls
                If k_t.GetRow(k_child) <> k_row OrElse k_t.GetRowSpan(k_child) <> 1 OrElse Not IsField(k_child) Then Continue For
                k_count += 1
                k_min = Math.Min(k_min, k_child.Height)
                k_max = Math.Max(k_max, k_child.Height)
                If k_sb.Length > 0 Then k_sb.Append(", ")
                k_sb.Append(k_child.Name).Append(" ").Append(k_child.Height)
            Next
            If k_count < 2 Then Continue For
            Mark(If(k_max - k_min > 1, "FAIL", "OK"), "ROW-FIELDS", Pth(k_t) & " row " & k_row & " field heights: " & k_sb.ToString())
        Next
    End Sub

    Friend Shared Function IsField(k_c As Control) As Boolean
        Return TypeOf k_c Is KBotTextBox OrElse TypeOf k_c Is KBotTextField OrElse TypeOf k_c Is KBotComboBox OrElse
               TypeOf k_c Is KBotDatePicker
    End Function

    ' What each child of a row asks for, in the fit's own terms (its content plus its margins).
    Private Shared Function RowDemand(k_t As KBotTableLayoutPanel, k_row As Integer) As String
        Dim k_sb As New StringBuilder()
        For Each k_child As Control In k_t.Controls
            If k_t.GetRow(k_child) <> k_row OrElse k_t.GetRowSpan(k_child) <> 1 Then Continue For
            Dim k_d As Integer
            Try
                k_d = ThemeFormFit.ContentDemand(k_child).Height + k_child.Margin.Vertical
            Catch ex As Exception
                GlobalErrorLog.Write("DpiMeasure.RowDemand", ex)
                k_d = -1
            End Try
            If k_sb.Length > 0 Then k_sb.Append(", ")
            k_sb.Append(k_child.Name).Append(" ").Append(k_d)
        Next
        Return k_sb.ToString()
    End Function

    ' ── Navigation bars ──────────────────────────────────────────────────────────

    ' A bar docked Left keeps the width the designer wrote (the platform scaled it); its captions are
    ' drawn in a font whose width does not scale the same way. The report says, per button, how much
    ' room the caption has against what it needs, and whether the painter puts «...» on it.
    Private Sub ReportNav(k_nav As KBotNavList)
        Dim k_fits As IReadOnlyList(Of KBotNavTextFit) = k_nav.MeasureTextFit()
        Dim k_scale As Double = _dpi / 96.0 * _zoom
        _lines.Add("")
        _lines.Add("[NAV] " & Pth(k_nav) & " " & k_nav.Orientation.ToString() & " dock " & k_nav.Dock.ToString() & " size " & SizeText(k_nav.Size) &
                   " | itemWidth(logical) " & k_nav.ItemWidth & " | font " & k_nav.Font.Name & " " & N(k_nav.Font.SizeInPoints) & "pt | buttons " & k_fits.Count)

        If _probe.AuthoredSize.ContainsKey(k_nav) Then
            Dim k_auth As Size = _probe.AuthoredSize(k_nav)
            If k_nav.Dock = DockStyle.Left Then
                Dim k_want As Double = ExpectD(k_auth.Width)
                Mark(If(Math.Abs(k_nav.Width - k_want) > 1, "FAIL", "OK"), "NAV-SIZE", Pth(k_nav) & " width authored " & k_auth.Width & " | live " & k_nav.Width & " | expected " & N(k_want))
            ElseIf k_nav.Dock = DockStyle.Top Then
                Dim k_want As Double = ExpectD(k_auth.Height)
                Mark(If(Math.Abs(k_nav.Height - k_want) > 1, "WARN", "OK"), "NAV-SIZE", Pth(k_nav) & " height authored " & k_auth.Height & " | live " & k_nav.Height & " | expected " & N(k_want))
            End If
        End If

        Dim k_spare As Integer = Integer.MaxValue
        Dim k_requiredSlot As Integer = 0
        For Each k_f As KBotNavTextFit In k_fits
            Dim k_needMax As Integer = Math.Max(k_f.NeededWidth, k_f.NeededSemiboldWidth)
            k_spare = Math.Min(k_spare, k_f.AvailableWidth - k_needMax)
            k_requiredSlot = Math.Max(k_requiredSlot, k_f.Slot.Width + (k_needMax - k_f.AvailableWidth))
            Dim k_text As String = Pth(k_nav) & "." & k_f.Key & " (" & k_f.TextLength & " chars" & If(k_f.Selected, ", selected", String.Empty) & ") slot " & SizeText(k_f.Slot.Size) &
                                   " | room " & k_f.AvailableWidth & " | needs " & k_f.NeededWidth & " (semibold " & k_f.NeededSemiboldWidth & ") | " & k_f.FontName & " | AutoSize would ask " & k_f.ContentWidth
            If k_f.Truncated Then
                Mark("FAIL", "NAV-TEXT", k_text & " -> ellipsis, " & (k_f.NeededWidth - k_f.AvailableWidth) & " px missing")
            ElseIf k_f.TruncatedIfSelected Then
                Mark("WARN", "NAV-TEXT-SELECTED", k_text & " -> fits now, cut once selected (semibold) by " & (k_f.NeededSemiboldWidth - k_f.AvailableWidth) & " px")
            Else
                Mark("OK", "NAV-TEXT", k_text)
            End If
        Next
        If k_fits.Count > 0 Then
            _lines.Add("  nav " & Pth(k_nav) & ": tightest caption has " & k_spare & " px to spare | a slot wide enough for every caption = " & k_requiredSlot & " px = " & N(k_requiredSlot / k_scale) & " logical (96 dpi)")
        End If
    End Sub

    ' ── Every other control ──────────────────────────────────────────────────────

    Private Sub ReportControl(k_c As Control)
        Dim k_line As String = Pth(k_c) & " (" & k_c.GetType().Name & ") dock " & k_c.Dock.ToString() & " at " & k_c.Left & "," & k_c.Top & " size " & SizeText(k_c.Size)

        Dim k_sc As SplitContainer = TryCast(k_c, SplitContainer)
        If k_sc IsNot Nothing Then
            Dim k_want As Double = ExpectD(_probe.AuthoredSplitter)
            Mark(If(Math.Abs(k_sc.SplitterDistance - k_want) > 1, "FAIL", "OK"), "SPLITTER", k_line & " | distance authored " & _probe.AuthoredSplitter & " | live " & k_sc.SplitterDistance & " | expected " & N(k_want))
            Return
        End If

        Dim k_grid As KBotDataView = TryCast(k_c, KBotDataView)
        If k_grid IsNot Nothing Then
            _lines.Add("[GRID] " & k_line & " | RowHeight(logical) " & k_grid.RowHeight & " | dpiScale x " & N(k_grid.DpiScaleX) & " y " & N(k_grid.DpiScaleY))
            Return
        End If

        ' A control with no dock keeps the size the designer wrote: the platform must have scaled it by the rule.
        If k_c.Dock = DockStyle.None AndAlso _probe.AuthoredSize.ContainsKey(k_c) Then
            Dim k_auth As Size = _probe.AuthoredSize(k_c)
            Dim k_wantW As Double = ExpectD(k_auth.Width)
            Dim k_wantH As Double = ExpectD(k_auth.Height)
            ' A field takes the height its place gives, never under the shared floor (FieldMetrics).
            If IsField(k_c) Then k_wantH = Math.Max(k_wantH, FieldMetrics.MinimumHeight(k_c))
            Dim k_text As String = k_line & " | authored " & SizeText(k_auth) & " | expected " & N(k_wantW) & "x" & N(k_wantH)
            If Math.Abs(k_c.Width - k_wantW) > 1 OrElse Math.Abs(k_c.Height - k_wantH) > 1 Then
                Mark("FAIL", "SIZE", k_text)
            Else
                Mark("OK", "SIZE", k_text)
            End If
        Else
            _lines.Add("[CTL] " & k_line)
        End If

        If k_c.Parent IsNot Nothing Then
            Dim k_cut As Integer = Math.Max(k_c.Bottom - k_c.Parent.ClientSize.Height, 0)
            Dim k_cutX As Integer = Math.Max(k_c.Right - k_c.Parent.ClientSize.Width, 0)
            If k_cut > 0 OrElse k_cutX > 0 Then Mark("FAIL", "CLIPPED", Pth(k_c) & " cut by its parent: " & k_cutX & " px right, " & k_cut & " px bottom")
        End If
        TextFit(k_c)
    End Sub

    ' Text controls: the box must be at least as tall as its own text asks, and the font must be
    ' the authored points times the zoom.
    Private Sub TextFit(k_c As Control)
        If Not IsTextual(k_c) Then Return
        Try
            Dim k_pref As Integer = k_c.GetPreferredSize(Size.Empty).Height
            Dim k_text As String = Pth(k_c) & " height " & k_c.Height & " | text asks " & k_pref & " | font " & N(k_c.Font.SizeInPoints) & "pt"
            If k_c.Height < k_pref Then
                Mark("WARN", "TEXT-HEIGHT", k_text & " -> box is " & (k_pref - k_c.Height) & " px shorter than its text")
            Else
                Mark("OK", "TEXT-HEIGHT", k_text)
            End If
            If _probe.AuthoredFont.ContainsKey(k_c) Then
                Dim k_wantPt As Double = _probe.AuthoredFont(k_c) * _zoom
                If Math.Abs(k_c.Font.SizeInPoints - k_wantPt) > 0.1 Then
                    Mark("WARN", "FONT", Pth(k_c) & " font " & N(k_c.Font.SizeInPoints) & "pt | authored " & N(_probe.AuthoredFont(k_c)) & "pt x zoom " & N(_zoom) & " = " & N(k_wantPt))
                End If
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("DpiMeasure.TextFit", ex)
            Mark("WARN", "TEXT-HEIGHT", Pth(k_c) & " could not be measured: " & ex.GetType().Name)
        End Try
    End Sub

    Private Shared Function IsTextual(k_c As Control) As Boolean
        Return TypeOf k_c Is KBotTextBox OrElse TypeOf k_c Is KBotTextField OrElse TypeOf k_c Is KBotComboBox OrElse
               TypeOf k_c Is KBotDatePicker OrElse TypeOf k_c Is KBotButton OrElse TypeOf k_c Is KBotLabel
    End Function

    ' ── Helpers ──────────────────────────────────────────────────────────────────

    ' authored (pixels of the stamp) -> pixels on this screen, by the one rule.
    Private Function ExpectD(k_authored As Double) As Double
        Return Math.Round(k_authored * _dpi / _stamp * _zoom)
    End Function

    Private Function Expect(k_authored As Double) As String
        Return N(ExpectD(k_authored))
    End Function

    Private Sub Mark(k_level As String, k_id As String, k_text As String)
        Select Case k_level
            Case "FAIL"
                _fail += 1
            Case "WARN"
                _warn += 1
            Case Else
                _ok += 1
        End Select
        _lines.Add("  [" & k_level & "] " & k_id & " " & k_text)
    End Sub

    Private Shared Function Pth(k_c As Control) As String
        Dim k_name As String = If(String.IsNullOrEmpty(k_c.Name), k_c.GetType().Name, k_c.Name)
        If k_c.Parent IsNot Nothing AndAlso Not String.IsNullOrEmpty(k_c.Parent.Name) Then Return k_c.Parent.Name & "." & k_name
        Return k_name
    End Function

    Private Shared Function SizeText(k_s As Size) As String
        Return k_s.Width & "x" & k_s.Height
    End Function

    Private Shared Function N(k_v As Double) As String
        Return k_v.ToString("0.##", CultureInfo.InvariantCulture)
    End Function

End Class
