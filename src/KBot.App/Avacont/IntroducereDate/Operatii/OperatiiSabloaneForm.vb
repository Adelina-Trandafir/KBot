Option Strict On
Imports System.Globalization
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «OperatiiSabloane» window (slices AV02-03 / AV02-04): the shell. A vertical bar like the one of «Sabloane» chooses the page, one at a time: «Operatii diverse»
''' (<see cref="OperatiiDiversePage"/>, the Access form OP9), «Facturi si plati» (<see cref="FacturiPlatiPage"/>, OPuri2017) and, slice AV03-04, «Salarii»
''' (<see cref="SalariiPage"/>, Salarii2015); the last two are read the first time they are shown.
''' Before the other page takes over, and before the window closes, the page in front settles what it has pending (the question of unsaved work); Cancel keeps the
''' operator where they are. The window follows the year of the title bar as it was when it opened (it is modal). Its own title bar carries the
''' subunit selector (no «Toate»: the pages work on ONE). Slice 0133-01: the pages work on a subunit of the main window, never on «Toate».
''' Slice AV02-13: on «Toate» the window still opens: it warns «choose a subunit in the title bar» and drops the selector's list down.
''' Slice AV02-12 (operator, 08.12.2026): that selector is the one of the application's bar: the same choices, and a pick goes to the application's bar,
''' which puts it in force as for a pick of its own; the pages then read again.
''' Slice AV02-11: when no subunit is in force at open, the WINDOW says why, once, after it is on screen; the pages stay empty and say nothing.
''' </summary>
Public Class OperatiiSabloaneForm
    Implements IPopupCaptionContext, IKeepsMinimumWidth

    Private Const KeyDiverse As String = "diverse"
    Private Const KeyFacturi As String = "facturi"
    Private Const KeySalarii As String = "salarii"
    Private Const KeyBurse As String = "burse"

    Private _api As IOperatiiApi
    Private _sablonApi As ISablonOperatiiApi
    Private _salariiApi As ISalariiApi
    Private _burseApi As IBurseApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer?
    Private _subunits As IReadOnlyList(Of SubunitateInfo)
    Private _mainBar As KBotCaptionBar
    Private _activeKey As String = KeyDiverse
    Private _boundDiverse As Boolean
    Private _boundFacturi As Boolean
    Private _boundSalarii As Boolean
    Private _boundBurse As Boolean
    Private _switching As Boolean
    Private _closeAfterCommit As Boolean
    ' Slice AV02-13: the application is on «Toate» and the window has subunits to choose from: it warns and drops the list down once it is shown.
    Private _mustPickSubunit As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_api">The posting API of the two pages of operations.</param>
    ''' <param name="k_sablonApi">The operation templates (the page «Operatii diverse» lists the ones of type A).</param>
    ''' <param name="k_salariiApi">The API of the page «Salarii».</param>
    ''' <param name="k_burseApi">The API of the page «Burse» (slice AV20-08).</param>
    ''' <param name="k_session">The application's session: the year and the subunit of the title bar.</param>
    ''' <param name="k_subunits">Every subunit of the unit; Nothing = not read yet.</param>
    ''' <param name="k_openOperation">Opens the editor of an operation (operation, subunit, year); True = saved. The page «Salarii» uses it.</param>
    ''' <param name="k_mainBar">The application's caption bar: its subunit selector is the one the window shows and picks from.</param>
    Public Sub New(k_api As IOperatiiApi, k_sablonApi As ISablonOperatiiApi, k_salariiApi As ISalariiApi, k_burseApi As IBurseApi, k_gate As ReauthGate, k_session As SessionContext,
                   Optional k_subunits As IReadOnlyList(Of SubunitateInfo) = Nothing,
                   Optional k_openOperation As Func(Of Integer, Integer, Integer, Threading.Tasks.Task(Of Boolean)) = Nothing,
                   Optional k_mainBar As KBotCaptionBar = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_sablonApi)
        ArgumentNullException.ThrowIfNull(k_salariiApi)
        ArgumentNullException.ThrowIfNull(k_burseApi)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        pageSalarii.OpenOperationEditor = k_openOperation   ' slice AV03-06: «Modifica operatie» of the salary operations
        _api = k_api
        _sablonApi = k_sablonApi
        _salariiApi = k_salariiApi
        _burseApi = k_burseApi
        _gate = k_gate
        _session = k_session
        _idSubunitate = _session.IdSubunitate
        _subunits = k_subunits
        _mainBar = k_mainBar
        ShowSubunits()
        _mustPickSubunit = _session.ToateSursele AndAlso Not _idSubunitate.HasValue AndAlso
                           capBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit).Count > 0
        SetCaption()
    End Sub

    ' Slice AV02-12: the window has no list of its own. Its selector holds the choices of the application's one, without «Toate»:
    ' the pages work on ONE subunit. Drawn with a single choice too, so it is there whenever the application's is.
    Private Sub ShowSubunits()
        If _mainBar Is Nothing Then Return
        Dim k_items As List(Of KeyValuePair(Of String, String)) = _mainBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit).
            Where(Function(k_p) Not String.Equals(k_p.Key, SubunitChoice.AllKey, StringComparison.Ordinal)).ToList()
        Dim k_key As String = If(_idSubunitate.HasValue, _idSubunitate.Value.ToString(CultureInfo.InvariantCulture), Nothing)
        If Not k_items.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then k_key = Nothing
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key, p_showSingleChoice:=True)
    End Sub

    ' Slice 0113-05: what the window works on, shown on the application's caption bar while the window is maximised (the
    ' subunit selector itself is taken from the window's own bar, where it can be picked).
    Private ReadOnly Property CaptionYear As Integer? Implements IPopupCaptionContext.CaptionYear
        Get
            Return If(_session Is Nothing, Nothing, CType(_session.An, Integer?))
        End Get
    End Property

    Private ReadOnly Property CaptionSubunitId As Integer? Implements IPopupCaptionContext.CaptionSubunitId
        Get
            Return _idSubunitate
        End Get
    End Property

    ' The first page reads its data once the window is up.
    Private Sub OperatiiSabloaneForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _api Is Nothing Then Return
            EnsureBound(KeyDiverse)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OperatiiSabloaneForm_Load", ex)
        End Try
    End Sub

    ' A page reads its data the first time it is shown, and again after the source changed.
    Private Sub EnsureBound(k_key As String)
        If String.Equals(k_key, KeySalarii, StringComparison.Ordinal) Then
            If _boundSalarii Then Return
            _boundSalarii = True
            pageSalarii.Bind(_salariiApi, _gate, _session, _idSubunitate)
        ElseIf String.Equals(k_key, KeyBurse, StringComparison.Ordinal) Then
            If _boundBurse Then Return
            _boundBurse = True
            pageBurse.Bind(_burseApi, _gate, _session, _idSubunitate)
        ElseIf String.Equals(k_key, KeyFacturi, StringComparison.Ordinal) Then
            If _boundFacturi Then Return
            _boundFacturi = True
            pageFacturi.Bind(_api, _gate, _session, _idSubunitate)
        Else
            If _boundDiverse Then Return
            _boundDiverse = True
            pageDiverse.Bind(_api, _sablonApi, _gate, _session, _idSubunitate)
        End If
    End Sub

    ' UI boundary (event handler): the page in front settles its pending work first; on Cancel the selector stays where it is (it never moves by itself).
    Private Async Sub CapBar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If _session Is Nothing OrElse _mainBar Is Nothing OrElse _switching OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            If String.Equals(e.Key, capBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then Return
                If IsDisposed Then Return
                ' Slice AV02-12: the application's bar takes the pick as one of its own. When it refuses (it says why), the window stays as it was.
                _mainBar.PickSelector(KBotCaptionBar.SelectorSubunit, e.Key)
                If IsDisposed OrElse Not String.Equals(_mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), e.Key, StringComparison.Ordinal) Then Return
                ' The subunit is in force before the selector moves: whoever listens to the bar reads the new one (slice 0113-05).
                _idSubunitate = _session.IdSubunitate
                capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, e.Key)
                ' Every page reads again for the new subunit: the one in front now, the others when they are shown.
                _boundDiverse = False
                _boundFacturi = False
                _boundSalarii = False
                _boundBurse = False
                EnsureBound(_activeKey)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.CapBar_SelectorChanged", ex)
        End Try
    End Sub

    Private ReadOnly Property ActivePage As IOperatiiRibbonPage
        Get
            Select Case _activeKey
                Case KeyFacturi
                    Return pageFacturi
                Case KeySalarii
                    Return pageSalarii
                Case KeyBurse
                    Return pageBurse
                Case Else
                    Return pageDiverse
            End Select
        End Get
    End Property

    Private Sub SetCaption()
        Dim k_year As String = If(_session Is Nothing, String.Empty, " · " & _session.An.ToString(CultureInfo.InvariantCulture))
        Dim k_page As String = If(String.Equals(_activeKey, KeyFacturi, StringComparison.Ordinal), "facturi și plăți",
                                  If(String.Equals(_activeKey, KeySalarii, StringComparison.Ordinal), "salarii",
                                     If(String.Equals(_activeKey, KeyBurse, StringComparison.Ordinal), "burse", "operații diverse")))
        capBar.Text = "K-BOT — Operații contabile · " & k_page & k_year
        Text = capBar.Text
    End Sub

    ' ── The vertical bar ────────────────────────────────────────────────────────

    ' UI boundary (event handler): the page in front settles its pending work first; on Cancel the bar goes back to it.
    Private Async Sub NavOperatii_SelectionChanged(k_key As String) Handles navOperatii.SelectionChanged
        Try
            If _session Is Nothing OrElse _switching OrElse String.Equals(k_key, _activeKey, StringComparison.Ordinal) Then Return
            _switching = True
            Try
                If Not Await ActivePage.CommitAsync().ConfigureAwait(True) Then
                    navOperatii.SelectedKey = _activeKey
                    Return
                End If
                If IsDisposed Then Return
                ShowPage(k_key)
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.NavOperatii_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowPage(k_key As String)
        _activeKey = k_key
        EnsureBound(k_key)
        pageDiverse.Visible = String.Equals(k_key, KeyDiverse, StringComparison.Ordinal)
        pageFacturi.Visible = String.Equals(k_key, KeyFacturi, StringComparison.Ordinal)
        pageSalarii.Visible = String.Equals(k_key, KeySalarii, StringComparison.Ordinal)
        pageBurse.Visible = String.Equals(k_key, KeyBurse, StringComparison.Ordinal)
        SetCaption()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)   ' slice AV02-09: the ribbon follows the page in front
    End Sub

    ' ── Closing ─────────────────────────────────────────────────────────────────

    ' The save cannot be awaited inside FormClosing: the window cancels the closing, settles the page in front, and closes after it.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            ' Slice AV02-09: «Inchide» of the ribbon does not take the focus, so what is still being typed is read first.
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing Then ActivePage.FlushTyped()
            If _session IsNot Nothing AndAlso Not _closeAfterCommit AndAlso e.CloseReason = CloseReason.UserClosing AndAlso ActivePage.HasPending Then
                e.Cancel = True
                CommitThenClose()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OnFormClosing", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub CommitThenClose()
        Try
            If Await ActivePage.CommitAsync().ConfigureAwait(True) AndAlso Not IsDisposed Then
                _closeAfterCommit = True
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.CommitThenClose", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_p As ThemePalette = ThemeManager.Current.Palette
            ' The form background IS the 1px outline of the window (Padding(2)).
            BackColor = k_p.BorderColor
            For Each k_c As Control In {tlyMain, pnlWork, pnlHost}
                k_c.BackColor = ThemeManager.Current.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
