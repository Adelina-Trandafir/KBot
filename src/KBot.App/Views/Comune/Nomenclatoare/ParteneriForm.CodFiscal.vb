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

''' <summary>The fiscal code of the partner (ANAF) and the bank of an IBAN (AVACONT_COMUN.BIC).</summary>
Partial Public Class ParteneriForm

    ' ── Fiscal code (ANAF) and bank (BIC) ──────────────────────────────────────

    ''' <summary>The digits of a fiscal code ("RO 21015411" = "21015411"), as the server compares them.</summary>
    Private Shared Function NormalizeCf(raw As String) As String
        Dim text As String = If(raw, String.Empty).Trim().ToUpperInvariant()
        If text.StartsWith("RO", StringComparison.Ordinal) Then text = text.Substring(2)
        Return New String(text.Where(Function(ch) ch >= "0"c AndAlso ch <= "9"c).ToArray())
    End Function

    ''' <summary>The bank of a Romanian IBAN from AVACONT_COMUN.BIC (characters 5-8), or "".</summary>
    Private Function BankFromIban(iban As String) As String
        If _catalog Is Nothing Then Return String.Empty
        Dim compact As String = New String(If(iban, String.Empty).Where(Function(ch) Not Char.IsWhiteSpace(ch)).ToArray()).ToUpperInvariant()
        If compact.Length < 8 Then Return String.Empty
        Dim bank As String = Nothing
        Return If(_catalog.Bic.TryGetValue(compact.Substring(4, 4), bank), If(bank, String.Empty), String.Empty)
    End Function

    ''' <summary>
    ''' Why <paramref name="cf"/> cannot be this partner's code (the unit's own, or another listed
    ''' partner's), or Nothing. The server checks again against every partner, hidden ones too.
    ''' </summary>
    Private Function FiscalCodeProblem(cf As String) As String
        If _catalog Is Nothing OrElse cf.Length = 0 OrElse IsTypeTwo(_current) Then Return Nothing
        If String.Equals(cf, _catalog.CfUnitate, StringComparison.Ordinal) Then
            Return $"Codul fiscal {cf} este chiar al unității; unitatea nu poate fi propriul partener."
        End If
        Dim other As Partener = _catalog.Partners.FirstOrDefault(
            Function(x) Not IsTypeTwo(x) AndAlso String.Equals(NormalizeCf(x.CodFiscal), cf, StringComparison.Ordinal) AndAlso
                        Not (_current IsNot Nothing AndAlso _current.IdPartener.HasValue AndAlso
                             Nullable.Equals(x.IdPartener, _current.IdPartener)))
        If other Is Nothing Then Return Nothing
        Return $"Există deja un partener cu codul fiscal {other.CodFiscal}: {other.CodPartener} — {other.Denumire}." & vbLf &
               "Poate exista un singur partener pentru un cod fiscal."
    End Function

    ' A Tip 2 partner has no fiscal code of its own: it is neither required nor compared (slice AV19-01).
    Private Shared Function IsTypeTwo(k_p As Partener) As Boolean
        Return k_p IsNot Nothing AndAlso String.Equals(If(k_p.Tip, String.Empty).Trim(), "2", StringComparison.Ordinal)
    End Function

    Private Sub TxtCodFiscal_Leave(sender As Object, e As EventArgs)
        Try
            LookupFiscalCode()
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.TxtCodFiscal_Leave", ex)
        End Try
    End Sub

    Private Sub TxtCodFiscal_FieldKeyDown(sender As Object, e As KeyEventArgs) Handles txtCodFiscal.FieldKeyDown
        Try
            If e.KeyCode <> Keys.Enter Then Return
            e.SuppressKeyPress = True
            LookupFiscalCode()
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.TxtCodFiscal_FieldKeyDown", ex)
        End Try
    End Sub

    ' UI boundary: a changed fiscal code is checked, then ANAF fills the name and the address (new
    ' partner or existing one). The same code left twice asks only once.
    Private Async Sub LookupFiscalCode()
        Try
            If _current Is Nothing OrElse _loading OrElse _busy OrElse _api Is Nothing Then Return
            Dim cf As String = NormalizeCf(txtCodFiscal.Text)
            If String.Equals(cf, _cfChecked, StringComparison.Ordinal) Then Return
            _cfChecked = cf
            If cf.Length = 0 Then Return
            ' ANAF knows firms: a Tip 2 partner and a scholarship beneficiary (a CNP) are not looked up (slice AV19-01).
            If IsTypeTwo(_current) OrElse _current.Grup = PartenerGrup.Burse Then Return
            If cf.Length < 2 OrElse cf.Length > 10 Then
                KBotMessage.Show(Me, $"«{txtCodFiscal.Text.Trim()}» nu este un cod fiscal valid.",
                                 "Cod fiscal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim problem As String = FiscalCodeProblem(cf)
            If problem IsNot Nothing Then
                KBotMessage.Show(Me, problem, "Cod fiscal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Dim info As PartenerAnaf
            SetBusy(True, "Se caută codul fiscal la ANAF…")
            Try
                info = Await _gate.RunAsync(Function() _api.GetPartenerAnafAsync(cf, CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False, Nothing)
            End Try
            If IsDisposed OrElse _current Is Nothing Then Return
            ' The operator may have typed another code while ANAF answered.
            If Not String.Equals(NormalizeCf(txtCodFiscal.Text), cf, StringComparison.Ordinal) Then Return
            txtDenumire.Text = info.Denumire
            txtAdresa.Text = info.Adresa
        Catch ex As ApiException
            GlobalErrorLog.Write("ParteneriForm.LookupFiscalCode", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Cod fiscal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.LookupFiscalCode", ex)
            If Not IsDisposed Then ShowWarning("Căutarea la ANAF a eșuat. Detalii în jurnalul de erori.", "Cod fiscal")
        End Try
    End Sub

End Class
