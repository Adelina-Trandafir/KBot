Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Xml.Linq

''' <summary>
''' One <c>f1103_indicator</c> of a budget file F1103 (slice ORG0-01): a budget line, with the amounts the file gives it.
''' An attribute the file does not carry stays empty (text) or <c>Nothing</c> (amount): nothing is made up.
''' </summary>
Public NotInheritable Class F1103Indicator
    ' Functional classification: chapter / subchapter / paragraph.
    Public Property CfCap As String = String.Empty
    Public Property CfScap As String = String.Empty
    Public Property CfPar As String = String.Empty
    ' Economic classification: title / article / alinea.
    Public Property CeTitlu As String = String.Empty
    Public Property CeArt As String = String.Empty
    Public Property CeAlin As String = String.Empty
    Public Property CbAn0 As Decimal?
    Public Property CbAn1 As Decimal?
    Public Property CbAn2 As Decimal?
    Public Property CbAn3 As Decimal?
    Public Property CbAnUlt As Decimal?
    Public Property CaAn0 As Decimal?
    Public Property LimitaCaAn0 As Decimal?

    ''' <summary>The functional code as the operator reads it: «65.03.02».</summary>
    Public ReadOnly Property CodFunctional As String
        Get
            Return $"{CfCap}.{CfScap}.{CfPar}"
        End Get
    End Property

    ''' <summary>The economic code as the operator reads it: «20.01.07».</summary>
    Public ReadOnly Property CodEconomic As String
        Get
            Return $"{CeTitlu}.{CeArt}.{CeAlin}"
        End Get
    End Property
End Class

''' <summary>A <c>f1103_buget</c> block: a sector / program / source of financing with its lines.</summary>
Public NotInheritable Class F1103Buget
    Public Property CodSecBug As String = String.Empty
    Public Property CodProgBug As String = String.Empty
    Public Property CodSfin As String = String.Empty
    ''' <summary>Empty when the block carries no <c>sect</c> (the sector 01 blocks do not).</summary>
    Public Property Sect As String = String.Empty
    Public ReadOnly Property Indicatori As New List(Of F1103Indicator)()
End Class

