Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice ME01-42. The received e-invoice of a payment allocation (<c>TZ_PlatiFacturi.IdPrimita</c>) is found ONLY through the evidence operation it pays:
''' <c>TZ_PlatiFacturi.IdEvidentiere</c> = <c>EF_PrimiteOperatii.IdOperatie</c>. One invoice = one evidence: an evidence operation linked to two different
''' e-invoices is an error of the data and stops the migration, nothing is chosen. A PAYMENT operation (<c>Tip</c> or document <c>Fel</c> «P») may cover several
''' invoices and is not an evidence. An allocation whose evidence operation has no e-invoice stays without one.
''' </summary>
Friend NotInheritable Class AvcFacturaPrimita

    Private Const Area As String = "EF_PrimiteOperatii"

    Private Const SharedEvidenceSql As String =
        "SELECT e.`IdOperatie`, o.`IdOperatieAccess`, o.`Explicatie`, GROUP_CONCAT(DISTINCT e.`IdPrimita` ORDER BY e.`IdPrimita` SEPARATOR ', ') " &
        "FROM `EF_PrimiteOperatii` e JOIN `TZ_Oper` o ON o.`IdOper` = e.`IdOperatie` JOIN `TZ_Documente` d ON d.`IdDocument` = o.`IdDocument` " &
        "WHERE e.`IdOperatie` > 0 AND COALESCE(o.`Tip`, '') <> 'P' AND COALESCE(d.`Fel`, '') <> 'P' " &
        "GROUP BY e.`IdOperatie`, o.`IdOperatieAccess`, o.`Explicatie` HAVING COUNT(DISTINCT e.`IdPrimita`) > 1 ORDER BY e.`IdOperatie`"

    ' only the allocations that came from Access, and only where nothing is set
    Private Const CompleteSql As String =
        "UPDATE `TZ_PlatiFacturi` a JOIN (SELECT `IdOperatie`, MIN(`IdPrimita`) AS `IdPrimita` FROM `EF_PrimiteOperatii` WHERE `IdOperatie` > 0 " &
        "GROUP BY `IdOperatie` HAVING COUNT(DISTINCT `IdPrimita`) = 1) e ON e.`IdOperatie` = a.`IdEvidentiere` " &
        "SET a.`IdPrimita` = e.`IdPrimita` WHERE a.`IdPrimita` IS NULL AND a.`IdAlocareAccess` IS NOT NULL"

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Verification, Access side: the evidence operations of the ticked units whose Access links (EFT_O) name more than one invoice. Slice ME01-61: it reads ALL the links of the file
    ''' (not only the ones the import would write, so no operation is missed), leaves out the links the operator already left out in «Legături e-factură», and names every invoice
    ''' (number, date, supplier, amount) so the operator knows what it is about.
    ''' </summary>
    Public Shared Function CheckAccess(k_context As AvcContext, k_rows As IEnumerable(Of AvcEftLinkRow), k_set As AvcOperatiiSet, k_excluded As ICollection(Of String)) As List(Of Finding)
        Try
            Dim k_groups = AvcEfLinkChoices.Groups(k_context, k_rows, k_set, k_excluded, True)
            Dim k_findings As New List(Of Finding)()
            If k_groups.Count = 0 Then Return k_findings
            Dim k_info = AvcEfLinkChoices.ReadInvoices(k_context, New HashSet(Of Integer)(k_groups.SelectMany(Function(k_g) k_g.Rows.Select(Function(k_r) k_r.IdEft.Value))))
            Dim k_documents As New Dictionary(Of (Integer, Integer), AvcDocumentRow)()
            For Each k_doc In k_set.Documente
                k_documents((k_doc.IdUnitate, k_doc.IdDocument)) = k_doc
            Next
            Dim k_lines As New List(Of String)()
            Dim k_sources As New List(Of AvcSourceRow)()
            For Each k_group In k_groups
                Dim k_text As New List(Of String)()
                For Each k_id In k_group.Rows.Select(Function(k_r) k_r.IdEft.Value).Distinct().OrderBy(Function(k_i) k_i)
                    Dim k_invoice As AvcEfInvoice = Nothing
                    k_text.Add(If(k_info.TryGetValue(k_id, k_invoice), k_invoice.Describe(), "factura IDEFT " & k_id.ToString(CultureInfo.InvariantCulture)))
                Next
                Dim k_situation As New AvcEfSituation() With {
                    .IdUnitate = k_group.IdUnitate, .UnitLabel = k_context.UnitLabel(k_group.IdUnitate), .IdOperatie = k_group.Operation.IdOperatie}
                Dim k_doc As AvcDocumentRow = Nothing
                If k_group.Operation.IdDocument.HasValue AndAlso k_documents.TryGetValue((k_group.IdUnitate, k_group.Operation.IdDocument.Value), k_doc) Then
                    k_situation.NumarNC = k_doc.NumarNC
                    k_situation.NumarDocument = k_doc.NumarDocument
                    k_situation.DataDocument = k_doc.DataDocument
                End If
                k_lines.Add($"{AvcEfLinkChoices.Capital(k_situation.OperationText())}: {k_group.Operation.Explicatie} – " & String.Join("; ", k_text))
                k_sources.Add(k_group.Operation.SourceRow)
            Next
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.EFACTURA, FindingClass.Blocant, Area, String.Empty,
                $"{k_lines.Count} operații de evidențiere sunt legate de mai multe e-facturi (o factură = o evidențiere). Alegeți factura care rămâne în «Legături e-factură»; Access nu se schimbă.", k_lines.Count).
                WithDetail(String.Join(vbLf, k_lines)), k_sources))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcFacturaPrimita.CheckAccess", ex)
            Throw
        End Try
    End Function

    ''' <summary>Verification, server side: the same error among the links already in the target. Server I/O: logs and rethrows.</summary>
    Public Shared Function CheckTarget(k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If Not TablesExist(k_cn, Nothing) Then Return k_findings
            Dim k_lines = SharedEvidences(k_cn, Nothing)
            If k_lines.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.EFACTURA, FindingClass.Blocant, Area, String.Empty,
                    $"În «{k_cn.Database}», {k_lines.Count} operații de evidențiere sunt legate de mai multe e-facturi (o factură = o evidențiere).", k_lines.Count).
                    WithDetail(String.Join(vbLf, k_lines)))
            End If
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcFacturaPrimita.CheckTarget", ex)
            Throw
        End Try
    End Function

    ''' <summary>Write: refuses the shared evidences, then sets the invoice of the allocations that have none. Can run any number of times.</summary>
    Public Shared Sub Complete(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_progress As IProgress(Of String))
        Try
            If Not TablesExist(k_cn, k_transaction) Then
                k_progress.Report("Legătura plată – e-factură: tabelele plăților sau ale e-facturilor lipsesc, nu s-a completat nimic.")
                Return
            End If
            Dim k_shared = SharedEvidences(k_cn, k_transaction)
            If k_shared.Count > 0 Then
                Throw New InvalidOperationException("Operații de evidențiere legate de mai multe e-facturi (o factură = o evidențiere):" & vbLf &
                                                    String.Join(vbLf, k_shared))
            End If
            k_dump.WriteStatement("TZ_PlatiFacturi", CompleteSql)
            Dim k_changed As Integer
            Using k_cmd As New MySqlCommand(CompleteSql, k_cn, k_transaction)
                k_changed = k_cmd.ExecuteNonQuery()
            End Using
            k_progress.Report($"«TZ_PlatiFacturi»: {k_changed.ToString(CultureInfo.InvariantCulture)} alocări au primit e-factura prin operația de evidențiere.")
        Catch ex As Exception
            GlobalErrorLog.Write("AvcFacturaPrimita.Complete", ex)
            Throw
        End Try
    End Sub

    Friend Shared Function IsPayment(k_op As AvcOperRow, k_documents As Dictionary(Of (Integer, Integer), AvcDocumentRow)) As Boolean
        If String.Equals(k_op.Tip, "P", StringComparison.OrdinalIgnoreCase) Then Return True
        Dim k_doc As AvcDocumentRow = Nothing
        Return k_op.IdDocument.HasValue AndAlso k_documents.TryGetValue((k_op.IdUnitate, k_op.IdDocument.Value), k_doc) AndAlso
               String.Equals(k_doc.Fel, "P", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function TablesExist(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Boolean
        Return {"TZ_PlatiFacturi", "TZ_Oper", "TZ_Documente", "EF_PrimiteOperatii"}.
               All(Function(k_table) AvcSql.TableExists(k_cn, k_cn.Database, k_table, k_transaction))
    End Function

    Private Shared Function SharedEvidences(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of String)
        Dim k_result As New List(Of String)()
        Using k_cmd As New MySqlCommand(SharedEvidenceSql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_access As String = If(k_reader.IsDBNull(1), "-", k_reader.GetInt32(1).ToString(CultureInfo.InvariantCulture))
                    k_result.Add($"IdOper {k_reader.GetInt32(0).ToString(CultureInfo.InvariantCulture)} (operația Access {k_access}) " &
                                 $"{If(k_reader.IsDBNull(2), String.Empty, k_reader.GetString(2))} – IdPrimita {Convert.ToString(k_reader.GetValue(3), CultureInfo.InvariantCulture)}")
                End While
            End Using
        End Using
        Return k_result
    End Function

End Class
