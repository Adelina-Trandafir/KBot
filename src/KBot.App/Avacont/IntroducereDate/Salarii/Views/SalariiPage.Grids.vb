Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV03-04: what the two grids show (the ANG rows; the VA / PC / PN rows of the chosen article), the totals and the keys of the page.
Partial Public Class SalariiPage

    Private Const FelVa As String = "VA"
    Private Const FelPc As String = "PC"
    Private Const FelPn As String = "PN"
    Private Const ColStare As String = "stare"
    Private Const ColSuma As String = "suma"

    Private Shared ReadOnly _romanian As New CultureInfo("ro-RO")

    Private _articol As SalariiArticol
    Private _fel As String = FelVa
    ' The articles whose totals no longer match their amounts (rounded when «2 zecimale» changed); the next calculation brings them back.
    Private ReadOnly _totaluriVechi As New HashSet(Of Integer)()

    Private Sub ClearGrids()
        _articol = Nothing
        _totaluriVechi.Clear()
        _filling = True
        Try
            gridAng.ClearRows()
            gridLinii.ClearRows()
        Finally
            _filling = False
        End Try
        gridLinii.FooterCaption = String.Empty
        lblArticol.Text = String.Empty
        lblTotaluri.Text = String.Empty
    End Sub

    Private Sub FillArticles()
        ClearGrids()
        If _stat Is Nothing Then Return
        SetDecimals()
        _filling = True
        gridAng.BeginUpdate()
        Try
            For Each k_article As SalariiArticol In _stat.Articole
                If k_article.Randuri.Count = 0 Then Continue For
                Dim k_ang As SalariiRand = k_article.Randuri(0)
                Dim k_row As KBotDataRow = gridAng.AddRow()
                k_row.Tag = k_article
                k_row("clsf") = ShortCode(k_article)
                FillRow(k_row, k_ang)
            Next
        Finally
            gridAng.EndUpdate()
            _filling = False
        End Try
        If gridAng.Rows.Count > 0 Then
            gridAng.CurrentRowIndex = 0
            SelectArticle(TryCast(gridAng.Rows(0).Tag, SalariiArticol))
        End If
    End Sub

    Private Shared Sub FillRow(k_row As KBotDataRow, k_data As SalariiRand)
        k_row("explicatie") = k_data.Explicatie
        k_row("contd") = k_data.ContDebit
        k_row("partd") = k_data.PartDebit
        k_row("contc") = k_data.ContCredit
        k_row("partc") = k_data.PartCredit
        k_row(ColSuma) = Boxed(k_data.Suma)
    End Sub

    Private Shared Function Boxed(k_value As Decimal?) As Object
        If k_value.HasValue Then Return k_value.Value
        Return Nothing
    End Function

    ' The article part of the classification, NN.NN.NN (Access «Art»).
    Private Shared Function ShortCode(k_article As SalariiArticol) As String
        Dim k_code As String = k_article.Clasificatie
        Return If(k_code.Length > 8, k_code.Substring(k_code.Length - 8), k_code)
    End Function

    Private Sub SetDecimals()
        Dim k_decimals As Integer = If(_stat Is Nothing, 0, _stat.Antet.Zecimale)
        gridAng.Column(ColSuma).DecimalPlaces = k_decimals
        gridLinii.Column(ColSuma).DecimalPlaces = k_decimals
    End Sub

    ' A new article opens on PC when its paragraph group is 03 (10.03.xx), else on VA (Access tmpSalarii.Form_Current).
    Private Sub SelectArticle(k_article As SalariiArticol)
        If k_article Is Nothing Then Return
        Dim k_changed As Boolean = Not ReferenceEquals(k_article, _articol)
        _articol = k_article
        lblArticol.Text = $"{ShortCode(k_article)} - {k_article.Explicatie}"
        If k_changed Then
            Dim k_code As String = ShortCode(k_article)
            ShowFel(If(k_code.Length >= 5 AndAlso String.Equals(k_code.Substring(3, 2), "03", StringComparison.Ordinal), FelPc, FelVa))
        End If
        ShowTotals()
    End Sub

    Private Sub ShowFel(k_fel As String)
        _fel = k_fel
        navFel.SelectedKey = k_fel   ' raises SelectionChanged, which ignores the kind already shown (_fel)
        _filling = True
        gridLinii.BeginUpdate()
        Try
            gridLinii.ClearRows()
            If _articol IsNot Nothing Then
                For Each k_data As SalariiRand In _articol.Randuri.Where(Function(k_r) String.Equals(k_r.Fel, k_fel, StringComparison.Ordinal))
                    Dim k_row As KBotDataRow = gridLinii.AddRow()
                    k_row.Tag = k_data
                    FillRow(k_row, k_data)
                Next
            End If
        Finally
            gridLinii.EndUpdate()
            _filling = False
        End Try
        ShowFooter()
        ShowBar(navDocFel, k_fel)
        LoadDocuments(k_fel)
    End Sub

    ' The amounts of the model on both grids (after a calculation).
    Private Sub ShowAmounts()
        _filling = True
        gridAng.BeginUpdate()
        gridLinii.BeginUpdate()
        Try
            For Each k_row As KBotDataRow In gridAng.Rows
                Dim k_article As SalariiArticol = TryCast(k_row.Tag, SalariiArticol)
                If k_article IsNot Nothing Then k_row(ColSuma) = Boxed(k_article.Randuri(0).Suma)
            Next
            For Each k_row As KBotDataRow In gridLinii.Rows
                Dim k_data As SalariiRand = TryCast(k_row.Tag, SalariiRand)
                If k_data IsNot Nothing Then k_row(ColSuma) = Boxed(k_data.Suma)
            Next
        Finally
            gridLinii.EndUpdate()
            gridAng.EndUpdate()
            _filling = False
        End Try
        gridAng.Invalidate()
        gridLinii.Invalidate()
        ShowFooter()
        ShowTotals()
    End Sub

    Private Function Amount(k_value As Decimal) As String
        Dim k_decimals As Integer = If(_stat Is Nothing, 0, _stat.Antet.Zecimale)
        Return k_value.ToString("N" & k_decimals.ToString(CultureInfo.InvariantCulture), _romanian)
    End Function

    ' The footer of the lower grid: a column total, as on the ANG grid. On a pay roll, as Access: VA without the medical leave rows, PC all of them,
    ' PN its one amount (every PN row carries it, so the first one is shown, not their sum). Operations are all added up.
    Private Sub ShowFooter()
        If Not InOperations AndAlso _articol Is Nothing Then
            gridLinii.FooterCaption = String.Empty
            Return
        End If
        Dim k_kind As String = If(InOperations, _opLower, _fel)
        gridLinii.Column(ColSuma).Aggregate = If(Not InOperations AndAlso String.Equals(k_kind, FelPn, StringComparison.Ordinal),
                                                 KBotAggregate.First, KBotAggregate.Sum)
        Select Case k_kind
            Case FelVa
                gridLinii.FooterCaption = "Total Rețineri"
            Case FelPc
                gridLinii.FooterCaption = "Total Plată Card"
            Case Else
                gridLinii.FooterCaption = If(InOperations, "Total Numerar", "Suma Numerar")
        End Select
    End Sub

    ' The rows the footer of the lower grid counts: every one but the VA rows of medical leave. Called by the grid.
    Private Shared Function CountsInTotal(k_row As KBotDataRow) As Boolean
        Dim k_data As SalariiRand = TryCast(k_row.Tag, SalariiRand)
        Return k_data Is Nothing OrElse Not (k_data.Cm AndAlso String.Equals(k_data.Fel, FelVa, StringComparison.Ordinal))
    End Function

    ' Under the lower grid: the ANG of the article, its payments (from the server) and whether they are equal.
    Private Sub ShowTotals()
        If _articol Is Nothing OrElse _articol.Randuri.Count = 0 OrElse _totaluriVechi.Contains(_articol.Ids) Then
            lblTotaluri.Text = String.Empty
            Return
        End If
        Dim k_ang As Decimal? = _articol.Randuri(0).Suma
        Dim k_totals As SalariiTotaluri = _articol.Totaluri
        Dim k_state As String = If(Not k_ang.HasValue, String.Empty, If(k_totals.Diferit, "  ·  DIFERITE", "  ·  egale"))
        lblTotaluri.Text = $"ANG {If(k_ang.HasValue, Amount(k_ang.Value), "-")}  ·  Plăți articol {Amount(k_totals.Plati)}{k_state}"
        Dim k_palette As ThemePalette = ThemeManager.Current.Palette
        lblTotaluri.ForeColor = If(k_ang.HasValue AndAlso k_totals.Diferit, k_palette.WarningColor, k_palette.TextDimColor)
    End Sub

    ' ── Rows ────────────────────────────────────────────────────────────────────

    Private Function RowOf(k_grid As KBotDataView, k_index As Integer) As (Articol As SalariiArticol, Rand As SalariiRand)
        If k_index < 0 OrElse k_index >= k_grid.Rows.Count Then Return (Nothing, Nothing)
        Dim k_tag As Object = k_grid.Rows(k_index).Tag
        If ReferenceEquals(k_grid, gridAng) Then
            Dim k_article As SalariiArticol = TryCast(k_tag, SalariiArticol)
            Return (k_article, k_article?.Randuri.FirstOrDefault())
        End If
        Return (_articol, TryCast(k_tag, SalariiRand))
    End Function

    ' UI boundary (event handler): the state icon, and no writing on a row that cannot take an amount.
    Private Sub Grid_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridAng.CellFormatting, gridLinii.CellFormatting
        Try
            Dim k_found = RowOf(DirectCast(sender, KBotDataView), e.RowIndex)
            If k_found.Rand Is Nothing Then Return
            Dim k_blocked As Boolean = k_found.Rand.Eroare.Length > 0 OrElse (k_found.Articol IsNot Nothing AndAlso k_found.Articol.Eroare.Length > 0)
            If String.Equals(e.ColumnKey, ColStare, StringComparison.Ordinal) Then
                If k_blocked Then
                    e.CellImage = StateIcon("error")
                ElseIf k_found.Rand.Operatii > 0 Then
                    e.CellImage = StateIcon(BookedState(k_found.Rand.Suma.GetValueOrDefault(), k_found.Rand.Inregistrat.GetValueOrDefault()))
                End If
            ElseIf String.Equals(e.ColumnKey, ColSuma, StringComparison.Ordinal) AndAlso k_blocked Then
                e.ReadOnlyCell = True
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Grid_CellFormatting", ex)
        End Try
    End Sub

    ' How much of the amount of a row with operations is booked (operator, 30.11.2026): green = all of it, orange = only a part, red = more than
    ' the pay roll says (or the other sign).
    Private Shared Function BookedState(k_sum As Decimal, k_booked As Decimal) As String
        If k_booked = k_sum Then Return "green"
        If Math.Abs(k_booked) < Math.Abs(k_sum) AndAlso (k_booked = 0D OrElse Math.Sign(k_booked) = Math.Sign(k_sum)) Then Return "orange"
        Return "red"
    End Function

    ' The state icons at 16 x 16 (at the screen's scale): the grid draws an image at its own size. Made once for each scale.
    Private ReadOnly _stateIcons As New Dictionary(Of String, Image)(StringComparer.Ordinal)
    Private _stateIconSide As Integer

    Private Function StateIcon(k_name As String) As Image
        Dim k_side As Integer = CInt(Math.Round(16 * DeviceDpi / 96.0))
        If k_side <> _stateIconSide Then
            For Each k_old As Image In _stateIcons.Values
                k_old.Dispose()
            Next
            _stateIcons.Clear()
            _stateIconSide = k_side
        End If
        Dim k_icon As Image = Nothing
        If _stateIcons.TryGetValue(k_name, k_icon) Then Return k_icon
        Dim k_source As Bitmap
        Select Case k_name
            Case "error" : k_source = My.Resources.Resources.invoice_error
            Case "green" : k_source = My.Resources.Resources.FX_GREEN_16
            Case "orange" : k_source = My.Resources.Resources.FX_ORANGE_16
            Case "red" : k_source = My.Resources.Resources.FX_RED_16
            Case Else
                Throw New ArgumentException($"Unknown row state '{k_name}'.", NameOf(k_name))
        End Select
        Using k_source
            k_icon = New Bitmap(k_source, New Size(k_side, k_side))
        End Using
        _stateIcons(k_name) = k_icon
        Return k_icon
    End Function

    ' What a cell says under the mouse: the name of the account or of the partner. Nothing = the grid's own tooltip of a cut text.
    ' UI boundary (called by the grid).
    Private Function TooltipOf(k_grid As KBotDataView, k_column As String, k_row As KBotDataRow) As String
        Try
            Dim k_line As SalariiLinieDocument = TryCast(k_row.Tag, SalariiLinieDocument)
            If k_line IsNot Nothing Then Return LineTooltip(k_column, k_line)
            Dim k_data As SalariiRand
            If ReferenceEquals(k_grid, gridAng) Then
                k_data = TryCast(k_row.Tag, SalariiArticol)?.Randuri.FirstOrDefault()
            Else
                k_data = TryCast(k_row.Tag, SalariiRand)
            End If
            If k_data Is Nothing Then Return Nothing
            Select Case k_column
                Case "contd" : Return k_data.ContDebitDenumire
                Case "contc" : Return k_data.ContCreditDenumire
                Case "partd" : Return k_data.PartDebitDenumire
                Case "partc" : Return k_data.PartCreditDenumire
                Case Else
                    Return Nothing
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.TooltipOf", ex)
            Return Nothing
        End Try
    End Function

    ' The same for an operation, or a row left to book (also in the box of a new document).
    Friend Shared Function LineTooltip(k_column As String, k_line As SalariiLinieDocument) As String
        Select Case k_column
            Case "contd" : Return k_line.ContDebitDenumire
            Case "contc" : Return k_line.ContCreditDenumire
            Case "partd" : Return k_line.PartDebitDenumire
            Case "partc" : Return k_line.PartCreditDenumire
            Case Else
                Return Nothing
        End Select
    End Function

    ' The status line says why a row is blocked and what is booked on it.
    Private Sub DescribeRow(k_article As SalariiArticol, k_data As SalariiRand)
        If k_data Is Nothing Then Return
        If k_article IsNot Nothing AndAlso k_article.Eroare.Length > 0 Then
            SetStatus(k_article.Eroare)
        ElseIf k_data.Eroare.Length > 0 Then
            SetStatus(k_data.Eroare)
        ElseIf k_data.Operatii > 0 Then
            SetStatus($"Operații contabile pe rând: {k_data.Operatii}, înregistrat: {Amount(k_data.Inregistrat.GetValueOrDefault())}.")
        Else
            SetStatus(BaseStatus())
        End If
    End Sub

    ' UI boundary (event handler).
    Private Sub GridAng_SelectionChanged(sender As Object, e As EventArgs) Handles gridAng.SelectionChanged
        Try
            If _filling OrElse _stat Is Nothing Then Return
            Dim k_found = RowOf(gridAng, gridAng.CurrentRowIndex)
            If k_found.Articol Is Nothing Then Return
            SelectArticle(k_found.Articol)
            DescribeRow(k_found.Articol, k_found.Rand)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.GridAng_SelectionChanged", ex)
        End Try
    End Sub

    ' UI boundary (event handler).
    Private Sub GridLinii_SelectionChanged(sender As Object, e As EventArgs) Handles gridLinii.SelectionChanged
        Try
            If _filling OrElse _stat Is Nothing Then Return
            Dim k_found = RowOf(gridLinii, gridLinii.CurrentRowIndex)
            DescribeRow(k_found.Articol, k_found.Rand)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.GridLinii_SelectionChanged", ex)
        End Try
    End Sub

    ' ── The list of kinds and the keys ──────────────────────────────────────────

    ' UI boundary (the list of kinds: «Retineri» VA, «Plata Card» PC, «Numerar» PN; the item keys are the kinds).
    Private Sub NavFel_SelectionChanged(k_key As String) Handles navFel.SelectionChanged
        Try
            If InOperations Then
                If Not _filling AndAlso Not _busy AndAlso Not String.IsNullOrEmpty(k_key) Then ActivateKind(k_key)
                Return
            End If
            If _stat Is Nothing OrElse _busy OrElse String.Equals(k_key, _fel, StringComparison.Ordinal) Then Return
            gridLinii.CommitPendingEdit()
            ShowFel(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavFel_SelectionChanged", ex)
        End Try
    End Sub

    ' R = VA, V = PC, N = PN, Tab = from one grid to the other (the keys of the Access form). UI boundary.
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Try
            If _stat IsNot Nothing AndAlso Not _busy AndAlso (gridAng.ContainsFocus OrElse gridLinii.ContainsFocus) Then
                Select Case keyData
                    Case Keys.R, Keys.V, Keys.N
                        Dim k_fel As String = If(keyData = Keys.R, FelVa, If(keyData = Keys.V, FelPc, FelPn))
                        ' As Access: a kind the article does not have is not opened.
                        If _articol IsNot Nothing AndAlso _articol.Randuri.Any(Function(k_r) String.Equals(k_r.Fel, k_fel, StringComparison.Ordinal)) Then
                            gridAng.CommitPendingEdit()
                            gridLinii.CommitPendingEdit()
                            ShowFel(k_fel)
                            FocusAmount(gridLinii)
                        End If
                        Return True
                    Case Keys.Tab
                        Dim k_from As KBotDataView = If(gridAng.ContainsFocus, gridAng, gridLinii)
                        k_from.CommitPendingEdit()
                        FocusAmount(If(ReferenceEquals(k_from, gridAng), gridLinii, gridAng))
                        Return True
                End Select
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ProcessCmdKey", ex)
        End Try
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub FocusAmount(k_grid As KBotDataView)
        If Not k_grid.Enabled Then Return
        k_grid.Focus()
        If k_grid.Rows.Count = 0 Then Return
        If k_grid.CurrentRowIndex < 0 Then k_grid.CurrentRowIndex = 0
        k_grid.CurrentColumnKey = ColSuma
    End Sub

End Class
