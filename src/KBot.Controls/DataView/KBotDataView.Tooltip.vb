Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' ETICHETA PLUTITOARE de celulă a <see cref="KBotDataView"/> (slice 0028): fereastra care
''' arată textul ÎNTREG al unei celule al cărei conținut nu încape în lățimea coloanei.
'''
''' <para><b>Doar când chiar nu încape.</b> Grila măsoară textul deja formatat (același pe care
''' l-ar picta, prin aceeași trecere de <c>CellFormatting</c>) cu fontul lui și îl compară cu
''' lățimea utilă a celulei. O etichetă care apare peste un text care se citea și așa e zgomot —
''' și, mai rău, acoperă exact celula pe care operatorul o citea.</para>
'''
''' <para>Decizia («pentru care celulă, cu ce text, unde») se ia AICI și rămâne calculabilă fără
''' ecran — de aceea <see cref="CellTooltipTextFor"/> e o funcție pură, verificabilă headless.
''' <see cref="KBotToolTip"/> se ocupă de randare.</para>
''' </summary>
Partial Class KBotDataView

    Private ReadOnly _cellTooltipOptions As New KBotCellTooltipOptions()
    Private Shared ReadOnly TooltipBalloonPadding As New Size(8, 5)
    Private _cellTip As KBotToolTip
    Private _tipTimer As Timer
    ' Ținta pentru care s-a pornit așteptarea (-1 / Nothing = niciuna).
    Private _tipRowIndex As Integer = -1
    Private _tipColKey As String = Nothing

    ''' <summary>
    ''' Obiectul de etichetă al grilei: pornit/stins, întârziere, lățime maximă, culori, font,
    ''' rotunjire. Culorile goale și fontul nesetat înseamnă «din temă», ca peste tot în K-BOT.
    ''' Se autorizează și din grila de proprietăți (obiect imbricat, extensibil).
    ''' </summary>
    <Category("K-BOT")>
    <Description("Eticheta plutitoare pentru celulele al căror text nu încape în coloană.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property CellTooltip As KBotCellTooltipOptions
        Get
            Return _cellTooltipOptions
        End Get
    End Property

    ''' <summary>Optional tooltip text or table XML for a cell, shown even when its value fits.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CellTooltipTableProvider As Func(Of String, KBotDataRow, String)

    ''' <summary>Optional plain text displayed with the cell's overlay or balloon layout, even when the cell value fits.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CellTooltipTextProvider As Func(Of String, KBotDataRow, String)

    ' Chemată din constructor: obiectul de setări trebuie să știe cui să-i ceară închiderea
    ' etichetei când e stins din designer sau din cod.
    Private Sub WireCellTooltip()
        _cellTooltipOptions.Owner = Me
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' DECIZIA — pură, deci verificabilă fără ecran
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Textul pe care l-ar arăta eticheta pentru o celulă, sau <c>Nothing</c> dacă nu i se cuvine
    ''' niciuna (text vid, text care încape, coloană fără text propriu).
    '''
    ''' Friend: e poarta de verificare headless a regulii «doar ce nu încape» — testele n-au cum
    ''' să plimbe un mouse, dar pot întreba direct.
    ''' </summary>
    Friend Function CellTooltipTextFor(colKey As String, rowIndex As Integer) As String
        Try
            If rowIndex < 0 OrElse rowIndex >= _rows.Count Then Return Nothing
            Dim col As KBotDataColumn = Nothing
            If colKey Is Nothing OrElse Not _columnIndex.TryGetValue(colKey, col) Then Return Nothing

            ' Doar coloanele care poartă TEXT propriu. O bifă, un buton radio sau o bară de
            ' progres n-au ce tăia, iar butonul își desenează eticheta centrată, pe fața lui.
            If col.ColumnType <> KBotColumnType.Text AndAlso col.ColumnType <> KBotColumnType.Combo Then
                Return Nothing
            End If

            Dim row As KBotDataRow = _rows(rowIndex)
            Dim value As Object = row(colKey)

            ' Aceeași trecere de formatare ca la pictare, pe argumentele de INTEROGARE (nu pe
            ' cele ale unei pictări în curs): eticheta trebuie să arate exact ce s-ar fi văzut,
            ' inclusiv un text pus de handler peste valoarea brută.
            ' Fontul e cel al coloanei (altfel al grilei), ca la pictare: eticheta se aprinde
            ' pentru ce NU încape, iar «cât încape» depinde de fontul cu care se scrie.
            _probeCellArgs.Reset(col, row, rowIndex, value, FormatValue(value, col),
                                 BackColor, ForeColor, CellFontFor(col), col.TextAlign,
                                 col.Enabled AndAlso row.Enabled)
            RaiseEvent CellFormatting(Me, _probeCellArgs)

            Dim text As String = _probeCellArgs.Text
            If String.IsNullOrEmpty(text) Then Return Nothing
            If Not TextOverflowsCell(text, _probeCellArgs.Font, col) Then Return Nothing
            Return text
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.CellTooltipTextFor", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Textul depășește lățimea utilă a celulei? Lățimea utilă e cea din <c>DrawTextCell</c>
    ''' (aceleași margini), minus zona chevronului la coloanele Combo — altfel eticheta n-ar
    ''' apărea taman pentru textele ascunse SUB săgeata de derulare.
    ''' </summary>
    Private Function TextOverflowsCell(text As String, font As Font, col As KBotDataColumn) As Boolean
        ' Marginile sunt ale COLOANEI, aceleași pe care le folosește și eticheta așezată peste
        ' celulă: măsurate altfel, eticheta ar apărea pentru un text care încăpea (sau invers).
        Dim disponibil As Integer = col.WidthPx - ScaleDpi(col.CellPadding.Left) - ScaleDpi(col.CellPadding.Right)
        If col.ColumnType = KBotColumnType.Combo Then disponibil -= ScaleDpi(ComboChevronZone)
        If disponibil <= 0 Then Return True
        Dim latime As Integer = MeasureText(text, If(font, Me.Font))
        Return latime > disponibil
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' URMĂRIREA CURSORULUI
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Chemată din <c>OnMouseMove</c> cu celula de sub cursor (cheie Nothing / index -1 = nicio
    ''' celulă). Ținta nouă repornește așteptarea; aceeași țintă nu face nimic — altfel eticheta
    ''' ar clipi la fiecare pixel de mișcare peste aceeași celulă.
    ''' </summary>
    Private Sub UpdateCellTooltip(p_colKey As String, p_rowIndex As Integer)
        If Not _cellTooltipOptions.Enabled OrElse KBotDesignTime.IsDesignTime(Me) Then
            CancelCellTooltip()
            Return
        End If
        If p_rowIndex = _tipRowIndex AndAlso String.Equals(p_colKey, _tipColKey, StringComparison.Ordinal) Then Return

        CancelCellTooltip()
        If p_rowIndex < 0 OrElse p_colKey Is Nothing Then Return
        ' Grilele cu tabel opțional cer conținutul la expirarea cronometrului.
        If CellTooltipTableProvider Is Nothing AndAlso CellTooltipTextProvider Is Nothing AndAlso
            CellTooltipTextFor(p_colKey, p_rowIndex) Is Nothing Then Return

        _tipRowIndex = p_rowIndex
        _tipColKey = p_colKey
        If _tipTimer Is Nothing Then
            KBotToolTipClickBlock.Install()   ' slice 0035-03: before the first click, not at the first label
            _tipTimer = New Timer()
            AddHandler _tipTimer.Tick, AddressOf OnCellTooltipTick
        End If
        _tipTimer.Interval = _cellTooltipOptions.Delay
        _tipTimer.Stop()
        _tipTimer.Start()
    End Sub

    ' Boundary UI (tick de cronometru): loghează și ÎNGHITE.
    Private Sub OnCellTooltipTick(p_sender As Object, p_e As EventArgs)
        Try
            _tipTimer?.Stop()
            ShowCellTooltip(Cursor.Position)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnCellTooltipTick", ex)
        End Try
    End Sub

    ' Scoate fereastra la locul ei. Transitiv acoperită de boundary-ul tick-ului.
    Private Sub ShowCellTooltip(p_cursorPosition As Point)
        Dim cellRect As Rectangle = CellRectangle(_tipColKey, _tipRowIndex)
        If cellRect.IsEmpty OrElse Not cellRect.Contains(PointToClient(p_cursorPosition)) Then
            CancelCellTooltip()
            Return
        End If

        Dim customText As String = CellTooltipTableProvider?.Invoke(_tipColKey, _rows(_tipRowIndex))
        If Not String.IsNullOrEmpty(customText) Then
            PrepareCellTip(Me.Font).ShowLegacyTip(Me, KBotToolTipContent.FromLegacyText(customText), p_cursorPosition, True)
            Return
        End If

        Dim text As String = CellTooltipTextProvider?.Invoke(_tipColKey, _rows(_tipRowIndex))
        Dim tooltipFont As Font = Marit(_cellTooltipOptions.Font)
        Dim col As KBotDataColumn = _columnIndex(_tipColKey)
        If String.IsNullOrEmpty(text) Then
            text = CellTooltipTextFor(_tipColKey, _tipRowIndex)
            tooltipFont = If(tooltipFont, _probeCellArgs.Font)
        Else
            tooltipFont = If(tooltipFont, CellFontFor(col))
        End If
        If text Is Nothing Then
            CancelCellTooltip()
            Return
        End If

        tooltipFont = If(tooltipFont, Me.Font)

        Dim bounds As Rectangle
        Dim textRect As Rectangle
        If _cellTooltipOptions.OverlayCell Then
            MeasureOverlayTooltip(text, tooltipFont, col, cellRect, bounds, textRect)
        Else
            MeasureBalloonTooltip(text, tooltipFont, cellRect, bounds, textRect)
        End If

        PrepareCellTip(tooltipFont).ShowCellTip(Me, text, bounds, textRect)
    End Sub

    Private Function PrepareCellTip(p_font As Font) As KBotToolTip
        If _cellTip Is Nothing Then _cellTip = New KBotToolTip() With {.AutoPopDelay = 0}
        _cellTip.Style.BackColor = TooltipBackColor()
        _cellTip.Style.ForeColor = TooltipForeColor()
        _cellTip.Style.BorderColor = TooltipBorderColor()
        _cellTip.Style.CornerRadius = _cellTooltipOptions.CornerRadius
        _cellTip.Style.Font = p_font
        _cellTip.Style.MaxWidth = _cellTooltipOptions.MaxWidth
        Return _cellTip
    End Function

    Protected Overrides Sub OnVisibleChanged(p_e As EventArgs)
        MyBase.OnVisibleChanged(p_e)
        If Not Visible Then CancelCellTooltip()
    End Sub

    ''' <summary>
    ''' Geometria etichetei care stă PESTE celulă: același colț stânga-sus, aceleași margini
    ''' interioare ca ale celulei, întinsă spre dreapta până la marginea zonei utile a grilei.
    ''' Ce nu încape nici pe banda aceea se rupe pe rânduri și COBOARĂ — mereu de la colțul de sus
    ''' al celulei, niciodată de sub ea.
    '''
    ''' <para>Ideea e ca operatorul să citească textul acolo unde se aștepta să-l găsească:
    ''' eticheta nu pare o fereastră pusă alături, ci celula lățită cât ar fi trebuit să fie de la
    ''' început. De aceea marginile și alinierea sunt ale CELULEI, nu ale unui balon.</para>
    ''' </summary>
    Private Sub MeasureOverlayTooltip(p_text As String, p_font As Font, p_col As KBotDataColumn,
                                      p_cellRect As Rectangle,
                                      ByRef p_bounds As Rectangle, ByRef p_textRect As Rectangle)
        Dim padS As Integer = ScaleDpi(p_col.CellPadding.Left)
        Dim padD As Integer = ScaleDpi(p_col.CellPadding.Right)
        ' Margine de respirație pe verticală DOAR când eticheta crește peste înălțimea rândului:
        ' cât timp e de un rând, ea trebuie să fie exact celula, deci nu se umflă cu nimic.
        Dim padY As Integer = ScaleDpi(3)

        ' Colțul stânga-sus e al celulei; o coloană derulată pe jumătate sub banda înghețată nu
        ' are voie să împingă eticheta în afara grilei.
        Dim stanga As Integer = Math.Max(0, p_cellRect.Left)
        ' Banda de care dispune: până la marginea din dreapta a zonei utile (fără bara verticală).
        ' MaxWidth nu se aplică aici — peste celulă, marginea grilei ESTE limita.
        Dim latimeMax As Integer = Math.Max(p_cellRect.Width, ViewportWidth() - stanga)
        Dim latTextMax As Integer = Math.Max(ScaleDpi(20), latimeMax - padS - padD)

        Dim masura As Size
        Dim latime As Integer
        Dim inaltime As Integer
        Dim latSimpla As Integer = MeasureText(p_text, p_font)
        If latSimpla <= latTextMax Then
            ' Încape pe un rând în banda rămasă: eticheta e chiar celula, lățită cât trebuie.
            masura = New Size(latSimpla, TextRenderer.MeasureText(p_text, p_font).Height)
            latime = Math.Min(latimeMax, Math.Max(p_cellRect.Width, latSimpla + padS + padD))
            inaltime = p_cellRect.Height
        Else
            ' Nu încape nici așa: se ia toată banda și textul coboară pe rânduri noi.
            masura = TextRenderer.MeasureText(p_text, p_font,
                                              New Size(latTextMax, Integer.MaxValue),
                                              TextFormatFlags.WordBreak)
            latime = latimeMax
            inaltime = Math.Max(p_cellRect.Height, masura.Height + 2 * padY)
        End If

        ' Textul, centrat pe verticală în ce a ieșit: un rând cade fix peste rândul celulei, iar
        ' unul rupt pornește de sus, ca dintr-o celulă mai înaltă.
        Dim sus As Integer = Math.Max(0, (inaltime - masura.Height) \ 2)
        p_textRect = New Rectangle(padS, sus, Math.Max(0, latime - padS - padD), masura.Height)

        Dim ancora As Point = PointToScreen(New Point(stanga, p_cellRect.Top))
        Dim zona As Rectangle = Screen.FromControl(Me).WorkingArea
        Dim x As Integer = Math.Max(zona.Left, Math.Min(ancora.X, zona.Right - latime))
        ' Singura abatere de la «exact peste celulă»: un text crescut care ar ieși sub marginea
        ' ecranului se urcă atât cât să rămână citibil — o etichetă pe jumătate afară nu ajută.
        Dim y As Integer = Math.Max(zona.Top, Math.Min(ancora.Y, zona.Bottom - inaltime))
        p_bounds = New Rectangle(x, y, latime, inaltime)
    End Sub

    ''' <summary>
    ''' Geometria BALONULUI clasic (<see cref="KBotCellTooltipOptions.OverlayCell"/> stins): sub
    ''' celulă, aliniat la stânga ei, lat cel mult cât <c>MaxWidth</c>; dacă n-are loc dedesubt,
    ''' deasupra.
    ''' </summary>
    Private Sub MeasureBalloonTooltip(p_text As String, p_font As Font, p_cellRect As Rectangle,
                                      ByRef p_bounds As Rectangle, ByRef p_textRect As Rectangle)
        Dim maxTextW As Integer = Math.Max(40, _cellTooltipOptions.MaxWidth - 2 * TooltipBalloonPadding.Width)
        Dim masura As Size = TextRenderer.MeasureText(p_text, p_font,
                                                      New Size(maxTextW, Integer.MaxValue),
                                                      TextFormatFlags.WordBreak)
        Dim latime As Integer = masura.Width + 2 * TooltipBalloonPadding.Width
        Dim inaltime As Integer = masura.Height + 2 * TooltipBalloonPadding.Height
        p_textRect = New Rectangle(TooltipBalloonPadding.Width, TooltipBalloonPadding.Height, masura.Width, masura.Height)

        Dim ancora As Point = PointToScreen(New Point(p_cellRect.Left, p_cellRect.Bottom + 1))
        Dim zona As Rectangle = Screen.FromControl(Me).WorkingArea
        Dim x As Integer = Math.Max(zona.Left, Math.Min(ancora.X, zona.Right - latime))
        Dim y As Integer = ancora.Y
        If y + inaltime > zona.Bottom Then
            y = PointToScreen(New Point(p_cellRect.Left, p_cellRect.Top)).Y - inaltime - 1
        End If
        y = Math.Max(zona.Top, Math.Min(y, zona.Bottom - inaltime))
        p_bounds = New Rectangle(x, y, latime, inaltime)
    End Sub

    ''' <summary>
    ''' Închide eticheta și uită ținta. Friend: o cheamă și <c>KBotCellTooltipOptions.Enabled</c>
    ''' când e stinsă, ca eticheta deja ieșită să nu rămână agățată pe ecran.
    ''' </summary>
    Friend Sub CancelCellTooltip()
        Try
            _tipTimer?.Stop()
            _tipRowIndex = -1
            _tipColKey = Nothing
            _cellTip?.HideNow()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.CancelCellTooltip", ex)
        End Try
    End Sub

    ' Eliberarea ferestrei + cronometrului (chemată din Dispose).
    Private Sub DisposeCellTooltip()
        If _tipTimer IsNot Nothing Then
            RemoveHandler _tipTimer.Tick, AddressOf OnCellTooltipTick
            _tipTimer.Dispose()
            _tipTimer = Nothing
        End If
        _cellTip?.Dispose()
        _cellTip = Nothing
    End Sub

    ' ── Culorile etichetei: din setări dacă operatorul le-a pus, altfel din temă ──

    Private Function TooltipBackColor() As Color
        If _cellTooltipOptions.BackColor <> Color.Empty Then Return _cellTooltipOptions.BackColor
        Return _cHeaderBack
    End Function

    Private Function TooltipForeColor() As Color
        If _cellTooltipOptions.ForeColor <> Color.Empty Then Return _cellTooltipOptions.ForeColor
        Return _cCellText
    End Function

    Private Function TooltipBorderColor() As Color
        If _cellTooltipOptions.BorderColor <> Color.Empty Then Return _cellTooltipOptions.BorderColor
        Return _cHeaderSep
    End Function

    ''' <summary>
    ''' Dreptunghiul (client) al unei celule, sau gol dacă nu e pe ecran. Ține cont de banda
    ''' înghețată și de derularea orizontală, exact ca pictarea.
    ''' </summary>
    Friend Function CellRectangle(colKey As String, rowIndex As Integer) As Rectangle
        If rowIndex < 0 OrElse rowIndex >= _rows.Count Then Return Rectangle.Empty
        ' Index de MODEL (așa vine din input); un rând filtrat afară n-are dreptunghi.
        Dim y As Integer = RowTopForModel(rowIndex)
        If y = Integer.MinValue Then Return Rectangle.Empty

        For Each cl In _frozenLayout
            If String.Equals(cl.Column.Key, colKey, StringComparison.Ordinal) Then
                Return New Rectangle(cl.X, y, cl.Column.WidthPx, _rowHeight)
            End If
        Next

        Dim hOffset As Integer = HScrollOffset()
        For Each cl In _scrollLayout
            If String.Equals(cl.Column.Key, colKey, StringComparison.Ordinal) Then
                Return New Rectangle(_frozenBandWidth + cl.X - hOffset, y, cl.Column.WidthPx, _rowHeight)
            End If
        Next

        Return Rectangle.Empty
    End Function

End Class
