Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV03-04 -- the «Salarii» page (the Access forms Salarii2015 and, AV03-06, Salarii2019): on the left the tree of the saved pay rolls, on the right
''' the chosen one: the ANG grid and, under it, the VA / PC / PN rows of the chosen article (picked in a horizontal list, AV03-12). Only the amounts are
''' written. Every calculation and every question about the booked operations comes from the server, as soon as a row is changed.
''' «Stat nou», «Salveaza», «Renunta», «Modifica denumire» and «Sterge stat» are in the ribbon of the main window. The bars above the two grids hold the
''' accounting documents of the pay roll (.Documente.vb). The operations view (.Operatii.vb) is kept but put away.
''' Files: .vb (data and state), .Arbore.vb (the tree), .Grids.vb (what the grids show, the keys), .Calcul.vb (an amount written),
''' .Salvare.vb (save, give up, rename, delete), .Documente.vb (the bars of documents), .Operatii.vb (the operations view), .Ribbon.vb.
''' </summary>
Public Class SalariiPage
    Implements IThemedControl, ISablonRibbonPage

    Private Const Titlu As String = "Salarii"
    Private Const MesajAlegeti As String = "Alegeți un stat în arbore sau apăsați «Stat nou»."

    Private _api As ISalariiApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer
    Private _bound As Boolean
    Private _busy As Boolean
    Private _filling As Boolean
    Private _dirty As Boolean
    Private _salvareIncerta As Boolean
    Private _context As SalariiContext
    Private _stat As SalariiStat
    Private ReadOnly _randuri As New Dictionary(Of String, SalariiRand)(StringComparer.Ordinal)
    ' The questions about the operations answered «yes» since the load.
    Private ReadOnly _confirmari As New HashSet(Of String)(StringComparer.Ordinal)

    Public Sub New()
        InitializeComponent()
        gridLinii.Column(ColSuma).AggregateRowFilter = AddressOf CountsInTotal
        gridAng.CellTooltipTextProvider = Function(k_column, k_row) TooltipOf(gridAng, k_column, k_row)
        gridLinii.CellTooltipTextProvider = Function(k_column, k_row) TooltipOf(gridLinii, k_column, k_row)
    End Sub

    ''' <summary>Hands the page what it needs and reads the forms and the tree of pay rolls. UI boundary: a failure is shown in the status line.</summary>
    ''' <param name="k_idSubunitate">The subunit in force; Nothing = none (the page stays locked and says so).</param>
    Public Async Sub Bind(k_api As ISalariiApi, k_gate As ReauthGate, k_session As SessionContext, k_idSubunitate As Integer?)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_gate)
            ArgumentNullException.ThrowIfNull(k_session)
            _api = k_api
            _gate = k_gate
            _session = k_session
            _bound = False
            _context = Nothing
            CloseOperations()
            ResetStat()
            BuildTree()
            If Not k_idSubunitate.HasValue Then
                SetStatus("Sursa/Sectorul ales nu are nicio subunitate: statele aparțin unei subunități. Creați-o în «Plan de conturi».")
                Return
            End If
            _idSubunitate = k_idSubunitate.Value
            _bound = True
            Await LoadContextAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Bind", ex)
        End Try
    End Sub

    ' The forms of the year and the tree of the saved pay rolls. What was open in the tree stays open.
    Private Async Function LoadContextAsync() As Task
        Try
            SetBusy(True)
            SetStatus("Se încarcă…")
            Dim k_context As SalariiContext = Await _gate.RunAsync(
                Function() _api.GetSalariiContextAsync(_idSubunitate, _session.An, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _context = k_context
            BuildTree()
            SetStatus(If(_stat IsNot Nothing, BaseStatus(),
                         If(k_context.State.Count = 0, "Subunitatea nu are state de salarii salvate. Apăsați «Stat nou».", MesajAlegeti)))
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.LoadContextAsync", ex)
            If Not IsDisposed Then SetStatus(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.LoadContextAsync", ex)
            If Not IsDisposed Then SetStatus("Datele nu au putut fi citite. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' The saved pay roll with this number, as the tree knows it; Nothing = it is not there any more.
    Private Function EntryOf(k_idStat As Integer) As SalariiStatArbore
        Return _context?.State.FirstOrDefault(Function(k_s) k_s.Antet.IdStat.GetValueOrDefault() = k_idStat)
    End Function

    Private Async Function OpenStatAsync(k_idStat As Integer) As Task
        Dim k_entry As SalariiStatArbore = EntryOf(k_idStat)
        If k_entry Is Nothing Then
            SyncSelection()
            Return
        End If
        Await LoadStatAsync(k_entry.Antet).ConfigureAwait(True)
    End Function

    ' A saved pay roll or a new one. The one on screen stays until the new one has arrived.
    Private Async Function LoadStatAsync(k_request As SalariiAntet) As Task
        If Not _bound OrElse _busy Then Return
        Try
            CloseOperations()
            SetBusy(True)
            SetStatus("Se încarcă statul…")
            Dim k_loaded As SalariiStat = Await _gate.RunAsync(
                Function() _api.GetStatSalariiAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            ' The server holds no explanation for a pay roll not saved yet: it is the one written in the box.
            If Not k_loaded.Antet.IdStat.HasValue Then k_loaded.Antet.Explicatie = k_request.Explicatie
            ShowStat(k_loaded)
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.LoadStatAsync", ex)
            If Not IsDisposed Then
                SetStatus(ex.Message)
                KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.LoadStatAsync", ex)
            If Not IsDisposed Then SetStatus("Statul nu a putut fi încărcat. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then
                SetBusy(False)
                SyncSelection()
            End If
        End Try
    End Function

    Private Sub ShowStat(k_loaded As SalariiStat)
        _stat = k_loaded
        _dirty = False
        _salvareIncerta = False
        _confirmari.Clear()
        _randuri.Clear()
        For Each k_article As SalariiArticol In k_loaded.Articole
            For Each k_row As SalariiRand In k_article.Randuri
                _randuri(k_row.Cheie) = k_row
            Next
        Next
        ForgetDocuments()
        _filling = True
        Try
            chkZecimale.Checked = k_loaded.Antet.Zecimale = 2
        Finally
            _filling = False
        End Try
        Dim k_left As Integer = k_loaded.LasateAfara.Count
        btnLasate.Text = $"Articole lăsate afară ({k_left})"
        btnLasate.Visible = k_left > 0
        FillArticles()
        LoadDocumentBars()
        If k_loaded.Articole.Count = 0 Then
            SetStatus("Statul nu are niciun articol: verificați șablonul de salarii.")
        ElseIf Not k_loaded.Antet.IdStat.HasValue Then
            SetStatus(BaseStatus())
        End If
    End Sub

    ' What the status line says when no row has anything to say: a new pay roll is named, so it is known which one is on screen.
    Private Function BaseStatus() As String
        If _stat Is Nothing OrElse _stat.Antet.IdStat.HasValue Then Return String.Empty
        Return $"Stat nou, nesalvat: {FormCode(_stat.Antet.ClsfF)} · {MonthCaption(_stat.Antet.Luna, _stat.Antet.An)}."
    End Function

    ' Nothing loaded: the right side is empty.
    Private Sub ResetStat()
        _stat = Nothing
        _dirty = False
        _salvareIncerta = False
        _confirmari.Clear()
        _randuri.Clear()
        ClearGrids()
        ForgetDocuments()
        LoadDocumentBars()
        _filling = True
        Try
            chkZecimale.Checked = False
        Finally
            _filling = False
        End Try
        btnLasate.Visible = False
        SyncSelection()
        RefreshState()
    End Sub

    ' UI boundary (button).
    Private Sub BtnLasate_Click(sender As Object, e As EventArgs) Handles btnLasate.Click
        Try
            If _stat Is Nothing Then Return
            Dim k_lines As IEnumerable(Of String) = _stat.LasateAfara.Select(Function(k_l) $"{k_l.Clasificatie} {k_l.Explicatie}: {k_l.Motiv}")
            KBotMessage.Show(Me, String.Join(vbLf, k_lines), "Articole lăsate afară", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.BtnLasate_Click", ex)
        End Try
    End Sub

    ' ── State of the controls ───────────────────────────────────────────────────

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        RefreshState()
    End Sub

    ' What can be used now: the grids once a pay roll is loaded. The tree stays as it is (a click while busy does nothing).
    Private Sub RefreshState()
        Dim k_loaded As Boolean = _stat IsNot Nothing
        gridAng.Enabled = Not _busy
        gridLinii.Enabled = Not _busy
        ' Over the operations, «Numerar» only for a pay roll that has it.
        Dim k_pn As Boolean = InOperations AndAlso EntryOf(_opStat.Value) IsNot Nothing AndAlso EntryOf(_opStat.Value).ArePn
        For Each k_fel As String In {FelVa, FelPc, FelPn}
            navFel.SetItemEnabled(k_fel, Not _busy AndAlso (k_loaded OrElse (InOperations AndAlso (k_pn OrElse k_fel <> FelPn))))
        Next
        EnableBar(navDocAng)
        EnableBar(navDocFel)
        ShowTopBar()
        chkZecimale.Enabled = k_loaded AndAlso Not _busy AndAlso Not _stat.Antet.IdStat.HasValue
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)   ' the buttons are in the ribbon
    End Sub

    Private Sub SetStatus(k_text As String)
        lblStare.Text = If(k_text, String.Empty)
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
            For Each k_c As Control In New Control() {splitPagina, splitGrile, splitAngajamente, splitVedere,
                                                       splitFeluri, tlyTotaluri, tlyJos}
                k_c.BackColor = k_scheme.PanelBack()
            Next
            lblStare.ForeColor = k_scheme.Palette.TextDimColor
            ShowTotals()
            BuildTree()   ' the colour of a pay roll with differences comes from the theme
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ApplyTheme", ex)
        End Try
    End Sub

End Class
