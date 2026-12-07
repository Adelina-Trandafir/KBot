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
''' Slice 03EF-15 (moved out of <see cref="VerconForm"/>, slices 00EF-48 .. 00EF-68): the work of «Trimite la Vercon» without the tree. It shows the lines of the invoices ticked in
''' the host's tree, grouped by invoice, with the account of VERCON proposed on each (or «fără cont» / «NU SE TRIMITE»), the note for the Administrator and the buttons. ALL the lines of
''' an invoice are sent. A sent invoice is shown read-only; while the Administrator has not taken it over, «Retrage de la Vercon» takes it back. Nothing is saved until a button is pressed.
''' The host (<see cref="IVerconHost"/>) owns the tree and the ticks. The rules (who may write, what can be sent, when it can be taken back) are the server's
''' (PYTHON/routes/efactura/primite_vercon.py). Plan: docs/EV_PLAN.md.
''' </summary>
Public Class VerconTrimitereView
    Implements IThemedContainer

    Private Const ColFactura As String = "factura"
    Private Const ColNr As String = "nr"
    Private Const ColDenumire As String = "denumire"
    Private Const ColCant As String = "cant"
    Private Const ColCuTva As String = "cuTva"
    Private Const ColCont As String = "cont"
    Private Const FaraCont As String = "(fără cont)"
    Private Const FaraContGrup As String = "Fără cont"
    ' Slice 00EF-56: a line marked so stays in e-Factura but VERCON never sees it (not in the NIR, not anywhere).
    Private Const NuSeTrimite As String = "NU SE TRIMITE"
    Private Const NuSeTrimiteGrup As String = "Nu se trimit"
    Private Const NotaInitiala As String = "Bifează facturile de trimis (ale unui singur furnizor odată): merg la Vercon cu TOATE liniile lor. Poți alege un cont pentru toate liniile (lângă notă), " &
                                           "pe antetul unei facturi sau pe fiecare linie. O linie fără cont rămâne pentru Administrator. Contul este doar o propunere. " &
                                           "O linie marcată «NU SE TRIMITE» nu ajunge deloc în Vercon (rămâne doar în e-Factura). " &
                                           "Un click pe o factură deja trimisă îi arată liniile; dacă Administratorul nu a preluat-o încă, o poți retrage și apoi trimite în altă parte. " &
                                           "Nu se trimite nimic până nu apeși butonul."
    Private Const NotaUnFurnizor As String = "Se poate trimite un singur furnizor odată: facturile bifate la alți furnizori au fost debifate."
    Private Shared ReadOnly _ro As New CultureInfo("ro-RO")

    ' What a row of the lines grid stands for: the invoice and the line.
    Private NotInheritable Class LineTag
        Public Property IdPrimita As Integer
        Public Property IdLinie As Integer
    End Class

    Private _api As IEFacturaApi
    Private _gate As ReauthGate
    Private _host As IVerconHost
    Private ReadOnly _cts As New CancellationTokenSource()
    ' The notice for the grid when the host took off the ticks of another supplier.
    Private _supplierNote As String = String.Empty
    ' The combo of accounts is being filled by code (its change must not write on the lines).
    Private _comboSync As Boolean
    Private _accountsLoaded As Boolean
    ' The state of each ticked invoice as the server gave it.
    Private ReadOnly _states As New Dictionary(Of Integer, EFacturaVerconStareFactura)()
    ' Face text of an account -> IdMasina, and back; the group (header) of an account.
    Private ReadOnly _idByLabel As New Dictionary(Of String, Integer)(StringComparer.CurrentCultureIgnoreCase)
    Private ReadOnly _labelById As New Dictionary(Of Integer, String)()
    Private ReadOnly _groupById As New Dictionary(Of Integer, String)()
    ' What the accountant picked for a line ({IdLinie -> face text}), kept when the lines grid is filled again.
    Private ReadOnly _choices As New Dictionary(Of Integer, String)()
    Private _items As New List(Of Object)()
    ' Slice 00EF-68: the invoice whose sending is on screen read-only (0 = none; the grid shows the ticked invoices), _view = the grid is in that mode,
    ' _modify = in that mode the sending still waits for the Administrator, so it can be taken back.
    Private _viewId As Integer
    Private _view As Boolean
    Private _wasView As Boolean
    Private _modify As Boolean
    Private _canWrite As Boolean = True
    Private _filling As Boolean
    Private _busy As Boolean
    Private _seq As Integer

    Public Sub New()
        InitializeComponent()
        lblAntet.Text = NotaInitiala
        AddHandler gridLinii.CellValidating, AddressOf GridLinii_CellValidating
        AddHandler gridLinii.CellValueChanged, AddressOf GridLinii_CellValueChanged
        AddHandler gridLinii.GroupHeaderValuePicked, AddressOf GridLinii_GroupHeaderValuePicked
        AddHandler Disposed, AddressOf View_Disposed
    End Sub

    ''' <summary>Gives the view what it needs to work; once, before anything is shown.</summary>
    Friend Sub Initialize(k_api As IEFacturaApi, k_gate As ReauthGate, k_host As IVerconHost)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_host)
        _api = k_api
        _gate = k_gate
        _host = k_host
    End Sub

    Private Sub View_Disposed(sender As Object, e As EventArgs)
        Try
            _cts.Cancel()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.View_Disposed", ex)
        End Try
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
        Catch ex As Exception
            GlobalErrorLog.Write("VerconTrimitereView.ApplyTheme", ex)
        End Try
    End Sub

    Friend ReadOnly Property Busy As Boolean
        Get
            Return _busy
        End Get
    End Property

    ''' <summary>A sent invoice is on screen read-only.</summary>
    Friend ReadOnly Property ViewingSent As Boolean
        Get
            Return _viewId <> 0
        End Get
    End Property

    ''' <summary>Reads the accounts of VERCON once. Boundary: throws (the host says what went wrong).</summary>
    Friend Async Function LoadAccountsAsync() As Task
        If _accountsLoaded Then Return
        Dim k_tree As List(Of EFacturaVerconGestiune) = Await _gate.RunAsync(Function() _api.GetVerconConturiAsync(_cts.Token)).ConfigureAwait(True)
        If IsDisposed Then Return
        BuildChoices(k_tree)
        _accountsLoaded = True
    End Function

    ''' <summary>The ticks of the host changed: the grid goes back to the ticked invoices. <paramref name="k_supplierNote"/>: ticks the host took off.</summary>
    Friend Async Function TicksChangedAsync(k_supplierNote As String) As Task
        _viewId = 0
        _supplierNote = If(k_supplierNote, String.Empty)
        _host.VerconTicksRead()
        Await SyncTicksAsync().ConfigureAwait(True)
    End Function

    ''' <summary>The list of the host was read again: what was read about the invoices is old.</summary>
    Friend Sub ForgetStates()
        CaptureChoices()
        _states.Clear()
        _viewId = 0
    End Sub

    Friend Sub ShowNotice(k_text As String, k_kind As NoticeKind)
        ntfMesaj.Show(k_text, k_kind)
        ntfMesaj.Visible = True
    End Sub

    Friend Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        gridLinii.Enabled = Not k_busy
        txtNota.Enabled = Not k_busy
        _host?.VerconBusyChanged(k_busy)
        RefreshButtons()
    End Sub

    Private Shared Function Fmt(k_value As Decimal) As String
        Return k_value.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    ' Reads the sending of an invoice from the server (the Administrator may have taken it over since the tree was built) and shows it read-only.
    Friend Async Function ShowSentAsync(k_idPrimita As Integer) As Task
        Dim k_mySeq As Integer = Interlocked.Increment(_seq)
        CaptureChoices()
        Dim k_state As EFacturaVerconStareFactura = Await _gate.RunAsync(Function() _api.GetVerconAsync(k_idPrimita, _cts.Token)).ConfigureAwait(True)
        If IsDisposed OrElse k_mySeq <> _seq Then Return
        Dim k_active As Boolean = k_state.Trimitere IsNot Nothing AndAlso
            (String.Equals(k_state.Trimitere.Stare, EFacturaVerconStare.Trimisa, StringComparison.Ordinal) OrElse
             String.Equals(k_state.Trimitere.Stare, EFacturaVerconStare.Preluata, StringComparison.Ordinal) OrElse
             String.Equals(k_state.Trimitere.Stare, EFacturaVerconStare.Partiala, StringComparison.Ordinal))
        If k_active Then
            _states(k_idPrimita) = k_state
            _viewId = k_idPrimita
            FillGrid()
            Return
        End If
        ' It is not sent any more (taken back or sent back meanwhile): the tree is read again, so the invoice is free to tick.
        _states.Remove(k_idPrimita)
        _viewId = 0
        Await _host.VerconRefreshTreeAsync().ConfigureAwait(True)
        If IsDisposed Then Return
        FillGrid()
    End Function

    ' Reads the state of every ticked invoice not known yet, then fills the lines grid. A newer tick makes this run stop (the newer one finishes the work).
    Private Async Function SyncTicksAsync() As Task
        Dim k_mySeq As Integer = Interlocked.Increment(_seq)
        CaptureChoices()
        For Each k_id As Integer In _host.VerconTickedIds()
            If _states.ContainsKey(k_id) Then Continue For
            Dim k_one As Integer = k_id
            Try
                Dim k_state As EFacturaVerconStareFactura = Await _gate.RunAsync(Function() _api.GetVerconAsync(k_one, _cts.Token)).ConfigureAwait(True)
                If IsDisposed OrElse k_mySeq <> _seq Then Return
                _states(k_id) = k_state
            Catch ex As ApiException
                GlobalErrorLog.Write("VerconForm.SyncTicksAsync", ex)
                _host.VerconUntick(k_id)
                ShowNotice(ex.Message, NoticeKind.Error)
            End Try
        Next
        If IsDisposed OrElse k_mySeq <> _seq Then Return
        _host.VerconTicksRead()
        FillGrid()
    End Function

    ' ── The tree of accounts ────────────────────────────────────────────────────

    ' The items of the combo: first «fără cont» (plain), then the accounts under their gestiune. The face text of an account says where it is (it is also what the typed search matches).
    Private Sub BuildChoices(k_tree As List(Of EFacturaVerconGestiune))
        _idByLabel.Clear()
        _labelById.Clear()
        _groupById.Clear()
        _items = New List(Of Object) From {New KBotComboGroupedItem(FaraCont, String.Empty, String.Empty, Nothing),
                                           New KBotComboGroupedItem(NuSeTrimite, String.Empty, String.Empty, Nothing)}
        For Each k_g As EFacturaVerconGestiune In k_tree
            Dim k_group As String = If(String.IsNullOrWhiteSpace(k_g.Subunitate) OrElse String.Equals(k_g.Subunitate, k_g.Gestiune, StringComparison.CurrentCultureIgnoreCase),
                                       k_g.Gestiune, $"{k_g.Subunitate} / {k_g.Gestiune}")
            For Each k_c As EFacturaVerconCont In k_g.Conturi
                Dim k_label As String = $"{k_group} / {k_c.Masina}"
                If _idByLabel.ContainsKey(k_label) Then k_label &= $" (#{k_c.IdMasina.ToString(CultureInfo.InvariantCulture)})"
                _idByLabel(k_label) = k_c.IdMasina
                _labelById(k_c.IdMasina) = k_label
                _groupById(k_c.IdMasina) = k_group
                _items.Add(New KBotComboGroupedItem(k_label, k_group, k_c.Masina, k_c.IdMasina))
            Next
        Next
        gridLinii.Column(ColCont).ComboItems = _items
        ' The combo beside the note offers the same items; it starts with nothing picked.
        _comboSync = True
        Try
            cmbCont.Items.Clear()
            cmbCont.Items.AddRange(_items)
            cmbCont.SelectedIndex = -1
        Finally
            _comboSync = False
        End Try
    End Sub

    ' The account the combo beside the note holds: the face text of the picked item; «fără cont» while nothing is picked.
    Private Function ComboAccount() As String
        If cmbCont.SelectedIndex < 0 Then Return FaraCont
        Return Convert.ToString(cmbCont.SelectedItem, CultureInfo.InvariantCulture)
    End Function

    ' The IdMasina a cell stands for: Nothing for «fără cont» (or text that is not an account).
    Private Function AccountOf(k_cell As Object) As Integer?
        Dim k_text As String = Convert.ToString(k_cell, CultureInfo.InvariantCulture)
        Dim k_id As Integer
        If Not String.IsNullOrWhiteSpace(k_text) AndAlso _idByLabel.TryGetValue(k_text, k_id) Then Return k_id
        Return Nothing
    End Function

    ' The cell holds «NU SE TRIMITE»: the line is not sent to VERCON at all.
    Private Shared Function IsExcluded(k_cell As Object) As Boolean
        Return String.Equals(Convert.ToString(k_cell, CultureInfo.InvariantCulture), NuSeTrimite, StringComparison.CurrentCultureIgnoreCase)
    End Function

    ' ── The lines (right) ───────────────────────────────────────────────────────

    Private Shared Function GroupText(k_f As EFacturaVerconFactura) As String
        Dim k_day As String = If(k_f.DataFact.HasValue, k_f.DataFact.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), "fără dată")
        Return $"{k_f.NrFact} / {k_day} · {k_f.Furnizor}"
    End Function

    ' Keeps what is in the cells (the accounts chosen so far), so the grid can be filled again without losing them.
    Private Sub CaptureChoices()
        ' The grid of a sent invoice shows what was sent, not choices of the accountant.
        If _view Then Return
        For Each k_row As KBotDataRow In gridLinii.Rows
            Dim k_tag As LineTag = TryCast(k_row.Tag, LineTag)
            If k_tag IsNot Nothing Then _choices(k_tag.IdLinie) = Convert.ToString(k_row(ColCont), CultureInfo.InvariantCulture)
        Next
    End Sub

    Private Shared Function NirNumber(k_d As EFacturaVerconDuplicat) As String
        Dim k_number As String = If(k_d.Numar.HasValue, k_d.Numar.Value.ToString(CultureInfo.InvariantCulture), "?")
        If k_d.NumarSub.HasValue AndAlso k_d.NumarSub.Value <> 0 Then k_number &= "." & k_d.NumarSub.Value.ToString("00", CultureInfo.InvariantCulture).TrimEnd("0"c)
        Return k_number
    End Function

    Private Shared Function StateText(k_t As EFacturaVerconTrimitere) As String
        Select Case k_t.Stare
            Case EFacturaVerconStare.Trimisa : Return If(k_t.Revenita, "trimisă din nou (NIR anulat)", "trimisă")
            Case EFacturaVerconStare.Preluata : Return "preluată într-un NIR"
            Case EFacturaVerconStare.Partiala : Return "asociată parțial în NIR-uri"
            Case EFacturaVerconStare.Returnata : Return "returnată"
            Case Else : Return "retrasă"
        End Select
    End Function

    ' Puts the lines on screen: those of the ticked invoices, or (_viewId) those of ONE sent invoice, read-only. An invoice that cannot be sent (sent already,
    ' no supplier among the partners, ...) is named in the notice and left out.
    Private Sub FillGrid()
        Dim k_notes As New List(Of String)()
        Dim k_ids As List(Of Integer)
        _view = _viewId <> 0 AndAlso _states.ContainsKey(_viewId)
        If _view Then
            k_ids = New List(Of Integer) From {_viewId}
        Else
            _viewId = 0
            k_ids = _host.VerconTickedIds().Where(Function(k_x) _states.ContainsKey(k_x)).ToList()
        End If
        _canWrite = k_ids.All(Function(k_x) _states(k_x).PoateScrie)
        _modify = _view AndAlso _states(_viewId).Trimitere IsNot Nothing AndAlso
                  String.Equals(_states(_viewId).Trimitere.Stare, EFacturaVerconStare.Trimisa, StringComparison.Ordinal)
        gridLinii.ReadOnlyGrid = _view
        _filling = True
        gridLinii.BeginUpdate()
        Try
            gridLinii.ClearRows()
            If Not _canWrite AndAlso Not _view Then k_notes.Add("Numai un utilizator cu rolul «Contabil» poate trimite facturi la Vercon.")
            For Each k_id As Integer In k_ids
                Dim k_state As EFacturaVerconStareFactura = _states(k_id)
                Dim k_name As String = k_state.Factura.NrFact
                If _view Then
                    k_notes.Add(ViewNotice(k_state))
                Else
                    If k_state.Trimitere IsNot Nothing Then
                        k_notes.Add($"Factura {k_name} este deja trimisă la Vercon (stare: {StateText(k_state.Trimitere)}); nu se trimite din nou.")
                        Continue For
                    End If
                    If Not k_state.PoateTrimite Then
                        k_notes.Add($"Factura {k_name} nu se poate trimite: {k_state.Motiv}")
                        Continue For
                    End If
                    For Each k_d As EFacturaVerconDuplicat In k_state.Duplicate
                        k_notes.Add($"Atenție: factura {k_name} pare deja înregistrată în Vercon (NIR {NirNumber(k_d)}, {k_d.Gestiune}).")
                    Next
                End If
                Dim k_group As String = GroupText(k_state.Factura)
                For Each k_l As EFacturaVerconLinie In k_state.Linii
                    Dim k_row As KBotDataRow = gridLinii.AddRow()
                    k_row.Tag = New LineTag() With {.IdPrimita = k_id, .IdLinie = k_l.IdLinie}
                    k_row(ColFactura) = k_group
                    k_row(ColNr) = k_l.NrLinie
                    k_row(ColDenumire) = k_l.Denumire
                    k_row(ColCant) = $"{k_l.Cant.ToString("N2", CultureInfo.CurrentCulture)} {k_l.Unit}".Trim()
                    k_row(ColCuTva) = CDbl(k_l.ValoareCuTva)
                    Dim k_label As String = Nothing
                    If _view Then
                        ' What went to Vercon: the account proposed on this line, «NU SE TRIMITE», or none.
                        If k_l.NuSeTrimite Then
                            k_row(ColCont) = NuSeTrimite
                        ElseIf k_l.IdMasina.HasValue AndAlso _labelById.TryGetValue(k_l.IdMasina.Value, k_label) Then
                            k_row(ColCont) = k_label
                        ElseIf k_l.IdMasina.HasValue AndAlso Not String.IsNullOrWhiteSpace(k_l.Cont) Then
                            k_row(ColCont) = If(String.IsNullOrWhiteSpace(k_l.Gestiune), k_l.Cont, $"{k_l.Gestiune} / {k_l.Cont}")
                        Else
                            k_row(ColCont) = FaraCont
                        End If
                    ElseIf _choices.TryGetValue(k_l.IdLinie, k_label) Then
                        k_row(ColCont) = k_label
                    Else
                        ' A line that has no choice yet takes the account held in the combo beside the note (none picked = «fără cont»).
                        k_row(ColCont) = ComboAccount()
                    End If
                Next
            Next
        Finally
            gridLinii.EndUpdate()
            _filling = False
        End Try
        ApplyMode(k_ids)
        If _supplierNote.Length > 0 Then
            k_notes.Add(_supplierNote)
            _supplierNote = String.Empty
        End If
        If k_notes.Count > 0 Then
            ShowNotice(String.Join(vbCrLf, k_notes), If(Not _view AndAlso (gridLinii.RowCount = 0 OrElse Not _canWrite), NoticeKind.Error, NoticeKind.Warning))
        Else
            ntfMesaj.Visible = False
        End If
        UpdateSummary()
        RefreshButtons()
    End Sub

    ' What the notice says on top of a sent invoice shown read-only: where it is, and what can be done.
    Private Function ViewNotice(k_state As EFacturaVerconStareFactura) As String
        Dim k_id As Integer = k_state.Factura.IdPrimita
        Dim k_where As String = _host.VerconStateText(k_id)
        If k_where.Length = 0 AndAlso k_state.Trimitere IsNot Nothing Then k_where = StateText(k_state.Trimitere)
        Dim k_name As String = k_state.Factura.NrFact
        If _modify Then
            Return $"Factura {k_name} este trimisă la Vercon: {k_where}. Nu se mai poate trimite din nou. Dacă vrei s-o trimiți în altă parte (alt cont, altă gestiune), apasă «Retrage de la Vercon» și apoi trimite-o."
        End If
        Return $"Factura {k_name} este trimisă la Vercon: {k_where}. Administratorul a preluat-o, deci nu se mai poate retrage."
    End Function

    ' What the mode shows: the button that takes the invoice back, the note (the one of the sending, read-only, while a sent invoice is on screen).
    Private Sub ApplyMode(k_ids As List(Of Integer))
        btnRetrage.Visible = _modify
        If _view Then
            Dim k_sending As EFacturaVerconTrimitere = _states(k_ids(0)).Trimitere
            txtNota.Text = If(k_sending Is Nothing, String.Empty, k_sending.Observatie)
            txtNota.ReadOnly = True
            txtNota.Enabled = Not _busy
        ElseIf _wasView Then
            txtNota.Text = String.Empty
            txtNota.ReadOnly = False
            txtNota.Enabled = Not _busy
        End If
        _wasView = _view
    End Sub

    ' The line at the bottom: where the lines go (per gestiune of the proposed accounts) and how many have no account.
    Private Sub UpdateSummary()
        Dim k_order As New List(Of String)()
        Dim k_count As New Dictionary(Of String, Integer)(StringComparer.CurrentCultureIgnoreCase)
        Dim k_sum As New Dictionary(Of String, Decimal)(StringComparer.CurrentCultureIgnoreCase)
        For Each k_row As KBotDataRow In gridLinii.Rows
            Dim k_id As Integer? = AccountOf(k_row(ColCont))
            Dim k_group As String = If(IsExcluded(k_row(ColCont)), NuSeTrimiteGrup, FaraContGrup)
            If k_id.HasValue Then
                Dim k_g As String = Nothing
                If _groupById.TryGetValue(k_id.Value, k_g) Then k_group = k_g
            End If
            If Not k_count.ContainsKey(k_group) Then
                k_order.Add(k_group)
                k_count(k_group) = 0
                k_sum(k_group) = 0D
            End If
            k_count(k_group) += 1
            Dim k_value As Double
            If Double.TryParse(Convert.ToString(k_row(ColCuTva), CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, k_value) Then k_sum(k_group) += CDec(k_value)
        Next
        If k_order.Count = 0 Then
            lblRezumat.Text = String.Empty
            Return
        End If
        ' The accounts by name, then «Fără cont», then «Nu se trimit» last.
        Dim k_rank As Func(Of String, Integer) = Function(k_g) If(String.Equals(k_g, NuSeTrimiteGrup, StringComparison.Ordinal), 2,
                                                                  If(String.Equals(k_g, FaraContGrup, StringComparison.Ordinal), 1, 0))
        k_order.Sort(Function(k_a, k_b)
                         If k_rank(k_a) <> k_rank(k_b) Then Return k_rank(k_a).CompareTo(k_rank(k_b))
                         Return String.Compare(k_a, k_b, StringComparison.CurrentCultureIgnoreCase)
                     End Function)
        lblRezumat.Text = "Unde merg liniile: " & String.Join("  ·  ", k_order.Select(
            Function(k_g) $"{k_g}: {k_count(k_g)} {If(k_count(k_g) = 1, "linie", "linii")}, {Fmt(k_sum(k_g))} lei"))
    End Sub

    ' How many invoices have lines in the grid now.
    Private Function InvoiceCount() As Integer
        Dim k_set As New HashSet(Of Integer)()
        For Each k_row As KBotDataRow In gridLinii.Rows
            Dim k_tag As LineTag = TryCast(k_row.Tag, LineTag)
            If k_tag IsNot Nothing Then k_set.Add(k_tag.IdPrimita)
        Next
        Return k_set.Count
    End Function

    Private Sub RefreshButtons()
        Dim k_count As Integer = If(_busy, 0, InvoiceCount())
        ' A sent invoice on screen cannot be sent again: only «Retrage» works, and only while the Administrator has not taken it over.
        btnTrimite.Enabled = Not _view AndAlso k_count > 0 AndAlso _canWrite AndAlso Not _busy
        btnRetrage.Enabled = _modify AndAlso _canWrite AndAlso Not _busy
        cmbCont.Enabled = Not _view AndAlso _canWrite AndAlso Not _busy
        btnTrimite.Text = If(Not _view AndAlso k_count > 0, $"Trimite la Vercon ({k_count})", "Trimite la Vercon")
    End Sub

End Class
