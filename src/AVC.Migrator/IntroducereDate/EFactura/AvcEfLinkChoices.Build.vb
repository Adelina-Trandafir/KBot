Imports System.Data.OleDb
Imports System.Globalization
Imports System.IO
Imports KBot.Common

' Slice ME01-61: finding the evidence operations that are linked to several received e-invoices, and the invoice each of them should keep.
Partial Friend NotInheritable Class AvcEfLinkChoices

    ''' <summary>A payment allocation of Access <c>PlatiFacturi</c>, as far as this window needs it.</summary>
    Private NotInheritable Class AllocationRow
        Public Property IdUnitate As Integer
        Public Property IdPlata As Integer
        Public Property IdFactura As Integer
        Public Property Platit As Decimal?
        Public Property DataPlata As Date?
    End Class

    ''' <summary>The ticked units by their source (<c>cale.accdb</c>, column Sursa), as the importer uses them for an EFT_O row without a unit.</summary>
    Friend Shared Function UnitBySursa(k_context As AvcContext) As Dictionary(Of String, List(Of Integer))
        Dim k_result As New Dictionary(Of String, List(Of Integer))(StringComparer.OrdinalIgnoreCase)
        For Each k_unit In k_context.Units.Where(Function(k_u) k_u.HasUnitFile AndAlso k_u.Sursa IsNot Nothing AndAlso k_u.Sursa.Trim().Length > 0)
            Dim k_list As List(Of Integer) = Nothing
            Dim k_sursa As String = k_unit.Sursa.Trim()
            If Not k_result.TryGetValue(k_sursa, k_list) Then
                k_list = New List(Of Integer)()
                k_result(k_sursa) = k_list
            End If
            If Not k_list.Contains(k_unit.IdUnitate) Then k_list.Add(k_unit.IdUnitate)
        Next
        Return k_result
    End Function

    ''' <summary>The unit of an EFT_O row: its own <c>IdUnitate</c>, else the one ticked unit whose source is the row's <c>Sursa</c>; Nothing otherwise.</summary>
    Friend Shared Function UnitOf(k_row As AvcEftLinkRow, k_unitBySursa As IDictionary(Of String, List(Of Integer))) As Integer?
        If k_row.IdUnitate.HasValue Then Return k_row.IdUnitate
        Dim k_units As List(Of Integer) = Nothing
        If k_row.Sursa.Length > 0 AndAlso k_unitBySursa.TryGetValue(k_row.Sursa, k_units) AndAlso k_units.Count = 1 Then Return k_units(0)
        Return Nothing
    End Function

    ''' <summary>
    ''' The evidence operations of the ticked units whose links name more than one invoice. A payment operation is not an evidence (one payment may cover several invoices)
    ''' and an operation that is not in Access <c>Oper</c> is reported by the link check, not here. With <paramref name="k_withoutExcluded"/> the links the operator already
    ''' left out do not count: what is left is the problem the operator has still to solve.
    ''' </summary>
    Friend Shared Function Groups(k_context As AvcContext, k_rows As IEnumerable(Of AvcEftLinkRow), k_set As AvcOperatiiSet, k_excluded As ICollection(Of String),
                                  k_withoutExcluded As Boolean) As List(Of (IdUnitate As Integer, Operation As AvcOperRow, Rows As List(Of AvcEftLinkRow)))
        Try
            Dim k_unitBySursa = UnitBySursa(k_context)
            Dim k_ticked As New HashSet(Of Integer)(k_context.Units.Where(Function(k_u) k_u.HasUnitFile).Select(Function(k_u) k_u.IdUnitate))
            Dim k_documents As New Dictionary(Of (Integer, Integer), AvcDocumentRow)()
            For Each k_doc In k_set.Documente
                k_documents((k_doc.IdUnitate, k_doc.IdDocument)) = k_doc
            Next
            Dim k_operations As New Dictionary(Of (Integer, Integer), AvcOperRow)()
            For Each k_op In k_set.Operatii
                k_operations((k_op.IdUnitate, k_op.IdOperatie)) = k_op
            Next
            Dim k_result As New List(Of (IdUnitate As Integer, Operation As AvcOperRow, Rows As List(Of AvcEftLinkRow)))()
            Dim k_byOperation As New Dictionary(Of (Integer, Integer), List(Of AvcEftLinkRow))()
            For Each k_row In k_rows
                If Not k_row.IdEft.HasValue OrElse Not k_row.IdOperatie.HasValue Then Continue For
                If k_withoutExcluded AndAlso k_excluded.Contains(k_row.IdEfto) Then Continue For
                Dim k_unit = UnitOf(k_row, k_unitBySursa)
                If Not k_unit.HasValue OrElse Not k_ticked.Contains(k_unit.Value) Then Continue For
                Dim k_key = (k_unit.Value, k_row.IdOperatie.Value)
                Dim k_list As List(Of AvcEftLinkRow) = Nothing
                If Not k_byOperation.TryGetValue(k_key, k_list) Then
                    k_list = New List(Of AvcEftLinkRow)()
                    k_byOperation(k_key) = k_list
                End If
                k_list.Add(k_row)
            Next
            For Each k_pair In k_byOperation.OrderBy(Function(k_p) k_p.Key.Item1).ThenBy(Function(k_p) k_p.Key.Item2)
                If k_pair.Value.Select(Function(k_r) k_r.IdEft.Value).Distinct().Count() < 2 Then Continue For
                Dim k_operation As AvcOperRow = Nothing
                If Not k_operations.TryGetValue(k_pair.Key, k_operation) OrElse AvcFacturaPrimita.IsPayment(k_operation, k_documents) Then Continue For
                k_result.Add((k_pair.Key.Item1, k_operation, k_pair.Value))
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.Groups", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' The situations for the window: every evidence operation of the ticked units linked to more than one invoice, with the invoices as the operator reads them, the partner found
    ''' on the operation, the invoice the detection proposes and the choice already recorded. Reads the received-invoices file and the unit files (only reads). Access I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Build(k_context As AvcContext, k_rows As IEnumerable(Of AvcEftLinkRow), k_set As AvcOperatiiSet, k_excluded As ICollection(Of String)) As List(Of AvcEfSituation)
        Try
            Dim k_groups = Groups(k_context, k_rows, k_set, k_excluded, False)
            Dim k_result As New List(Of AvcEfSituation)()
            If k_groups.Count = 0 Then Return k_result
            Dim k_ids As New HashSet(Of Integer)(k_groups.SelectMany(Function(k_g) k_g.Rows.Select(Function(k_r) k_r.IdEft.Value)))
            Dim k_info = ReadInvoices(k_context, k_ids)
            Dim k_allocations = ReadAllocations(k_context)
            Dim k_documents As New Dictionary(Of (Integer, Integer), AvcDocumentRow)()
            For Each k_doc In k_set.Documente
                k_documents((k_doc.IdUnitate, k_doc.IdDocument)) = k_doc
            Next

            For Each k_group In k_groups
                Dim k_situation As New AvcEfSituation() With {
                    .IdUnitate = k_group.IdUnitate, .UnitLabel = k_context.UnitLabel(k_group.IdUnitate), .IdOperatie = k_group.Operation.IdOperatie,
                    .Explicatie = k_group.Operation.Explicatie}
                Dim k_doc As AvcDocumentRow = Nothing
                If k_group.Operation.IdDocument.HasValue AndAlso k_documents.TryGetValue((k_group.IdUnitate, k_group.Operation.IdDocument.Value), k_doc) Then
                    k_situation.NumarNC = k_doc.NumarNC
                    k_situation.NumarDocument = k_doc.NumarDocument
                    k_situation.DataDocument = k_doc.DataDocument
                End If
                For Each k_byInvoice In k_group.Rows.GroupBy(Function(k_r) k_r.IdEft.Value).OrderBy(Function(k_g) k_g.Key)
                    Dim k_invoice As New AvcEfInvoice() With {.IdEft = k_byInvoice.Key}
                    Dim k_known As AvcEfInvoice = Nothing
                    If k_info.TryGetValue(k_byInvoice.Key, k_known) Then
                        k_invoice.Numar = k_known.Numar
                        k_invoice.Data = k_known.Data
                        k_invoice.Cui = k_known.Cui
                        k_invoice.Furnizor = k_known.Furnizor
                        k_invoice.Total = k_known.Total
                    End If
                    k_invoice.Links.AddRange(k_byInvoice)
                    k_situation.Invoices.Add(k_invoice)
                Next
                DetectPartner(k_situation, k_set, k_allocations)
                AddPayments(k_situation, k_allocations)
                Propose(k_situation, k_excluded)
                k_result.Add(k_situation)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.Build", ex)
            Throw
        End Try
    End Function

    ' The choice already recorded wins; else the one invoice whose tax code is the partner's, as a PROPOSAL the operator still confirms.
    Private Shared Sub Propose(k_situation As AvcEfSituation, k_excluded As ICollection(Of String))
        Dim k_kept = k_situation.Invoices.Where(Function(k_i) Not k_i.Links.All(Function(k_l) k_excluded.Contains(k_l.IdEfto))).ToList()
        If k_kept.Count = 1 AndAlso k_situation.Invoices.Count > 1 AndAlso
           k_situation.Invoices.Where(Function(k_i) Not ReferenceEquals(k_i, k_kept(0))).All(Function(k_i) k_i.Links.All(Function(k_l) k_excluded.Contains(k_l.IdEfto))) Then
            k_situation.Chosen = k_kept(0)
            k_situation.IsSaved = True
            Return
        End If
        Dim k_matches = k_situation.Invoices.Where(Function(k_i) k_i.MatchesPartner).ToList()
        If k_matches.Count = 1 Then
            k_situation.Chosen = k_matches(0)
            k_situation.Proposed = True
        End If
    End Sub

    ' ---- the partner of the operation -------------------------------------------------------------------------------

    ' The supplier: the partner on the credit of 401 of the evidence; else, from the payment, the partner on the debit of 401. No partner = nothing is proposed.
    Private Shared Sub DetectPartner(k_situation As AvcEfSituation, k_set As AvcOperatiiSet, k_allocations As List(Of AllocationRow))
        Dim k_code As String = SingleCode(k_set.Credit, k_situation.IdUnitate, k_situation.IdOperatie)
        If k_code.Length > 0 Then
            k_situation.PartnerSource = "creditul contului 401 al operației " & k_situation.IdOperatie.ToString(CultureInfo.InvariantCulture)
        Else
            For Each k_payment In k_allocations.Where(Function(k_a) k_a.IdUnitate = k_situation.IdUnitate AndAlso k_a.IdFactura = k_situation.IdOperatie).
                                                Select(Function(k_a) k_a.IdPlata).Distinct().OrderBy(Function(k_id) k_id)
                k_code = SingleCode(k_set.Debit, k_situation.IdUnitate, k_payment)
                If k_code.Length > 0 Then
                    k_situation.PartnerSource = "debitul contului 401 al plății " & k_payment.ToString(CultureInfo.InvariantCulture)
                    Exit For
                End If
            Next
        End If
        If k_code.Length = 0 Then Return
        k_situation.PartnerCode = k_code
        Dim k_partner As AvcPartnerRow = Nothing
        If k_set.Parteneri.TryGetValue(k_situation.IdUnitate.ToString(CultureInfo.InvariantCulture) & "|" & k_code, k_partner) Then
            k_situation.PartnerName = k_partner.Denumire
            k_situation.PartnerCui = k_partner.CodFiscal
            Dim k_cui As String = Digits(k_partner.CodFiscal)
            If k_cui.Length > 0 Then
                For Each k_invoice In k_situation.Invoices
                    k_invoice.MatchesPartner = String.Equals(Digits(k_invoice.Cui), k_cui, StringComparison.Ordinal)
                Next
            End If
        End If
    End Sub

    ' The one partner code on the 401 lines of an operation; empty when there is none or when the lines name several partners (nothing is guessed).
    Private Shared Function SingleCode(k_lines As IEnumerable(Of AvcLinieRow), k_unit As Integer, k_operation As Integer) As String
        Dim k_codes = k_lines.Where(Function(k_l) k_l.IdUnitate = k_unit AndAlso k_l.IdOperatie = k_operation AndAlso k_l.SimbolCont.Trim().StartsWith("401", StringComparison.Ordinal)).
                              Select(Function(k_l) k_l.CodPartener.Trim()).
                              Where(Function(k_c) k_c.Length > 0 AndAlso k_c <> "0").
                              Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        Return If(k_codes.Count = 1, k_codes(0), String.Empty)
    End Function

    ''' <summary>A tax code as digits only: no «RO», no spaces, no leading zeros. Empty when nothing is left.</summary>
    Friend Shared Function Digits(k_code As String) As String
        If String.IsNullOrWhiteSpace(k_code) Then Return String.Empty
        Dim k_upper As String = k_code.ToUpperInvariant().Replace("RO", String.Empty)
        Return New String(k_upper.Where(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c).ToArray()).TrimStart("0"c)
    End Function

    Private Shared Sub AddPayments(k_situation As AvcEfSituation, k_allocations As List(Of AllocationRow))
        For Each k_row In k_allocations.Where(Function(k_a) k_a.IdUnitate = k_situation.IdUnitate AndAlso k_a.IdFactura = k_situation.IdOperatie).OrderBy(Function(k_a) k_a.IdPlata)
            Dim k_text As String = "plata " & k_row.IdPlata.ToString(CultureInfo.InvariantCulture)
            If k_row.DataPlata.HasValue Then k_text &= " din " & DateText(k_row.DataPlata.Value)
            If k_row.Platit.HasValue Then k_text &= ", " & AmountText(k_row.Platit.Value) & " lei"
            k_situation.Payments.Add(k_text)
        Next
    End Sub

    ' ---- Access reads (only reads) ----------------------------------------------------------------------------------

    ''' <summary>
    ''' The invoices the operator needs to recognise: number, date, supplier, tax code, total, read from <c>EFT</c> of the received-invoices file. An invoice that is not found
    ''' (or a file that is not there) is simply not in the answer, and the text names the invoice by its IDEFT. Access I/O: logs and rethrows.
    ''' </summary>
    Friend Shared Function ReadInvoices(k_context As AvcContext, k_ids As ICollection(Of Integer)) As Dictionary(Of Integer, AvcEfInvoice)
        Try
            Dim k_result As New Dictionary(Of Integer, AvcEfInvoice)()
            If k_ids.Count = 0 OrElse k_context.EfReceivedFile.Length = 0 OrElse Not File.Exists(k_context.EfReceivedFile) Then Return k_result
            Using k_cn = AccessProvider.Open(k_context.EfReceivedFile, k_context.AccessPassword)
                Dim k_table As String = AccessSchema.ResolveTableName(k_cn, "EFT")
                If k_table Is Nothing Then Return k_result
                Using k_reader = AccessSchema.OpenKeyReader(k_cn, k_table, {"IDEFT", "NrFact", "DataFact", "CUI", "DenumireP", "TOTAL"})
                    While k_reader.Read()
                        Dim k_id As Integer
                        If Not Integer.TryParse(AvcSql.AsText(k_reader.ValueOrMissing("IDEFT")), NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) OrElse Not k_ids.Contains(k_id) Then Continue While
                        k_result(k_id) = New AvcEfInvoice() With {
                            .IdEft = k_id, .Numar = AvcSql.AsText(k_reader.ValueOrMissing("NrFact")), .Data = AsDate(k_reader.ValueOrMissing("DataFact")),
                            .Cui = AvcSql.AsText(k_reader.ValueOrMissing("CUI")), .Furnizor = AvcSql.AsText(k_reader.ValueOrMissing("DenumireP")),
                            .Total = AsAmount(k_reader.ValueOrMissing("TOTAL"))}
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.ReadInvoices", ex)
            Throw
        End Try
    End Function

    ' The payment allocations of every ticked unit: which payment operation paid which evidence operation.
    Private Shared Function ReadAllocations(k_context As AvcContext) As List(Of AllocationRow)
        Dim k_result As New List(Of AllocationRow)()
        For Each k_unit In k_context.Units.Where(Function(k_u) k_u.HasUnitFile)
            Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                Dim k_table As String = AccessSchema.ResolveTableName(k_cn, "PlatiFacturi")
                If k_table Is Nothing Then Continue For
                Using k_reader = AccessSchema.OpenKeyReader(k_cn, k_table, {"IdPlata", "IdFactura", "Platit", "DataPlata"})
                    While k_reader.Read()
                        Dim k_payment As Integer
                        Dim k_invoice As Integer
                        If Not Integer.TryParse(AvcSql.AsText(k_reader.ValueOrMissing("IdPlata")), NumberStyles.Integer, CultureInfo.InvariantCulture, k_payment) OrElse
                           Not Integer.TryParse(AvcSql.AsText(k_reader.ValueOrMissing("IdFactura")), NumberStyles.Integer, CultureInfo.InvariantCulture, k_invoice) Then Continue While
                        k_result.Add(New AllocationRow() With {
                            .IdUnitate = k_unit.IdUnitate, .IdPlata = k_payment, .IdFactura = k_invoice,
                            .Platit = AsAmount(k_reader.ValueOrMissing("Platit")), .DataPlata = AsDate(k_reader.ValueOrMissing("DataPlata"))})
                    End While
                End Using
            End Using
        Next
        Return k_result
    End Function

    Private Shared Function AsDate(k_value As Object) As Date?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Date Then Return CDate(k_value)
        Dim k_parsed As Date
        Return If(Date.TryParse(AvcSql.AsText(k_value), CultureInfo.InvariantCulture, DateTimeStyles.None, k_parsed), CType(k_parsed, Date?), Nothing)
    End Function

    Private Shared Function AsAmount(k_value As Object) As Decimal?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Decimal OrElse TypeOf k_value Is Double OrElse TypeOf k_value Is Single OrElse TypeOf k_value Is Integer Then Return Convert.ToDecimal(k_value, CultureInfo.InvariantCulture)
        Dim k_parsed As Decimal
        Return If(Decimal.TryParse(AvcSql.AsText(k_value), NumberStyles.Number, CultureInfo.InvariantCulture, k_parsed), CType(k_parsed, Decimal?), Nothing)
    End Function

End Class
