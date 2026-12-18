Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' PICTOGRAMA DE FILTRARE din antetul <see cref="KBotDataView"/> (slice 0028-03) — butonul care
''' desfășoară meniul de sortare și filtrare al coloanei, ca săgeata din foaia de date Access.
'''
''' <para><b>MĂRIMEA se pune pe GRILĂ</b> (<see cref="KBotDataView.FilterIconSize"/>, px logici,
''' implicit 16×16): filtrul e o funcție a grilei, aceeași pe toate coloanele, deci se hotărăște
''' o dată pentru tot antetul. O coloană poate să o bată cu
''' <see cref="KBotDataColumn.ColumnFilterIconSize"/>, care cât timp nu e scris întoarce chiar
''' valoarea grilei.</para>
'''
''' <para><b>Restul se hotărăște PE COLOANĂ, în designer.</b> Steagul și înfățișarea butonului stau pe
''' <see cref="KBotDataColumn"/> (<c>ShowColumnFilter</c>, <c>ColumnFilterIcon</c>,
''' <c>ColumnFilterHoverColor</c>), lângă celelalte pictograme de
''' antet ale coloanei; aici rămâne doar ce ține de GRILĂ — așezarea, hit-testul, pictarea și
''' deschiderea meniului. Pe coloanele <see cref="KBotColumnType.Button"/> și
''' <see cref="KBotColumnType.ProgressBar"/> filtrarea nu se poate aprinde deloc (vezi
''' <see cref="KBotDataColumn.ShowColumnFilter"/>).</para>
'''
''' <para><b>Stă mereu în același loc</b> (capătul din dreapta al celulei de antet), iar
''' <see cref="KBotDataColumn.HeaderRightIcon"/> se mută la stânga lui. Vezi
''' <c>ComputeHeaderCellLayout</c>: nici unul, nici celălalt nu se sacrifică la îngustare, fiindcă
''' amândouă se apasă.</para>
'''
''' <para><b>The image says the state (slice DGV0-03).</b> Plain funnel while the column is not
''' filtered (or its own <c>ColumnFilterIcon</c>); a filtered column shows the applied, advanced
''' (condition) or sort-and-filter image: see <c>FilterImageFor</c>.</para>
''' </summary>
Partial Class KBotDataView

    ' Coloana al cărei buton de filtru e sub cursor (pe CHEIE, ca la pictogramele de antet:
    ' o coloană poate fi înlocuită în colecție între două mișcări de mouse).
    Private _hotFilterKey As String = Nothing

    ' Slice DGV0-02: coloana al cărei ANTET e sub cursor (nu doar pictograma) și coloana al cărei
    ' meniu de filtrare e deschis acum — amândouă pe CHEIE. Servesc doar când pâlnia se arată la hover.
    Private _hotHeaderCellKey As String = Nothing
    Private _openFilterMenuKey As String = Nothing

    ' Slice DGV0-03: hover-only is the rule for every grid, so it is the default.
    Private _filterIconVisibility As KBotFilterIconVisibility = KBotFilterIconVisibility.OnHoverOrFiltered

    ''' <summary>
    ''' Slice DGV0-02 / DGV0-03: when the header funnel is drawn. <c>OnHoverOrFiltered</c> (default):
    ''' on the column whose header is under the mouse (or whose filter menu is open) and on every
    ''' filtered or grouped column. <c>OnHover</c>: only under the mouse / open menu.
    ''' <c>Always</c>: on every column. Slice DGV0-08: while the funnel is hidden the title is laid on
    ''' the whole cell and makes room when it shows (see <c>KBotDataView.HeaderReveal</c>). Do not set it
    ''' per grid.
    ''' </summary>
    <Category("K-BOT: Filtrare")>
    <Description("Când se arată pictograma de filtrare din antet: Always = mereu; OnHover = doar sub cursor; OnHoverOrFiltered = sub cursor și pe coloanele care au un filtru pus.")>
    <DefaultValue(KBotFilterIconVisibility.OnHoverOrFiltered)>
    Public Property FilterIconVisibility As KBotFilterIconVisibility
        Get
            Return _filterIconVisibility
        End Get
        Set(value As KBotFilterIconVisibility)
            If Not [Enum].IsDefined(GetType(KBotFilterIconVisibility), value) Then
                Throw New ArgumentException("Unknown FilterIconVisibility: " & value.ToString(), NameOf(value))
            End If
            If _filterIconVisibility = value Then Return
            _filterIconVisibility = value
            Invalidate()
        End Set
    End Property

    ''' <summary>
    ''' Pâlnia acestei coloane se desenează acum? Locul ei e rezervat oricum; aici se hotărăște doar
    ''' pictarea. Hit-testul nu depinde de asta: pâlnia ascunsă stă în celula de antet, iar pentru a
    ''' ajunge cu mouse-ul pe ea cursorul trece întâi peste antet, care o arată.
    ''' </summary>
    Private Function IsFilterIconShown(col As KBotDataColumn) As Boolean
        If _filterIconVisibility = KBotFilterIconVisibility.Always Then Return True
        ' Slice DGV0-03: a guided tour is pointing at the funnel, with no mouse on the header.
        If _helpShowsFilterIcons Then Return True
        If col Is Nothing Then Return False
        If _hotHeaderCellKey IsNot Nothing AndAlso
           String.Equals(_hotHeaderCellKey, col.Key, StringComparison.Ordinal) Then Return True
        If _openFilterMenuKey IsNot Nothing AndAlso
           String.Equals(_openFilterMenuKey, col.Key, StringComparison.Ordinal) Then Return True
        Return _filterIconVisibility = KBotFilterIconVisibility.OnHoverOrFiltered AndAlso
               (HasColumnFilter(col.Key) OrElse IsColumnGrouped(col))
    End Function

    ' Slice DGV0-02: coloana e nivel de grupare activ? (Nivelurile fără coloană nu contează.)
    Private Function IsColumnGrouped(col As KBotDataColumn) As Boolean
        Return col IsNot Nothing AndAlso GroupLevelFor(col.Key) IsNot Nothing
    End Function

    ''' <summary>
    ''' Slice DGV0-02: ține minte coloana al cărei antet e sub cursor (Nothing = niciuna) și
    ''' repictează doar dacă pâlnia chiar depinde de ea. Chemată din OnMouseMove (boundary UI,
    ''' care are propriul Try).
    ''' </summary>
    Friend Sub UpdateHeaderCellHover(pt As Point)
        Dim col As KBotDataColumn = Nothing
        ' Slice DGV0-12: a group cell is not the header of any column, so it shows no funnel.
        If _showHeader AndAlso pt.Y >= 0 AndAlso pt.Y < HeaderBandHeight() AndAlso Not IsOnHeaderGroupCell(pt) Then col = ColumnAtX(pt.X)
        SetHotHeaderCell(If(col Is Nothing, Nothing, col.Key))
        ' Slice DGV0-21: the corner above the selector band is a header cell too.
        SetHotSelectorCorner(_showRowSelectors AndAlso pt.X >= 0 AndAlso pt.X < RowSelectorWidth() AndAlso
                             pt.Y >= 0 AndAlso pt.Y < HeaderBandHeight())
    End Sub

    ''' <summary>Cursorul a plecat din control: nicio coloană nu mai e survolată.</summary>
    Friend Sub ClearHeaderCellHover()
        SetHotHeaderCell(Nothing)
        SetHotSelectorCorner(False)
    End Sub

    Private Sub SetHotHeaderCell(k_key As String)
        If String.Equals(k_key, _hotHeaderCellKey, StringComparison.Ordinal) Then Return
        _hotHeaderCellKey = k_key
        ' Slice DGV0-13: the header cell under the mouse also gets a hover colour (it sorts on click), so this always repaints the band.
        Invalidate(New Rectangle(0, 0, Width, HeaderBandHeight()))
    End Sub

    ''' <summary>
    ''' Meniul de filtrare al unei coloane e pe cale să se deschidă. Gazda poate să-l oprească
    ''' (<c>Cancel</c>) — de pildă o vedere care își filtrează singură datele pe server.
    ''' </summary>
    Public Event ColumnFilterOpening As EventHandler(Of KBotColumnFilterOpeningEventArgs)

    ' Mărimea pictogramei de filtrare pentru TOATĂ grila, în px LOGICI (96 dpi) — vezi mai jos.
    Private _filterIconSize As Size = KBotDataColumn.DefaultFilterIconSize

    ''' <summary>
    ''' Mărimea (px la 96 dpi) a butonului de filtrare din antet, pentru TOATE coloanele. Implicit
    ''' 16×16.
    '''
    ''' <para><b>De ce pe grilă.</b> Filtrul e o funcție a grilei, aceeași pe fiecare coloană — un
    ''' antet cu zece pâlnii de mărimi diferite n-ar spune nimic în plus, doar ar arăta neîngrijit.
    ''' Se pune o dată aici și se vede peste tot. O coloană care chiar are nevoie de altceva își
    ''' scrie propriul <see cref="KBotDataColumn.ColumnFilterIconSize"/>, care bate valoarea asta
    ''' — aceeași înțelegere ca peste tot în K-BOT: nesetat = «de la gazdă», setat de operator
    ''' câștigă.</para>
    '''
    ''' <para><b>Valoarea rămâne LOGICĂ.</b> Ce se scrie aici e ce se serializează în designer;
    ''' scalarea la DPI (și la mărimea cerută de operator) se face la folosire, prin
    ''' <see cref="KBotDataColumn.ColumnFilterIconSizePx"/>. Vezi regula din
    ''' <c>KBotDataView.Dpi.vb</c>.</para>
    ''' </summary>
    <Category("K-BOT: Filtrare")>
    <Description("Mărimea (px @96dpi) a butonului de filtrare din antet, pentru toate coloanele. O coloană cu ColumnFilterIconSize propriu bate valoarea asta.")>
    Public Property FilterIconSize As Size
        Get
            Return _filterIconSize
        End Get
        Set(value As Size)
            Dim nou As New Size(Math.Max(1, value.Width), Math.Max(1, value.Height))
            If _filterIconSize = nou Then Return
            _filterIconSize = nou
            ' Pictogramele schimbă podeaua de lățime a fiecărei coloane filtrabile, deci se
            ' re-măsoară tot — la fel ca la o schimbare de pictogramă pe coloană.
            OnColumnIconsChanged()
        End Set
    End Property

    ' Size nu poate purta <DefaultValue> (atributul cere o constantă) — fără perechea
    ' ShouldSerialize/Reset, designerul ar scrie 16×16 în fiecare formular gazdă.
    Private Function ShouldSerializeFilterIconSize() As Boolean
        Return _filterIconSize <> KBotDataColumn.DefaultFilterIconSize
    End Function

    Private Sub ResetFilterIconSize()
        FilterIconSize = KBotDataColumn.DefaultFilterIconSize
    End Sub

    ''' <summary>Vreo coloană poartă butonul de filtrare? (Hit-testul se oprește din asta.)</summary>
    Friend Function AnyColumnFilterShown() As Boolean
        For Each col In _columns
            If col.FilterEnabled Then Return True
        Next
        Return False
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' GEOMETRIE
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Mărimea butonului de filtrare pe o anumită coloană — goală dacă acea coloană nu-l poartă
    ''' (steagul stins, tip interzis, sau coloană lipsă).
    ''' </summary>
    Friend Function FilterIconSizeFor(col As KBotDataColumn) As Size
        If col Is Nothing OrElse Not col.FilterEnabled Then Return Size.Empty
        Return col.ColumnFilterIconSizePx
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' PICTARE (acoperită tranzitiv de Try-ul din OnPaint)
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Desenează pictograma de filtrare a unei coloane. Fundalul de hover merge dedesubt, ca la
    ''' pictograma din dreapta: e un buton, deci trebuie să se vadă că răspunde.
    ''' </summary>
    Private Sub DrawColumnFilterIcon(g As Graphics, col As KBotDataColumn, iconRect As Rectangle)
        If iconRect.IsEmpty Then Return
        ' Slice DGV0-02: pâlnia ascunsă nu se desenează (nici placa de hover); locul rămâne rezervat.
        ' Slice DGV0-08: it fades in and out; k_reveal is its opacity.
        Dim k_reveal As Single = FilterReveal(col)
        If k_reveal <= 0.0F Then Return

        If IsFilterIconHot(col) Then
            Dim k_hover As Color = FilterIconHoverResolved(col)
            Using b As New SolidBrush(Color.FromArgb(CInt(k_hover.A * k_reveal), k_hover))
                Using path As GraphicsPath = RoundedRect(Rectangle.Inflate(iconRect, 3, 3), ScaleDpi(3))
                    g.FillPath(b, path)
                End Using
            End Using
        End If

        ' Slice DGV0-02: o coloană GRUPATĂ (și nefiltrată) arată alt semn în același loc — filtrul câștigă,
        ' deci o coloană și filtrată, și grupată rămâne cu pâlnia.
        If Not HasColumnFilter(col.Key) AndAlso IsColumnGrouped(col) Then
            DrawGroupGlyph(g, iconRect, k_reveal)
            Return
        End If

        DrawFilterImage(g, FilterImageFor(col), iconRect, k_reveal)
    End Sub

    ' Slice DGV0-03: the header images, loaded once (every read of My.Resources makes a new bitmap).
    Private Shared ReadOnly FunnelImage As Image = My.Resources.Resources.filter_funnel
    Private Shared ReadOnly AppliedImage As Image = My.Resources.Resources.filter_applied
    Private Shared ReadOnly AdvancedImage As Image = My.Resources.Resources.filter_advanced
    Private Shared ReadOnly SortedImage As Image = My.Resources.Resources.filter_sorted

    ''' <summary>
    ''' Slice DGV0-03: the image of a column's filter button, by state. Filtered columns always show a
    ''' state image, over the column's own <c>ColumnFilterIcon</c>: sorted too = sort and filter;
    ''' else a condition = advanced; else picked values = applied. Not filtered = the column's own
    ''' image, else the plain funnel.
    ''' </summary>
    Private Function FilterImageFor(col As KBotDataColumn) As Image
        Dim k_filter As KBotColumnFilter = ColumnFilter(col.Key)
        If k_filter Is Nothing Then Return If(col.ColumnFilterIcon, FunnelImage)
        If RowSortDirectionOf(col.Key) <> KBotSortDirection.None Then Return SortedImage
        If k_filter.Condition <> KBotFilterOperator.None Then Return AdvancedImage
        Return AppliedImage
    End Function

    ' The source images are 32px and the button is smaller, so they are scaled down smoothly.
    Private Shared Sub DrawFilterImage(g As Graphics, k_image As Image, r As Rectangle, k_opacity As Single)
        Dim k_old As InterpolationMode = g.InterpolationMode
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        Try
            If k_opacity >= 1.0F Then
                g.DrawImage(k_image, r)
            Else
                Using k_attrs As New Imaging.ImageAttributes()
                    Dim k_matrix As New Imaging.ColorMatrix()
                    k_matrix.Matrix33 = k_opacity
                    k_attrs.SetColorMatrix(k_matrix)
                    g.DrawImage(k_image, r, 0, 0, k_image.Width, k_image.Height, GraphicsUnit.Pixel, k_attrs)
                End Using
            End If
        Finally
            g.InterpolationMode = k_old
        End Try
    End Sub

    ''' <summary>
    ''' Slice DGV0-02: semnul «coloană grupată» — un antet de grup (bara lungă) cu rândurile lui trase la
    ''' dreapta dedesubt, în accent. Desenat, ca să nu ceară nicio imagine.
    ''' </summary>
    Private Sub DrawGroupGlyph(g As Graphics, r As Rectangle, k_opacity As Single)
        Dim latura As Integer = Math.Max(8, Math.Min(r.Width, r.Height))
        Dim x As Single = r.Left + (r.Width - latura) / 2.0F
        Dim y As Single = r.Top + (r.Height - latura) / 2.0F
        Dim gros As Single = Math.Max(2.0F, latura * 0.16F)

        Dim bare As RectangleF() = {
            New RectangleF(x + latura * 0.08F, y + latura * 0.14F, latura * 0.84F, gros),
            New RectangleF(x + latura * 0.32F, y + latura * 0.42F, latura * 0.6F, gros),
            New RectangleF(x + latura * 0.32F, y + latura * 0.7F, latura * 0.6F, gros)}

        Dim vechiu As SmoothingMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Try
            Using b As New SolidBrush(Color.FromArgb(CInt(_cHeaderBaseline.A * k_opacity), _cHeaderBaseline))
                For Each bara As RectangleF In bare
                    g.FillRectangle(b, bara)
                Next
            End Using
        Finally
            g.SmoothingMode = vechiu
        End Try
    End Sub

    ' Coloana e cea survolată? Comparație pe cheie (vezi _hotFilterKey).
    Private Function IsFilterIconHot(col As KBotDataColumn) As Boolean
        If _hotFilterKey Is Nothing OrElse col Is Nothing Then Return False
        Return String.Equals(_hotFilterKey, col.Key, StringComparison.Ordinal)
    End Function

    ''' <summary>
    ''' Culoarea de hover a butonului de filtrare: cea fixată pe coloană, altfel o spălare din
    ''' culoarea de text a antetului — adică din TEMĂ, ca peste tot.
    ''' </summary>
    Friend Function FilterIconHoverResolved(col As KBotDataColumn) As Color
        If col IsNot Nothing AndAlso col.ColumnFilterHoverColor <> Color.Empty Then
            Return col.ColumnFilterHoverColor
        End If
        Return Color.FromArgb(40, HeaderForeResolved())
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' HIT-TEST + HOVER (chemate din partiala .Input)
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Coloana a cărei pictogramă de filtrare e sub punct (Nothing = niciuna), plus dreptunghiul
    ''' ei. Banda înghețată se caută prima, fiindcă ea se pictează PESTE cea derulată.
    ''' </summary>
    Friend Function FilterIconTarget(pt As Point, ByRef iconRect As Rectangle) As KBotDataColumn
        iconRect = Rectangle.Empty
        If Not AnyColumnFilterShown() Then Return Nothing
        ' Înălțimea EFECTIVĂ a benzii (poate fi mai mare decât HeaderHeight când o coloană are
        ' titlul pe mai multe linii) — altfel pâlnia s-ar apăsa doar în treimea de sus.
        Dim bandH As Integer = HeaderBandHeight()
        If bandH <= 0 Then Return Nothing
        If pt.Y < 0 OrElse pt.Y >= bandH Then Return Nothing

        For Each cl In _frozenLayout
            Dim r As Rectangle = HeaderLayoutFor(cl.Column, HeaderCellRect(cl.Column, cl.X, bandH)).FilterIcon
            If Not r.IsEmpty AndAlso r.Contains(pt) Then
                iconRect = r
                Return cl.Column
            End If
        Next

        ' Sub banda înghețată nu se mai caută: acolo coloanele derulate sunt acoperite.
        If pt.X < _frozenBandWidth OrElse pt.X >= ViewportWidth() Then Return Nothing

        Dim hOffset As Integer = HScrollOffset()
        For Each cl In _scrollLayout
            Dim r As Rectangle = HeaderLayoutFor(cl.Column,
                HeaderCellRect(cl.Column, _frozenBandWidth + cl.X - hOffset, bandH)).FilterIcon
            If Not r.IsEmpty AndAlso r.Contains(pt) Then
                iconRect = r
                Return cl.Column
            End If
        Next

        Return Nothing
    End Function

    ''' <summary>
    ''' Actualizează hover-ul pictogramei de filtrare. True dacă punctul e chiar peste una —
    ''' atunci apelantul pune cursorul de mână și nu mai caută nimic altceva acolo.
    ''' </summary>
    Friend Function UpdateFilterIconHover(pt As Point) As Boolean
        Dim r As Rectangle = Rectangle.Empty
        Dim col As KBotDataColumn = FilterIconTarget(pt, r)
        Dim cheie As String = If(col Is Nothing, Nothing, col.Key)
        If Not String.Equals(cheie, _hotFilterKey, StringComparison.Ordinal) Then
            _hotFilterKey = cheie
            Invalidate()
        End If
        Return col IsNot Nothing
    End Function

    ''' <summary>Stinge hover-ul pictogramei de filtrare (cursorul a plecat din control).</summary>
    Friend Sub ClearFilterIconHover()
        If _hotFilterKey Is Nothing Then Return
        _hotFilterKey = Nothing
        Invalidate()
    End Sub

    ''' <summary>
    ''' Deschide meniul de filtrare al unei coloane, ca și cum s-ar fi apăsat pictograma ei.
    ''' Public: o gazdă poate lega aceeași comandă de un buton propriu sau de o tastă.
    ''' </summary>
    Public Sub ShowColumnFilterMenu(colKey As String)
        Try
            Dim col As KBotDataColumn = Column(colKey)      ' cheie necunoscută => ArgumentException
            RecalcColumnLayout()
            Dim r As Rectangle = DebugFilterIconRect(colKey)
            ' Fără pictogramă pe ecran (coloana e ascunsă, derulată afară sau exclusă), meniul se
            ' deschide sub colțul din stânga-sus al antetului: tot trebuie să se vadă undeva.
            If r.IsEmpty Then r = New Rectangle(0, 0, 1, Math.Max(1, HeaderBandHeight()))
            OpenColumnFilterMenu(col, r)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ShowColumnFilterMenu", ex)
            Throw
        End Try
    End Sub

    ' Construiește și arată meniul. Boundary UI (vine dintr-un click): loghează + înghite — o
    ' fereastră care nu s-a putut deschide nu are voie să dărâme grila de sub ea.
    Private Sub OpenColumnFilterMenu(col As KBotDataColumn, iconRect As Rectangle)
        Try
            Dim args As New KBotColumnFilterOpeningEventArgs(col.Key, iconRect)
            RaiseEvent ColumnFilterOpening(Me, args)
            If args.Cancel Then Return

            ' Slice DGV0-15: sorting left the menu (a click on the header sorts). A column that can neither
            ' be filtered nor grouped would open an empty window: nothing opens.
            If Not col.AllowFiltering AndAlso Not (EnableGrouping AndAlso col.AllowGrouping) Then Return

            ' Grila se predă meniului ca să-și poată citi starea de GRUPARE (nivelul coloanei și
            ' ierarhia). Meniul nu scrie nimic prin ea — hotărârile vin înapoi pe evenimentele de
            ' mai jos, ca filtrul și sortarea.
            Dim meniu As New KBotFilterPopup(col.Key,
                                             If(col.HeaderText, col.Key),
                                             col.ValueType,
                                             DistinctDisplayValues(col.Key),
                                             ColumnFilter(col.Key),
                                             SortDirectionFor(col.Key),
                                             Me,
                                             KBotColumnFormat.DateOperandFormat(col.Format, col.FormatString))

            AddHandler meniu.FilterAccepted,
                Sub(s As Object, e As KBotFilterAcceptedEventArgs) SetColumnFilter(e.Filter)
            AddHandler meniu.GroupingRequested,
                Sub(s As Object, e As KBotGroupingRequestedEventArgs) SetColumnGroupLevel(e.ColumnKey, e.Level)

            ' Arătat NEMODAL, deci WinForms îl eliberează singur la închidere — vezi CustomPopup:
            ' un «Using» aici l-ar distruge înainte să-l vadă cineva.
            ' Slice DGV0-02: cât timp meniul e deschis, cursorul e în el, nu pe antet — pâlnia coloanei
            ' lui rămâne totuși desenată (altfel ar dispărea exact sub meniul care o poartă).
            _openFilterMenuKey = col.Key
            AddHandler meniu.FormClosed,
                Sub(s As Object, e As FormClosedEventArgs)
                    _openFilterMenuKey = Nothing
                    Invalidate()
                End Sub
            Invalidate()

            ' Slice DGV0-15: the menu hangs from the column (left edge, width, directly under the
            ' header). A column that is not on screen has no rectangle: the icon placement stays.
            meniu.ShowBelow(Me, iconRect, ColumnHeaderBand(col.Key))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OpenColumnFilterMenu", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice DGV0-15: paints, into <paramref name="k_rect"/>, the header cell of ONE column as if it had grown to that
    ''' rectangle: the same band fill (colour / gradient of the scheme, or the one pinned on the grid), the same baseline,
    ''' and the column's caption EXACTLY where the grid writes it -- the cell is the column's own width (the rectangle's left
    ''' edge is the column's left edge), laid out with the grid's own functions (icon room, centring, the slide beside the
    ''' funnel while the menu is open), in the column's own font, colour and alignment. What lies to the right of the cell
    ''' (the menu is never narrower than the column, but can be wider) is the plain band fill: nothing of any other column
    ''' is drawn. Called by the filter menu's header strip from its own Paint, so a scheme switch repaints it.
    ''' </summary>
    Friend Sub PaintMenuHeader(k_g As Graphics, k_rect As Rectangle, k_colKey As String)
        Dim k_col As KBotDataColumn = Column(k_colKey)       ' unknown key => ArgumentException
        FillBand(k_g, k_rect, _bHeaderBack, _cHeaderGradientEnd)

        Dim k_cell As New Rectangle(k_rect.Left, k_rect.Top, Math.Min(Math.Max(1, k_col.WidthPx), k_rect.Width), k_rect.Height)
        Dim k_room As Rectangle = HeaderLayoutFor(k_col, k_cell).Text
        Dim k_title As Rectangle = HeaderTitleRect(k_col, k_cell, k_room)
        If k_title.Width > 0 Then
            TextRenderer.DrawText(k_g, k_col.HeaderText, HeaderFontFor(k_col), HeaderTextRect(k_col, k_title),
                                  HeaderForeResolved(), HeaderTextFlags(k_col))
        End If

        If _pHeaderBaseline IsNot Nothing Then
            k_g.DrawLine(_pHeaderSep, k_rect.Left, k_rect.Bottom - 1, k_rect.Right - 1, k_rect.Bottom - 1)
            k_g.DrawLine(_pHeaderBaseline, k_rect.Left, k_rect.Bottom - 1, k_rect.Right - 1, k_rect.Bottom - 1)
        End If
    End Sub

    ' The WHOLE header band over one column, in client coordinates (both rows when the header has
    ' two, slice DGV0-12): the strip the filter menu hangs from. Empty = the column is not drawn.
    Private Function ColumnHeaderBand(k_colKey As String) As Rectangle
        RecalcColumnLayout()
        Dim k_bandH As Integer = HeaderBandHeight()
        ' The control's border is drawn LAST, over the top row of the header: what the eye sees as the header
        ' starts below it, so the menu that replaces the header starts there too (1 px at 100 %, more when scaled).
        Dim k_inset As Integer = Math.Min(BorderDevicePx(), Math.Max(0, k_bandH - 1))
        For Each k_cl In _frozenLayout
            If String.Equals(k_cl.Column.Key, k_colKey, StringComparison.Ordinal) Then
                Return New Rectangle(k_cl.X, k_inset, k_cl.Column.WidthPx, k_bandH - k_inset)
            End If
        Next
        Dim k_hOffset As Integer = HScrollOffset()
        For Each k_cl In _scrollLayout
            If String.Equals(k_cl.Column.Key, k_colKey, StringComparison.Ordinal) Then
                Return New Rectangle(_frozenBandWidth + k_cl.X - k_hOffset, k_inset, k_cl.Column.WidthPx, k_bandH - k_inset)
            End If
        Next
        Return Rectangle.Empty
    End Function

    ' Sensul de sortare al unei coloane ANUME: None dacă sortarea stă pe altă coloană — meniul
    ' arată bifa numai pe coloana lui, nu pe cea sortată din altă parte.
    Private Function SortDirectionFor(colKey As String) As KBotSortDirection
        Return RowSortDirectionOf(colKey)     ' slice DGV0-13: the column's place in the whole sort order
    End Function

    ''' <summary>
    ''' Dreptunghiul pictogramei de filtrare a unei coloane, în coordonate client (gol = nu se
    ''' vede). Friend: poarta de verificare headless a testelor — hit-testul nu se poate proba cu
    ''' mouse-ul.
    ''' </summary>
    Friend Function DebugFilterIconRect(colKey As String) As Rectangle
        RecalcColumnLayout()
        Dim bandH As Integer = HeaderBandHeight()
        For Each cl In _frozenLayout
            If String.Equals(cl.Column.Key, colKey, StringComparison.Ordinal) Then
                Return HeaderLayoutFor(cl.Column, HeaderCellRect(cl.Column, cl.X, bandH)).FilterIcon
            End If
        Next
        Dim hOffset As Integer = HScrollOffset()
        For Each cl In _scrollLayout
            If String.Equals(cl.Column.Key, colKey, StringComparison.Ordinal) Then
                Return HeaderLayoutFor(cl.Column,
                    HeaderCellRect(cl.Column, _frozenBandWidth + cl.X - hOffset, bandH)).FilterIcon
            End If
        Next
        Return Rectangle.Empty
    End Function

    ''' <summary>
    ''' Apăsare peste pictograma de filtrare. True dacă a fost consumată — atunci grila nu mai
    ''' pornește o redimensionare și nu mai mută selecția.
    ''' </summary>
    Friend Function HandleFilterIconMouseDown(pt As Point) As Boolean
        Dim r As Rectangle = Rectangle.Empty
        Dim col As KBotDataColumn = FilterIconTarget(pt, r)
        If col Is Nothing Then Return False
        ' În designer pictograma se VEDE, dar nu deschide nimic: un meniu deschis peste suprafața
        ' de design ar fura click-urile de la unealta de proiectare.
        If Not KBotDesignTime.IsDesignTime(Me) Then OpenColumnFilterMenu(col, r)
        Return True
    End Function

End Class

''' <summary>
''' Argumentele lui <c>KBotDataView.ColumnFilterOpening</c> (slice 0028-03): cheia coloanei,
''' dreptunghiul pictogramei apăsate (ca gazda să-și poată așeza propriul meniu sub ea) și
''' portița de anulare.
''' </summary>
Public Class KBotColumnFilterOpeningEventArgs
    Inherits CancelEventArgs

    Public Sub New(columnKey As String, iconRectangle As Rectangle)
        Me.ColumnKey = columnKey
        Me.IconRectangle = iconRectangle
    End Sub

    ''' <summary>Cheia coloanei al cărei meniu de filtrare se deschide.</summary>
    Public ReadOnly Property ColumnKey As String

    ''' <summary>Dreptunghiul pictogramei apăsate, în coordonate CLIENT ale grilei.</summary>
    Public ReadOnly Property IconRectangle As Rectangle

End Class
