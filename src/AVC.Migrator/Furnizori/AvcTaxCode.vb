''' <summary>
''' Slice AV19-03: the check of a fiscal code (Access <c>VER_CF</c>, plan <c>PLAN_FURNIZORI.md</c> §4). It decides which codes are suppliers
''' that can be asked at ANAF. Only <c>AVC.Migrator</c> checks: the server lets the ANAF answer decide.
''' </summary>
''' <remarks>
''' The Access rule: «RO» and the spaces are removed, the code is padded with zeros on the left to 10 digits, and the first 9 digits times
''' 7, 5, 3, 2, 1, 7, 5, 3, 2, summed, times 10, modulo 11 (10 becomes 0) must give the tenth digit. Unlike Access (H17), an empty code,
''' zeros only, a single digit and more than 10 digits do not pass.
''' </remarks>
Friend NotInheritable Class AvcTaxCode

    Private Const FullLength As Integer = 10
    Private Const MinLength As Integer = 2
    Private Shared ReadOnly Weights As Integer() = {7, 5, 3, 2, 1, 7, 5, 3, 2}

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The code as <c>Furnizori</c> keeps it (digits only, no «RO», no leading zeros) when it passes the check; empty otherwise.
    ''' </summary>
    Public Shared Function Normalize(k_code As String) As String
        If String.IsNullOrWhiteSpace(k_code) Then Return String.Empty
        Dim k_digits As String = New String(k_code.ToUpperInvariant().Replace("RO", String.Empty).Where(Function(k_c) Not Char.IsWhiteSpace(k_c)).ToArray())
        If k_digits.Length < MinLength OrElse k_digits.Length > FullLength Then Return String.Empty
        If Not k_digits.All(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c) Then Return String.Empty
        Dim k_trimmed As String = k_digits.TrimStart("0"c)
        If k_trimmed.Length < MinLength Then Return String.Empty
        Dim k_full As String = k_digits.PadLeft(FullLength, "0"c)
        Dim k_sum As Integer = 0
        For k_index As Integer = 0 To Weights.Length - 1
            k_sum += (AscW(k_full(k_index)) - AscW("0"c)) * Weights(k_index)
        Next
        Dim k_control As Integer = (k_sum * 10) Mod 11
        If k_control = 10 Then k_control = 0
        Return If(k_control = AscW(k_full(FullLength - 1)) - AscW("0"c), k_trimmed, String.Empty)
    End Function

End Class
