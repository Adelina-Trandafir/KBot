Option Strict On
Imports System.ComponentModel
Imports System.Linq
Imports KBot.Common

''' <summary>
''' SORTAREA și FILTRAREA <see cref="KBotDataView"/> (slice 0028-03) — adică harta dintre ce
''' ține grila și ce se vede pe ecran.
'''
''' <para><b>Două numerotări, și niciodată amestecate.</b> Un <i>index de model</i> arată în
''' <c>_rows</c>, adică în ordinea în care apelantul a adăugat rândurile. O <i>poziție de vedere</i>
''' arată în <see cref="_view"/>, adică în ordinea de pe ecran, după ce filtrarea a scos rânduri și
''' sortarea le-a rearanjat. Regula, fără excepție:</para>
'''
''' <list type="bullet">
''' <item><description><b>API-ul public vorbește în indici de MODEL</b> — <c>Item(cheie, index)</c>,
''' <c>CurrentRowIndex</c>, <c>CellClick</c>, <c>EnsureVisible</c>, <c>IsRowEnabled</c> înseamnă azi
''' exact ce însemnau înainte de filtrare. Un apelant care ține minte un index nu are ce afla
''' despre filtre.</description></item>
''' <item><description><b>Geometria lucrează în poziții de VEDERE</b> — <c>RowTop</c>,
''' <c>FirstVisibleRow</c>, virtualizarea, hit-testul. Ele nu au ce face cu rândurile ascunse.</description></item>
''' </list>
'''
''' <para><b>De ce se reconstruiește leneș.</b> <see cref="_view"/> se marchează murdar la orice
''' schimbare de model și se recalculează la prima CITIRE (<see cref="EnsureView"/>), nu pe loc.
''' Altfel o încărcare în masă între <c>BeginUpdate</c> și <c>EndUpdate</c> ar lăsa harta în urma
''' rândurilor, iar o pictare căzută la mijloc ar indexa în gol — exact felul de excepție care apare
''' o dată la o mie de încărcări și nu se reproduce niciodată.</para>
'''
''' <para><b>Ordinea: întâi filtrarea, apoi sortarea.</b> Invers ar însemna să ordonăm rânduri pe
''' care oricum le aruncăm.</para>
''' </summary>
Partial Class KBotDataView

    ' Indicii de MODEL, în ordinea de afișare. Rebuild leneș — vezi EnsureView.
    Private ReadOnly _view As New List(Of Integer)()

    ' Drumul invers: index de model -> poziție de vedere, sau -1 dacă rândul e filtrat afară.
    ' Ținut ca tablou (nu dicționar): o căutare per rând pictat, de mii de ori pe secundă.
    Private _viewOf As Integer() = Array.Empty(Of Integer)()

    Private _viewDirty As Boolean = True

    ' Slice DGV0-13: the operator's sort order, one entry per sorted column, in priority order (the first is the main key).
    ' Never holds a None direction or the same column twice.
    Private ReadOnly _sortColumns As New List(Of KBotSortColumn)()

    ' Filtrele active, pe cheie de coloană. Un filtru inactiv nu intră aici (vezi SetColumnFilter).
    Private ReadOnly _filters As New Dictionary(Of String, KBotColumnFilter)(StringComparer.Ordinal)

    Protected Friend Property ShowDataColumnMenus As Boolean
    Protected Property TextSortComparer As StringComparer

    ''' <summary>Filtrele s-au schimbat (așezate, modificate sau șterse).</summary>
    Public Event FilterChanged As EventHandler

    ''' <summary>Sortarea s-a schimbat.</summary>
    Public Event SortChanged As EventHandler

    ' ══════════════════════════════════════════════════════════════════════════
    ' HARTA — reconstrucție leneșă
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Marchează harta murdară. O cheamă orice schimbare de model (rânduri adăugate/golite,
    ''' valoare scrisă, format schimbat) — vezi <c>RecomputeDerived</c>.
    ''' </summary>
    Friend Sub InvalidateView()
        _viewDirty = True
        ' Benzile stau PESTE hartă (slice 0029): dacă ea se reface, ele nu mai au pe ce sta.
        ' Marcajul e ieftin — reconstrucția lor e la fel de leneșă (vezi EnsureBands).
        InvalidateBands()
    End Sub

    ''' <summary>
    ''' Se asigură că harta e la zi. O cheamă FIECARE cititor (pictare, geometrie, hit-test,
    ''' agregate) — e ieftină cât timp nu s-a schimbat nimic.
    ''' </summary>
    Friend Sub EnsureView()
        If Not _viewDirty Then Return
        RebuildView()
    End Sub

    ' Reconstruiește harta: întâi filtrarea, apoi sortarea. PURĂ față de restul controlului —
    ' nu invalidează, nu ridică evenimente, nu atinge selecția. Așa poate fi chemată din
    ' mijlocul unei pictări fără să pornească o recursie de invalidări.
    Private Sub RebuildView()
        Try
            _view.Clear()

            Dim hasManagedDraft As Boolean = _managedDraftRow IsNot Nothing
            Dim dataCount As Integer = _rows.Count - If(hasManagedDraft, 1, 0)
            For i As Integer = 0 To dataCount - 1
                If _rows(i).IsDraft OrElse RowPassesFilters(i) Then _view.Add(i)
            Next

            ' Nivelurile de grupare se recitesc ÎNAINTE de sortare: ele sunt primele chei de
            ' ordonare, iar o listă rămasă în urma coloanelor ar sorta după o coloană ștearsă.
            RefreshActiveLevels()

            If _activeLevels.Count > 0 OrElse _sortColumns.Count > 0 Then SortView()
            If hasManagedDraft Then _view.Add(dataCount)

            ' Drumul invers, refăcut din zero: un rând filtrat afară rămâne pe -1.
            If _viewOf.Length <> _rows.Count Then ReDim _viewOf(Math.Max(0, _rows.Count - 1))
            For i As Integer = 0 To _viewOf.Length - 1
                _viewOf(i) = -1
            Next
            For pozitie As Integer = 0 To _view.Count - 1
                _viewOf(_view(pozitie)) = pozitie
            Next

            _viewDirty = False
        Catch ex As Exception
            ' Boundary: harta e citită din pictare, deci o excepție aici ar cădea în bucla de
            ' mesaje. Logăm și lăsăm o hartă IDENTITATE — grila arată tot, adică prea mult,
            ' niciodată prea puțin: un filtru care se pierde se vede, unul care ascunde greșit nu.
            GlobalErrorLog.Write("KBotDataView.RebuildView", ex)
            FallbackIdentityView()
        End Try
    End Sub

    ' Harta identitate (fără filtrare, fără sortare) — plasa de siguranță de mai sus.
    Private Sub FallbackIdentityView()
        _view.Clear()
        If _viewOf.Length <> _rows.Count Then ReDim _viewOf(Math.Max(0, _rows.Count - 1))
        For i As Integer = 0 To _rows.Count - 1
            _view.Add(i)
            _viewOf(i) = i
        Next
        _viewDirty = False
    End Sub

    ''' <summary>
    ''' Sortarea vederii. List.Sort NU e stabilă, deci comparatorul cade la egalitate pe indexul de
    ''' model: fără asta, două rânduri cu aceeași valoare și-ar schimba locul între ele la fiecare
    ''' resortare, iar o grilă care se rearanjează singură arată ca un bug.
    '''
    ''' <para><b>Precedența, de la slice 0029.</b> Cheile de GRUPARE se compară primele, în ordinea
    ''' nivelurilor, și abia după ele coloana cerută de operator din antet. Asta e regula din
    ''' fereastra «Sorting and Grouping» a unui raport Access, și nu e o preferință de stil: un
    ''' grup înseamnă rândurile aceleiași chei, LIPITE. Dacă sortarea operatorului ar putea trece
    ''' înaintea cheii de grupare, aceleași chei s-ar împrăștia prin listă și fiecare bucată și-ar
    ''' primi propriul antet și propriul total — o grilă în care «Total ianuarie» apare de patru
    ''' ori, cu patru sume diferite. Așa, un click pe antet ordonează ÎNĂUNTRUL grupurilor și nu
    ''' poate rupe gruparea niciodată.</para>
    '''
    ''' <para>Sortarea pe o coloană care e ea însăși cheie de grupare nu ajunge aici deloc: ea
    ''' întoarce sensul nivelului — vezi <see cref="ApplySort"/>.</para>
    ''' </summary>
    Private Sub SortView()
        ' Cheile de grupare, pregătite o dată (nu o căutare de coloană per comparație).
        Dim nrNiveluri As Integer = _activeLevels.Count
        Dim cheiGrup(Math.Max(0, nrNiveluri - 1)) As String
        Dim tipuriGrup(Math.Max(0, nrNiveluri - 1)) As KBotValueType
        Dim descrescatorGrup(Math.Max(0, nrNiveluri - 1)) As Boolean
        ' Un nivel cu KeyPattern se ordonează după CHEIA TĂIATĂ, nu după valoarea brută: cheia e
        ' ce leagă rândurile într-un grup, deci ea trebuie să fie și ce le așază lipite. Se citește
        ' în tipul coloanei (o zi tăiată dintr-o ștampilă se ordonează ca dată, nu ca text) și se
        ' calculează O DATĂ pe rând vizibil, nu la fiecare comparație — n log n expresii regulate
        ' pe o grilă de jurnal ar fi exact prețul pe care sortarea nu are voie să-l plătească.
        Dim cheiTaiate As String()() = New String(Math.Max(0, nrNiveluri - 1))() {}
        ' Slice DGV0-18: a column with a SortKeySelector orders its groups by that key (classes by level, not IX before V). The groups
        ' still break on the displayed text, kept in cheiTaiate to hold equal keys with different texts apart.
        Dim cheiAlese As Object()() = New Object(Math.Max(0, nrNiveluri - 1))() {}
        For d As Integer = 0 To nrNiveluri - 1
            Dim nivel As KBotGroupLevel = _activeLevels(d)
            Dim gc As KBotDataColumn = _columnIndex(nivel.ColumnKey)
            cheiGrup(d) = gc.Key
            tipuriGrup(d) = If(nivel.DatePart <> KBotGroupDatePart.None, KBotValueType.Text, gc.ValueType)   ' a DatePart key is yyyyMMdd text
            descrescatorGrup(d) = (nivel.SortDirection = KBotSortDirection.Descending)
            If nivel.HasKeyPattern OrElse nivel.DatePart <> KBotGroupDatePart.None Then
                Dim chei(Math.Max(0, _rows.Count - 1)) As String
                For Each mi As Integer In _view
                    chei(mi) = GroupSortText(_rows(mi), nivel)
                Next
                cheiTaiate(d) = chei
            ElseIf gc.SortKeySelector IsNot Nothing Then
                Dim k_texts(Math.Max(0, _rows.Count - 1)) As String
                Dim k_keys(Math.Max(0, _rows.Count - 1)) As Object
                For Each mi As Integer In _view
                    k_texts(mi) = GroupKeyText(_rows(mi), nivel)
                    k_keys(mi) = gc.SortKeySelector(_rows(mi))
                Next
                cheiTaiate(d) = k_texts
                cheiAlese(d) = k_keys
            End If
        Next

        ' Slice DGV0-13: the operator's sort — every column of the sort order, in priority order. It may be empty (a grid that is only
        ' grouped). A column that has vanished since the sort was set is skipped.
        Dim k_sortKeyOf As New List(Of String)()
        Dim k_sortType As New List(Of KBotValueType)()
        Dim k_sortDesc As New List(Of Boolean)()
        Dim k_sortSelected As New List(Of Object())()
        For Each k_sc As KBotSortColumn In _sortColumns
            Dim k_col As KBotDataColumn = Nothing
            If Not _columnIndex.TryGetValue(k_sc.ColumnKey, k_col) Then Continue For
            k_sortKeyOf.Add(k_col.Key)
            k_sortType.Add(k_col.ValueType)
            k_sortDesc.Add(k_sc.Direction = KBotSortDirection.Descending)
            Dim k_selected As Object() = Nothing
            If k_col.SortKeySelector IsNot Nothing Then
                k_selected = New Object(_rows.Count - 1) {}
                For Each mi As Integer In _view
                    k_selected(mi) = k_col.SortKeySelector(_rows(mi))
                Next
            End If
            k_sortSelected.Add(k_selected)
        Next
        Dim k_sortCount As Integer = k_sortKeyOf.Count

        If nrNiveluri = 0 AndAlso k_sortCount = 0 Then Return

        _view.Sort(Function(a As Integer, b As Integer) As Integer
                       For d As Integer = 0 To nrNiveluri - 1
                           Dim semnGrup As Integer
                           If cheiAlese(d) IsNot Nothing Then
                               semnGrup = CompareSortValues(cheiAlese(d)(a), cheiAlese(d)(b), tipuriGrup(d), explicitKey:=True)
                               If semnGrup = 0 Then semnGrup = CompareSortValues(cheiTaiate(d)(a), cheiTaiate(d)(b), KBotValueType.Text)
                           ElseIf cheiTaiate(d) IsNot Nothing Then
                               semnGrup = CompareSortValues(cheiTaiate(d)(a), cheiTaiate(d)(b), tipuriGrup(d))
                           Else
                               semnGrup = CompareSortValues(
                                   _rows(a)(cheiGrup(d)), _rows(b)(cheiGrup(d)), tipuriGrup(d))
                           End If
                           If semnGrup <> 0 Then Return If(descrescatorGrup(d), -semnGrup, semnGrup)
                       Next

                       Dim draftOrder As Integer = _rows(a).IsDraft.CompareTo(_rows(b).IsDraft)
                       If draftOrder <> 0 Then Return draftOrder
                       For s As Integer = 0 To k_sortCount - 1
                           Dim semn As Integer = If(k_sortSelected(s) Is Nothing,
                               CompareSortValues(_rows(a)(k_sortKeyOf(s)), _rows(b)(k_sortKeyOf(s)), k_sortType(s)),
                               CompareSortValues(k_sortSelected(s)(a), k_sortSelected(s)(b), k_sortType(s), explicitKey:=True))
                           If semn <> 0 Then Return If(k_sortDesc(s), -semn, semn)
                       Next

                       Return a.CompareTo(b)
                   End Function)
    End Sub

    Private Function CompareSortValues(a As Object, b As Object, valueType As KBotValueType, Optional explicitKey As Boolean = False) As Integer
        If (explicitKey OrElse (TextSortComparer IsNot Nothing AndAlso valueType = KBotValueType.Text)) AndAlso
           Not KBotFilterEngine.IsBlank(a) AndAlso Not KBotFilterEngine.IsBlank(b) Then
            If explicitKey AndAlso Not TypeOf a Is String AndAlso a.GetType() Is b.GetType() Then
                Dim key As IComparable = TryCast(a, IComparable)
                If key IsNot Nothing Then Return key.CompareTo(b)
            End If
            If TextSortComparer IsNot Nothing AndAlso valueType = KBotValueType.Text Then
                Return TextSortComparer.Compare(a.ToString(), b.ToString())
            End If
        End If
        Return KBotFilterEngine.Compare(a, b, valueType)
    End Function

    ' Rândul trece de TOATE filtrele active? Un filtru pe o coloană dispărută între timp se sare.
    Private Function RowPassesFilters(modelIndex As Integer) As Boolean
        If _filters.Count = 0 Then Return True
        Dim row As KBotDataRow = _rows(modelIndex)

        For Each pereche In _filters
            Dim col As KBotDataColumn = Nothing
            If Not _columnIndex.TryGetValue(pereche.Key, col) Then Continue For
            Dim brut As Object = row(pereche.Key)
            If Not pereche.Value.Matches(brut, FormatValue(brut, col), col.ValueType) Then Return False
        Next

        Return True
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' TRADUCEREA celor două numerotări
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>Câte rânduri se văd (după filtrare). Nu confunda cu numărul celor de pe ecran.</summary>
    Friend Function ViewCount() As Integer
        EnsureView()
        Return _view.Count
    End Function

    ''' <summary>Indexul de MODEL al unei poziții de vedere, sau -1 dacă poziția nu există.</summary>
    Protected Friend Function ModelIndexAt(viewPosition As Integer) As Integer
        EnsureView()
        If viewPosition < 0 OrElse viewPosition >= _view.Count Then Return -1
        Return _view(viewPosition)
    End Function

    ''' <summary>Poziția de VEDERE a unui index de model, sau -1 dacă rândul e filtrat afară.</summary>
    Friend Function ViewPositionOf(modelIndex As Integer) As Integer
        EnsureView()
        If modelIndex < 0 OrElse modelIndex >= _viewOf.Length Then Return -1
        Return _viewOf(modelIndex)
    End Function

    ''' <summary>Rândul de la o poziție de vedere, sau Nothing.</summary>
    Friend Function ViewRowAt(viewPosition As Integer) As KBotDataRow
        Dim mi As Integer = ModelIndexAt(viewPosition)
        If mi < 0 Then Return Nothing
        Return _rows(mi)
    End Function

    ''' <summary>
    ''' Rândurile VIZIBILE, în ordinea de afișare. Pe ele lucrează agregatele din subsol și
    ''' măsurarea de auto-dimensionare: un total care ar aduna și rândurile ascunse de un filtru
    ''' n-ar mai fi totalul paginii pe care o citește operatorul.
    ''' </summary>
    Friend Function ViewRows() As IEnumerable(Of KBotDataRow)
        EnsureView()
        Return _view.Select(Function(mi) _rows(mi))
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' API PUBLIC — sortare
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Cheia coloanei după care se sortează (Nothing = nesortat). Slice DGV0-13: cu mai multe coloane de sortare e cea
    ''' PRINCIPALĂ (prima); lista întreagă e <see cref="SortColumns"/>.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SortColumnKey As String
        Get
            Return If(_sortColumns.Count = 0, Nothing, _sortColumns(0).ColumnKey)
        End Get
    End Property

    ''' <summary>Sensul sortării curente (al coloanei principale — vezi <see cref="SortColumnKey"/>).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SortDirection As KBotSortDirection
        Get
            Return If(_sortColumns.Count = 0, KBotSortDirection.None, _sortColumns(0).Direction)
        End Get
    End Property

    ''' <summary>
    ''' Slice DGV0-13: the whole sort order, main key first. A copy — change it with <see cref="ApplySort"/> or
    ''' <see cref="ApplySortColumns"/>. Does not hold the group levels (they sort by themselves, see <see cref="GroupLevelFor"/>).
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SortColumns As IReadOnlyList(Of KBotSortColumn)
        Get
            Return New List(Of KBotSortColumn)(_sortColumns)
        End Get
    End Property

    ' Slice DGV0-13: the direction a column has in the row sort order (None = not in it). Group levels do not count here.
    Private Function RowSortDirectionOf(k_key As String) As KBotSortDirection
        For Each k_sc As KBotSortColumn In _sortColumns
            If String.Equals(k_sc.ColumnKey, k_key, StringComparison.Ordinal) Then Return k_sc.Direction
        Next
        Return KBotSortDirection.None
    End Function

    ''' <summary>
    ''' Slice DGV0-13: the direction a column is sorted in AS THE HEADER SHOWS IT: the level's direction for a grouped column, else its place
    ''' in the sort order; None = not sorted.
    ''' </summary>
    Friend Function SortDirectionOfColumn(k_key As String) As KBotSortDirection
        If String.IsNullOrEmpty(k_key) Then Return KBotSortDirection.None
        Dim k_level As KBotGroupLevel = GroupLevelFor(k_key)
        If k_level IsNot Nothing Then Return k_level.SortDirection
        Return RowSortDirectionOf(k_key)
    End Function

    ''' <summary>
    ''' Sortează după o coloană. <see cref="KBotSortDirection.None"/> (sau o cheie vidă) readuce
    ''' ordinea de încărcare. Cheie necunoscută => <see cref="ArgumentException"/>, ca peste tot.
    '''
    ''' <para><b>Pe o grilă GRUPATĂ (slice 0029) sunt două cazuri, și amândouă păstrează
    ''' gruparea:</b></para>
    ''' <list type="number">
    ''' <item><description>coloana e o cheie de grupare => se schimbă SENSUL acelui nivel. E
    ''' singurul lucru pe care îl poate însemna «sortează după lună» într-o grilă grupată pe lună:
    ''' lunile sunt deja adunate, tot ce mai rămâne de ales e dacă merg în sus sau în jos. Sortarea
    ''' de rând se ridică atunci, ca antetul să nu arate două semne de sortare deodată;</description></item>
    ''' <item><description>orice altă coloană => se sortează ÎNĂUNTRUL fiecărui grup, sub cheile de
    ''' grupare (vezi <see cref="SortView"/>).</description></item>
    ''' </list>
    ''' </summary>
    Public Sub ApplySort(colKey As String, direction As KBotSortDirection)
        Try
            ' Slice DGV0-13: this call always leaves ONE sort column (or none): it replaces the whole sort order.
            _sortColumns.Clear()
            If direction <> KBotSortDirection.None AndAlso Not String.IsNullOrEmpty(colKey) Then
                Column(colKey)                  ' cheie necunoscută => ArgumentException
                Dim nivel As KBotGroupLevel = GroupLevelFor(colKey)
                If nivel IsNot Nothing Then
                    ' Nivelul își schimbă sensul; sortarea de rând se ridică (vezi rezumatul).
                    nivel.SortDirection = direction
                Else
                    _sortColumns.Add(New KBotSortColumn(colKey, direction))
                End If
            End If
            AfterViewStateChanged()
            RaiseEvent SortChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ApplySort", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Slice DGV0-13: sets the whole sort order — several columns, main key first (what Shift+click on headers builds). Entries with
    ''' direction None are left out; an empty list clears the sort. Unknown key or the same column twice =>
    ''' <see cref="ArgumentException"/>. Unlike <see cref="ApplySort"/> it does not touch group levels.
    ''' </summary>
    Public Sub ApplySortColumns(k_columns As IEnumerable(Of KBotSortColumn))
        Try
            Dim k_next As New List(Of KBotSortColumn)()
            If k_columns IsNot Nothing Then
                For Each k_sc As KBotSortColumn In k_columns
                    If k_sc.Direction = KBotSortDirection.None OrElse String.IsNullOrEmpty(k_sc.ColumnKey) Then Continue For
                    Column(k_sc.ColumnKey)      ' unknown key => ArgumentException
                    For Each k_have As KBotSortColumn In k_next
                        If String.Equals(k_have.ColumnKey, k_sc.ColumnKey, StringComparison.Ordinal) Then
                            Throw New ArgumentException($"Column '{k_sc.ColumnKey}' is twice in the sort order.", NameOf(k_columns))
                        End If
                    Next
                    k_next.Add(k_sc)
                Next
            End If
            _sortColumns.Clear()
            _sortColumns.AddRange(k_next)
            AfterViewStateChanged()
            RaiseEvent SortChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ApplySortColumns", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Nivelul de grupare așezat pe o coloană, sau <c>Nothing</c>. Îl citesc <see cref="ApplySort"/>
    ''' și antetul (ca să arate semnul de sortare al nivelului pe coloana lui de grupare).
    ''' </summary>
    Public Function GroupLevelFor(colKey As String) As KBotGroupLevel
        If String.IsNullOrEmpty(colKey) Then Return Nothing
        RefreshActiveLevels()
        For Each nivel In _activeLevels
            If String.Equals(nivel.ColumnKey, colKey, StringComparison.Ordinal) Then Return nivel
        Next
        Return Nothing
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' API PUBLIC — filtrare
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>Vreo coloană e filtrată?</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property IsFiltered As Boolean
        Get
            Return _filters.Count > 0
        End Get
    End Property

    ''' <summary>Câte rânduri trec de filtrele active (= câte se văd).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property FilteredRowCount As Integer
        Get
            Return ViewCount()
        End Get
    End Property

    ''' <summary>Filtrul așezat pe o coloană, sau <c>Nothing</c> dacă nu e niciunul.</summary>
    ''' <summary>
    ''' Slice AV02-05: the rows the operator sees, in the order they are shown (filters and sort applied), e.g. for an export
    ''' of «the list as on screen». A copy: changing the grid afterwards does not change it.
    ''' </summary>
    Public Function VisibleRows() As IReadOnlyList(Of KBotDataRow)
        Return ViewRows().ToList()
    End Function

    Public Function ColumnFilter(colKey As String) As KBotColumnFilter
        Dim f As KBotColumnFilter = Nothing
        If colKey IsNot Nothing AndAlso _filters.TryGetValue(colKey, f) Then Return f
        Return Nothing
    End Function

    ''' <summary>Coloana e filtrată? (Pictograma de antet o citește ca să se arate „aprinsă”.)</summary>
    Public Function HasColumnFilter(colKey As String) As Boolean
        Return ColumnFilter(colKey) IsNot Nothing
    End Function

    ''' <summary>
    ''' Așază (sau înlocuiește) filtrul unei coloane. Un filtru care nu restrânge nimic
    ''' (<see cref="KBotColumnFilter.IsActive"/> = False) ȘTERGE filtrul coloanei — altfel antetul
    ''' ar purta semnul de «filtrat» fără ca ceva să fie filtrat.
    ''' </summary>
    Public Sub SetColumnFilter(filter As KBotColumnFilter)
        Try
            If filter Is Nothing Then Throw New ArgumentNullException(NameOf(filter))
            Column(filter.ColumnKey)            ' cheie necunoscută => ArgumentException
            If filter.IsActive Then
                _filters(filter.ColumnKey) = filter
            Else
                _filters.Remove(filter.ColumnKey)
            End If
            AfterViewStateChanged()
            RaiseEvent FilterChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.SetColumnFilter", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Ridică filtrul unei coloane. O coloană nefiltrată = no-op tăcut (nu e o eroare).</summary>
    Public Sub ClearColumnFilter(colKey As String)
        Try
            If colKey Is Nothing OrElse Not _filters.Remove(colKey) Then Return
            AfterViewStateChanged()
            RaiseEvent FilterChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ClearColumnFilter", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Ridică TOATE filtrele (sortarea rămâne pe loc).</summary>
    Public Sub ClearAllFilters()
        Try
            If _filters.Count = 0 Then Return
            _filters.Clear()
            AfterViewStateChanged()
            RaiseEvent FilterChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ClearAllFilters", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Valorile DISTINCTE ale unei coloane, așa cum se afișează ele, pentru lista de bifat.
    ''' Celulele goale intră o singură dată, sub <see cref="KBotFilterEngine.CheieGol"/>.
    '''
    ''' <para>Se calculează peste rândurile care trec de filtrele CELORLALTE coloane, nu peste
    ''' toate: exact ca în Access, unde o listă deja restrânsă nu-ți mai oferă valori care oricum
    ''' n-ar aduce niciun rând. Filtrul coloanei ÎNSEȘI se ignoră — altfel, odată bifată o valoare,
    ''' celelalte ar dispărea din listă și nu s-ar mai putea răzgândi nimeni.</para>
    ''' </summary>
    Public Function DistinctDisplayValues(colKey As String) As List(Of String)
        Try
            Dim col As KBotDataColumn = Column(colKey)      ' cheie necunoscută => ArgumentException
            Dim vazute As New HashSet(Of String)(If(TextSortComparer, StringComparer.CurrentCultureIgnoreCase))
            Dim rezultat As New List(Of KeyValuePair(Of String, Object))()

            For i As Integer = 0 To _rows.Count - 1
                If _rows(i).IsDraft OrElse Not RowPassesOtherFilters(i, colKey) Then Continue For
                Dim brut As Object = _rows(i)(colKey)
                Dim text As String = If(KBotFilterEngine.IsBlank(brut),
                                        KBotFilterEngine.CheieGol,
                                        FormatValue(brut, col))
                If Not vazute.Add(text) Then Continue For
                Dim key As Object = If(TextSortComparer Is Nothing, text, brut)
                If col.SortKeySelector IsNot Nothing Then key = col.SortKeySelector(_rows(i))
                rezultat.Add(New KeyValuePair(Of String, Object)(text, key))
            Next

            ' Ordinea din listă e cea de sortare a coloanei, nu cea de întâlnire: o listă de valori
            ' în ordine aleatoare se citește la fel de greu ca o coloană nesortată.
            rezultat.Sort(Function(a, b) CompareSortValues(a.Value, b.Value, col.ValueType, col.SortKeySelector IsNot Nothing))
            Return rezultat.Select(Function(item) item.Key).ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.DistinctDisplayValues", ex)
            Throw
        End Try
    End Function

    ' Rândul trece de filtrele TUTUROR coloanelor în afară de una (vezi DistinctDisplayValues).
    Private Function RowPassesOtherFilters(modelIndex As Integer, exceptKey As String) As Boolean
        If _filters.Count = 0 Then Return True
        Dim row As KBotDataRow = _rows(modelIndex)

        For Each pereche In _filters
            If String.Equals(pereche.Key, exceptKey, StringComparison.Ordinal) Then Continue For
            Dim col As KBotDataColumn = Nothing
            If Not _columnIndex.TryGetValue(pereche.Key, col) Then Continue For
            Dim brut As Object = row(pereche.Key)
            If Not pereche.Value.Matches(brut, FormatValue(brut, col), col.ValueType) Then Return False
        Next

        Return True
    End Function

    ' ══════════════════════════════════════════════════════════════════════════
    ' DUPĂ o schimbare de sortare/filtrare
    ' ══════════════════════════════════════════════════════════════════════════

    ' Harta se reface, subsolul se re-agregă peste rândurile rămase, iar selecția se verifică:
    ' rândul curent poate să fi fost tocmai filtrat afară, și o selecție pe un rând invizibil ar
    ' muta editarea și săgețile într-un loc pe care nimeni nu-l vede.
    Private Sub AfterViewStateChanged()
        RecomputeDerived()          ' marchează harta murdară ȘI re-agregă subsolul peste ea
        DropSelectionIfHidden()
        LayoutChanged()             ' rândurile vizibile s-au schimbat => alt conținut de derulat
    End Sub

    Private Function ColumnEditChangesView(colKey As String) As Boolean
        Return ShowDataColumnMenus AndAlso (HasColumnFilter(colKey) OrElse
            RowSortDirectionOf(colKey) <> KBotSortDirection.None)
    End Function

    ' Selecția cade dacă rândul ei a fost FILTRAT AFARĂ. Editarea deschisă se abandonează întâi —
    ' un editor plutind peste un rând care tocmai a dispărut ar rămâne agățat în aer.
    '
    ' English (slice 0029): a row hidden by a COLLAPSED GROUP deliberately does NOT drop the
    ' selection, and the difference matters. A filter says the row is not part of the page any
    ' more — there is nothing to go back to. Collapsing says "not right now", and it is meant to be
    ' undone: if the selection were dropped, Ctrl+Right could never re-open what Ctrl+Left just
    ' closed, because there would be no row left to ask about. The row keeps the selection, draws
    ' nothing (it has no band), and anchors navigation on its group's header — see AnchorBandOfRow.
    Private Sub DropSelectionIfHidden()
        If _currentRowIndex < 0 Then Return
        If ViewPositionOf(_currentRowIndex) >= 0 Then Return
        If _editing Then CancelEdit()
        _currentRowIndex = -1
        RaiseEvent SelectionChanged(Me, EventArgs.Empty)
    End Sub

End Class
