Imports System.Text.RegularExpressions

''' <summary>
''' The two small rules on a bank account text that the partner steps use: the account without spaces, in capitals, and the shape of an IBAN.
''' Moved from KBot.Migrator (ME01-46, 02.12.2026) when AVC.Migrator stopped depending on it; the account writing is in
''' <c>AvcPartnerAccounts</c>.
''' </summary>
Friend NotInheritable Class PartnerAccounts

    Private Shared ReadOnly IbanShape As New Regex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant)

    Private Sub New()
    End Sub

    Public Shared Function Compact(k_text As String) As String
        Return New String(If(k_text, String.Empty).Where(Function(k_ch) Not Char.IsWhiteSpace(k_ch)).ToArray()).ToUpperInvariant()
    End Function

    Public Shared Function IsIban(k_compact As String) As Boolean
        Return IbanShape.IsMatch(If(k_compact, String.Empty))
    End Function

End Class
