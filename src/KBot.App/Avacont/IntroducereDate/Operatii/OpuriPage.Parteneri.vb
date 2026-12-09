Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice OP01-01 -- the grid of the payer and the beneficiary of the «OP Cod Bare» page: the first column names the row (Denumire, Cod fiscal, Clasificatie,
''' Cont IBAN, Banca), the other two are «Platitor» and «Beneficiar». The cells are typed per ROW, not per column:
'''   Platitor: only «Clasificatie» can be edited (the tree of the classifications; the IBAN and the bank of the payer follow from it); the rest is shown.
'''   Beneficiar: «Denumire» (the partner, a list that is searched by typing), «Clasificatie» (the angajament code of the partner on the classification: a list when
'''   there are several, the text of the one when there is one; the indicator detected is shown with it), «Cont IBAN» (one of the partner's accounts); the code and
'''   the bank of an account follow from the choice. The cells that cannot be edited are LOCKED (they look like any other), never disabled.
''' The bank of an IBAN is the server's answer (<see cref="IOpuriApi.GetOpuriBancaAsync"/>).
''' </summary>
Partial Public Class OpuriPage

    Private Const RowDen As Integer = 0
    Private Const RowCui As Integer = 1
    Private Const RowClsf As Integer = 2
    Private Const RowIban As Integer = 3
    Private Const RowBanca As Integer = 4
    Private Const ColLabel As String = "eticheta"
    Private Const ColPayer As String = "platitor"
    Private Const ColBenef As String = "beneficiar"
    ' The account of the unit is always at the State Treasury: the payer's bank is this text, never read from the IBAN.
    Private Const PayerBank As String = "Trezoreria Statului"

    ''' <summary>One choice of a list of the grid: what it shows and what it stands for (a partner, an account, an angajament code).</summary>
    Private NotInheritable Class Pick
        Public ReadOnly Caption As String
        Public ReadOnly Tag As Object

        Public Sub New(k_caption As String, k_tag As Object)
            Caption = k_caption
            Tag = k_tag
        End Sub

        Public Overrides Function ToString() As String
            Return Caption
        End Function
    End Class

    ' The tree of the classifications of the payer (the column «Platitor» holds them in its Clasificatie cell).
    Private ReadOnly _clsfSettings As New ClasificatiiComboSettings()
    Private _clsfItems As New List(Of ClasificatiiComboItem)()
    ' The lists of the beneficiary's cells (the grid asks for them cell by cell: ComboItemsRequested).
    Private ReadOnly _partnerPicks As New List(Of Object)()
    Private ReadOnly _accountPicks As New List(Of Object)()
    Private ReadOnly _codePicks As New List(Of Object)()
    ' The angajament code (IdLegInd) the save sends: the one chosen or the only one; Nothing = the server's own choice / the code the order has.
    Private _legInd As Integer?

    Private Sub InitPartnersGrid()
        For Each k_label As String In {"Denumire", "Cod fiscal", "Clasificație", "Cont IBAN", "Banca"}
            Dim k_row As KBotDataRow = gridParteneri.AddRow()
            k_row(ColLabel) = k_label
        Next
        gridParteneri.Column(ColPayer).ClasificatiiSettings = _clsfSettings
    End Sub

    ' ── The cells ───────────────────────────────────────────────────────────────

    Private Function CellOf(k_row As Integer, k_col As String) As Object
        Return gridParteneri.Rows(k_row)(k_col)
    End Function

    Private Sub PutCell(k_row As Integer, k_col As String, k_value As Object)
        gridParteneri.Rows(k_row)(k_col) = k_value
    End Sub

    Private Function ChosenPartner() As FacturiPlatiPartener
        Return TryCast(TryCast(CellOf(RowDen, ColBenef), Pick)?.Tag, FacturiPlatiPartener)
    End Function

    Private Function ChosenAccount() As PlataCont
        Return TryCast(TryCast(CellOf(RowIban, ColBenef), Pick)?.Tag, PlataCont)
    End Function

    Private Function ChosenCode() As PlataCodAngajament
        Return TryCast(TryCast(CellOf(RowClsf, ColBenef), Pick)?.Tag, PlataCodAngajament)
    End Function

    ' The classification of the payer that is chosen (the item of the cell keeps the server's row in its Tag).
    Private Function SelectedClassification() As OpuriClasificatie
        Return TryCast(TryCast(CellOf(RowClsf, ColPayer), ClasificatiiComboItem)?.Tag, OpuriClasificatie)
    End Function

    Private Sub ClearPartners()
        For k_i As Integer = RowDen To RowBanca
            PutCell(k_i, ColPayer, Nothing)
            PutCell(k_i, ColBenef, Nothing)
        Next
        _accountPicks.Clear()
        _codePicks.Clear()
        _legInd = Nothing
        gridParteneri.Invalidate()
    End Sub

    ' The data of the order on screen, as text; the lists are filled when the operator starts to edit.
    Private Sub ShowPartners(k_d As OpuriDetalii)
        PutCell(RowDen, ColPayer, k_d.DenUnitate)
        PutCell(RowCui, ColPayer, k_d.CFUnitate)
        PutCell(RowClsf, ColPayer, ClassificationOfIban(k_d.ContUnitate))
        PutCell(RowIban, ColPayer, k_d.ContUnitate)
        PutCell(RowBanca, ColPayer, If(String.IsNullOrWhiteSpace(k_d.ContUnitate), String.Empty, PayerBank))
        PutCell(RowDen, ColBenef, k_d.DenPartener)
        PutCell(RowCui, ColBenef, k_d.CFPartener)
        PutCell(RowClsf, ColBenef, CodeText(k_d.CodAngajament, k_d.CodIndicator))
        PutCell(RowIban, ColBenef, k_d.ContBeneficiar)
        PutCell(RowBanca, ColBenef, k_d.BancaBeneficiar)
        _accountPicks.Clear()
        _codePicks.Clear()
        _legInd = Nothing
        gridParteneri.Invalidate()
    End Sub

    ' The classification an order was made on: the one whose treasury IBAN is the payer's IBAN of the order (the order itself keeps no classification).
    Private Function ClassificationOfIban(k_iban As String) As ClasificatiiComboItem
        Dim k_wanted As String = If(k_iban, String.Empty).Replace(" ", String.Empty)
        If k_wanted.Length = 0 Then Return Nothing
        Return _clsfItems.FirstOrDefault(Function(k_i) Not k_i.IsNone AndAlso
            String.Equals(If(TryCast(k_i.Tag, OpuriClasificatie)?.Iban, String.Empty).Replace(" ", String.Empty), k_wanted, StringComparison.OrdinalIgnoreCase))
    End Function

    ' «CodAng (indicator CodInd)»: the code and the indicator that follows from the classification.
    Private Shared Function CodeText(k_code As String, k_indicator As String) As String
        If String.IsNullOrWhiteSpace(k_code) Then Return String.Empty
        Return If(String.IsNullOrWhiteSpace(k_indicator), k_code, $"{k_code} (indicator {k_indicator})")
    End Function

    Private Shared Function CaptionOfPartner(k_p As FacturiPlatiPartener) As String
        Return If(String.IsNullOrWhiteSpace(k_p.Cui), k_p.Denumire, k_p.Denumire & " (" & k_p.Cui & ")")
    End Function

    ' The lists of the subunit (read again when the order on screen belongs to another subunit).
    Private Sub FillSubunitLists()
        ClasificatiiNamesCache.EnsureLoaded()
        _clsfItems = _classifications.Clasificatii.Select(AddressOf ClasificatiiComboFeed.FromOpuri).ToList()
        _clsfSettings.Names = ClasificatiiNamesCache.Names
        _clsfSettings.Items = _clsfItems
        _partnerPicks.Clear()
        For Each k_p As FacturiPlatiPartener In _partners
            _partnerPicks.Add(New Pick(CaptionOfPartner(k_p), k_p))
        Next
    End Sub

    Private Sub ClearSubunitLists()
        _clsfItems = New List(Of ClasificatiiComboItem)()
        _clsfSettings.Items = _clsfItems
        _partnerPicks.Clear()
    End Sub

    ' ── Which cells can be edited ───────────────────────────────────────────────

    ' LOCKED, not disabled: the cell looks like any other but opens no editor.
    Private Function IsPartnerCellLocked(k_row As Integer, k_col As String) As Boolean
        If _mode = PageMode.View Then Return True
        If String.Equals(k_col, ColLabel, StringComparison.Ordinal) Then Return True
        If String.Equals(k_col, ColPayer, StringComparison.Ordinal) Then Return k_row <> RowClsf OrElse _clsfItems.Count = 0
        Select Case k_row
            Case RowDen
                Return False
            Case RowClsf
                ' the only code of the partner on the classification is filled in and shown; with several, or none, the cell opens for the operator
                Return _codePicks.Count = 1
            Case RowIban
                Return _accountPicks.Count = 0
            Case Else
                Return True
        End Select
    End Function

    ' UI boundary (grid event).
    Private Sub GridParteneri_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridParteneri.CellFormatting
        Try
            If e.Row Is Nothing Then Return
            If IsPartnerCellLocked(e.RowIndex, e.ColumnKey) Then e.ReadOnlyCell = True
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridParteneri_CellFormatting", ex)
        End Try
    End Sub

    ' UI boundary (grid event): the lists of the cell being edited.
    Private Sub GridParteneri_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridParteneri.ComboItemsRequested
        Try
            If Not String.Equals(e.ColumnKey, ColBenef, StringComparison.Ordinal) Then Return
            Select Case e.RowIndex
                Case RowDen
                    e.Items = _partnerPicks
                Case RowClsf
                    e.Items = _codePicks
                Case RowIban
                    e.Items = _accountPicks
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridParteneri_ComboItemsRequested", ex)
        End Try
    End Sub

    ' Only a choice of the list counts: a text that is not one goes back to what the cell had.
    Private Sub GridParteneri_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridParteneri.CellValidating
        Try
            If String.Equals(e.ColumnKey, ColPayer, StringComparison.Ordinal) Then
                If Not TypeOf e.ProposedValue Is ClasificatiiComboItem Then e.ProposedValue = CellOf(e.RowIndex, ColPayer)
            ElseIf String.Equals(e.ColumnKey, ColBenef, StringComparison.Ordinal) Then
                If Not TypeOf e.ProposedValue Is Pick Then e.ProposedValue = CellOf(e.RowIndex, ColBenef)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridParteneri_CellValidating", ex)
        End Try
    End Sub

    ' UI boundary (grid event): what the operator chose drives the rest of the grid.
    Private Async Sub GridParteneri_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridParteneri.CellValueChanged
        Try
            If _filling OrElse _mode = PageMode.View OrElse Object.Equals(e.OldValue, e.NewValue) Then Return
            If String.Equals(e.ColumnKey, ColBenef, StringComparison.Ordinal) Then
                Select Case e.RowIndex
                    Case RowDen
                        Await BeneficiaryChangedAsync(e.OldValue).ConfigureAwait(True)
                    Case RowClsf
                        _dirty = True
                        Dim k_code As PlataCodAngajament = ChosenCode()
                        If k_code IsNot Nothing Then _legInd = k_code.IdLegInd
                    Case RowIban
                        Dim k_account As PlataCont = ChosenAccount()
                        _ibanTouched = k_account IsNot Nothing
                        _dirty = True
                        If k_account IsNot Nothing Then Await ShowBankAsync(ColBenef, k_account.Iban).ConfigureAwait(True)
                End Select
            ElseIf String.Equals(e.ColumnKey, ColPayer, StringComparison.Ordinal) AndAlso e.RowIndex = RowClsf Then
                Await ClassificationChangedAsync().ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.GridParteneri_CellValueChanged", ex)
        End Try
    End Sub

    ' The partner's accounts, codes and open invoices are read for the beneficiary chosen.
    Private Async Function BeneficiaryChangedAsync(k_old As Object) As Task
        Dim k_partner As FacturiPlatiPartener = ChosenPartner()
        If k_partner Is Nothing Then Return
        ' Access (Beneficiar_BeforeUpdate): the beneficiary does not change while invoices carry amounts.
        If HasAllocations() Then
            KBotMessage.Show(Me, "Beneficiarul nu se schimbă cât timp sunt sume de plată pe facturi: puneți întâi 0 pe ele.", "Ordine de plată",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _filling = True
            Try
                PutCell(RowDen, ColBenef, k_old)
            Finally
                _filling = False
            End Try
            gridParteneri.Invalidate()
            Return
        End If
        _dirty = True
        _ibanTouched = False
        _filling = True
        Try
            PutCell(RowCui, ColBenef, k_partner.Cui)
            PutCell(RowClsf, ColBenef, Nothing)
            PutCell(RowIban, ColBenef, Nothing)
            PutCell(RowBanca, ColBenef, Nothing)
        Finally
            _filling = False
        End Try
        Await LoadPartnerAsync(k_partner.IdPartener, True, True).ConfigureAwait(True)
    End Function

    ' The IBAN of the payer follows the classification, the bank follows the IBAN; the codes of the partner on it are read again.
    Private Async Function ClassificationChangedAsync() As Task
        Dim k_clsf As OpuriClasificatie = SelectedClassification()
        If k_clsf Is Nothing Then Return
        _dirty = True
        _filling = True
        Try
            PutCell(RowIban, ColPayer, k_clsf.Iban)
            PutCell(RowBanca, ColPayer, PayerBank)
        Finally
            _filling = False
        End Try
        gridParteneri.Invalidate()
        Dim k_partner As FacturiPlatiPartener = ChosenPartner()
        If k_partner IsNot Nothing Then Await LoadPartnerAsync(k_partner.IdPartener, False, True).ConfigureAwait(True)
    End Function

    ' Slice OP01-01: the bank of an IBAN (a treasury IBAN gives the treasury unit, any other the bank of its code) is the server's answer; an empty IBAN leaves the cell empty.
    Private Async Function ShowBankAsync(k_col As String, k_iban As String) As Task
        Try
            If String.IsNullOrWhiteSpace(k_iban) Then
                PutCell(RowBanca, k_col, String.Empty)
                gridParteneri.Invalidate()
                Return
            End If
            Dim k_bank As String = Await _gate.RunAsync(Function() _api.GetOpuriBancaAsync(k_iban, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            PutCell(RowBanca, k_col, k_bank)
            gridParteneri.Invalidate()
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.ShowBankAsync", ex)
            If Not IsDisposed Then
                PutCell(RowBanca, k_col, String.Empty)
                KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.ShowBankAsync", ex)
            If Not IsDisposed Then
                PutCell(RowBanca, k_col, String.Empty)
                KBotMessage.Show(Me, "Banca nu a putut fi citită. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Function

    ''' <summary>
    ''' Reads the partner's accounts, codes and open invoices. k_fillInvoices = the open-invoice grids are filled (a new beneficiary); k_replaceCodes = the code cell takes
    ''' the code of the partner on the classification chosen (a new order, a new beneficiary or a new classification); otherwise the code the order has stays and only the
    ''' list to choose another one is filled.
    ''' </summary>
    Private Async Function LoadPartnerAsync(k_idPartener As Integer, k_fillInvoices As Boolean, k_replaceCodes As Boolean) As Task
        Try
            SetBusy(True)
            Dim k_clsf As OpuriClasificatie = SelectedClassification()
            Dim k_idClsf As Integer = If(k_clsf Is Nothing, 0, k_clsf.IdClsf)
            Dim k_data As FacturiPartener = Await _gate.RunAsync(
                Function() _opApi.GetFacturiPartenerAsync(_workSid, _session.An, k_idPartener, k_idClsf, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _partnerData = k_data
            _filling = True
            Try
                Dim k_keep As Object = CellOf(RowIban, ColBenef)
                _accountPicks.Clear()
                For Each k_c As PlataCont In k_data.Conturi
                    _accountPicks.Add(New Pick(k_c.Iban, k_c))
                Next
                If _mode = PageMode.Add OrElse _details Is Nothing OrElse Not _details.IdPartener.HasValue OrElse _details.IdPartener.Value <> k_idPartener Then
                    Dim k_default As PlataCont = k_data.Conturi.FirstOrDefault(Function(k_c) k_data.IdCont.HasValue AndAlso k_c.IdCont = k_data.IdCont.Value)
                    If k_default Is Nothing AndAlso k_data.Conturi.Count > 0 Then k_default = k_data.Conturi(0)
                    PutCell(RowIban, ColBenef, If(k_default Is Nothing, CType(String.Empty, Object), _accountPicks.First(Function(k_p) ReferenceEquals(DirectCast(k_p, Pick).Tag, k_default))))
                Else
                    PutCell(RowIban, ColBenef, k_keep)
                End If
                FillCodes(k_data, k_replaceCodes)
                If k_fillInvoices Then
                    gridAsociate.ClearRows()
                    FillOpen(gridNeasociate, k_data.Curent)
                    FillOpen(gridAnterior, k_data.Anterior)
                End If
            Finally
                _filling = False
            End Try
            gridParteneri.Invalidate()
            RefreshValueLock()
            ' the bank follows the account of the beneficiary (an account kept as typed text keeps the bank it has)
            Dim k_account As PlataCont = ChosenAccount()
            If k_account IsNot Nothing Then
                Await ShowBankAsync(ColBenef, k_account.Iban).ConfigureAwait(True)
            ElseIf k_data.Conturi.Count = 0 OrElse String.IsNullOrWhiteSpace(Convert.ToString(CellOf(RowIban, ColBenef), CultureInfo.CurrentCulture)) Then
                PutCell(RowBanca, ColBenef, String.Empty)
                gridParteneri.Invalidate()
            End If
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.LoadPartnerAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.LoadPartnerAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Datele beneficiarului nu au putut fi citite. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' The codes of the partner on the classification: the list to choose from; the cell takes the only one, or the one in force, when k_replace.
    Private Sub FillCodes(k_data As FacturiPartener, k_replace As Boolean)
        _codePicks.Clear()
        For Each k_c As PlataCodAngajament In k_data.Coduri
            _codePicks.Add(New Pick(CodeText(k_c.CodAng, k_c.CodInd), k_c))
        Next
        If Not k_replace Then Return
        Dim k_chosen As Pick = Nothing
        If _codePicks.Count = 1 Then
            k_chosen = DirectCast(_codePicks(0), Pick)
        ElseIf k_data.IdLegInd.HasValue Then
            k_chosen = _codePicks.Cast(Of Pick)().FirstOrDefault(Function(k_p) DirectCast(k_p.Tag, PlataCodAngajament).IdLegInd = k_data.IdLegInd.Value)
        End If
        PutCell(RowClsf, ColBenef, k_chosen)
        _legInd = If(k_chosen Is Nothing, CType(Nothing, Integer?), DirectCast(k_chosen.Tag, PlataCodAngajament).IdLegInd)
    End Sub

End Class
