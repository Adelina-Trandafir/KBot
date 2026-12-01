Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json
Imports Row = VRC.Manuale.ManualeRow

Friend NotInheritable Class ManualeRow
    Inherits Dictionary(Of String, Object)

    Friend Sub New()
        MyBase.New(StringComparer.OrdinalIgnoreCase)
    End Sub
End Class

Friend Module ManualeRows
    Friend ReadOnly Romanian As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")

    Friend Function IndexRows(p_rows As IEnumerable(Of Row), p_field As String, p_table As String) As Dictionary(Of Integer, Row)
        Dim result As New Dictionary(Of Integer, Row)()
        For Each entry In p_rows
            Dim key = RequiredId(entry, p_field)
            If Not result.TryAdd(key, entry) Then Throw New InvalidDataException($"{p_table}.{p_field} are cheia repetată {key}.")
        Next
        Return result
    End Function

    Friend Function RequiredId(p_row As Row, p_field As String) As Integer
        Dim key = OptionalId(p_row, p_field)
        If Not key.HasValue Then Throw New InvalidDataException($"Valoare lipsă sau zero în {p_field}.")
        Return key.Value
    End Function

    Friend Function OptionalId(p_row As Row, p_field As String) As Integer?
        Dim value = VrcConvert.ToDecimal(p_row(p_field))
        If Not value.HasValue OrElse value.Value = 0D Then Return Nothing
        Dim key As Integer
        Dim reason As String = Nothing
        If Not VrcConvert.WholeInt(value.Value, key, reason) Then Throw New InvalidDataException($"{p_field}: {reason}.")
        Return key
    End Function

    Friend Function ExistingRow(p_index As Dictionary(Of Integer, Row), p_key As Integer, p_label As String) As Row
        Dim result As Row = Nothing
        If Not p_index.TryGetValue(p_key, result) Then Throw New InvalidDataException($"{p_label}: nu există cheia {p_key}.")
        Return result
    End Function

    Friend Function CopyFields(p_source As Row, p_fields As String) As Row
        Dim result As New Row()
        For Each field In p_fields.Split(" "c)
            Dim value As Object = Nothing
            p_source.TryGetValue(field, value)
            result.Add(field, value)
        Next
        Return result
    End Function

    Friend Function ReadText(p_row As Row, p_field As String) As String
        Return Convert.ToString(p_row(p_field), CultureInfo.InvariantCulture)
    End Function

    Friend Function TextKey(p_value As String) As String
        Return Romanian.TextInfo.ToUpper(p_value.Trim().Normalize(NormalizationForm.FormC))
    End Function

    Friend Function Number(p_row As Row, p_field As String) As Decimal
        Dim value = VrcConvert.ToDecimal(p_row(p_field))
        If Not value.HasValue Then Throw New InvalidDataException($"Lipsește valoarea numerică din {p_field}.")
        Return value.Value
    End Function

    Friend Function Amount(p_value As Object) As Decimal
        Return VrcConvert.ToDecimal(p_value).GetValueOrDefault()
    End Function

    Friend Sub ConvertSaveDate(p_line As Row, p_table As String, p_id As Integer, p_report As YearReport)
        Dim value = p_line("DataSalvare")
        If value Is Nothing OrElse TypeOf value Is DateTime Then Return
        Dim raw = Convert.ToString(value, CultureInfo.InvariantCulture)
        Dim parsed As DateTime
        If DateTime.TryParse(raw, Romanian, DateTimeStyles.AllowWhiteSpaces, parsed) OrElse
            DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, parsed) Then
            p_line("DataSalvare") = parsed
        Else
            p_line("DataSalvare") = Nothing
            If Not String.IsNullOrWhiteSpace(raw) Then
                p_report.Observatii.Add($"{p_table} {p_id}: DataSalvare «{raw}» a rămas doar în raport.")
            End If
        End If
    End Sub
End Module

''' <summary>VRC.Migrator reunites catalogue rows by their numeric source key across exercises.</summary>
Friend NotInheritable Class ManualeCatalogue
    Private ReadOnly _sharedKeys As New Dictionary(Of String, Dictionary(Of String, Integer))(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _products As New Dictionary(Of (Account As Integer, Title As String, Unit As String), Row)()
    Private ReadOnly _variants As New Dictionary(Of (Product As Integer, Price As Decimal, Code As String), Row)()

    Friend Function RemapShared(p_table As String, p_field As String, p_fields As String,
                                p_input As List(Of Row), p_output As List(Of Row)) As Dictionary(Of Integer, Integer)
        Dim keys As Dictionary(Of String, Integer) = Nothing
        If Not _sharedKeys.TryGetValue(p_table, keys) Then
            keys = New Dictionary(Of String, Integer)(StringComparer.Ordinal)
            _sharedKeys.Add(p_table, keys)
        End If

        Dim sourceKeys As New Dictionary(Of Integer, Integer)()
        For Each item In IndexRows(p_input, p_field, p_table).OrderBy(Function(p_item) p_item.Key)
            Dim fields = CopyFields(item.Value, p_fields)
            Dim signature = JsonSerializer.Serialize(fields)
            Dim id As Integer
            If Not keys.TryGetValue(signature, id) Then
                id = keys.Count + 1
                keys.Add(signature, id)
            End If
            sourceKeys.Add(item.Key, id)
            fields(p_field) = id
            p_output.Add(fields)
        Next
        Return sourceKeys
    End Function

    Friend Function ResolveVariant(p_account As Integer, p_incoming As Row, p_code As String) As (Product As Row, PriceRow As Row)
        Dim title = ReadText(p_incoming, "DenumireProdus")
        Dim unit = ReadText(p_incoming, "UM")
        If String.IsNullOrWhiteSpace(title) OrElse String.IsNullOrWhiteSpace(unit) Then
            Throw New InvalidDataException($"Intrarea {p_incoming("ID")} pentru «{p_code}» are denumirea sau UM lipsă.")
        End If
        Dim productKey = (p_account, TextKey(title), TextKey(unit))
        Dim cpv = ReadText(p_incoming, "CPV")
        Dim product As Row = Nothing
        If Not _products.TryGetValue(productKey, product) Then
            product = New Row() From {
                {"ID", _products.Count + 1}, {"IdMasina", p_account}, {"DenumireP", title}, {"UM", unit}, {"CPV", cpv}
            }
            _products.Add(productKey, product)
        ElseIf Romanian.CompareInfo.Compare(cpv, ReadText(product, "CPV"), CompareOptions.IgnoreCase) > 0 Then
            ' The Access transfer used Max(CPV) for this product.
            product("CPV") = cpv
        End If

        Dim price = Number(p_incoming, "PUTVA")
        Dim productId = RequiredId(product, "ID")
        Dim variantKey = (productId, price, TextKey(p_code))
        Dim variantRow As Row = Nothing
        If Not _variants.TryGetValue(variantKey, variantRow) Then
            variantRow = New Row() From {
                {"IdProdus", _variants.Count + 1}, {"ID", productId}, {"PUTVA", price}
            }
            _variants.Add(variantKey, variantRow)
        End If
        Return (product, variantRow)
    End Function
End Class
