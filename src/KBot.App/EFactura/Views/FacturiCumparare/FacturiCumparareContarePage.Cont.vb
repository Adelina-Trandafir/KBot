Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>Slice AV19-01: the angajament code and the supplier's account of the payment.</summary>
Partial Public Class FacturiCumparareContarePage

    ' Slice AV19-01: the angajament code and the account. With several codes, or several accounts and none «implicit», the operator chooses.
    Private Sub ClearPaymentChoices()
        cmbCodAng.Items.Clear()
        cmbCodAng.SelectedIndex = -1
        cmbCodAng.Enabled = False
        cmbIban.Items.Clear()
        cmbIban.SelectedIndex = -1
        cmbIban.Enabled = False
    End Sub

    ' Reached from ShowResult, while _filling is set.
    Private Sub FillPaymentChoices(k_r As EFacturaContariRaspuns)
        ClearPaymentChoices()
        For Each k_code As PlataCodAngajament In k_r.Coduri
            cmbCodAng.Items.Add(CType(k_code, Object))
        Next
        cmbCodAng.SelectedItem = CType(k_r.Coduri.FirstOrDefault(Function(k_c) Nullable.Equals(k_c.IdLegInd, k_r.IdLegInd)), Object)
        cmbCodAng.Enabled = k_r.Coduri.Count > 1
        For Each k_account As PlataCont In k_r.Conturi
            cmbIban.Items.Add(CType(k_account, Object))
        Next
        cmbIban.SelectedItem = CType(k_r.Conturi.FirstOrDefault(Function(k_a) Nullable.Equals(k_a.IdCont, k_r.IdCont)), Object)
        cmbIban.Enabled = k_r.Conturi.Count > 1 OrElse (k_r.Conturi.Count = 1 AndAlso cmbIban.SelectedItem Is Nothing)
    End Sub

    Private Sub CmbCodAng_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCodAng.SelectedIndexChanged
        Try
            If _filling Then Return
            Dim k_code As PlataCodAngajament = TryCast(cmbCodAng.SelectedItem, PlataCodAngajament)
            If k_code IsNot Nothing Then RaiseEvent CodAles(k_code.IdLegInd)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareContarePage.CmbCodAng_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub CmbIban_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIban.SelectedIndexChanged
        Try
            If _filling Then Return
            Dim k_account As PlataCont = TryCast(cmbIban.SelectedItem, PlataCont)
            If k_account IsNot Nothing Then RaiseEvent ContAles(k_account.IdCont)
        Catch ex As Exception
            GlobalErrorLog.Write("FacturiCumparareContarePage.CmbIban_SelectedIndexChanged", ex)
        End Try
    End Sub

End Class
