Imports System.Globalization

''' <summary>
''' The kind of document a number is written for. The kind decides the exact text; no caller formats a
''' number of an official document by itself (slice 0134-01).
''' </summary>
Public Enum DocNumberKind
    ''' <summary>Decimal fields of the DDF form data (XFA XML): two decimals, dot, no thousands.</summary>
    DdfXml = 1
    ''' <summary>Decimal fields of the ORD form data (XFA XML): two decimals, dot, no thousands.</summary>
    OrdXml = 2
    ''' <summary>The OP model printed for the Treasury: two decimals, dot, no zero before the dot under 1 (.50).</summary>
    OpPdf = 3
    ''' <summary>Whole-lei attributes of NOTAFD.xml: the value rounded to 2 decimals, then Int() (floor).</summary>
    NotafdWholeLei = 4
End Enum

''' <summary>
''' THE one place that rounds and writes the numbers of the documents sent to ANAF / the Treasury.
''' Every value is first rounded to 2 decimals (half away from zero), so the binary tail of a sum
''' (76363.73000000001) never reaches a form: the XFA decimal fields take it as text, and the scripts
''' of the form then concatenate instead of adding. The separators are the ones the data of each
''' document asks for: a dot for decimals and no thousands separator; the form puts its own
''' «76.363,73» on screen.
''' </summary>
Public NotInheritable Class DocNumbers

    Private Sub New()
    End Sub

    ''' <summary>The value rounded to 2 decimals, half away from zero. Going through Decimal drops the binary tail.</summary>
    Public Shared Function Round2(k_value As Double) As Decimal
        Return Round2(CDec(k_value))
    End Function

    ''' <summary>The value rounded to 2 decimals, half away from zero.</summary>
    Public Shared Function Round2(k_value As Decimal) As Decimal
        Return Math.Round(k_value, 2, MidpointRounding.AwayFromZero)
    End Function

    ''' <summary>The text of a number for the given kind of document.</summary>
    Public Shared Function Text(k_value As Double, k_kind As DocNumberKind) As String
        Return Text(CDec(k_value), k_kind)
    End Function

    ''' <summary>The text of a number for the given kind of document. An unknown kind is an <see cref="ArgumentException"/>.</summary>
    Public Shared Function Text(k_value As Decimal, k_kind As DocNumberKind) As String
        Dim k_rounded As Decimal = Round2(k_value)
        Select Case k_kind
            Case DocNumberKind.DdfXml, DocNumberKind.OrdXml
                Return TwoDecimals(k_rounded)
            Case DocNumberKind.OpPdf
                Dim k_text As String = TwoDecimals(k_rounded)
                If k_text.StartsWith("0.", StringComparison.Ordinal) Then Return k_text.Substring(1)
                If k_text.StartsWith("-0.", StringComparison.Ordinal) Then Return "-" & k_text.Substring(2)
                Return k_text
            Case DocNumberKind.NotafdWholeLei
                Return Math.Floor(k_rounded).ToString("0", CultureInfo.InvariantCulture)
            Case Else
                Throw New ArgumentException("Unknown document number kind: " & CInt(k_kind).ToString(CultureInfo.InvariantCulture), NameOf(k_kind))
        End Select
    End Function

    ' "0.00" with a dot; a zero is always "0.00" (never "-0.00").
    Private Shared Function TwoDecimals(k_rounded As Decimal) As String
        If k_rounded = 0D Then Return "0.00"
        Return k_rounded.ToString("0.00", CultureInfo.InvariantCulture)
    End Function

End Class
