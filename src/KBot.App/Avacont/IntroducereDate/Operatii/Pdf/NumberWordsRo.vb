Option Strict On
Imports System.Globalization

''' <summary>
''' Slice AV02-15 -- a number in Romanian words WITHOUT spaces, without diacritics, ported from the Access module NumberWordsRO (mdl_NumberWordsRO.txt) so that the
''' «adica» line of the PDF «Ordin de plata» reads exactly as the Access report prints it (e.g. 490.05 -> «patrusutenouazecivirgulazerocinci lei.»).
''' Fractional part: one digit = tens («.5» = cincizeci); two to four digits keep every leading zero as «zero», the rest read as a whole number; at most 4 decimals.
''' </summary>
Friend NotInheritable Class NumberWordsRo

    Private Sub New()
    End Sub

    Private Shared ReadOnly Units As String() = "zero unu doi trei patru cinci sase sapte opt noua".Split(" "c)
    Private Shared ReadOnly UnitsFeminine As String() = "zero una doua trei patru cinci sase sapte opt noua".Split(" "c)
    Private Shared ReadOnly Teens As String() = "zece unsprezece doisprezece treisprezece paisprezece cincisprezece saisprezece saptesprezece optsprezece nouasprezece".Split(" "c)
    Private Shared ReadOnly TensOfWhole As String() = "  douazeci treizeci patruzeci cincizeci saizeci saptezeci optzeci nouazeci".Split(" "c)
    Private Shared ReadOnly TensOfFraction As String() = " zece douazeci treizeci patruzeci cincizeci saizeci saptezeci optzeci nouazeci".Split(" "c)
    Private Shared ReadOnly Hundreds As String() = " osuta douasute treisute patrusute cincisute sasesute saptesute optsute nouasute".Split(" "c)

    ''' <summary>Access <c>SumaLit</c>: the words of the amount and « lei.».</summary>
    Friend Shared Function SumaLit(k_amount As Double) As String
        Return ToWords(k_amount.ToString("R", CultureInfo.InvariantCulture)) & " lei."
    End Function

    ''' <summary>Access <c>NumberToWordsNoSpace</c>; an invalid text gives an empty string (as the VBA function exits).</summary>
    Friend Shared Function ToWords(k_value As String) As String
        Dim k_text As String = If(k_value, String.Empty).Trim().Replace(" ", String.Empty)
        If k_text.Length = 0 Then Return String.Empty
        Dim k_hasComma As Boolean = k_text.Contains(","c)
        Dim k_hasDot As Boolean = k_text.Contains("."c)
        If k_hasComma AndAlso k_hasDot Then Return String.Empty
        Dim k_int As String = k_text
        Dim k_frac As String = String.Empty
        If k_hasComma OrElse k_hasDot Then
            Dim k_parts As String() = k_text.Split(If(k_hasComma, ","c, "."c))
            If k_parts.Length <> 2 Then Return String.Empty
            k_int = k_parts(0)
            k_frac = k_parts(1)
        End If
        If k_int.Length = 0 Then k_int = "0"
        Dim k_number As Double
        If Not Double.TryParse(k_int, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) Then Return String.Empty
        If k_number < 0 OrElse k_number > 999999999.0 OrElse k_number <> Math.Floor(k_number) Then Return String.Empty
        If k_frac.Length > 0 Then
            If k_frac.Length > 4 OrElse Not k_frac.All(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c) Then Return String.Empty
        End If

        Dim k_result As String = WholeToWords(CLng(k_number))
        If k_frac.Length > 0 Then
            k_result &= "virgula"
            If k_frac.Length = 1 Then
                Dim k_digit As Integer = Integer.Parse(k_frac, CultureInfo.InvariantCulture)
                If k_digit >= 1 AndAlso k_digit <= 9 Then k_result &= TensOfFraction(k_digit)
            Else
                Dim k_firstNonZero As Integer = 0
                For k_i As Integer = 0 To k_frac.Length - 1
                    If k_frac(k_i) <> "0"c Then
                        k_firstNonZero = k_i + 1
                        Exit For
                    End If
                Next
                For k_i As Integer = 1 To k_firstNonZero - 1
                    k_result &= Units(0)
                Next
                If k_firstNonZero > 0 Then
                    Dim k_rest As String = k_frac.Substring(k_firstNonZero - 1)
                    k_result &= If(k_rest.Length = 1, Units(Integer.Parse(k_rest, CultureInfo.InvariantCulture)), WholeToWords(Long.Parse(k_rest, CultureInfo.InvariantCulture)))
                End If
            End If
        End If
        Return k_result
    End Function

    Private Shared Function WholeToWords(k_n As Long) As String
        If k_n = 0 Then Return "zero"
        Dim k_result As String = String.Empty
        Dim k_millions As Long = k_n \ 1000000L
        k_n = k_n Mod 1000000L
        Dim k_thousands As Long = k_n \ 1000L
        Dim k_rest As Long = k_n Mod 1000L
        If k_millions > 0 Then
            Select Case k_millions
                Case 1
                    k_result = "unmilion"
                Case 2
                    k_result = "douamilioane"
                Case Else
                    k_result = ThreeDigits(k_millions, False) & "milioane"
            End Select
        End If
        If k_thousands > 0 Then
            Select Case k_thousands
                Case 1
                    k_result &= "omie"
                Case 2
                    k_result &= "douamii"
                Case Else
                    k_result &= ThreeDigits(k_thousands, True) & "mii"
            End Select
        End If
        If k_rest > 0 Then k_result &= ThreeDigits(k_rest, False)
        Return k_result
    End Function

    Private Shared Function ThreeDigits(k_n As Long, k_feminine As Boolean) As String
        Dim k_h As Integer = CInt(k_n \ 100L)
        Dim k_r As Integer = CInt(k_n Mod 100L)
        Dim k_result As String = String.Empty
        If k_h > 0 Then k_result = Hundreds(k_h)
        If k_r > 0 Then
            If k_r < 10 Then
                k_result &= If(k_feminine, UnitsFeminine(k_r), Units(k_r))
            ElseIf k_r < 20 Then
                k_result &= Teens(k_r - 10)
            Else
                Dim k_t As Integer = k_r \ 10
                Dim k_u As Integer = k_r Mod 10
                k_result &= TensOfWhole(k_t)
                If k_u > 0 Then k_result &= "si" & If(k_feminine, UnitsFeminine(k_u), Units(k_u))
            End If
        End If
        Return k_result
    End Function

End Class
