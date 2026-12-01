Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

' Slice AV04-01: the lookups of the operation templates in one query each, and their write in groups of rows.
Partial Friend NotInheritable Class AvcSablonOperatiiStep

    ' Every fixed partner and every classification the templates name, asked at once and put in the caches the per-line lookups read.
    ' A classification the target holds more than once is left to the one-key query, which keeps taking the one it takes.
    Private Sub PrimeLookups(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_partners As Dictionary(Of String, Long?),
                             k_classes As Dictionary(Of String, ClassRef))
        AvcKeyLookup.PrimePartnerIds(k_cn, k_transaction,
            _set.Rows.SelectMany(Function(k_r) k_r.Linii.SelectMany(Function(k_l) {(Unit:=k_r.IdUnitate, Mark:=k_l.PartDebit), (Unit:=k_r.IdUnitate, Mark:=k_l.PartCredit)})),
            k_partners)
        Dim k_keys = _set.Rows.SelectMany(Function(k_r) k_r.Linii.Where(Function(k_l) k_l.Clsf > 0).Select(Function(k_l) (Unit:=k_r.IdUnitate, IdAcc:=CLng(k_l.Clsf)))).
            Distinct().ToList()
        Dim k_found = AvcKeyLookup.Classes(k_cn, k_transaction, k_keys)
        For k_index As Integer = 0 To k_keys.Count - 1
            Dim k_cacheKey As String = $"{k_keys(k_index).Unit.ToString(CultureInfo.InvariantCulture)}|{k_keys(k_index).IdAcc.ToString(CultureInfo.InvariantCulture)}"
            Dim k_rows As List(Of (Code As String, Form As String, IdClsf As Long)) = Nothing
            If Not k_found.TryGetValue(k_index, k_rows) Then
                k_classes(k_cacheKey) = Nothing
            ElseIf k_rows.Count = 1 Then
                k_classes(k_cacheKey) = New ClassRef() With {.Key = k_rows(0).Code, .Form = k_rows(0).Form, .IdClsf = k_rows(0).IdClsf}
            End If
        Next
    End Sub

    ' The templates the target does not have (by their Access keys): all the headers in groups, their new keys read back by the same
    ' Access keys, then all the lines in groups.
    Private Function WriteByAccessKeys(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                       k_progress As IProgress(Of String), k_cancel As CancellationToken, k_toWrite As List(Of Resolved)) As List(Of AvcWritten)
        Dim k_existing As Dictionary(Of String, Long) = ReadTemplateIds(k_cn, k_transaction)
        Dim k_new As List(Of Resolved) = k_toWrite.Where(Function(k_r) Not k_existing.ContainsKey(AccessKey(k_r.Row.IdUnitate, k_r.Row.Ida))).ToList()

        Dim k_headers As New List(Of AvcBulkRow)()
        For Each k_item In k_new
            Dim k_values = HeaderValues(k_item)
            k_values("IdUnitateAccess") = k_item.Row.IdUnitate
            k_values("IdSablonAccess") = k_item.Row.Ida
            k_headers.Add(New AvcBulkRow(TemplateName(k_context, k_item), k_values))
        Next
        AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, "TZ_SablonOperatii", HeaderColumns.Concat(HeaderKeyColumns).ToArray(), k_headers,
                       "«TZ_SablonOperatii»: șabloane", k_cancel)

        Dim k_ids As Dictionary(Of String, Long) = ReadTemplateIds(k_cn, k_transaction)
        Dim k_lines As New List(Of AvcBulkRow)()
        For Each k_item In k_new
            Dim k_idSablon As Long = k_ids(AccessKey(k_item.Row.IdUnitate, k_item.Row.Ida))
            For Each k_line In k_item.Linii
                Dim k_values = LineValues(k_line, k_idSablon)
                k_values("IdLinieAccess") = k_line.IdAccess
                k_lines.Add(New AvcBulkRow($"{TemplateName(k_context, k_item)}, linia {k_line.ContDebit} = {k_line.ContCredit} (ID {k_line.IdAccess})", k_values))
            Next
        Next
        AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, "TZ_SablonOperatiiLinie", LineColumns.Concat(LineKeyColumns).ToArray(), k_lines,
                       "«TZ_SablonOperatiiLinie»: linii", k_cancel)

        k_dump.FlushAll()
        Dim k_skipped As Integer = k_toWrite.Count - k_new.Count
        If k_skipped > 0 Then k_progress.Report($"«TZ_SablonOperatii»: {k_skipped} șabloane existau deja și au rămas neschimbate.")
        k_progress.Report($"«TZ_SablonOperatii»: {k_new.Count} șabloane, {k_lines.Count} linii (confirmate la COMMIT).")
        Return New List(Of AvcWritten) From {New AvcWritten("TZ_SablonOperatii", k_new.Count), New AvcWritten("TZ_SablonOperatiiLinie", k_lines.Count)}
    End Function

    ' The templates the target holds that came from Access: "unit|IDA" to IdSablon.
    Private Shared Function ReadTemplateIds(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Dictionary(Of String, Long)
        Dim k_result As New Dictionary(Of String, Long)(StringComparer.Ordinal)
        Using k_cmd As New MySqlCommand("SELECT `IdSablon`, `IdUnitateAccess`, `IdSablonAccess` FROM `TZ_SablonOperatii` " &
                                        "WHERE `IdUnitateAccess` IS NOT NULL AND `IdSablonAccess` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result(AccessKey(k_reader.GetInt32(1), k_reader.GetInt64(2))) = k_reader.GetInt64(0)
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function AccessKey(k_idUnitate As Integer, k_ida As Long) As String
        Return k_idUnitate.ToString(CultureInfo.InvariantCulture) & "|" & k_ida.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function TemplateName(k_context As AvcContext, k_item As Resolved) As String
        Return $"unitatea {k_context.UnitLabel(k_item.Row.IdUnitate)}, șablonul «{k_item.Row.Explicatie}» (IDA {k_item.Row.Ida.ToString(CultureInfo.InvariantCulture)})"
    End Function

End Class
