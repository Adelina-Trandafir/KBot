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
''' Slice AV20-10 -- «Elimina debifatii» (plan <c>PLAN_AV_BURSE.md</c> §1.3, D9): the beneficiaries that are already operated and whose tick is cleared are taken out of their operations. They stay
''' in the month, without operations (they can be operated again). Taking out every beneficiary of a payment deletes the payment, its orders and its evidence. A bank whose rows are all
''' operated shows them all ticked: the operator clears the ones to take out.
''' </summary>
Partial Public Class BursePage

    ' The operated beneficiaries of the bank whose tick is cleared.
    Private Function UntickedOperated() As List(Of BurseBeneficiar)
        Dim k_rows As New List(Of BurseBeneficiar)()
        For k_i As Integer = 0 To gridBeneficiari.Rows.Count - 1
            Dim k_b As BurseBeneficiar = TryCast(gridBeneficiari.Rows(k_i).Tag, BurseBeneficiar)
            If k_b IsNot Nothing AndAlso k_b.Operat AndAlso Not gridBeneficiari.GetRowChecked(k_i) Then k_rows.Add(k_b)
        Next
        Return k_rows
    End Function

    ''' <summary>True when at least one operated beneficiary is unticked and nothing else is going on.</summary>
    Private Function CanEliminate() As Boolean
        Return HasBank() AndAlso Not _busy AndAlso Not _salvareIncerta AndAlso UntickedOperated().Count > 0
    End Function

    ' UI boundary: started without await (ribbon).
    Private Async Sub EliminateFromRibbon()
        Try
            If Not CanEliminate() Then Return
            Dim k_rows As List(Of BurseBeneficiar) = UntickedOperated()
            Dim k_ask As String = $"{k_rows.Count.ToString(CultureInfo.InvariantCulture)} burse debifate se scot din operațiile contabile." & vbLf &
                "Ordinele lor de plată se șterg, iar sumele evidențierii și plății se micșorează (dacă nu rămâne nicio bursă pe o plată, se șterg plata și evidențierea ei)." & vbLf &
                "Bursele rămân în lună, neoperate. Continuați?"
            If KBotMessage.Show(Me, k_ask, "Burse", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Dim k_request As New BurseScoateCerere() With {.IdSubunitate = _idSubunitate, .IdLuna = _selLuna.IdLuna, .IdBanca = _selBanca.IdBanca}
            k_request.Ids.AddRange(k_rows.Select(Function(k_b) k_b.IdBursa))
            Dim k_result As BurseScoateRezultat = Nothing
            Try
                SetBusy(True)
                k_result = Await _gate.RunAsync(Function() _api.ScoateBurseAsync(k_request, CancellationToken.None)).ConfigureAwait(True)
            Catch ex As ApiException
                GlobalErrorLog.Write("BursePage.EliminateFromRibbon", ex)
                Warn(ex.Message)
                Return
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return
            Dim k_text As String = $"{k_result.Eliminate.ToString(CultureInfo.InvariantCulture)} burse au fost scoase din operații și au rămas în lună, neoperate."
            If k_result.PlatiSterse > 0 Then k_text &= vbLf & $"Au fost șterse {k_result.PlatiSterse.ToString(CultureInfo.InvariantCulture)} plăți, cu ordinele lor de plată."
            If k_result.EvidenteSterse > 0 Then k_text &= vbLf & $"Au fost șterse {k_result.EvidenteSterse.ToString(CultureInfo.InvariantCulture)} evidențieri."
            LogInfo(k_text.Replace(vbLf, " "))
            Dim k_luna As Integer = _selLuna.IdLuna
            Dim k_banca As Integer = _selBanca.IdBanca
            Await LoadAsync(k_luna, k_banca).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.EliminateFromRibbon", ex)
            Warn("Bursele nu au putut fi scoase din operații. Detalii în jurnalul de erori.")
        End Try
    End Sub

End Class
