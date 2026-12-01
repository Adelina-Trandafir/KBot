Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice AV19-01: the angajament code and the bank account of the payment. The server proposes both; with several codes
''' on the classification, or several accounts and none «implicit», the operator chooses. A chosen code brings its account.
''' </summary>
Partial Public Class FacturiPlatiPage

    Private Sub ClearPaymentChoices()
        cmbCodAng.Items.Clear()
        cmbCodAng.SelectedIndex = -1
        cmbCodAng.Enabled = False
        cmbIban.Items.Clear()
        cmbIban.SelectedIndex = -1
        cmbIban.Enabled = False
    End Sub

    ' Reached from LoadPartnerAsync, while _filling is set.
    Private Sub FillPaymentChoices(k_data As FacturiPartener)
        ClearPaymentChoices()
        For Each k_code As PlataCodAngajament In k_data.Coduri
            cmbCodAng.Items.Add(CType(k_code, Object))
        Next
        cmbCodAng.SelectedItem = CType(k_data.Coduri.FirstOrDefault(Function(k_c) Nullable.Equals(k_c.IdLegInd, k_data.IdLegInd)), Object)
        cmbCodAng.Enabled = k_data.Coduri.Count > 1
        For Each k_account As PlataCont In k_data.Conturi
            cmbIban.Items.Add(CType(k_account, Object))
        Next
        cmbIban.SelectedItem = CType(k_data.Conturi.FirstOrDefault(Function(k_a) Nullable.Equals(k_a.IdCont, k_data.IdCont)), Object)
        cmbIban.Enabled = k_data.Conturi.Count > 1 OrElse (k_data.Conturi.Count = 1 AndAlso cmbIban.SelectedItem Is Nothing)
    End Sub

    Private Sub CmbCodAng_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCodAng.SelectedIndexChanged
        Try
            If _filling Then Return
            Dim k_code As PlataCodAngajament = TryCast(cmbCodAng.SelectedItem, PlataCodAngajament)
            If k_code Is Nothing OrElse k_code.Iban.Length = 0 Then Return
            For Each k_item As Object In cmbIban.Items
                Dim k_account As PlataCont = TryCast(k_item, PlataCont)
                If k_account IsNot Nothing AndAlso String.Equals(k_account.Iban, k_code.Iban, StringComparison.Ordinal) Then
                    cmbIban.SelectedItem = k_item
                    Exit For
                End If
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiPlatiPage.CmbCodAng_SelectedIndexChanged", ex)
        End Try
    End Sub

    ' Why the payment cannot be made with what is chosen, or "".
    Private Function PaymentChoiceProblem() As String
        If cmbCodAng.Items.Count > 1 AndAlso cmbCodAng.SelectedItem Is Nothing Then
            Return "Partenerul are mai multe coduri de angajament pe această clasificație; alegeți unul."
        End If
        If cmbIban.SelectedItem Is Nothing Then
            Return If(cmbIban.Items.Count > 0, "Alegeți contul partenerului: are mai multe și niciunul «implicit».",
                      "Partenerul nu are niciun cont bancar configurat: nu se poate face ordinul de plată.")
        End If
        Return String.Empty
    End Function

    Private Function ChosenCodeId() As Integer?
        Return TryCast(cmbCodAng.SelectedItem, PlataCodAngajament)?.IdLegInd
    End Function

    Private Function ChosenAccountId() As Integer?
        Return TryCast(cmbIban.SelectedItem, PlataCont)?.IdCont
    End Function

End Class