''' <summary>A whole F1103 file: the header attributes and the budget blocks.</summary>
Public NotInheritable Class F1103Document
    Public Property DRec As String = String.Empty
    Public Property SumaControl As String = String.Empty
    Public Property LunaR As String = String.Empty
    Public Property An As String = String.Empty
    Public Property NumeIp As String = String.Empty
    Public Property CuiIp As String = String.Empty
    Public Property Special As String = String.Empty
    Public Property TipBug As String = String.Empty
    Public Property AnApr As String = String.Empty
    Public Property OrdTert As String = String.Empty
    Public ReadOnly Property Bugete As New List(Of F1103Buget)()
End Class

''' <summary>
''' Reads the XML that «Descarca XML» of finantare.org gives (namespace <c>mfp:anaf:dgti:f1103:declaratie:v1</c>), the same
''' shape the Access form <c>Buget_Individual</c> writes. Throws on a file that is not a F1103 (no logging here: KBot.Domain
''' cannot reach the error log; the caller logs).
''' </summary>
Public NotInheritable Class F1103Reader

    Private Shared ReadOnly Ns As XNamespace = "mfp:anaf:dgti:f1103:declaratie:v1"

    Private Sub New()
    End Sub

    ''' <summary>
    ''' A fiscal code made comparable (slice ORG0-02): letters and digits only, upper case, a leading «RO» before a digit
    ''' dropped. The same rule the server applies (<c>utils/partner_accounts.normalize_cui</c>): change both or none.
    ''' </summary>
    Public Shared Function NormalizeCui(value As String) As String
        Dim k_clean As String = New String(If(value, String.Empty).Where(Function(k_ch) Char.IsLetterOrDigit(k_ch)).ToArray()).ToUpperInvariant()
        If k_clean.Length > 2 AndAlso k_clean.StartsWith("RO", StringComparison.Ordinal) AndAlso Char.IsDigit(k_clean(2)) Then
            k_clean = k_clean.Substring(2)
        End If
        Return k_clean
    End Function

    ''' <summary>
    ''' Reads a file. The site's file DECLARES <c>encoding="utf-16"</c> but its bytes are single-byte text (checked on
    ''' 2026_11_02_buget.xml, 04.12.2026), so loading it by path fails: the text is read first and parsed from the string,
    ''' where the declaration is ignored.
    ''' </summary>
    Public Shared Function ReadFile(path As String) As F1103Document
        If String.IsNullOrWhiteSpace(path) Then Throw New ArgumentException("path is empty.", NameOf(path))
        Return Parse(File.ReadAllText(path))
    End Function

    Public Shared Function Parse(text As String) As F1103Document
        If String.IsNullOrWhiteSpace(text) Then Throw New FormatException("Fișierul F1103 este gol.")
        Dim k_doc As XDocument = XDocument.Parse(text)
        Dim k_root As XElement = k_doc.Root
        If k_root Is Nothing OrElse k_root.Name <> Ns + "f1103" Then
            Throw New FormatException("Fișierul nu este un F1103 (lipsește elementul f1103 din spațiul de nume așteptat).")
        End If

        Dim k_result As New F1103Document() With {
            .DRec = Attr(k_root, "d_rec"), .SumaControl = Attr(k_root, "suma_control"), .LunaR = Attr(k_root, "luna_r"),
            .An = Attr(k_root, "an"), .NumeIp = Attr(k_root, "nume_ip"), .CuiIp = Attr(k_root, "cui_ip"),
            .Special = Attr(k_root, "special"), .TipBug = Attr(k_root, "tip_bug"), .AnApr = Attr(k_root, "an_apr"),
            .OrdTert = Attr(k_root, "ord_tert")}

        For Each k_b As XElement In k_root.Elements(Ns + "f1103_buget")
            Dim k_buget As New F1103Buget() With {
                .CodSecBug = Attr(k_b, "cod_sec_bug"), .CodProgBug = Attr(k_b, "cod_prog_bug"),
                .CodSfin = Attr(k_b, "cod_sfin"), .Sect = Attr(k_b, "sect")}
            For Each k_i As XElement In k_b.Elements(Ns + "f1103_indicator")
                k_buget.Indicatori.Add(New F1103Indicator() With {
                    .CfCap = Attr(k_i, "cf_cap"), .CfScap = Attr(k_i, "cf_scap"), .CfPar = Attr(k_i, "cf_par"),
                    .CeTitlu = Attr(k_i, "ce_titlu"), .CeArt = Attr(k_i, "ce_art"), .CeAlin = Attr(k_i, "ce_alin"),
                    .CbAn0 = Amount(k_i, "cb_an_0"), .CbAn1 = Amount(k_i, "cb_an_1"), .CbAn2 = Amount(k_i, "cb_an_2"),
                    .CbAn3 = Amount(k_i, "cb_an_3"), .CbAnUlt = Amount(k_i, "cb_an_ult"), .CaAn0 = Amount(k_i, "ca_an_0"),
                    .LimitaCaAn0 = Amount(k_i, "limita_ca_an_0")})
            Next
            k_result.Bugete.Add(k_buget)
        Next
        Return k_result
    End Function

    Private Shared Function Attr(k_el As XElement, k_name As String) As String
        Dim k_a As XAttribute = k_el.Attribute(k_name)
        Return If(k_a Is Nothing, String.Empty, k_a.Value)
    End Function

    Private Shared Function Amount(k_el As XElement, k_name As String) As Decimal?
        Dim k_a As XAttribute = k_el.Attribute(k_name)
        If k_a Is Nothing OrElse String.IsNullOrWhiteSpace(k_a.Value) Then Return Nothing
        Dim k_value As Decimal
        If Not Decimal.TryParse(k_a.Value, NumberStyles.Number, CultureInfo.InvariantCulture, k_value) Then
            Throw New FormatException($"Suma «{k_a.Value}» din atributul {k_name} nu este un număr.")
        End If
        Return k_value
    End Function

End Class
