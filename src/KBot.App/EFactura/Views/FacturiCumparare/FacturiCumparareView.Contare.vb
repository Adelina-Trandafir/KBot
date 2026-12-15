Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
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

' Slice 01EF-02 / 01EF-07 -- the first view of the bar, «Contari» (window with all the invoices only). It starts from the menu of an invoice, «Adaugă operații contabile»: that
' invoice is ticked, the page is filled with it and ONLY the other invoices of the same supplier get a tick box (the suppliers have none). At least one invoice stays ticked
' («Renunță» takes all off). Every change of the ticks, of the classification, of the templates or of a value to pay asks the server to calculate again and the page shows the answer.
Partial Public Class FacturiCumparareView

    Private _contareSeq As Integer
    Private _contareSupplier As String = String.Empty
    Private _contareClsf As Integer?
    Private _contareE As Integer?
    Private _contareP As Integer?
    Private _contareENone As Boolean   ' slice 04EF-01: the evidence template was taken off -> payment only
    Private _contarePartner As Integer?
    Private _contarePartnerAsked As Boolean
    ' Slice AV19-01: the angajament code and the supplier's account the operator chose (Nothing = the server's proposal).
    Private _contareCod As Integer?
    Private _contareCont As Integer?
    Private ReadOnly _contarePlatit As New Dictionary(Of Integer, Decimal)()
    Private _contareUltim As EFacturaContariRaspuns
    Private _subunitHost As ISubunitHost
    Private _contareSalveaza As Boolean

    ''' <summary>Slice 01EF-02: the main window, which holds the subunit in force (the selector of the title bar is the application's). «Contari» books in that subunit and recalculates when it changes.</summary>
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SubunitHost As ISubunitHost
        Get
            Return _subunitHost
        End Get
        Set(k_value As ISubunitHost)
            If _subunitHost IsNot Nothing Then RemoveHandler _subunitHost.SubunitPicked, AddressOf HostSubunitPicked
            _subunitHost = k_value
            If _subunitHost IsNot Nothing Then AddHandler _subunitHost.SubunitPicked, AddressOf HostSubunitPicked
        End Set
    End Property

    ' The operator picked a subunit in the title bar (the selector has already moved). The classifications offered are those of the source of the subunit, so the choices
    ' made so far are dropped and the page is calculated again. UI boundary (async Sub): logs and swallows.
    Private Async Sub HostSubunitPicked(k_key As String)
        Try
            If Not Visible OrElse Not InContare Then Return
            _contareClsf = Nothing
            _contareCod = Nothing
            _contareCont = Nothing
            _contareE = Nothing
            _contareP = Nothing
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.HostSubunitPicked", ex)
        End Try
    End Sub

    Private ReadOnly Property InContare As Boolean
        Get
            Return arbore.TickMode = EFacturaTickMode.Contare
        End Get
    End Property

    ' «Contari» came on screen or left it. UI boundary: logs and swallows.
    Private Sub ContareShownChanged()
        Try
            If InContare Then
                ' Nothing ticked: when the invoice shown already has operations they are shown (slice 03EF-13).
                Dim k_ignored As Task = If(arbore.ContareCount > 0, RefreshContareAsync(), ShowBookedAsync())   ' never throws: it reports into the page
            Else
                _contareSeq += 1
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.ContareShownChanged", ex)
        End Try
    End Sub

    ' UI boundary: «Adaugă operații contabile» of the tree.
    Private Async Sub Arbore_AccountingRequested(k_p As EFacturaPrimita) Handles arbore.AccountingRequested
        Try
            Await StartContareAsync(k_p).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_AccountingRequested", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): the ticks of «Contari» or of «Recepții» changed.
    Private Async Sub Arbore_TicksChanged() Handles arbore.TicksChanged
        Try
            If _receptiiWide Then
                Await ApplyReceptiiSetAsync().ConfigureAwait(True)
            ElseIf InContare Then
                _contarePartnerAsked = False   ' a new set of ticks: an unresolved partner is asked again
                Await RefreshContareAsync().ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Arbore_TicksChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The menu «Adaugă operații contabile» of an invoice (slice 01EF-07): anything ticked before is dropped, this invoice becomes the only tick, its supplier is the one being
    ''' booked, the page «Contări» is shown and filled, and the other invoices of the supplier get their tick boxes. UI boundary: logs and swallows.
    ''' </summary>
    Private Async Function StartContareAsync(k_p As EFacturaPrimita) As Task
        Try
            ClearTicks()
            arbore.StartContare(k_p)
            _contareSupplier = EFacturaTree.SupplierKey(k_p)
            If Not InContare Then
                ' The page comes on screen: the tree is rebuilt with the boxes and the tick, and the page asks for the calculation.
                detalii.navDetaliu.SelectedKey = FacturiCumparareDetaliiView.ViewContare
                ShowPage(FacturiCumparareDetaliiView.ViewContare)
                Return
            End If
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.StartContareAsync", ex)
        End Try
    End Function

    Private Function SubunitInForce() As Integer?
        Return If(_subunitHost Is Nothing, CType(Nothing, Integer?), _subunitHost.CurrentSubunitId)
    End Function

    Private Sub ResetContare()
        _contareSeq += 1
        _contareUltim = Nothing
        arbore.ClearContareTicks()
        _contareSupplier = String.Empty
        ResetContareChoices()
        detalii.pgContare.ShowEmpty()
        NotifyContare()
    End Sub

    Private Sub ResetContareChoices()
        _contareClsf = Nothing
        _contareE = Nothing
        _contareP = Nothing
        _contareENone = False
        _contarePartner = Nothing
        _contarePartnerAsked = False
        _contareCod = Nothing
        _contareCont = Nothing
        _contarePlatit.Clear()
    End Sub

    ''' <summary>Asks the server for the calculation of the ticked invoices and puts it on the page; a failure becomes a line on the page and in the notice. Never throws.</summary>
    Private Async Function RefreshContareAsync() As Task
        Try
            Dim k_ids As List(Of Integer) = arbore.ContareIds()
            If k_ids.Count = 0 Then
                _contareSeq += 1
                _contareSupplier = String.Empty
                ResetContareChoices()
                detalii.pgContare.ShowEmpty()
                arbore.ApplyContareBoxes()
                Return
            End If
            Dim k_supplier As String = arbore.SupplierKeyOf(k_ids(0))
            If Not String.Equals(k_supplier, _contareSupplier, StringComparison.Ordinal) Then
                ResetContareChoices()
                _contareSupplier = k_supplier
            End If
            Dim k_mySeq As Integer = Interlocked.Increment(_contareSeq)
            Dim k_answer As EFacturaContariRaspuns = Await AskContareAsync(k_ids).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _contareSeq Then Return
            ' The partner is found by tax code only; when several have it the operator picks (once per set of ticks). Closing the box leaves the page with the blocking warning.
            If Not k_answer.PartenerGasit AndAlso k_answer.Parteneri.Count > 1 AndAlso Not _contarePartnerAsked Then
                _contarePartnerAsked = True
                Using k_dialog As New AlegePartenerForm("Contări", $"facturile furnizorului {k_answer.FurnizorDenumire}", k_answer.FurnizorCui, k_answer.Parteneri)
                    If k_dialog.ShowDialog(FindForm()) = DialogResult.OK AndAlso k_dialog.Selected IsNot Nothing Then
                        _contarePartner = k_dialog.Selected.IdPartener
                        k_answer = Await AskContareAsync(k_ids).ConfigureAwait(True)
                    End If
                End Using
                If IsDisposed OrElse k_mySeq <> _contareSeq Then Return
            End If
            ' The first answer for a supplier may suggest a classification (the only one fitting): it is taken and the page is calculated once more.
            If Not _contareClsf.HasValue AndAlso k_answer.ClasificatieSugerata.HasValue Then
                _contareClsf = k_answer.ClasificatieSugerata
                k_answer = Await AskContareAsync(k_ids).ConfigureAwait(True)
                If IsDisposed OrElse k_mySeq <> _contareSeq Then Return
            End If
            _contareE = k_answer.IdSablonE
            _contareP = k_answer.IdSablonP
            For Each k_row As EFacturaContariRand In k_answer.Evidenta
                If _contarePlatit.ContainsKey(k_row.IdPrimita) Then _contarePlatit(k_row.IdPrimita) = k_row.Platit
            Next
            _contareUltim = k_answer
            detalii.pgContare.ShowResult(k_answer)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.RefreshContareAsync", ex)
            detalii.pgContare.ShowEmpty()
            ShowProblem(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.RefreshContareAsync", ex)
            detalii.pgContare.ShowEmpty()
            ShowProblem("Calculul contării nu a putut fi făcut. Detalii în jurnalul de erori.")
        Finally
            NotifyContare()
        End Try
    End Function

    ' Slice 04EF-01: what is booked follows the templates the operator holds: evidence only; evidence and payment; payment only (the evidence template taken off).
    Private Function ContareMode() As String
        If Not _contareP.HasValue Then Return "evidentiere"
        Return If(_contareENone, "plata", "ambele")
    End Function

    Private Async Function AskContareAsync(k_ids As List(Of Integer)) As Task(Of EFacturaContariRaspuns)
        Dim k_request As New EFacturaContariCerere() With {.IdClsf = _contareClsf, .IdSablonE = If(_contareENone, CType(Nothing, Integer?), _contareE), .IdSablonP = _contareP,
            .An = YearFilter(), .IdSubunitate = SubunitInForce(), .IdPartener = _contarePartner, .[Mod] = ContareMode(), .Protectie = AppSettings.Current.ContariProtectiePlati,
            .IdLegInd = _contareCod, .IdCont = _contareCont}
        k_request.Ids.AddRange(k_ids)
        For Each k_pair As KeyValuePair(Of Integer, Decimal) In _contarePlatit
            If k_ids.Contains(k_pair.Key) Then k_request.Platit(k_pair.Key) = k_pair.Value
        Next
        Return Await _gate.RunAsync(Function() _api.CalculateContariAsync(k_request, _cts.Token)).ConfigureAwait(True)
    End Function

    ' ── The page's events ───────────────────────────────────────────────────────

    Private Async Sub PgContare_ClasificatieAleasa(k_idClsf As Integer)
        Try
            _contareClsf = k_idClsf
            _contareCod = Nothing   ' the codes belong to the classification
            _contareCont = Nothing
            _contareE = Nothing
            _contareP = Nothing
            _contareENone = False
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgContare_ClasificatieAleasa", ex)
        End Try
    End Sub

    Private Async Sub PgContare_SablonAles(k_fel As String, k_idSablon As Integer)
        Try
            If String.Equals(k_fel, "E", StringComparison.Ordinal) Then
                ' 0 = the evidence template was taken off: payment only (needs a payment template; without one the page goes back to evidence)
                _contareENone = k_idSablon <= 0
                _contareE = If(k_idSablon > 0, CType(k_idSablon, Integer?), Nothing)
            Else
                _contareP = If(k_idSablon > 0, CType(k_idSablon, Integer?), Nothing)   ' 0 = the payment template was taken off: no order of payment
            End If
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgContare_SablonAles", ex)
        End Try
    End Sub

    ' Slice AV19-01: a chosen code brings its account.
    Private Async Sub PgContare_CodAles(k_idLegInd As Integer)
        Try
            _contareCod = k_idLegInd
            _contareCont = Nothing
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgContare_CodAles", ex)
        End Try
    End Sub

    Private Async Sub PgContare_ContAles(k_idCont As Integer)
        Try
            _contareCont = k_idCont
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgContare_ContAles", ex)
        End Try
    End Sub

    Private Async Sub PgContare_PlatitSchimbat(k_idPrimita As Integer, k_valoare As Decimal)
        Try
            _contarePlatit(k_idPrimita) = k_valoare
            Await RefreshContareAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.PgContare_PlatitSchimbat", ex)
        End Try
    End Sub

    ' The page told that what decides «Salvează» changed (the explanation became valid, a blocking warning appeared ...): the ribbon button follows.
    Private Sub PgContare_SalvareStareSchimbata()
        NotifyContare()
    End Sub

    ' The shown invoice as the LIST holds it: only the list carries NrOperatii (the detail read of an invoice does not, it is always 0 there).
    Private Function ShownListed() As EFacturaPrimita
        Return arbore.Find(_shownId)
    End Function

    ' Slice 03EF-13: the invoice shown (clicked in the tree) already has accounting operations and no booking is in progress: the page shows them, read only (the
    ' template used is chosen in the lists, the operations are written in the evidence and payment grids). An invoice without operations leaves the page empty.
    ' Never throws: a failure becomes a line in the notice.
    Private Async Function ShowBookedAsync() As Task
        Try
            If Not InContare OrElse arbore.ContareCount > 0 Then Return
            Dim k_p As EFacturaPrimita = ShownListed()
            If k_p Is Nothing OrElse k_p.NrOperatii = 0 Then
                _contareSeq += 1
                detalii.pgContare.ShowEmpty()
                NotifyContare()
                Return
            End If
            Dim k_id As Integer = k_p.IdPrimita
            Dim k_mySeq As Integer = Interlocked.Increment(_contareSeq)
            Dim k_booked As EFacturaContariExistente = Await _gate.RunAsync(Function() _api.GetContariExistenteAsync(k_id, _cts.Token)).ConfigureAwait(True)
            If IsDisposed OrElse k_mySeq <> _contareSeq OrElse arbore.ContareCount > 0 OrElse k_id <> _shownId Then Return
            detalii.pgContare.ShowBooked(k_booked)
            NotifyContare()
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.ShowBookedAsync", ex)
            ShowProblem(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.ShowBookedAsync", ex)
            ShowProblem("Operațiile contabile ale facturii nu au putut fi citite. Detalii în jurnalul de erori.")
        End Try
    End Function

    ' Takes every tick off the tree and empties the page. Raises no tick event.
    Private Sub ClearTicks()
        ResetContare()
    End Sub

    ' «Salvează evidențierea» (slice 01EF-04). The warnings that need a confirmation are shown together and, when the operator agrees, their codes go with the request
    ' (the server checks them again). Started by the ribbon button «Salvează» (slice 03EF-04). UI boundary (async Sub): logs and swallows; a failure becomes a line in the notice.
    Private Async Sub SaveContare()
        Dim k_asteaptaRaspuns As Boolean = False
        Try
            If _contareSalveaza OrElse _contareUltim Is Nothing Then Return
            _contareSalveaza = True
            Dim k_answer As EFacturaContariRaspuns = _contareUltim
            Dim k_confirm As List(Of EFacturaContariAvertisment) = k_answer.Avertismente.Where(
                Function(k_a) String.Equals(k_a.Grav, "confirmare", StringComparison.Ordinal)).ToList()
            If k_confirm.Count > 0 Then
                Dim k_text As String = String.Join(Environment.NewLine & Environment.NewLine, k_confirm.Select(Function(k_a) k_a.Text)) &
                                       Environment.NewLine & Environment.NewLine & "Continuați cu salvarea?"
                If KBotMessage.Show(FindForm(), k_text, "Contări", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            End If
            Dim k_noteValid As Boolean
            Dim k_note As Integer? = detalii.pgContare.NotaAleasa(k_noteValid)
            If Not k_noteValid Then
                KBotMessage.Show(FindForm(), "Numărul notei contabile trebuie să fie un număr întreg pozitiv.", "Contări", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim k_destinatie As EFacturaContariNota = k_answer.Note.FirstOrDefault(Function(n) k_note.HasValue AndAlso n.NumarNC = k_note.Value)
            Dim k_request As New EFacturaContariCerere() With {
                .IdClsf = If(k_answer.Clasificatie Is Nothing, CType(Nothing, Integer?), k_answer.Clasificatie.IdClsf),
                .IdSablonE = k_answer.IdSablonE, .IdSablonP = k_answer.IdSablonP, .An = YearFilter(),
                .IdSubunitate = If(k_answer.Subunitate?.IdSubunitate, SubunitInForce()),
                .NumarNC = k_note, .IdNota = If(k_destinatie IsNot Nothing AndAlso k_destinatie.IdNota > 0, k_destinatie.IdNota, CType(Nothing, Integer?)),
                .NotaNoua = If(k_destinatie Is Nothing OrElse k_destinatie.IdNota > 0, CType(k_destinatie Is Nothing, Boolean?), Nothing),
                .IdPartener = If(k_answer.IdPartener, _contarePartner), .[Mod] = k_answer.[Mod], .Protectie = AppSettings.Current.ContariProtectiePlati,
                .IdLegInd = k_answer.IdLegInd, .IdCont = k_answer.IdCont}
            If Not String.Equals(k_answer.[Mod], "evidentiere", StringComparison.Ordinal) Then
                k_request.DataOP = detalii.pgContare.DataOP()
                k_request.ExplicatieOP = detalii.pgContare.ExplicatieOP()
            End If
            k_request.Ids.AddRange(arbore.ContareIds())
            For Each k_row As EFacturaContariRand In k_answer.Evidenta
                k_request.Platit(k_row.IdPrimita) = k_row.Platit   ' the amounts shown are the ones booked
                If Not String.Equals(k_request.[Mod], "plata", StringComparison.Ordinal) Then k_request.EvidentaAsteptata(k_row.IdPrimita) = k_row.Suma
            Next
            k_request.Confirmari.AddRange(k_confirm.Select(Function(k_a) k_a.Cod))
            k_asteaptaRaspuns = True
            Dim k_saved As EFacturaContariSalvat = Await _gate.RunAsync(Function() _api.SaveContariAsync(k_request, _cts.Token)).ConfigureAwait(True)
            k_asteaptaRaspuns = False
            ' Slice 04EF-01: the order number the operator saw before saving was provisional; the REAL one comes back here.
            Dim k_op As String = If(k_saved.Plata Is Nothing, String.Empty,
                $" Ordinul de plată are numărul {k_saved.Plata.NrOP.ToString(CultureInfo.CurrentCulture)}" &
                If(k_saved.Plata.NrOP.ToString(CultureInfo.InvariantCulture) <> detalii.pgContare.NumarOpAfisat, " (numărul afișat înainte de salvare era provizoriu).", "."))
            KBotMessage.Show(FindForm(), $"Salvare efectuată: nota contabilă {k_saved.NumarNC.ToString(CultureInfo.CurrentCulture)} ({k_saved.Subunitate}), " &
                             $"{k_saved.NrOperatii.ToString(CultureInfo.CurrentCulture)} operații." & k_op, "Contări", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearTicks()
            Await ReloadAsync().ConfigureAwait(True)
            Await ShowBookedAsync().ConfigureAwait(True)   ' slice 03EF-13: what was just saved
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.SaveContare", ex)
            If k_asteaptaRaspuns AndAlso (Not ex.StatusCode.HasValue OrElse ex.StatusCode.Value >= 500) Then
                ClearTicks()
                _contareUltim = Nothing
                ShowProblem("Rezultatul salvării este incert. Reîncărcați situația înainte de a relua.")
            Else
                ShowProblem(ex.Message)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.SaveContare", ex)
            If k_asteaptaRaspuns Then
                ClearTicks()
                _contareUltim = Nothing
                ShowProblem("Rezultatul salvării este incert. Reîncărcați situația înainte de a relua.")
            Else
                ShowProblem("Situația nu a putut fi reîncărcată. Detalii în jurnalul de erori.")
            End If
        Finally
            _contareSalveaza = False
        End Try
    End Sub

    ' Slice 04EF-01: «Șterge plata» -- the payment the operator stands on goes together with its order of payment (the server refuses a locked order and says why).
    ' UI boundary (async Sub): logs and swallows; a failure becomes a line in the notice.
    Private Async Sub DeletePayment()
        Try
            Dim k_pay As EFacturaContariPlataExistenta = detalii.pgContare.PlataAleasa
            If k_pay Is Nothing OrElse Not k_pay.IdOP.HasValue Then Return
            If KBotMessage.Show(FindForm(), $"Ștergeți plata și ordinul de plată {k_pay.NrOP.GetValueOrDefault().ToString(CultureInfo.CurrentCulture)}? Operația nu se poate anula.", "Contări",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Dim k_idOp As Integer = k_pay.IdOP.Value
            Await _gate.RunAsync(Function() _api.DeleteContariPlataAsync(k_idOp, _cts.Token)).ConfigureAwait(True)
            Await ReloadAsync().ConfigureAwait(True)
            Await ShowBookedAsync().ConfigureAwait(True)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("FacturiCumparareView.DeletePayment", ex)
            ShowProblem(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.DeletePayment", ex)
            ShowProblem("Plata nu a putut fi ștearsă. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' ── The buttons of the ribbon (slice 03EF-02..05): the view group of the window shows them while «Contari» is on screen ──
    ' The ribbon belongs to the shell, not to this view: the window asks these functions and hears ReceptiiActionChanged when an answer changes.

    Public Const RibbonContareAscunde As String = "ef_contare_ascunde"
    Public Const RibbonContareStergePlata As String = "ef_contare_sterge_plata"

    Private Const SalveazaTip As String = "Înregistrează facturile bifate cu șablonul de evidențiere ales: o notă contabilă, un document și o operație pentru fiecare factură. Dacă ai ales și șablonul de plată, se înregistrează și plata cu ordinul de plată (poți salva și doar plata, scoțând șablonul de evidențiere)."

    ' Tells the window that the buttons of «Contari» may have changed (it asks them again). Safe before the handle exists: only an event.
    Private Sub NotifyContare()
        If IsDisposed Then Return
        RaiseEvent ReceptiiActionChanged(Me, EventArgs.Empty)
    End Sub

    ' Booking is in progress while at least one invoice is ticked.
    Private Function ContareEditing() As Boolean
        Return InContare AndAlso arbore.ContareCount > 0
    End Function

    ''' <summary>The view «Contari» is on screen (the group of the ribbon takes its name).</summary>
    Public ReadOnly Property ContareRibbonVisible As Boolean
        Get
            Return InContare
        End Get
    End Property

    ''' <summary>The button <paramref name="k_key"/> of the ribbon is on screen: «Ascunde» always, «Șterge plata» while nothing is being booked.</summary>
    Public Function ContareRibbonShown(k_key As String) As Boolean
        If Not InContare Then Return False
        Select Case k_key
            Case RibbonContareAscunde
                Return True
            Case RibbonContareStergePlata
                Return Not ContareEditing()   ' slice 04EF-01: while an invoice with payments is only looked at
            Case Else
                Throw New ArgumentException($"Buton necunoscut al vederii Contări: {k_key}", NameOf(k_key))
        End Select
    End Function

    ''' <summary>The button can be pressed (shown but dimmed otherwise).</summary>
    Public Function ContareRibbonEnabled(k_key As String) As Boolean
        Dim k_p As EFacturaPrimita = ShownInvoice()
        Dim k_listed As EFacturaPrimita = ShownListed()
        Select Case k_key
            Case RibbonContareStergePlata
                ' Only an order that is not locked (not in an OPME, not confirmed by a statement) can be deleted.
                Dim k_pay As EFacturaContariPlataExistenta = detalii.pgContare.PlataAleasa
                Return k_pay IsNot Nothing AndAlso k_pay.IdOP.HasValue AndAlso Not k_pay.Blocat
            Case RibbonContareAscunde
                ' An invoice with accounting operations cannot be archived (the server refuses); one already archived can be taken out.
                Return k_p IsNot Nothing AndAlso (arbore.IsArchived(k_p.IdPrimita) OrElse (k_listed IsNot Nothing AndAlso k_listed.NrOperatii = 0))
            Case Else
                Throw New ArgumentException($"Buton necunoscut al vederii Contări: {k_key}", NameOf(k_key))
        End Select
    End Function

    ' ── Slice RBB0-01: «Adaugare», «Salvare», «Renunta» and «Export» of the view are the default commands ──

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this view takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        If Not InContare Then Return
        Select Case e.Action
            Case KBotRibbonAction.Add
                ' «Adauga» before the booking; «Salveaza» and «Renunta» in its place while it lasts.
                If Not ContareEditing() Then
                    e.Show(ShownInvoice() IsNot Nothing, "Adaugă operații contabile",
                           "Începe înregistrarea facturii alese în arbore: factura se bifează, iar pagina se umple cu calculul. Se pot bifa și celelalte facturi ale aceluiași furnizor.")
                End If
            Case KBotRibbonAction.Save
                If ContareEditing() Then
                    Dim k_details As String = detalii.pgContare.Detalii
                    e.Show(Not _contareSalveaza AndAlso detalii.pgContare.PoateSalva, "Salvează",
                           If(k_details.Length = 0, SalveazaTip, SalveazaTip & vbLf & vbLf & k_details))
                End If
            Case KBotRibbonAction.Discard
                If ContareEditing() Then e.Show(True, "Renunță", "Scoate toate bifele din arbore și golește pagina.")
            Case KBotRibbonAction.Export
                e.Show(ShownInvoice() IsNot Nothing, "Exportă factura", "Exportă pe disc factura aleasă în arbore: ca arhivă ZIP sau ca fișier XML.")
        End Select
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            Dim k_p As EFacturaPrimita = ShownInvoice()
            If k_p Is Nothing Then Return
            Dim k_ignored As Task = StartContareAsync(k_p)   ' never throws: it logs
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            SaveContare()
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Actions_Save", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            ClearTicks()
            Dim k_ignored As Task = ShowBookedAsync()   ' slice 03EF-13: back to what the shown invoice has booked
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Actions_Discard", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): the popup of «Export» under the button.
    Private Sub Actions_Export(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ExportClicked
        Try
            Dim k_p As EFacturaPrimita = ShownInvoice()
            If k_p Is Nothing OrElse CustomPopup.ClosedJustNow Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(EFacturaTree.MenuZip, "Arhivă &ZIP"),
                New CustomPopupItem(EFacturaTree.MenuXml, "Fișier &XML")}
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) arbore.RunInvoiceCommand(k_args.Item.Key, k_p)
            k_menu.ShowBelow(e.Anchor, e.AnchorRect)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.Actions_Export", ex)
        End Try
    End Sub

    ''' <summary>The text of the button when it changes with the state («Ascunde...» becomes «Scoate din arhivă» for an archived invoice); empty = the designer's text stays.</summary>
    Public Function ContareRibbonText(k_key As String) As String
        If Not String.Equals(k_key, RibbonContareAscunde, StringComparison.Ordinal) Then Return String.Empty
        Dim k_p As EFacturaPrimita = ShownInvoice()
        Return If(k_p IsNot Nothing AndAlso arbore.IsArchived(k_p.IdPrimita), "Scoate din arhivă", "Ascunde...")
    End Function

    ''' <summary>The tooltip of the button when it carries news (why a payment cannot be deleted). Empty = the designer's text stays.</summary>
    Public Function ContareRibbonTip(k_key As String) As String
        If String.Equals(k_key, RibbonContareStergePlata, StringComparison.Ordinal) Then
            Dim k_pay As EFacturaContariPlataExistenta = detalii.pgContare.PlataAleasa
            If k_pay IsNot Nothing AndAlso k_pay.Blocat Then Return "Plata nu se mai poate șterge. " & k_pay.MotivBlocare
            Return String.Empty
        End If
        Return String.Empty
    End Function

    ''' <summary>
    ''' One of the view's own ribbon buttons was pressed («Ascunde», «Șterge plata»). UI boundary: logs and swallows.
    ''' </summary>
    Public Sub RunContareRibbon(k_key As String, k_anchor As Control, k_rect As Rectangle)
        Try
            Dim k_p As EFacturaPrimita = ShownInvoice()
            Select Case k_key
                Case RibbonContareStergePlata
                    If ContareRibbonEnabled(k_key) Then DeletePayment()
                Case RibbonContareAscunde
                    If k_p Is Nothing Then Return
                    arbore.RunInvoiceCommand(If(arbore.IsArchived(k_p.IdPrimita), EFacturaTree.MenuScoateArhiva, EFacturaTree.MenuArhiveaza), k_p)
                Case Else
                    Throw New ArgumentException($"Buton necunoscut al vederii Contări: {k_key}", NameOf(k_key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareView.RunContareRibbon", ex)
        End Try
    End Sub

End Class
