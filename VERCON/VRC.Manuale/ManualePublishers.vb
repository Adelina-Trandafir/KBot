Imports System.Buffers.Binary
Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports Row = VRC.Manuale.ManualeRow

Friend NotInheritable Class ManualePublisher
    Friend Property IdF As Integer
    Public Property Denumire As String
    Public Property CodFiscal As String
End Class

Friend NotInheritable Class ManualePublishers
    Private Shared ReadOnly StockName As New Regex("^(?:STOC|SOLD) INI[TȚŢ]IAL$", RegexOptions.CultureInvariant)
    Private ReadOnly _names As New Dictionary(Of String, ManualePublisher)(StringComparer.Ordinal)
    Private ReadOnly _codes As New HashSet(Of String)(StringComparer.Ordinal)

    Friend Function Register(p_name As String) As Integer?
        Dim display = p_name.Trim()
        Dim nameKey = TextKey(Regex.Replace(display, "\s+", " "))
        If nameKey.Length = 0 OrElse StockName.IsMatch(nameKey) Then Return Nothing

        Dim publisher As ManualePublisher = Nothing
        If _names.TryGetValue(nameKey, publisher) Then Return publisher.IdF

        Dim hash = SHA256.HashData(Encoding.UTF8.GetBytes(nameKey))
        ' The suffix remains outside ANAF's 2–10 digit format even in screens that extract only digits.
        Dim code = VrcManualeSource.PublisherPrefix & BinaryPrimitives.ReadUInt64BigEndian(hash).ToString("D20", CultureInfo.InvariantCulture)
        If Not _codes.Add(code) Then Throw New InvalidDataException($"Două edituri au primit același cod intern la «{display}».")
        publisher = New ManualePublisher With {.IdF = _names.Count + 1, .Denumire = display, .CodFiscal = code}
        _names.Add(nameKey, publisher)
        Return publisher.IdF
    End Function

    Friend Function AccessRows() As IEnumerable(Of Row)
        Return _names.Values.Select(Function(p_item) New Row From {
            {"IDF", p_item.IdF}, {"Denumire", p_item.Denumire}, {"CF", p_item.CodFiscal}
        })
    End Function

    Friend Function Partners() As IEnumerable(Of ManualePublisher)
        Return _names.Values.OrderBy(Function(p_item) p_item.Denumire, StringComparer.Create(Romanian, True))
    End Function

End Class
