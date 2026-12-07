Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice AV19-05 (plan H28-H32): the suppliers that receive the payment of the invoices of the supplier of the partner shown (the garnishment case;
''' <c>gridBeneficiari</c>, table <c>Parteneri_Beneficiari</c>). The last row is empty: a supplier chosen in it adds a beneficiary. The list
''' offered is the suppliers the unit has (partners with a supplier). The whole list is sent with the partner.
''' </summary>
Partial Public Class ParteneriForm

    Private Const ColBBene As String = "beneficiar"
    Private Const ColBCf As String = "cod_fiscal"
    Private Const BeneficiariCaption As String = "Beneficiari"
    Private Shared ReadOnly SpareBeneficiaryTag As New Object()

    ' The caption of the combo -> the supplier.
    Private ReadOnly _beneficiaryChoices As New Dictionary(Of String, PartenerBeneficiar)(StringComparer.Ordinal)
    Private _beneficiariesFilling As Boolean

    Private Shared Function BeneficiaryCaption(k_name As String, k_cf As String) As String
        Return If(String.IsNullOrWhiteSpace(k_cf), k_name, $"{k_name} — {k_cf}")
    End Function

    ' Can this partner have beneficiaries? Only one that has a supplier.
    Private Function BeneficiariesAllowed() As Boolean
        Return _current IsNot Nothing AndAlso _current.IdFurnizor.HasValue AndAlso _current.IdPartener.HasValue
    End Function

    Private Sub FillBeneficiaries(k_p As Partener)
        _beneficiariesFilling = True
        gridBeneficiari.BeginUpdate()
        Try
            gridBeneficiari.ClearRows()
            _beneficiaryChoices.Clear()
            If k_p Is Nothing Then Return
            Dim k_items As New List(Of Object)()
            If _catalog IsNot Nothing Then
                For Each k_o As Partener In _catalog.Partners.
                        Where(Function(p_partner) p_partner.IdFurnizor.HasValue AndAlso p_partner.ReprezentantFurnizor).
                        OrderBy(Function(k_x) k_x.Denumire, RomanianText)
                    If k_p.IdFurnizor.HasValue AndAlso k_o.IdFurnizor.Value = k_p.IdFurnizor.Value Then Continue For
                    Dim k_caption As String = BeneficiaryCaption(k_o.Denumire, k_o.CodFiscal)
                    If _beneficiaryChoices.ContainsKey(k_caption) Then Continue For
                    _beneficiaryChoices.Add(k_caption, New PartenerBeneficiar() With {
                        .IdFurnizor = k_o.IdFurnizor.Value, .CodFiscal = k_o.CodFiscal, .Denumire = k_o.Denumire})
                    k_items.Add(k_caption)
                Next
            End If
            gridBeneficiari.Column(ColBBene).ComboItems = k_items
            For Each k_b As PartenerBeneficiar In k_p.Beneficiari
                Dim k_caption As String = BeneficiaryCaption(k_b.Denumire, k_b.CodFiscal)
                If Not _beneficiaryChoices.ContainsKey(k_caption) Then _beneficiaryChoices.Add(k_caption, k_b)
                Dim k_row As KBotDataRow = gridBeneficiari.AddRow()
                k_row(ColBBene) = k_caption
                k_row(ColBCf) = k_b.CodFiscal
                k_row(ColDelete) = DeleteCaption
            Next
            AddSpareBeneficiary()
        Finally
            gridBeneficiari.EndUpdate()
            _beneficiariesFilling = False
        End Try
        gridBeneficiari.ClearDirty()
    End Sub

    Private Sub AddSpareBeneficiary()
        Dim k_row As KBotDataRow = gridBeneficiari.AddRow()
        k_row.Tag = SpareBeneficiaryTag
    End Sub

    ' The line above the views: the supplier of the partner (the fiscal code ANAF knows, shared by all the units).
    Private Sub ShowSupplier(k_p As Partener)
        If k_p Is Nothing Then
            lblFurnizor.Text = String.Empty
        ElseIf k_p.Furnizor IsNot Nothing Then
            Dim k_sync As String = If(k_p.Furnizor.SyncedAt.HasValue,
                $"sincronizat cu ANAF la {k_p.Furnizor.SyncedAt.Value.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture)}", "nesincronizat cu ANAF")
            lblFurnizor.Text = $"Furnizor: {k_p.Furnizor.Denumire} — CF {k_p.Furnizor.CodFiscal} ({k_sync})"
        ElseIf k_p.IdPartener.HasValue Then
            lblFurnizor.Text = "Partenerul nu are furnizor (codul fiscal nu este al unei firme)."
        Else
            lblFurnizor.Text = "Furnizorul se creează la salvare, după codul fiscal."
        End If
    End Sub

    Private Sub UpdateBeneficiariesState()
        gridBeneficiari.Enabled = BeneficiariesAllowed()
        If _current Is Nothing Then
            lblBeneficiari.Text = "Beneficiari ai plății"
        ElseIf Not _current.IdPartener.HasValue Then
            lblBeneficiari.Text = "Beneficiari ai plății — salvați întâi partenerul"
        ElseIf Not _current.IdFurnizor.HasValue Then
            lblBeneficiari.Text = "Beneficiari ai plății — partenerul nu are furnizor"
        Else
            lblBeneficiari.Text = $"Beneficiari ai plății — facturile lui {_current.Denumire} se pot plăti acestor furnizori"
        End If
    End Sub

    Private Sub GridBeneficiari_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridBeneficiari.CellFormatting
        If Not ReferenceEquals(e.Row?.Tag, SpareBeneficiaryTag) Then Return
        If e.ColumnKey = ColDelete Then
            e.HideButton = True
            e.Enabled = False
            e.HideGlyph = True
        End If
    End Sub

    Private Sub GridBeneficiari_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridBeneficiari.CellValidating
        Try
            If _beneficiariesFilling OrElse e.ColumnKey <> ColBBene Then Return
            Dim k_text As String = CellText(e.ProposedValue)
            Dim k_problem As String = Nothing
            If k_text.Length = 0 Then
                If Not ReferenceEquals(gridBeneficiari.Rows(e.RowIndex).Tag, SpareBeneficiaryTag) Then k_problem = "Alegeți furnizorul sau scoateți rândul."
            ElseIf Not _beneficiaryChoices.ContainsKey(k_text) Then
                k_problem = "Alegeți un furnizor din listă."
            ElseIf Enumerable.Range(0, gridBeneficiari.RowCount).Any(
                    Function(k_i) k_i <> e.RowIndex AndAlso String.Equals(CellText(gridBeneficiari(ColBBene, k_i)), k_text, StringComparison.Ordinal)) Then
                k_problem = "Furnizorul este deja în listă."
            End If
            If k_problem Is Nothing Then
                e.ProposedValue = k_text
                tips.HideNow()
            Else
                e.Cancel = True
                ShowBalanceEditTip(k_problem)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridBeneficiari_CellValidating", ex)
        End Try
    End Sub

    Private Sub GridBeneficiari_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridBeneficiari.CellValueChanged
        Try
            If _beneficiariesFilling OrElse e.ColumnKey <> ColBBene Then Return
            Dim k_row As KBotDataRow = gridBeneficiari.Rows(e.RowIndex)
            Dim k_text As String = CellText(e.NewValue)
            Dim k_b As PartenerBeneficiar = Nothing
            k_row(ColBCf) = If(_beneficiaryChoices.TryGetValue(k_text, k_b), k_b.CodFiscal, String.Empty)
            If ReferenceEquals(k_row.Tag, SpareBeneficiaryTag) Then
                If k_text.Length = 0 Then Return
                k_row.Tag = Nothing
                k_row(ColDelete) = DeleteCaption
                AddSpareBeneficiary()
            End If
            gridBeneficiari.Invalidate()
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridBeneficiari_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub GridBeneficiari_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridBeneficiari.ButtonClick
        Try
            If e.ColumnKey <> ColDelete OrElse _busy Then Return
            If e.RowIndex < 0 OrElse e.RowIndex >= gridBeneficiari.RowCount Then Return
            If ReferenceEquals(gridBeneficiari.Rows(e.RowIndex).Tag, SpareBeneficiaryTag) Then Return
            gridBeneficiari.RemoveRowAt(e.RowIndex)
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridBeneficiari_ButtonClick", ex)
        End Try
    End Sub

    ' The ids of the suppliers the grid holds, in order. Nothing is sent for a partner that cannot have beneficiaries.
    Private Function ReadBeneficiaries() As List(Of Integer)
        Dim k_list As New List(Of Integer)()
        If Not BeneficiariesAllowed() Then Return k_list
        For k_i As Integer = 0 To gridBeneficiari.RowCount - 1
            Dim k_row As KBotDataRow = gridBeneficiari.Rows(k_i)
            If ReferenceEquals(k_row.Tag, SpareBeneficiaryTag) Then Continue For
            Dim k_b As PartenerBeneficiar = Nothing
            If _beneficiaryChoices.TryGetValue(CellText(k_row(ColBBene)), k_b) Then k_list.Add(k_b.IdFurnizor)
        Next
        Return k_list
    End Function

End Class
