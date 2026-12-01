Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice AV03-04: an amount written. The server calculates; its question about the booked operations is asked at once («Nu» keeps the old amounts).
Partial Public Class SalariiPage

    ' 1.234.567,50 as the grid writes it.
    Private Shared ReadOnly _grouped As New Regex("^-?[0-9]{1,3}(\.[0-9]{3})+(,[0-9]+)?$", RegexOptions.CultureInvariant)

    ' The change being worked on: the save waits for it. False = it was refused or answered «Nu».
    Private _calcul As Task(Of Boolean)

    ' UI boundary (event handler).
    Private Sub Grid_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridAng.CellValueChanged, gridLinii.CellValueChanged
        Try
            If _filling OrElse _stat Is Nothing OrElse Not String.Equals(e.ColumnKey, ColSuma, StringComparison.Ordinal) Then Return
            Dim k_grid As KBotDataView = DirectCast(sender, KBotDataView)
            Dim k_found = RowOf(k_grid, e.RowIndex)
            If k_found.Rand Is Nothing Then Return
            If _busy Then
                ShowAmounts()
                Return
            End If
            _calcul = ChangeAmountAsync(k_grid, k_found.Articol, k_found.Rand, e.NewValue)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.Grid_CellValueChanged", ex)
        End Try
    End Sub

    Private Async Function ChangeAmountAsync(k_grid As KBotDataView, k_article As SalariiArticol, k_data As SalariiRand,
                                             k_typed As Object) As Task(Of Boolean)
        Try
            Await Task.Yield()   ' the grid finishes its own commit first
            If IsDisposed OrElse _stat Is Nothing Then Return False
            Dim k_amount As Decimal? = Nothing
            If Not TryReadAmount(k_typed, k_amount) Then
                Return Refuse("Suma scrisă nu este un număr.")
            End If
            If k_amount.HasValue AndAlso Decimal.Round(k_amount.Value, _stat.Antet.Zecimale) <> k_amount.Value Then
                Return Refuse(If(_stat.Antet.Zecimale = 0, "Statul nu are zecimale.", "Suma poate avea cel mult două zecimale."))
            End If
            If Nullable.Equals(k_amount, k_data.Suma) Then
                ShowAmounts()
                Return True
            End If
            Dim k_loaded As SalariiStat = _stat
            Dim k_amounts As Dictionary(Of String, Decimal?) = CurrentAmounts()
            Dim k_result As SalariiCalcul
            SetBusy(True)
            Try
                ' A box opened meanwhile on another cell still shows its amount from before the calculation: it is closed now.
                gridAng.CommitPendingEdit()
                gridLinii.CommitPendingEdit()
                k_result = Await _gate.RunAsync(
                    Function() _api.CalculeazaSalariiAsync(k_loaded.Antet, k_loaded.Versiune, k_amounts, k_data.Cheie, k_amount,
                                                           CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed OrElse Not ReferenceEquals(_stat, k_loaded) Then Return False
            If k_result.Intrebare.Length > 0 Then
                If KBotMessage.Show(Me, k_result.Intrebare, Titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                    ShowAmounts()
                    Return False
                End If
                _confirmari.UnionWith(k_result.Confirmari)
            End If
            k_data.Suma = k_amount
            For Each k_pair As KeyValuePair(Of String, Decimal?) In k_result.Sume
                Dim k_other As SalariiRand = Nothing
                If Not _randuri.TryGetValue(k_pair.Key, k_other) Then Throw New ArgumentException($"Unknown pay-roll row '{k_pair.Key}'.")
                k_other.Suma = k_pair.Value
            Next
            For Each k_pair As KeyValuePair(Of Integer, SalariiTotaluri) In k_result.Totaluri
                Dim k_target As SalariiArticol = k_loaded.Articole.FirstOrDefault(Function(k_a) k_a.Ids = k_pair.Key)
                If k_target IsNot Nothing Then
                    k_target.Totaluri = k_pair.Value
                    _totaluriVechi.Remove(k_target.Ids)
                End If
            Next
            _dirty = True
            ShowAmounts()
            EnableBar(navDocAng)   ' a changed pay roll shows «+» again
            EnableBar(navDocFel)
            DescribeRow(k_article, k_data)
            If k_result.Avertismente.Count > 0 Then
                KBotMessage.Show(Me, String.Join(vbLf & vbLf, k_result.Avertismente), Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            If Not IsDisposed AndAlso k_grid.Enabled Then k_grid.Focus()
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.ChangeAmountAsync", ex)
            Return If(IsDisposed, False, Refuse(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ChangeAmountAsync", ex)
            Return If(IsDisposed, False, Refuse("Suma nu a putut fi calculată. Detalii în jurnalul de erori."))
        End Try
    End Function

    ' The old amounts come back and the operator is told why.
    Private Function Refuse(k_message As String) As Boolean
        ShowAmounts()
        SetStatus(k_message)
        KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Return False
    End Function

    Private Function CurrentAmounts() As Dictionary(Of String, Decimal?)
        Return _randuri.ToDictionary(Function(k_p) k_p.Key, Function(k_p) k_p.Value.Suma, StringComparer.Ordinal)
    End Function

    ' Empty = no amount. «1.234,50», «1234,5» and «1234.5» are read; anything else is refused.
    Friend Shared Function TryReadAmount(k_typed As Object, ByRef k_amount As Decimal?) As Boolean
        k_amount = Nothing
        If k_typed Is Nothing Then Return True
        Dim k_text As String = Convert.ToString(k_typed, _romanian).Trim().Replace(" "c, String.Empty)
        If k_text.Length = 0 Then Return True
        Dim k_number As Decimal
        If _grouped.IsMatch(k_text) Then k_text = k_text.Replace(".", String.Empty)
        If Not Decimal.TryParse(k_text.Replace(","c, "."c), NumberStyles.AllowLeadingSign Or NumberStyles.AllowDecimalPoint,
                                CultureInfo.InvariantCulture, k_number) Then Return False
        k_amount = k_number
        Return True
    End Function

    ' UI boundary (event handler). «2 zecimale» is chosen on a new pay roll only; as in Access, every amount is rounded to the chosen decimals.
    Private Sub ChkZecimale_CheckedChanged(sender As Object, e As EventArgs) Handles chkZecimale.CheckedChanged
        Try
            If _filling OrElse _stat Is Nothing OrElse _stat.Antet.IdStat.HasValue Then Return
            gridAng.CommitPendingEdit()
            gridLinii.CommitPendingEdit()
            Dim k_decimals As Integer = If(chkZecimale.Checked, 2, 0)
            _stat.Antet.Zecimale = k_decimals
            For Each k_article As SalariiArticol In _stat.Articole
                For Each k_data As SalariiRand In k_article.Randuri
                    If Not k_data.Suma.HasValue Then Continue For
                    Dim k_rounded As Decimal = Math.Round(k_data.Suma.Value, k_decimals, MidpointRounding.ToEven)
                    If k_rounded = k_data.Suma.Value Then Continue For
                    k_data.Suma = k_rounded
                    _totaluriVechi.Add(k_article.Ids)
                    _dirty = True
                Next
            Next
            SetDecimals()
            ShowAmounts()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ChkZecimale_CheckedChanged", ex)
        End Try
    End Sub

End Class
