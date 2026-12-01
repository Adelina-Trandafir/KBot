Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>The «Coduri angajament» of the partner (<c>gridCoduri</c>); since slice AV19-01 a code takes one of the partner's accounts.</summary>
Partial Public Class ParteneriForm

    ' The row of the account list that leaves a code without an account.
    Private Const NoAccount As String = "(fără cont)"

    Private Sub FillCodes(p As Partener)
        gridCoduri.BeginUpdate()
        Try
            gridCoduri.ClearRows()
            If p Is Nothing Then Return
            For Each c As PartenerCod In p.Coduri
                Dim row As KBotDataRow = gridCoduri.AddRow()
                row(ColId) = If(c.Id.HasValue, CObj(c.Id.Value), Nothing)
                row(ColIdLeg) = If(c.IdLeg.HasValue, CObj(c.IdLeg.Value), Nothing)
                row(ColClsf) = c.Clsf
                row(ColCont) = c.ContBancar
                row(ColCodAng) = c.CodAng
                row(ColCodInd) = c.CodInd
                row(ColDelete) = DeleteCaption
            Next
        Finally
            gridCoduri.EndUpdate()
        End Try
        gridCoduri.ClearDirty()
    End Sub

    ' Slice AV19-01: the code of an internal partner is the unit's own or ignored, so it links nothing.
    Private Function IsInternalPartner() As Boolean
        Return _current IsNot Nothing AndAlso _current.Grup = PartenerGrup.Intern
    End Function

    ' Slice 0121-03: the codes belong to the supplier's fiscal code. They can be edited only while a fiscal code is typed
    ' and, for a saved partner, is still the saved one (a changed code is saved first; the codes of the new code are then read).
    Private Function CodesAllowed() As Boolean
        If _current Is Nothing OrElse IsInternalPartner() Then Return False
        Dim k_cf As String = NormalizeCf(txtCodFiscal.Text)
        ' Slice AV19-05: the codes belong to the SUPPLIER, which exists for a fiscal code of 2 to 10 digits (the server creates it on the first save).
        If k_cf.Length < 2 OrElse k_cf.Length > 10 Then Return False
        If _current.Grup = PartenerGrup.Burse Then Return False
        If Not _current.IdPartener.HasValue Then Return True
        Return _current.IdFurnizor.HasValue AndAlso
               String.Equals(k_cf, NormalizeCf(_current.CodFiscal), StringComparison.Ordinal)
    End Function

    Private Sub UpdateCodesState()
        gridCoduri.Enabled = CodesAllowed()
        If _current Is Nothing Then
            lblCoduri.Text = "Coduri angajament"
        ElseIf IsInternalPartner() Then
            lblCoduri.Text = "Coduri angajament — nu se folosesc la un partener intern"
        ElseIf NormalizeCf(txtCodFiscal.Text).Length = 0 Then
            lblCoduri.Text = "Coduri angajament — introduceți întâi codul fiscal"
        ElseIf Not _current.IdFurnizor.HasValue AndAlso _current.IdPartener.HasValue AndAlso NormalizeCf(txtCodFiscal.Text).Length > 10 Then
            lblCoduri.Text = "Coduri angajament — codul fiscal nu este al unei firme (cel mult 10 cifre)"
        ElseIf Not CodesAllowed() Then
            lblCoduri.Text = "Coduri angajament — salvați întâi noul cod fiscal"
        ElseIf _current.IdPartener.HasValue Then
            lblCoduri.Text = $"Coduri angajament — {_current.Denumire}"
        Else
            lblCoduri.Text = "Coduri angajament — partener nou"
        End If
    End Sub

    ' The accounts offered to a code are the ones the accounts grid holds now.
    Private Sub GridCoduri_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridCoduri.ComboItemsRequested
        Try
            If e.ColumnKey <> ColCont Then Return
            Dim k_items As New List(Of Object) From {NoAccount}
            k_items.AddRange(AccountIbans())
            Dim k_now As String = CellText(gridCoduri(ColCont, e.RowIndex))
            If k_now.Length > 0 AndAlso Not k_items.Contains(k_now) Then k_items.Add(k_now)
            e.Items = k_items
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridCoduri_ComboItemsRequested", ex)
        End Try
    End Sub

    Private Sub GridCoduri_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridCoduri.CellValidating
        Try
            Dim k_text As String = CellText(e.ProposedValue)
            If e.ColumnKey = ColCont AndAlso String.Equals(k_text, NoAccount, StringComparison.Ordinal) Then k_text = String.Empty
            e.ProposedValue = k_text
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridCoduri_CellValidating", ex)
        End Try
    End Sub

    Private Sub GridCoduri_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridCoduri.CellValueChanged
        Try
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridCoduri_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub ParteneriForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Try
            If e.KeyData <> Keys.Insert OrElse Not gridCoduri.ContainsFocus Then Return
            If _current Is Nothing OrElse _busy OrElse Not CodesAllowed() Then Return
            e.SuppressKeyPress = True
            If Not gridCoduri.CommitPendingEdit() Then Return
            Dim row As KBotDataRow = gridCoduri.AddRow()
            row(ColDelete) = DeleteCaption
            row.IsDirty = True
            SetDirty(True)
            Dim index As Integer = gridCoduri.RowCount - 1
            gridCoduri.EnsureVisible(index)
            gridCoduri.EditCell(ColCodAng, index)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.ParteneriForm_KeyDown", ex)
        End Try
    End Sub

    ' Esc twice removes a code just added with Insert. Existing codes use the grid's normal revert.
    Private Sub GridCoduri_RowCancelRequested(sender As Object, e As KBotRowCancelEventArgs) Handles gridCoduri.RowCancelRequested
        Try
            If _busy OrElse e.RowIndex < 0 OrElse e.RowIndex >= gridCoduri.RowCount Then Return
            If gridCoduri(ColId, e.RowIndex) IsNot Nothing OrElse gridCoduri(ColIdLeg, e.RowIndex) IsNot Nothing Then Return
            e.Handled = True
            gridCoduri.RemoveRowAt(e.RowIndex)
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridCoduri_RowCancelRequested", ex)
        End Try
    End Sub

    Private Sub GridCoduri_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridCoduri.ButtonClick
        Try
            If e.ColumnKey <> ColDelete OrElse _busy Then Return
            If e.RowIndex < 0 OrElse e.RowIndex >= gridCoduri.RowCount Then Return
            Dim id As Object = gridCoduri(ColId, e.RowIndex)
            Dim k_idLeg As Object = gridCoduri(ColIdLeg, e.RowIndex)
            If id IsNot Nothing Then
                _deletedCodes.Add(Convert.ToInt32(id, CultureInfo.InvariantCulture))
            ElseIf k_idLeg IsNot Nothing Then
                _deletedLegs.Add(Convert.ToInt32(k_idLeg, CultureInfo.InvariantCulture))
            End If
            gridCoduri.RemoveRowAt(e.RowIndex)
            SetDirty(True)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.GridCoduri_ButtonClick", ex)
        End Try
    End Sub

    ' The codes as the grid shows them; the first row without «Cod ang.» (or a code used twice) is reported and opened.
    ' An internal partner sends none.
    Private Function ReadCodes(k_accounts As List(Of PartenerCont), ByRef problem As String) As List(Of PartenerCod)
        Dim k_list As New List(Of PartenerCod)()
        If IsInternalPartner() Then Return k_list
        Dim k_seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For i As Integer = 0 To gridCoduri.RowCount - 1
            Dim row As KBotDataRow = gridCoduri.Rows(i)
            Dim k_codAng As String = CellText(row(ColCodAng))
            Dim k_codInd As String = CellText(row(ColCodInd))
            If k_codAng.Length = 0 Then
                problem = $"Codurile de angajament, rândul {i + 1}: completați «Cod ang.»."
            ElseIf Not k_seen.Add(k_codAng & "|" & k_codInd) Then
                problem = $"Codurile de angajament, rândul {i + 1}: " &
                          $"{If(k_codInd.Length = 0, k_codAng, k_codAng & "-" & k_codInd)} apare de două ori."
            End If
            If problem IsNot Nothing Then
                gridCoduri.EnsureVisible(i)
                gridCoduri.EditCell(ColCodAng, i)
                Return k_list
            End If
            Dim k_id As Object = row(ColId)
            Dim k_idLeg As Object = row(ColIdLeg)
            Dim k_iban As String = CellText(row(ColCont))
            Dim k_account As PartenerCont = k_accounts.FirstOrDefault(
                Function(k_a) String.Equals(k_a.Iban, k_iban, StringComparison.Ordinal))
            k_list.Add(New PartenerCod() With {
                .Id = If(k_id Is Nothing, CType(Nothing, Integer?), Convert.ToInt32(k_id, CultureInfo.InvariantCulture)),
                .IdLeg = If(k_idLeg Is Nothing, CType(Nothing, Integer?), Convert.ToInt32(k_idLeg, CultureInfo.InvariantCulture)),
                .ContBancar = k_iban,
                .IdCont = k_account?.IdCont,
                .CodAng = k_codAng,
                .CodInd = k_codInd})
        Next
        Return k_list
    End Function

End Class
