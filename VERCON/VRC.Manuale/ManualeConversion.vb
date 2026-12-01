Imports System.IO
Imports System.Text.RegularExpressions
Imports Row = VRC.Manuale.ManualeRow

Friend NotInheritable Class ManualeConversion
    Private ReadOnly _catalogue As New ManualeCatalogue()
    Private Shared ReadOnly OpeningCode As New Regex("^\s*S\s*\.?\s*I(?:\s|\.|$)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)

    Friend Function ConvertYear(p_year As Integer, p_path As String, p_hash As String, p_sector As String,
                               p_source As Dictionary(Of String, List(Of Row))) As ManualeYear
        Dim report As New YearReport With {.An = p_year, .FisierSursa = p_path, .Sha256Sursa = p_hash}
        Dim output = p_source.Keys.ToDictionary(Function(p_table) p_table, Function(p_table) New List(Of Row)(),
                                                StringComparer.OrdinalIgnoreCase)
        output.Add("Produse", New List(Of Row)())
        output.Add("ProduseP", New List(Of Row)())
        Dim settings As New List(Of Row) From {
            New Row From {{"ID", 1}, {"S", VrcManualeSource.PartnerSetting}, {"V", 1}}
        }
        If p_sector.Length > 0 Then
            settings.Add(New Row From {{"ID", 2}, {"S", VrcManualeSource.SectorSettingPrefix & p_sector}, {"V", 1}})
        End If
        output.Add("Setari", settings)
        If p_source("NR").Count <> 1 Then Throw New InvalidDataException($"{p_year}: tabelul NR trebuie să aibă un singur rând.")
        report.Zecimale = RequiredDecimals(p_source("NR")(0))
        output("NR").Add(p_source("NR")(0))

        Dim accounts = IndexRows(p_source("Masini"), "IdMasina", "Masini")
        If accounts.Values.Any(Function(p_row) Not {"", "M"}.Contains(TextKey(ReadText(p_row, "TIP")))) Then
            Throw New InvalidDataException($"{p_year}: sursa de manuale trebuie să conțină numai conturi de materiale.")
        End If
        Dim accountKeys = _catalogue.RemapShared("Masini", "IdMasina", "IdMasina Masina TIP", p_source("Masini"), output("Masini"))
        Dim clientKeys = _catalogue.RemapShared("Clienti", "IDC", "IDC Denumire Adresa CF J CNP Cont", p_source("Clienti"), output("Clienti"))
        Dim commissionKeys = _catalogue.RemapShared("ComisieNIR", "IdComisie", "IdComisie Receptie1 Receptie2 Receptie3 Receptie4",
                                                    p_source("ComisieNIR"), output("ComisieNIR"))
        Dim vatKeys = _catalogue.RemapShared("TVA", "IdTVA", "IdTVA TVA Explicatie", p_source("TVA"), output("TVA"))

        Dim publishers = IndexRows(p_source("Furnizori"), "IDF", "Furnizori")
        Dim publisherCatalogue As New ManualePublishers()
        For Each name In publishers.Values.Select(Function(p_row) ReadText(p_row, "Denumire")).
            OrderBy(Function(p_name) p_name, StringComparer.Create(Romanian, True))
            publisherCatalogue.Register(name)
        Next
        Dim receipts = IndexRows(p_source("NIR"), "IdIntrare", "NIR")
        Dim consumption = IndexRows(p_source("Iesiri_H"), "IdBonConsum", "Iesiri_H")
        Dim codes As New Dictionary(Of String, String)(StringComparer.Ordinal)
        For Each codeRow In p_source("Coduri")
            Dim code = ReadText(codeRow, "CodProdus")
            If String.IsNullOrWhiteSpace(code) OrElse Not codes.TryAdd(TextKey(code), code) Then
                Throw New InvalidDataException($"{p_year}: Coduri conține un cod gol sau ambiguu.")
            End If
        Next

        Dim ledger As New ManualeLedger()
        Dim productRows As New Dictionary(Of Integer, Row)()
        Dim variantRows As New Dictionary(Of Integer, Row)()
        Dim lots As New Dictionary(Of (Receipt As Integer, Account As Integer, Code As String, Price As Decimal), List(Of Row))()
        Dim incoming = IndexRows(p_source("Intrari"), "ID", "Intrari")
        Dim incomingByReceipt As New Dictionary(Of Integer, List(Of Row))()
        For Each source In incoming.OrderBy(Function(p_item) p_item.Key)
            Dim line = source.Value
            Dim receiptId = RequiredId(line, "IdIntrare")
            If Not receipts.ContainsKey(receiptId) Then Throw New InvalidDataException($"Intrari {source.Key}: NIR {receiptId} lipsește.")
            Dim account = RequiredId(line, "IdMasina")
            Dim codeKey = TextKey(ReadText(line, "CodProdus"))
            Dim code As String = Nothing
            If Not codes.TryGetValue(codeKey, code) Then Throw New InvalidDataException($"Intrari {source.Key}: produsul lipsește din Coduri.")
            Dim built = _catalogue.ResolveVariant(ResolveId(accountKeys, account, "Masini").Value, line, code)
            Dim variantId = RequiredId(built.PriceRow, "IdProdus")
            productRows.TryAdd(RequiredId(built.Product, "ID"), built.Product)
            variantRows.TryAdd(variantId, built.PriceRow)

            Dim converted = CopyFields(line, "ID IdIntrare IDTVA Cant Pret TVA Valoare PUTVA ValoareCUTVA DataSalvare")
            converted("IdProdus") = variantId
            converted("IDTVA") = ResolveId(vatKeys, OptionalId(line, "IDTVA"), "TVA")
            ConvertSaveDate(converted, "Intrari", source.Key, report)
            output("Intrari").Add(converted)

            Append(incomingByReceipt, receiptId, line)
            Append(lots, (receiptId, account, codeKey, Number(line, "PUTVA")), line)
            Dim quantity = Number(line, "Cant")
            ledger.Add(receiptId, account, codeKey, 0, quantity)
            report.CantitateIntrari += quantity
            report.ValoareIntrari += Amount(line("ValoareCUTVA"))
        Next
        output("Produse").AddRange(productRows.Values)
        output("ProduseP").AddRange(variantRows.Values)
        Dim incomingVariants = IndexRows(output("Intrari"), "ID", "Intrari convertite")

        For Each receipt In receipts.Values.OrderBy(Function(p_row) SortDate(p_row("Data"))).
            ThenBy(Function(p_row) Amount(p_row("Numar")))
            Dim id = RequiredId(receipt, "IdIntrare")
            If IsTrue(receipt("Storno")) OrElse OptionalId(receipt, "IdStorno").HasValue Then
                Throw New InvalidDataException($"NIR {id}: conversia de manuale nu include stornările.")
            End If
            Dim invoice = ReadText(receipt, "NrFact")
            Dim opening = VrcConvert.IsOpeningStock(invoice) OrElse OpeningCode.IsMatch(invoice)
            CheckDate(receipt, "Data", id, p_year, opening)
            Dim converted = CopyFields(receipt, "IdIntrare IDF IDFV NrFact Data Numar Valoare DataFc Storno IdStorno FurnizorV")
            converted("Storno") = False
            converted("IdStorno") = Nothing
            Dim publisherNameForReceipt = PublisherName(receipt, publishers)
            Dim publisherId = publisherCatalogue.Register(publisherNameForReceipt)
            converted("IDF") = If(opening, Nothing, publisherId)
            converted("IDFV") = publisherId
            converted("FurnizorV") = publisherNameForReceipt
            If opening Then
                report.StocuriInitiale.Add(New OpeningReceipt With {.IdIntrare = id, .NumarFacturaSursa = invoice})
                If Not VrcConvert.IsOpeningStock(invoice) Then converted("NrFact") = "Stoc initial - " & invoice
            End If

            Dim lines As List(Of Row) = Nothing
            If incomingByReceipt.TryGetValue(id, lines) Then
                Dim classes = lines.Select(Function(p_line) RequiredId(p_line, "IdMasina")).Distinct().ToArray()
                If classes.Length = 1 Then converted("IdMasina") = accountKeys(classes(0))
                If classes.Length > 1 Then
                    report.AnteteCuMaiMulteConturi.Add(New MixedReceipt With {
                        .IdIntrare = id,
                        .Conturi = classes.Select(Function(p_key) ReadText(accounts(p_key), "Masina")).
                            OrderBy(Function(p_name) p_name, StringComparer.Create(Romanian, True)).ToArray()
                    })
                End If
                Dim commissions = lines.Select(Function(p_line) OptionalId(p_line, "IDComisie")).Distinct().ToArray()
                If commissions.Length = 1 Then converted("IdComisie") = ResolveId(commissionKeys, commissions(0), "ComisieNIR")
                If commissions.Length > 1 Then
                    For Each commission In commissions
                        ResolveId(commissionKeys, commission, "ComisieNIR")
                    Next
                    report.Observatii.Add($"NIR {id}: liniile au comisii diferite. Antetul a rămas fără comisie.")
                End If
            End If
            output("NIR").Add(converted)
        Next
        output("Furnizori").AddRange(publisherCatalogue.AccessRows())
        report.Edituri.AddRange(publisherCatalogue.Partners())

        For Each bon In consumption.Values.OrderBy(Function(p_row) SortDate(p_row("DataBC"))).
            ThenBy(Function(p_row) SortBonNumber(ReadText(p_row, "NumarBC")))
            Dim id = RequiredId(bon, "IdBonConsum")
            If IsTrue(bon("Retur")) OrElse OptionalId(bon, "IdRetur").HasValue Then
                Throw New InvalidDataException($"BC {id}: conversia de manuale nu include retururile.")
            End If
            CheckDate(bon, "DataBC", id, p_year, False)
            Dim converted = CopyFields(bon, "IdBonConsum IDC NumarBC DataBC ValoareBC IdMasina Expl Retur IdRetur DataSalvare")
            converted("Retur") = False
            converted("IdRetur") = Nothing
            converted("IdMasina") = ResolveId(accountKeys, RequiredId(bon, "IdMasina"), "Masini")
            converted("IDC") = ResolveId(clientKeys, RequiredId(bon, "IDC"), "Clienti")
            ConvertSaveDate(converted, "Iesiri_H", id, report)
            output("Iesiri_H").Add(converted)
        Next

        Dim amountsByBon As New Dictionary(Of Integer, Decimal)()
        Dim origins As New List(Of ExitOrigin)()
        Dim outRows = IndexRows(p_source("Iesiri"), "ID", "Iesiri")
        For Each source In outRows.OrderBy(Function(p_item) p_item.Key)
            Dim line = source.Value
            Dim bonId = RequiredId(line, "IdBonConsum")
            Dim bon = ExistingRow(consumption, bonId, "Iesiri")
            Dim account = RequiredId(bon, "IdMasina")
            Dim receipt = OptionalId(line, "IdIntrare")
            Dim code = ReadText(line, "CodProdus")
            Dim codeKey = TextKey(code)
            Dim candidates As List(Of Row) = Nothing
            If Not receipt.HasValue OrElse Not lots.TryGetValue((receipt.Value, account, codeKey, Number(line, "PUTVA")), candidates) OrElse
                candidates.Count <> 1 Then
                Throw New InvalidDataException($"Iesiri {source.Key}, BC {bonId}, cod «{code}»: nu se poate identifica o singură linie de intrare de proveniență.")
            End If
            Dim origin = candidates(0)
            Dim originId = RequiredId(origin, "ID")
            Dim variantId = RequiredId(incomingVariants(originId), "IdProdus")

            Dim converted = CopyFields(line, "ID IdBonConsum Cant PUTVA ValoareCUTVA DataSalvare")
            converted("IdProdus") = variantId
            ConvertSaveDate(converted, "Iesiri", source.Key, report)
            output("Iesiri").Add(converted)

            Dim quantity = Number(line, "Cant")
            ledger.Add(receipt.Value, account, codeKey, bonId, quantity)
            Dim lineTotal = Amount(line("ValoareCUTVA"))
            amountsByBon(bonId) = amountsByBon.GetValueOrDefault(bonId) + lineTotal
            report.CantitateIesiri += quantity
            report.ValoareIesiri += lineTotal
            origins.Add(New ExitOrigin With {
                .IdLinieIesire = source.Key, .IdBonConsum = bonId, .NumarBon = ReadText(bon, "NumarBC"),
                .IdIntrare = receipt.Value, .IdLinieIntrare = originId, .IdProdus = variantId,
                .Cont = ReadText(accounts(account), "Masina"),
                .Editura = PublisherName(receipts(receipt.Value), publishers), .Cantitate = quantity,
                .DataBon = SortDate(bon("DataBC")), .DenumireProdus = ReadText(line, "Denumire")
            })
            If TextKey(ReadText(line, "Denumire")) <> TextKey(ReadText(origin, "DenumireProdus")) OrElse
                TextKey(ReadText(line, "UM")) <> TextKey(ReadText(origin, "UM")) Then
                report.Observatii.Add($"Iesiri {source.Key}: denumirea ori UM diferă de intrarea {originId}. Varianta urmează lotul de proveniență.")
            End If
        Next
        report.ProvenientaIesiri.AddRange(origins.OrderBy(Function(p_origin) p_origin.DataBon).
            ThenBy(Function(p_origin) SortBonNumber(p_origin.NumarBon)).
            ThenBy(Function(p_origin) p_origin.DenumireProdus, StringComparer.Create(Romanian, True)))

        ledger.CompareWithSource(p_source("IntrariIesiri"), p_year)
        For Each bon In output("Iesiri_H")
            Dim id = RequiredId(bon, "IdBonConsum")
            Dim total = Amount(bon("ValoareBC"))
            Dim lines = amountsByBon.GetValueOrDefault(id)
            If Math.Round(total, report.Zecimale) <> Math.Round(lines, report.Zecimale) Then
                report.DiferenteBonuri.Add(New BonDifference With {
                    .IdBonConsum = id, .NumarBon = ReadText(bon, "NumarBC"), .TotalAntet = total, .SumaLinii = lines
                })
            End If
        Next
        report.DocumenteIntrare = receipts.Count
        report.BonuriConsum = consumption.Count
        report.LiniiIntrare = incoming.Count
        report.LiniiIesire = outRows.Count
        report.SoldCantitativ = report.CantitateIntrari - report.CantitateIesiri
        report.SoldValoric = report.ValoareIntrari - report.ValoareIesiri
        Return New ManualeYear With {.Tables = output, .Report = report}
    End Function

    Private Shared Sub Append(Of p_TKey)(p_index As Dictionary(Of p_TKey, List(Of Row)), p_key As p_TKey, p_line As Row)
        Dim lines As List(Of Row) = Nothing
        If Not p_index.TryGetValue(p_key, lines) Then
            lines = New List(Of Row)()
            p_index.Add(p_key, lines)
        End If
        lines.Add(p_line)
    End Sub

    Private Shared Function ResolveId(p_index As Dictionary(Of Integer, Integer), p_id As Integer?, p_table As String) As Integer?
        If Not p_id.HasValue Then Return Nothing
        Dim mapped As Integer
        If Not p_index.TryGetValue(p_id.Value, mapped) Then
            Throw New InvalidDataException($"{p_table}: cheia {p_id.Value} este referită din documente și lipsește.")
        End If
        Return mapped
    End Function

    Private Shared Function RequiredDecimals(p_row As Row) As Integer
        Dim value = VrcConvert.ToDecimal(p_row("ZEC"))
        If Not value.HasValue OrElse value.Value < 0D OrElse value.Value > 4D OrElse value.Value <> Math.Truncate(value.Value) Then
            Throw New InvalidDataException("NR.ZEC trebuie să fie un număr întreg între 0 și 4.")
        End If
        Return CInt(value.Value)
    End Function

    Private Shared Function IsTrue(p_value As Object) As Boolean
        Return p_value IsNot Nothing AndAlso Convert.ToBoolean(p_value)
    End Function

    Private Shared Function SortDate(p_value As Object) As DateTime
        Return If(TypeOf p_value Is DateTime, DirectCast(p_value, DateTime), DateTime.MinValue)
    End Function

    Private Shared Function SortBonNumber(p_number As String) As Long
        Dim number = p_number.Trim()
        If number.StartsWith("BC ", StringComparison.OrdinalIgnoreCase) Then number = number.Substring(3)
        Return VrcConvert.LeadingNumber(number).GetValueOrDefault(Long.MaxValue)
    End Function

    Private Shared Sub CheckDate(p_row As Row, p_field As String, p_id As Integer, p_year As Integer, p_opening As Boolean)
        Dim value = p_row(p_field)
        If Not TypeOf value Is DateTime Then Throw New InvalidDataException($"Documentul {p_id} are data {p_field} lipsă.")
        Dim year = DirectCast(value, DateTime).Year
        If year <> p_year AndAlso (Not p_opening OrElse year <> p_year - 1) Then
            Throw New InvalidDataException($"Documentul {p_id} este din {year}, în afara exercițiului {p_year}.")
        End If
    End Sub

    Private Shared Function PublisherName(p_receipt As Row, p_publishers As Dictionary(Of Integer, Row)) As String
        For Each field In {"IDFV", "IDF"}
            Dim key = OptionalId(p_receipt, field)
            Dim publisher As Row = Nothing
            If key.HasValue AndAlso p_publishers.TryGetValue(key.Value, publisher) Then
                Dim name = ReadText(publisher, "Denumire")
                If Not String.IsNullOrWhiteSpace(name) AndAlso field = "IDFV" Then Return name
                Dim copied = ReadText(p_receipt, "FurnizorV")
                If Not String.IsNullOrWhiteSpace(copied) Then Return copied
                If Not String.IsNullOrWhiteSpace(name) Then Return name
            End If
        Next
        Return ReadText(p_receipt, "FurnizorV")
    End Function
End Class

Friend NotInheritable Class ManualeLedger
    Private ReadOnly _quantities As New Dictionary(Of (Receipt As Integer, Account As Integer, Code As String, Bon As Integer), Decimal)()

    Friend Sub Add(p_receipt As Integer, p_account As Integer, p_code As String, p_bon As Integer, p_quantity As Decimal)
        Dim key = (p_receipt, p_account, p_code, p_bon)
        _quantities(key) = _quantities.GetValueOrDefault(key) + p_quantity
    End Sub

    Friend Sub CompareWithSource(p_rows As List(Of Row), p_year As Integer)
        Dim source As New ManualeLedger()
        For Each line In p_rows
            Dim receipt = RequiredId(line, "IdIntrare")
            Dim account = RequiredId(line, "IdMasina")
            Dim bon = OptionalId(line, "IdBonConsum").GetValueOrDefault()
            Dim code = TextKey(ReadText(line, "CodProdus"))
            Dim incoming = Amount(line("CantIntrare"))
            Dim outgoing = Amount(line("CantIesire"))
            If OptionalId(line, "IdRetur").HasValue OrElse OptionalId(line, "IdStorno").HasValue OrElse
                (bon = 0 AndAlso outgoing <> 0D) OrElse (bon <> 0 AndAlso incoming <> 0D) Then
                Throw New InvalidDataException($"IntrariIesiri: mișcare nesuportată la NIR {receipt}, BC {bon}, cod «{code}».")
            End If
            source.Add(receipt, account, code, bon, If(bon = 0, incoming, outgoing))
        Next
        For Each key In _quantities.Keys.Union(source._quantities.Keys)
            Dim expected As Decimal
            Dim actual As Decimal
            If Not _quantities.TryGetValue(key, expected) OrElse Not source._quantities.TryGetValue(key, actual) OrElse
                Math.Abs(expected - actual) >= 0.00005D Then
                Throw New InvalidDataException($"{p_year}, IntrariIesiri: diferență la NIR {key.Receipt}, BC {key.Bon}, cont {key.Account}, cod «{key.Code}».")
            End If
        Next
    End Sub
End Class
