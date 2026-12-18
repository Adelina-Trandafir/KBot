Imports System.Globalization
Imports KBot.Common
Imports KBot.Controls

''' <summary>
''' Slice ME01-61: «Legături e-factură». Every evidence operation that Access links to more than one received e-invoice is listed; the operator picks the invoice that
''' stays linked (K-BOT keeps one link per evidence operation). The supplier found on the operation (the partner on the credit of 401 of the evidence, else on the debit of 401
''' of its payment) is matched on the tax code and PROPOSES the invoice; where no supplier is found nothing is proposed, and any proposal can be changed. Nothing is written
''' until «Salvează alegerile»; Access is never changed. Every control is declared in the designer file.
''' </summary>
Public Class AvcEfLinksForm

    Private Const AppTitle As String = "Migrare Avacont"

    Private ReadOnly _situations As New List(Of AvcEfSituation)()
    Private _save As Func(Of IEnumerable(Of AvcEfSituation), (Written As Integer, Removed As Integer))
    Private _shown As AvcEfSituation

    Public Sub New()
        InitializeComponent()
    End Sub

    Friend Sub New(k_situations As IEnumerable(Of AvcEfSituation), k_save As Func(Of IEnumerable(Of AvcEfSituation), (Written As Integer, Removed As Integer)))
        InitializeComponent()
        _situations.AddRange(k_situations)
        _save = k_save
    End Sub

    Private Sub AvcEfLinksForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            FillOperations(0)
        Catch ex As Exception
            ShowError("AvcEfLinksForm.Load", "Lista operațiilor nu a putut fi afișată.", ex)
        End Try
    End Sub

    ' ---- the operations ------------------------------------------------------------------------------------------

    Private Sub FillOperations(k_select As Integer)
        dgvOperatii.BeginUpdate()
        Try
            dgvOperatii.ClearRows()
            For Each k_situation In _situations
                Dim k_row = dgvOperatii.AddRow()
                k_row.Tag = k_situation
                k_row("unitate") = k_situation.UnitLabel
                k_row("operatie") = k_situation.IdOperatie
                k_row("nota") = If(k_situation.NumarNC.HasValue, k_situation.NumarNC.Value.ToString(CultureInfo.InvariantCulture), String.Empty)
                k_row("document") = k_situation.NumarDocument & If(k_situation.DataDocument.HasValue, " din " & AvcEfLinkChoices.DateText(k_situation.DataDocument.Value), String.Empty)
                k_row("explicatie") = k_situation.Explicatie
                k_row("partener") = k_situation.PartnerText()
                k_row("facturi") = k_situation.Invoices.Count
                k_row("alegere") = ChoiceText(k_situation)
            Next
        Finally
            dgvOperatii.EndUpdate()
        End Try
        _shown = Nothing
        If _situations.Count > 0 Then dgvOperatii.CurrentRowIndex = Math.Max(0, Math.Min(k_select, _situations.Count - 1))
        ShowCurrent()
        UpdateStatus()
    End Sub

    Private Shared Function ChoiceText(k_situation As AvcEfSituation) As String
        If k_situation.Chosen Is Nothing Then Return "De ales"
        Dim k_name As String = If(k_situation.Chosen.Numar.Length > 0, k_situation.Chosen.Numar, "IDEFT " & k_situation.Chosen.IdEft.ToString(CultureInfo.InvariantCulture))
        If k_situation.Changed Then Return "Aleasă: " & k_name & " (nesalvată)"
        If k_situation.Proposed Then Return "Propusă după furnizor: " & k_name & " (nesalvată)"
        Return "Salvată: " & k_name
    End Function

    Private Sub UpdateStatus()
        Dim k_chosen As Integer = _situations.Where(Function(k_s) k_s.Chosen IsNot Nothing).Count()
        Dim k_unsaved As Integer = _situations.Where(Function(k_s) k_s.Chosen IsNot Nothing AndAlso (k_s.Proposed OrElse k_s.Changed)).Count()
        lblStare.Text = $"Operații: {_situations.Count} · cu factură aleasă: {k_chosen} · de ales: {_situations.Count - k_chosen} · nesalvate: {k_unsaved}"
        btnSalveaza.Enabled = _situations.Any(Function(k_s) k_s.Changed OrElse (k_s.Proposed AndAlso k_s.Chosen IsNot Nothing))
    End Sub

    Private Sub DgvOperatii_SelectionChanged(sender As Object, e As EventArgs) Handles dgvOperatii.SelectionChanged
        Try
            ShowCurrent()
        Catch ex As Exception
            ShowError("AvcEfLinksForm.SelectOperation", "Facturile operației nu au putut fi afișate.", ex)
        End Try
    End Sub

    ' ---- the invoices of the selected operation ------------------------------------------------------------------

    Private Function CurrentSituation() As AvcEfSituation
        Return TryCast(dgvOperatii.CurrentRow?.Tag, AvcEfSituation)
    End Function

    Private Sub ShowCurrent()
        Dim k_situation = CurrentSituation()
        If ReferenceEquals(k_situation, _shown) AndAlso k_situation IsNot Nothing Then Return
        _shown = k_situation
        FillInvoices(k_situation)
    End Sub

    Private Sub FillInvoices(k_situation As AvcEfSituation)
        dgvFacturi.BeginUpdate()
        Try
            dgvFacturi.ClearRows()
            If k_situation Is Nothing Then
                lblDetaliu.Text = String.Empty
                Return
            End If
            For Each k_invoice In k_situation.Invoices
                Dim k_row = dgvFacturi.AddRow()
                k_row.Tag = k_invoice
                k_row("factura") = If(k_invoice.Numar.Length > 0, k_invoice.Numar, "IDEFT " & k_invoice.IdEft.ToString(CultureInfo.InvariantCulture))
                k_row("data") = If(k_invoice.Data.HasValue, AvcEfLinkChoices.DateText(k_invoice.Data.Value), String.Empty)
                k_row("furnizor") = k_invoice.Furnizor
                k_row("cui") = k_invoice.Cui
                k_row("total") = If(k_invoice.Total.HasValue, AvcEfLinkChoices.AmountText(k_invoice.Total.Value), String.Empty)
                k_row("potrivire") = If(k_invoice.MatchesPartner, "da", String.Empty)
                k_row("stare") = InvoiceText(k_situation, k_invoice)
            Next
            ' the chosen invoice is the one under the cursor, so «Păstrează» does not have to be pressed again on it
            Dim k_at As Integer = k_situation.Invoices.FindIndex(Function(k_i) ReferenceEquals(k_i, k_situation.Chosen))
            If k_situation.Invoices.Count > 0 Then dgvFacturi.CurrentRowIndex = Math.Max(0, k_at)
        Finally
            dgvFacturi.EndUpdate()
        End Try
        lblDetaliu.Text = DetailText(k_situation)
    End Sub

    Private Shared Function InvoiceText(k_situation As AvcEfSituation, k_invoice As AvcEfInvoice) As String
        If k_situation.Chosen Is Nothing Then Return String.Empty
        Return If(ReferenceEquals(k_invoice, k_situation.Chosen), "Rămâne legată de operație", "Nu se mai leagă de operație")
    End Function

    Private Shared Function DetailText(k_situation As AvcEfSituation) As String
        Dim k_lines As New List(Of String)()
        k_lines.Add(AvcEfLinkChoices.Capital(k_situation.OperationText()) & If(k_situation.Explicatie.Length > 0, ": " & k_situation.Explicatie & ".", "."))
        If k_situation.PartnerCode.Length > 0 Then
            k_lines.Add($"Furnizor găsit pe operație: {k_situation.PartnerText()}, din {k_situation.PartnerSource}.")
        Else
            k_lines.Add("Nu s-a găsit furnizorul pe operație (niciun partener pe contul 401 al evidențierii sau al plății): nu se propune nimic, alegeți factura.")
        End If
        If k_situation.Payments.Count > 0 Then k_lines.Add("Plăți pe operație: " & String.Join("; ", k_situation.Payments) & ".")
        Return String.Join(Environment.NewLine, k_lines)
    End Function

    ' ---- the choice ----------------------------------------------------------------------------------------------

    Private Sub BtnAlege_Click(sender As Object, e As EventArgs) Handles btnAlege.Click
        Try
            Dim k_situation = CurrentSituation()
            Dim k_invoice = TryCast(dgvFacturi.CurrentRow?.Tag, AvcEfInvoice)
            If k_situation Is Nothing OrElse k_invoice Is Nothing Then
                KBotMessage.Show("Selectați întâi o operație și, în tabelul de jos, factura care rămâne legată de ea.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If ReferenceEquals(k_situation.Chosen, k_invoice) AndAlso Not k_situation.Proposed Then Return
            k_situation.Chosen = k_invoice
            k_situation.Proposed = False
            k_situation.Changed = True
            RefreshChoice(k_situation)
        Catch ex As Exception
            ShowError("AvcEfLinksForm.Choose", "Alegerea nu a putut fi făcută.", ex)
        End Try
    End Sub

    Private Sub BtnRenunta_Click(sender As Object, e As EventArgs) Handles btnRenunta.Click
        Try
            Dim k_situation = CurrentSituation()
            If k_situation Is Nothing OrElse k_situation.Chosen Is Nothing Then Return
            k_situation.Chosen = Nothing
            k_situation.Proposed = False
            ' what was saved must be taken back at «Salvează»; a choice never saved is simply forgotten
            k_situation.Changed = k_situation.IsSaved
            RefreshChoice(k_situation)
        Catch ex As Exception
            ShowError("AvcEfLinksForm.GiveUp", "Renunțarea la alegere nu a putut fi făcută.", ex)
        End Try
    End Sub

    ' Redraws both tables and keeps the same operation selected.
    Private Sub RefreshChoice(k_situation As AvcEfSituation)
        FillOperations(_situations.IndexOf(k_situation))
    End Sub

    ' ---- saving --------------------------------------------------------------------------------------------------

    Private Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Dim k_toSave = _situations.Where(Function(k_s) k_s.Changed OrElse (k_s.Proposed AndAlso k_s.Chosen IsNot Nothing)).ToList()
            If k_toSave.Count = 0 Then Return
            Dim k_proposed As Integer = k_toSave.Where(Function(k_s) k_s.Proposed).Count()
            Dim k_taken As Integer = k_toSave.Where(Function(k_s) k_s.Chosen Is Nothing).Count()
            Dim k_text As String = $"Se salvează alegerea pentru {k_toSave.Count - k_taken} operații"
            If k_proposed > 0 Then k_text &= $", din care {k_proposed} propuse după furnizor și neschimbate de tine"
            k_text &= "."
            If k_taken > 0 Then k_text &= Environment.NewLine & $"{k_taken} operații își pierd alegerea: toate legăturile lor se aduc din nou la migrare."
            k_text &= Environment.NewLine & Environment.NewLine & "Facturile lăsate deoparte nu se mai leagă de operație la migrare și rămân neprocesate în K-BOT. Access nu se schimbă." &
                      Environment.NewLine & Environment.NewLine & "Continuați?"
            If KBotMessage.Show(k_text, AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            For Each k_situation In k_toSave
                k_situation.Changed = True   ' a proposal that is accepted is written like a choice
            Next
            Dim k_result = _save.Invoke(k_toSave)
            For Each k_situation In k_toSave
                k_situation.Changed = False
                k_situation.Proposed = False
                k_situation.IsSaved = k_situation.Chosen IsNot Nothing
            Next
            Dim k_index As Integer = Math.Max(0, dgvOperatii.CurrentRowIndex)
            FillOperations(k_index)
            KBotMessage.Show($"Alegerile sunt salvate: {k_result.Written} legături lăsate deoparte, {k_result.Removed} legături readuse." & Environment.NewLine &
                             "Apăsați «Verifică» ca să se vadă în raport.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            ShowError("AvcEfLinksForm.Save", "Alegerile nu au putut fi salvate.", ex)
        End Try
    End Sub

    Private Sub AvcEfLinksForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If DialogResult = DialogResult.OK Then Return
            If Not _situations.Any(Function(k_s) k_s.Changed) Then Return
            Dim k_answer = KBotMessage.Show("Ai alegeri nesalvate. Le pierzi dacă închizi acum." & Environment.NewLine & Environment.NewLine & "Închizi fereastra?",
                                            AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If k_answer <> DialogResult.Yes Then e.Cancel = True
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinksForm.Closing", ex)
        End Try
    End Sub

    Private Sub ShowError(k_where As String, k_message As String, k_error As Exception)
        GlobalErrorLog.Write(k_where, k_error)
        KBotMessage.Show(k_message & Environment.NewLine & Environment.NewLine & k_error.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
