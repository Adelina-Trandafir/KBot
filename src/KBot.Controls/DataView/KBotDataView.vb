Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' Grilă owner-drawn, NELEGATĂ de date, virtualizată — imită un formular continuu Access.
''' Widget-ul de listă partajat pentru vederile K-BOT (Sumar întâi, apoi Istoric, Recepții…).
''' Pictăm doar rândurile vizibile și plutim UN singur editor real peste celula activă, deci
''' numărul de handle-uri rămâne mic indiferent de câte rânduri sunt.
'''
''' Se auto-tematizează prin <see cref="IThemedControl"/> (ca familia KBotNavList): culorile
''' vin din paleta schemei active (ApplyTheme), niciodată literale.
'''
''' Fișierul acesta ține STAREA + API-ul public. Restul e împărțit pe parțiale, ca la
''' AdvancedTreeControl: <c>.Theming</c> (culori/resurse GDI), <c>.Layout</c> (geometrie,
''' virtualizare, scrollbar-uri), <c>.Painting</c> (pictare).
''' </summary>
<ToolboxItem(True)>
<DefaultProperty("Columns")>
Public Class KBotDataView
    Inherits Control
    Implements IThemedControl
    Implements ISupportInitialize

    ' ── Model (deținut de control) ──────────────────────────────────────────────
    ' English (slice 0025): the column list is a KBotDataColumnCollection so the Visual Studio
    ' property grid can author it through the stock collection dialog. Mutating it rebuilds
    ' _columnIndex and triggers a layout — AddColumn no longer has to do that itself.
    Private ReadOnly _columns As New KBotDataColumnCollection()
    Private ReadOnly _columnIndex As New Dictionary(Of String, KBotDataColumn)(StringComparer.Ordinal)
    Private ReadOnly _rows As New List(Of KBotDataRow)()

    ' Între BeginInit și EndInit (blocul emis de designer) validările se suspendă și layout-ul
    ' se amână: coloanele sosesc una câte una, iar o cheie pe jumătate tastată nu are voie să
    ' arunce din InitializeComponent.
    Private _initializing As Boolean

    ' ── Aspect / comportament ───────────────────────────────────────────────────
    ' MĂSURILE ÎN PIXELI vin în PERECHI: «…Logic» = ce a scris operatorul (px la 96 dpi, valoarea
    ' pe care o întoarce proprietatea și pe care o serializează designerul); câmpul fără sufix =
    ' aceeași măsură SCALATĂ la DPI-ul ecranului, cu care se pictează. Vezi KBotDataView.Dpi.vb.
    Private _rowHeightLogic As Integer = 28
    Private _rowHeight As Integer = 28
    Private _headerHeightLogic As Integer = 30
    Private _headerHeight As Integer = 30
    Private _showHeader As Boolean = True
    Private _alternatingRows As Boolean = True
    Private _readOnlyGrid As Boolean = False
    Private _frozenColumnCount As Integer = 0

    ' ── Banda de subsol (slice 0017-01, rebotezată în 0028) ───────────────────
    ' O bandă fixată jos, sora benzii de antet. NU e un rând: exclusă din _rows, RowCount,
    ' virtualizare, selecție, hit-testing și urmărirea modificărilor.
    ' _footerHeight <= 0 înseamnă „urmărește HeaderHeight”; o înălțime reală o suprascrie.
    Private _showFooter As Boolean = False
    Private _footerHeightLogic As Integer = 0
    Private _footerHeight As Integer = 0
    ' Textul agregat formatat, cache-uit pe cheie de coloană; recalculat când se schimbă modelul
    ' (AddRow / ClearRows / EndUpdate / commit de editare) ca pictarea să nu re-agrege niciodată.
    Private ReadOnly _footerText As New Dictionary(Of String, String)(StringComparer.Ordinal)

    ' Celula curentă (selecție). -1 / Nothing = fără selecție. Se schimbă DOAR prin
    ' SetCurrentCell (vezi partiala .Input), ca evenimentul să se ridice o singură dată.
    Private _currentRowIndex As Integer = -1
    Private _currentColumnKey As String

    ' Adâncimea BeginUpdate/EndUpdate — cât e > 0, invalidările interne se amână.
    Private _updateDepth As Integer = 0

    ' ── Evenimente de formatare (handler-ele „bogate” vin în 0010-04) ────────────

    ''' <summary>Ridicat pentru fiecare celulă pictată. Argumentele sunt REFOLOSITE — nu le reține.</summary>
    Public Event CellFormatting As EventHandler(Of KBotCellFormattingEventArgs)

    ''' <summary>Ridicat o dată pe rând, înaintea celulelor. Argumentele sunt REFOLOSITE — nu le reține.</summary>
    Public Event RowFormatting As EventHandler(Of KBotRowFormattingEventArgs)

    ' ── Evenimente de interacțiune (argumente proaspete, nu refolosite) ─────────

    ''' <summary>Click simplu pe o celulă.</summary>
    Public Event CellClick As EventHandler(Of KBotCellEventArgs)

    ''' <summary>Click simplu pe titlul unei coloane (RowIndex = -1). Nu se ridică după o redimensionare a coloanei.</summary>
    Public Event HeaderClick As EventHandler(Of KBotCellEventArgs)

    ''' <summary>Dublu-click pe o celulă.</summary>
    Public Event CellDoubleClick As EventHandler(Of KBotCellEventArgs)

    ''' <summary>
    ''' ME01-08: mouse-ul se mișcă peste o celulă de date; handler-ul poate alege cursorul (de ex. mâna peste o celulă-link). Argumentele sunt
    ''' proaspete, cu cursorul implicit al grilei deja în ele.
    ''' </summary>
    Public Event CellCursor As EventHandler(Of KBotCellCursorEventArgs)

    ''' <summary>Celulă de tip Button acționată (click sau Space).</summary>
    Public Event ButtonClick As EventHandler(Of KBotButtonClickEventArgs)

    ''' <summary>Valoarea unei celule s-a schimbat (comutare sau commit de editare).</summary>
    Public Event CellValueChanged As EventHandler(Of KBotCellValueEventArgs)

    ''' <summary>Rândul sau coloana curentă s-a schimbat.</summary>
    Public Event SelectionChanged As EventHandler

    ' Instanțe REFOLOSITE de argumente (zero alocări per celulă la mii de rânduri).
    Private ReadOnly _cellArgs As New KBotCellFormattingEventArgs()
    Private ReadOnly _rowArgs As New KBotRowFormattingEventArgs()

    ' Instanțe SEPARATE pentru interogări din afara pictării (IsCellEnabled / input), ca o
    ' întrebare să nu calce peste argumentele unei pictări în curs.
    Private ReadOnly _probeCellArgs As New KBotCellFormattingEventArgs()
    Private ReadOnly _probeRowArgs As New KBotRowFormattingEventArgs()

    ''' <summary>
    ''' Câte rânduri de date a pictat ultimul <c>OnPaint</c>. Poarta de verificare a
    ''' virtualizării în teste (headless, prin DrawToBitmap) — nu e API public.
    ''' </summary>
    Friend Property DebugLastPaintedDataRows As Integer

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or
                 ControlStyles.Selectable, True)
        TabStop = True
        _columns.Owner = Me
        _levels.Owner = Me
        InitializeComponent()
        SetDefaultColors()
        RebuildThemeResources()
        WireScrollBars()
        WireEditors()
        WireCellTooltip()
    End Sub

    ' ========================================================================
    ' API PUBLIC — Coloane
    ' ========================================================================

    ''' <summary>Adaugă o coloană. Cheia trebuie să fie nevidă și unică (altfel ArgumentException).</summary>
    Public Function AddColumn(key As String, headerText As String, type As KBotColumnType, width As Integer) As KBotDataColumn
        If String.IsNullOrWhiteSpace(key) Then Throw New ArgumentException("Cheie vidă.", NameOf(key))
        If _columnIndex.ContainsKey(key) Then Throw New ArgumentException($"Cheie de coloană duplicată: '{key}'.", NameOf(key))
        Dim col As New KBotDataColumn(key, headerText, type, width)
        ' Indexul, totalurile și layout-ul vin de la colecție (slice 0025) — nu le repetăm aici.
        _columns.Add(col)
        Return col
    End Function

    ''' <summary>
    ''' Coloanele, în ordinea de inserare. Editabilă din grila de proprietăți (dialogul standard
    ''' de colecție) sau din cod, prin <see cref="AddColumn"/> — aceeași colecție.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Coloanele grilei, în ordinea de afișare.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property Columns As KBotDataColumnCollection
        Get
            Return _columns
        End Get
    End Property

    ' ── Legătura colecție -> control (slice 0025) ───────────────────────────────

    ''' <summary>
    ''' Called by <see cref="KBotDataColumnCollection"/> after every add / replace / remove /
    ''' clear. While the designer's init block runs, only the index is rebuilt — the layout pass
    ''' is done once, at <c>EndInit</c>.
    ''' </summary>
    Friend Sub OnColumnsChanged()
        RebuildColumnIndex()
        ' Nivelurile de grupare arată către coloane pe cheie: una ștearsă trebuie să stingă nivelul
        ' care se sprijinea pe ea, altfel sortarea ar căuta o coloană care nu mai există.
        RefreshActiveLevels()
        If _initializing Then Return
        ' O coloană construită liber (fără Owner) și-a putut lua orice pereche ValueType ×
        ' Aggregate: setterul ei n-avea de la cine să afle. Intrarea în grilă e locul unde
        ' perechea devine a NOASTRĂ, deci se verifică acum — la fel de tare ca la EndInit.
        ' În designer se sare, din același motiv ca ValidateColumns: o excepție acolo ar închide
        ' formularul, nu ar corecta modelul.
        If Not KBotDesignTime.IsDesignTime(Me) Then
            For Each col In _columns
                col.ValidateSettled()
            Next
        End If
        RecomputeDerived()
        LayoutChanged()
    End Sub

    ''' <summary>
    ''' Rebuilds the key → column index from the collection. Duplicate keys are skipped SILENTLY
    ''' here on purpose (the designer inserts a keyless column on «Add»); the loud check lives in
    ''' <see cref="AddColumn"/> and in <c>EndInit</c>.
    ''' </summary>
    Friend Sub RebuildColumnIndex()
        _columnIndex.Clear()
        For Each col In _columns
            If String.IsNullOrWhiteSpace(col.Key) Then Continue For
            If _columnIndex.ContainsKey(col.Key) Then Continue For
            _columnIndex(col.Key) = col
        Next
    End Sub

    ''' <summary>
    ''' Called by <see cref="KBotDataColumn.Key"/> after a rename (grid has no rows).
    '''
    ''' English (slice 0025-03): wrapped on its own because the ONLY path here is the column's Key
    ''' setter, and that setter is deliberately left unwrapped — its <c>InvalidOperationException</c>
    ''' guard is the documented contract, and logging every legitimate rejection would turn the
    ''' error file into a transcript of somebody typing in the property grid. A real failure in the
    ''' index rebuild or the layout pass, on the other hand, is worth recording.
    ''' </summary>
    Friend Sub OnColumnKeyChanged(oldKey As String, newKey As String)
        Try
            RebuildColumnIndex()
            ' Selecția curentă putea sta pe cheia veche — o mutăm, nu o lăsăm să atârne.
            If String.Equals(_currentColumnKey, oldKey, StringComparison.Ordinal) Then
                _currentColumnKey = newKey
            End If
            If _initializing Then Return
            RecomputeDerived()
            LayoutChanged()
        Catch ex As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotDataView.OnColumnKeyChanged", ex)
            Throw
        End Try
    End Sub

    Friend Sub OnColumnAutoSizeModeChanged()
        If _initializing Then Return
        LayoutChanged()
    End Sub

    ' ── ISupportInitialize ──────────────────────────────────────────────────────

    ''' <summary>Începutul blocului de inițializare emis de designer (validările se suspendă).</summary>
    Public Sub BeginInit() Implements ISupportInitialize.BeginInit
        _initializing = True
    End Sub

    ''' <summary>
    ''' Sfârșitul blocului de inițializare: se validează coloanele (cheie nevidă și unică) și se
    ''' recalculează o singură dată indexul, totalurile și layout-ul.
    '''
    ''' În DESIGNER validarea se sare: o cheie pe jumătate tastată ar arunca din
    ''' <c>InitializeComponent</c>, adică formularul nu s-ar mai deschide deloc.
    ''' </summary>
    Public Sub EndInit() Implements ISupportInitialize.EndInit
        Try
            _initializing = False
            RebuildColumnIndex()
            ' Aceeași regulă ca la coloane: în DESIGNER validarea se sare, fiindcă o excepție din
            ' InitializeComponent înseamnă un formular care nu se mai deschide deloc.
            If Not KBotDesignTime.IsDesignTime(Me) Then
                ValidateColumns()
                ValidateGroupLevels()
                ValidateFillColumn()
            End If
            RefreshActiveLevels()
            RecomputeDerived()
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.EndInit", ex)
            Throw
        End Try
    End Sub

    ' Cheile coloanelor: nevide și unice — același contract ca AddColumn. Plus perechea
    ' ValueType × Aggregate (slice 0028): în setter verificarea se amână cât timp grila e în
    ' BeginInit, fiindcă designerul poate emite agregatul înaintea tipului; AICI perechea e
    ' AȘEZATĂ, deci o nepotrivire e a modelului, nu a ordinii de emitere.
    Private Sub ValidateColumns()
        Dim seen As New HashSet(Of String)(StringComparer.Ordinal)
        For i As Integer = 0 To _columns.Count - 1
            Dim col As KBotDataColumn = _columns(i)
            If String.IsNullOrWhiteSpace(col.Key) Then
                Throw New ArgumentException($"Cheie de coloană vidă la poziția {i} («{If(col.HeaderText, String.Empty)}»).", NameOf(Columns))
            End If
            If Not seen.Add(col.Key) Then
                Throw New ArgumentException($"Cheie de coloană duplicată: '{col.Key}' (poziția {i}).", NameOf(Columns))
            End If
            col.ValidateSettled()
        Next
    End Sub

    ''' <summary>
    ''' Chemată de <see cref="KBotDataColumn"/> după o schimbare de format: se re-formatează și
    ''' corpul, și agregatele din subsol — altfel un total ar rămâne scris în formatul vechi, sub
    ''' o coloană deja trecută la cel nou. Boundary: loghează + înghite.
    ''' </summary>
    Friend Sub OnColumnFormatChanged()
        Try
            If _initializing Then Return
            RecomputeDerived()
            InvalidateContent()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnColumnFormatChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Chemată de <see cref="KBotDataColumn"/> când i s-a schimbat TITLUL sau steagul
    ''' <see cref="KBotDataColumn.MultiLine"/>. Nu e o simplă repictare: titlul intră în măsurarea
    ''' la conținut, iar pe o coloană cu mai multe linii el hotărăște și înălțimea benzii de antet
    ''' (vezi <c>EffectiveHeaderHeight</c>) — deci se cere o trecere de layout întreagă.
    ''' Boundary: loghează + înghite — o tastare în grila de proprietăți n-are voie să arunce.
    ''' </summary>
    ''' <summary>
    ''' Chemată de <see cref="KBotDataColumn.Width"/> când CALLER-ul îi schimbă lățimea (nu și de
    ''' trecerea de layout, care scrie prin <c>SetLayoutWidth</c>).
    '''
    ''' <para>Uită înălțimea măsurată a antetului și cere o repictare — atât. NU pornește o trecere
    ''' de layout, deși ar părea locul: în timpul unei trageri de margine, lățimea se scrie ÎNAINTE
    ''' ca respectiva coloană să fie marcată <c>UserSized</c>, iar o trecere «la conținut» pornită
    ''' între cele două ar re-măsura coloana chiar de sub mouse-ul care o trage. Pictarea își
    ''' reface oricum singură offset-urile (<c>RecalcColumnLayout</c> din <c>OnPaint</c>), iar
    ''' apelanții care chiar au nevoie de bare recalculate — tragerea, umplerea — cheamă explicit
    ''' <c>LayoutChanged</c> după ce starea lor s-a așezat.</para>
    ''' </summary>
    Friend Sub OnColumnWidthChanged()
        Try
            If _initializing Then Return
            ' Banda de antet e o funcție de lățimi: o coloană lărgită își rupe titlul în mai
            ' puține rânduri, deci măsurătoarea veche nu mai e valabilă.
            InvalidateHeaderHeight()
            InvalidateContent()
            ' Slice DGV0-05: in the designer a percent grid shows computed widths, so a new Width needs a new preview.
            If UsesPercentWidths() AndAlso KBotDesignTime.IsDesignTime(Me) Then LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnColumnWidthChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' A column's <see cref="KBotDataColumn.Visible"/> changed. Unlike a width write this is a
    ''' full relayout: the set of columns on screen is different, so offsets, the auto-size pass
    ''' (which may now reveal or drop a <c>WhenRoom</c> column) and the header band all move.
    ''' </summary>
    Friend Sub OnColumnVisibleChanged()
        Try
            If _initializing Then Return
            InvalidateHeaderHeight()
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnColumnVisibleChanged", ex)
        End Try
    End Sub

    Friend Sub OnColumnHeaderChanged()
        Try
            If _initializing Then Return
            LayoutChanged()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.OnColumnHeaderChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Suntem în blocul <c>BeginInit</c>/<c>EndInit</c> emis de designer? O citește
    ''' <see cref="KBotDataColumn"/>, ca validările lui să se amâne până la <c>EndInit</c>.
    ''' </summary>
    Friend ReadOnly Property IsInitializing As Boolean
        Get
            Return _initializing
        End Get
    End Property

    ''' <summary>Coloana după cheie. Cheie necunoscută => ArgumentException (fără no-op tăcut).</summary>
    Public Function Column(key As String) As KBotDataColumn
        Dim col As KBotDataColumn = Nothing
        If key IsNot Nothing AndAlso _columnIndex.TryGetValue(key, col) Then Return col
        Throw New ArgumentException($"Cheie de coloană necunoscută: '{key}'.", NameOf(key))
    End Function

    ''' <summary>
    ''' Câte coloane vizibile din stânga sunt înghețate (nu derulează orizontal).
    ''' NOTĂ: acesta e mecanismul autoritar; <c>KBotDataColumn.Frozen</c> rămâne metadata
    ''' neutilizată deocamdată (vezi worklog 0010-02).
    ''' </summary>
    <Category("K-BOT")>
    <Description("Câte coloane vizibile din stânga rămân înghețate (nu derulează orizontal).")>
    <DefaultValue(0)>
    Public Property FrozenColumnCount As Integer
        Get
            Return _frozenColumnCount
        End Get
        Set(value As Integer)
            _frozenColumnCount = Math.Max(0, value)
            LayoutChanged()
        End Set
    End Property

    ' ========================================================================
    ' API PUBLIC — Rânduri
    ' ========================================================================

    ''' <summary>Adaugă un rând gol și îl întoarce ca să-l umple caller-ul.</summary>
    Public Function AddRow() As KBotDataRow
        Dim r As New KBotDataRow()
        If _managedDraftRow IsNot Nothing Then
            Dim index As Integer = _rows.Count - 1
            _rows.Insert(index, r)
            If _currentRowIndex >= index Then _currentRowIndex += 1
            If _editRowIndex >= index Then _editRowIndex += 1
        Else
            _rows.Add(r)
        End If
        RecomputeDerived()
        LayoutChanged()
        Return r
    End Function

    ''' <summary>
    ''' Rândurile, în ordinea de inserare (doar-citire). Sunt DATE de rulare: nu apar în grila de
    ''' proprietăți și nu se serializează niciodată în <c>*.Designer.vb</c>.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property Rows As IReadOnlyList(Of KBotDataRow)
        Get
            Return If(_rowsForPasteValidation, _rows)
        End Get
    End Property

    ''' <summary>Numărul de rânduri.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property RowCount As Integer
        Get
            Return Rows.Count
        End Get
    End Property

    ''' <summary>
    ''' Removes one row (slice 0087). An open editor is abandoned first (nothing written); the
    ''' selection moves to the row that takes its place, or to the new last row. Out of range ->
    ''' <see cref="ArgumentOutOfRangeException"/>.
    ''' </summary>
    Public Sub RemoveRowAt(index As Integer)
        Try
            If index < 0 OrElse index >= _rows.Count Then
                Throw New ArgumentOutOfRangeException(NameOf(index), index, "No row at this index.")
            End If
            If _editing Then CancelEdit()
            Dim row As KBotDataRow = _rows(index)
            Dim replaceDraft As Boolean = ReferenceEquals(row, _managedDraftRow)
            If replaceDraft Then _managedDraftRow = Nothing
            _selectedRows.Remove(row)
            Dim removedAnchor As Boolean = ReferenceEquals(_rowSelectionAnchor, row)
            Dim removedLastSelection As Boolean = ReferenceEquals(_lastSelectedRow, row)
            If ReferenceEquals(_selectorPressedRow, row) Then EndRowSelectorGesture()
            _rows.RemoveAt(index)
            If replaceDraft Then EnsureManagedDraft()
            If _showRowSelectors AndAlso _currentRowIndex > index Then _currentRowIndex -= 1
            If _currentRowIndex >= _rows.Count Then _currentRowIndex = _rows.Count - 1
            RecomputeDerived()
            If ShowDataColumnMenus AndAlso IsFiltered AndAlso ViewPositionOf(_currentRowIndex) < 0 Then _currentRowIndex = -1
            LayoutChanged()
            If removedLastSelection Then _lastSelectedRow = SelectedRows.LastOrDefault()
            If removedAnchor Then _rowSelectionAnchor = _lastSelectedRow
            RaiseEvent SelectionChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.RemoveRowAt", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Golește toate rândurile (și selecția).</summary>
    Public Sub ClearRows()
        CancelCellTooltip()
        EndRowSelectorGesture()
        ClearRowSelectorSelection()
        _rows.Clear()
        _managedDraftRow = Nothing
        EnsureManagedDraft()
        _currentRowIndex = -1
        RecomputeDerived()
        LayoutChanged()
    End Sub

    ''' <summary>
    ''' Rândurile EDITATE DE OPERATOR de la ultima curățare (commit de editare sau comutare de
    ''' bifă/opțiune). Încărcarea programatică a datelor NU apare aici — vezi
    ''' <see cref="KBotDataRow.IsDirty"/>.
    ''' </summary>
    Public Function GetDirtyRows() As IReadOnlyList(Of KBotDataRow)
        Dim dirty As New List(Of KBotDataRow)()
        For Each r In _rows
            If r.IsDirty AndAlso Not r.IsDraft Then dirty.Add(r)
        Next
        Return dirty
    End Function

    ''' <summary>
    ''' Coboară steagul „editat” pe TOATE rândurile — baseline curat după o încărcare sau
    ''' după ce modificările au fost trimise la server.
    ''' </summary>
    Public Sub ClearDirty()
        For Each r In _rows
            r.MarkClean()
        Next
    End Sub

    ' ========================================================================
    ' API PUBLIC — Valori
    ' ========================================================================

    ''' <summary>
    ''' Valoarea celulei (cheie coloană × index rând). SET scrie în rând (ridică IsDirty) și
    ''' invalidează celula. Index de rând în afara intervalului => excepție.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Default Public Property Item(colKey As String, rowIndex As Integer) As Object
        Get
            Return Rows(rowIndex)(colKey)
        End Get
        Set(value As Object)
            _rows(rowIndex)(colKey) = value
            ' English (slice 0017-01): a per-cell write through the control keeps the totals
            ' band live (guarded internally against BeginUpdate batches — bulk loads recompute
            ' once at EndUpdate). Writing straight to KBotDataRow bypasses this by design; those
            ' loads are always wrapped in BeginUpdate/EndUpdate.
            RecomputeDerived()
            InvalidateCell(colKey, rowIndex)
        End Set
    End Property

    ' ========================================================================
    ' API PUBLIC — Activare efectivă (coloană × rând × celulă)
    ' ========================================================================

    ''' <summary>
    ''' Rândul e activ? = <c>Row.Enabled</c>, apoi eventualul veto din <c>RowFormatting</c>.
    ''' </summary>
    Public Function IsRowEnabled(rowIndex As Integer) As Boolean
        Try
            Dim row As KBotDataRow = Rows(rowIndex)
            _probeRowArgs.Reset(rowIndex, row, BackColor, ForeColor, row.Enabled)
            RaiseEvent RowFormatting(Me, _probeRowArgs)
            Return _probeRowArgs.Enabled
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.IsRowEnabled", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Activarea EFECTIVĂ a unei celule: <c>Column.Enabled AndAlso Row.Enabled AndAlso
    ''' cellEnabled</c>, unde cele două din urmă trec prin <c>RowFormatting</c>, respectiv
    ''' <c>CellFormatting</c> (handler-ul poate coborî pe False, nu poate ridica peste
    ''' rând/coloană). Aceeași rezoluție ca la pictare — și baza pentru blocarea
    ''' input-ului/editării (0010-05/06).
    ''' </summary>
    ''' <summary>The host's <c>CellFormatting</c> says this cell may not be edited although it is shown as active (<c>ReadOnlyCell</c>).</summary>
    Public Function IsCellReadOnly(colKey As String, rowIndex As Integer) As Boolean
        Try
            Dim col As KBotDataColumn = Column(colKey)
            Dim row As KBotDataRow = Rows(rowIndex)
            _probeCellArgs.Reset(col, row, rowIndex, row(colKey), String.Empty, BackColor, ForeColor, CellFontFor(col), col.TextAlign, True)
            RaiseEvent CellFormatting(Me, _probeCellArgs)
            Return _probeCellArgs.ReadOnlyCell
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.IsCellReadOnly", ex)
            Throw
        End Try
    End Function

    Public Function IsCellEnabled(colKey As String, rowIndex As Integer) As Boolean
        Try
            Dim col As KBotDataColumn = Column(colKey)   ' cheie necunoscută => ArgumentException
            If Not col.Enabled Then Return False
            If Not IsRowEnabled(rowIndex) Then Return False

            Dim row As KBotDataRow = Rows(rowIndex)
            Dim value As Object = row(colKey)
            _probeCellArgs.Reset(col, row, rowIndex, value, String.Empty,
                                 BackColor, ForeColor, CellFontFor(col), col.TextAlign, True)
            RaiseEvent CellFormatting(Me, _probeCellArgs)
            Return _probeCellArgs.Enabled
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.IsCellEnabled", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Setează o celulă de tip <see cref="KBotColumnType.OptionButton"/>. Bifarea (True) le
    ''' stinge pe celelalte opțiuni din ACELAȘI RÂND care au același <c>OptionGroup</c> —
    ''' exclusivitatea cerută de un grup de butoane radio. Un grup vid => opțiune independentă.
    ''' </summary>
    Public Sub SetOptionValue(colKey As String, rowIndex As Integer, value As Boolean)
        Try
            Dim col As KBotDataColumn = Column(colKey)   ' cheie necunoscută => ArgumentException
            If col.ColumnType <> KBotColumnType.OptionButton Then
                Throw New ArgumentException($"Coloana '{colKey}' nu e de tip OptionButton.", NameOf(colKey))
            End If
            Dim row As KBotDataRow = _rows(rowIndex)
            row.CaptureBaseline()
            row(colKey) = value
            If value Then ClearOptionSiblings(row, col)
            row.IsDirty = True          ' e o COMUTARE, nu o încărcare
            InvalidateRow(rowIndex)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.SetOptionValue", ex)
            Throw
        End Try
    End Sub

    ' Stinge opțiunile-surori din același rând + același grup (exclusivitate radio).
    Private Sub ClearOptionSiblings(row As KBotDataRow, col As KBotDataColumn)
        If String.IsNullOrEmpty(col.OptionGroup) Then Return
        For Each other In _columns
            If ReferenceEquals(other, col) Then Continue For
            If other.ColumnType <> KBotColumnType.OptionButton Then Continue For
            If Not String.Equals(other.OptionGroup, col.OptionGroup, StringComparison.Ordinal) Then Continue For
            row(other.Key) = False
        Next
    End Sub

    ' ========================================================================
    ' API PUBLIC — Aspect / comportament
    ' ========================================================================

    ''' <summary>Înălțimea fixă a unui rând (px). Implicit 28.</summary>
    <Category("K-BOT: Body")>
    <Description("Înălțimea fixă a unui rând, în pixeli la 96 dpi (se scalează cu ecranul).")>
    <DefaultValue(28)>
    Public Property RowHeight As Integer
        Get
            Return _rowHeightLogic
        End Get
        Set(value As Integer)
            _rowHeightLogic = Math.Max(1, value)
            _rowHeight = SY(_rowHeightLogic)
            ' Benzile își iau înălțimea de aici (o bandă de grup fără înălțime proprie urmărește
            ' RowHeight), deci offset-urile lor cumulate nu mai sunt valabile.
            InvalidateBands()
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Înălțimea benzii de antet (px). Implicit 30.
    '''
    ''' <para>De când există <see cref="KBotDataColumn.MultiLine"/>, e MINIMUL benzii, nu
    ''' înălțimea ei fixă: o coloană cu titlul pe mai multe linii ridică banda cât îi trebuie și o
    ''' lasă la loc când se lărgește. Ce se vede efectiv pe ecran e
    ''' <see cref="EffectiveHeaderHeight"/>; numărul de aici nu se schimbă niciodată singur, ca să
    ''' rămână ce a cerut operatorul.</para>
    ''' </summary>
    <Category("K-BOT: Header")>
    <Description("Înălțimea benzii de antet, în pixeli. Cu coloane MultiLine e MINIMUL benzii (ea crește cât cere textul).")>
    <DefaultValue(30)>
    Public Property HeaderHeight As Integer
        Get
            Return _headerHeightLogic
        End Get
        Set(value As Integer)
            _headerHeightLogic = Math.Max(0, value)
            _headerHeight = SY(_headerHeightLogic)
            InvalidateHeaderHeight()
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Banda de antet se măsoară după text (implicit, <c>True</c>), sau rămâne fix la
    ''' <see cref="HeaderHeight"/>?
    '''
    ''' <para><c>False</c> înseamnă exact ce spune: înălțimea hotărâtă în designer, indiferent dacă
    ''' titlurile încap sau nu. Un titlu pe două rânduri într-o bandă de un rând se va TĂIA — și e
    ''' o tăiere cerută, nu o scăpare: uneori un antet care își schimbă înălțimea singur, pe
    ''' măsură ce coloanele se lățesc, mișcă tot ce e sub el, iar o grilă așezată lângă alta
    ''' trebuie să rămână aliniată cu vecina ei.</para>
    '''
    ''' <para>Cât timp e <c>True</c>, <see cref="HeaderHeight"/> e minimul benzii, iar
    ''' <see cref="MaxHeaderHeight"/> plafonul ei. Stins, amândouă rămân fără efect în afară de
    ''' primul: banda e chiar <see cref="HeaderHeight"/>.</para>
    ''' </summary>
    <Category("K-BOT: Header")>
    <Description("Banda de antet se măsoară după text (crește pentru titlurile pe mai multe rânduri). False = rămâne fix la HeaderHeight, iar ce nu încape se taie.")>
    <DefaultValue(True)>
    Public Property AutoSizeHeaderHeight As Boolean
        Get
            Return _autoSizeHeaderHeight
        End Get
        Set(value As Boolean)
            If _autoSizeHeaderHeight = value Then Return
            _autoSizeHeaderHeight = value
            InvalidateHeaderHeight()
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Plafonul (px) până la care banda de antet are voie să crească pentru coloanele
    ''' <see cref="KBotDataColumn.MultiLine"/>. <c>0</c> (implicit) = fără plafon. Contează doar
    ''' cât timp <see cref="AutoSizeHeaderHeight"/> e pornit.
    '''
    ''' <para>E o supapă, nu o dimensiune: o coloană strâmtată până la podeaua ei ar putea cere
    ''' cinci-șase rânduri de titlu, iar o bandă de antet cât un sfert de grilă e o greșeală
    ''' vizibilă, nu o adaptare. Peste plafon titlul se taie cu elipsă, ca oriunde altundeva.
    ''' Plafonul nu coboară niciodată sub <see cref="HeaderHeight"/> — acela e minimul cerut
    ''' explicit, iar două proprietăți care se contrazic n-au voie să dea o bandă imposibilă.</para>
    ''' </summary>
    <Category("K-BOT: Header")>
    <Description("Cât are voie să crească banda de antet pentru coloanele MultiLine (px). 0 = fără plafon.")>
    <DefaultValue(0)>
    Public Property MaxHeaderHeight As Integer
        Get
            Return _maxHeaderHeight
        End Get
        Set(value As Integer)
            Dim nou As Integer = Math.Max(0, value)
            If _maxHeaderHeight = nou Then Return
            _maxHeaderHeight = nou
            InvalidateHeaderHeight()
            LayoutChanged()
        End Set
    End Property

    ''' <summary>Afișează banda de antet. Implicit True.</summary>
    <Category("K-BOT: Header")>
    <Description("Afișează banda de antet.")>
    <DefaultValue(True)>
    Public Property ShowHeader As Boolean
        Get
            Return _showHeader
        End Get
        Set(value As Boolean)
            _showHeader = value
            LayoutChanged()
        End Set
    End Property

    ''' <summary>Fundal alternant pe rânduri pare/impare. Implicit True.</summary>
    <Category("K-BOT: Body")>
    <Description("Fundal alternant pe rândurile pare/impare.")>
    <DefaultValue(True)>
    Public Property AlternatingRows As Boolean
        Get
            Return _alternatingRows
        End Get
        Set(value As Boolean)
            _alternatingRows = value
            InvalidateContent()
        End Set
    End Property

    ''' <summary>True => nicio celulă nu intră vreodată în editare (vederi read-only, ex. Sumar).</summary>
    <Category("K-BOT: Body")>
    <Description("True => nicio celulă nu intră vreodată în editare (vederi doar-citire).")>
    <DefaultValue(False)>
    Public Property ReadOnlyGrid As Boolean
        Get
            Return _readOnlyGrid
        End Get
        Set(value As Boolean)
            If _readOnlyGrid = value Then Return
            _readOnlyGrid = value
            If _allowRowAdd Then RefreshManagedDraft()
        End Set
    End Property

    ''' <summary>
    ''' Afișează banda fixă de SUBSOL, la baza grilei (slice 0017-01, rebotezată în 0028 din
    ''' <c>ShowTotalsRow</c>). Implicit False. Banda agregă fiecare coloană după
    ''' <see cref="KBotDataColumn.Aggregate"/>, participă la derularea orizontală și la coloanele
    ''' înghețate exact ca și corpul, și nu e niciodată un rând selectabil. Aprinderea ei
    ''' micșorează corpul derulabil cu <see cref="FooterHeight"/>.
    ''' </summary>
    <Category("K-BOT: Footer")>
    <Description("Afișează banda fixă de subsol (agregate), la baza grilei.")>
    <DefaultValue(False)>
    Public Property FooterVisible As Boolean
        Get
            Return _showFooter
        End Get
        Set(value As Boolean)
            If _showFooter = value Then Return
            _showFooter = value
            RecomputeDerived()
            LayoutChanged()
        End Set
    End Property

    ''' <summary>
    ''' Înălțimea benzii de subsol, în pixeli. Implicit urmărește <see cref="HeaderHeight"/>, până
    ''' când i se dă o valoare pozitivă; o valoare ne-pozitivă readuce urmărirea antetului.
    ''' </summary>
    <Category("K-BOT: Footer")>
    <Description("Înălțimea benzii de subsol (px). 0 => urmărește HeaderHeight.")>
    Public Property FooterHeight As Integer
        Get
            Return If(_footerHeightLogic > 0, _footerHeightLogic, _headerHeightLogic)
        End Get
        Set(value As Integer)
            _footerHeightLogic = Math.Max(0, value)
            _footerHeight = SY(_footerHeightLogic)
            LayoutChanged()
        End Set
    End Property

    ' English (slice 0025): NOT a DefaultValue property. The getter returns HeaderHeight while the
    ' band is on "track the header", so a DefaultValue(0) would make the designer serialise the
    ' RESOLVED number (e.g. 30) and pin the band for good — a round-trip that silently changes the
    ' meaning. ShouldSerialize/Reset express "unset" correctly and the designer honours them.
    Private Function ShouldSerializeFooterHeight() As Boolean
        Return _footerHeightLogic > 0
    End Function

    Private Sub ResetFooterHeight()
        FooterHeight = 0
    End Sub

    ' ========================================================================
    ' API PUBLIC — Bulk / refresh
    ' ========================================================================

    ''' <summary>Suspendă invalidările/relayout-ul pe durata adăugărilor în masă.</summary>
    Public Sub BeginUpdate()
        _updateDepth += 1
    End Sub

    ''' <summary>Reia pictarea; la revenirea la 0 recalculează layout-ul și repictează o dată.</summary>
    Public Sub EndUpdate()
        If _updateDepth > 0 Then _updateDepth -= 1
        If _updateDepth = 0 Then
            RecomputeDerived()
            If ShowDataColumnMenus AndAlso IsFiltered Then DropSelectionIfHidden()
            UpdateLayout()
            Invalidate()
        End If
    End Sub

    ''' <summary>Invalidează o celulă. Deocamdată invalidare integrală (suficient, repictarea e ieftină).</summary>
    Public Sub InvalidateCell(colKey As String, rowIndex As Integer)
        InvalidateContent()
    End Sub

    ''' <summary>Invalidează un rând. Deocamdată invalidare integrală.</summary>
    Public Sub InvalidateRow(rowIndex As Integer)
        InvalidateContent()
    End Sub

    ' Invalidare care respectă BeginUpdate/EndUpdate (doar repictare).
    Private Sub InvalidateContent()
        If _updateDepth = 0 Then Invalidate()
    End Sub

    ' Schimbare care afectează geometria (coloane/rânduri/înălțimi): relayout + repictare.
    Private Sub LayoutChanged()
        If _updateDepth <> 0 Then Return
        UpdateLayout()
        Invalidate()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Try
            ' Dimensiunea la care se întoarce butonul de strângere = ultima avută desfășurat.
            RememberExpandedExtent()
            UpdateLayout()
        Catch ex As Exception
            ' Boundary UI: relayout-ul nu are voie să arunce în bucla de mesaje.
            GlobalErrorLog.Write("KBotDataView.OnResize", ex)
        End Try
    End Sub

End Class
