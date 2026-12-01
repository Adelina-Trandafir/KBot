Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

' Slice AV04-01: the lookups of the salary templates in one query, and their write in groups of rows.
Partial Friend NotInheritable Class AvcSablonSalariiStep

    ' Every fixed partner the articles and their lines name, asked at once and put in the cache the per-line lookup reads.
    Private Sub PrimeLookups(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_partners As Dictionary(Of String, Long?))
        Dim k_marks As New List(Of (Unit As Integer, Mark As String))()
        For Each k_row In _set.Rows
            k_marks.Add((k_row.IdUnitate, k_row.PartD))
            k_marks.Add((k_row.IdUnitate, k_row.PartC))
            For Each k_line In k_row.Linii
                k_marks.Add((k_row.IdUnitate, k_line.PartD))
                k_marks.Add((k_row.IdUnitate, k_line.PartC))
            Next
        Next
        AvcKeyLookup.PrimePartnerIds(k_cn, k_transaction, k_marks, k_partners)
    End Sub

    ' The articles the target does not have (by their Access keys): all the headers in groups and their new keys read back by the same
    ' Access keys; then the VA lines, read back the same way, because a PC line points at its VA line; then the other lines.
    Private Function WriteByAccessKeys(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                       k_progress As IProgress(Of String), k_cancel As CancellationToken, k_toWrite As List(Of Resolved)) As List(Of AvcWritten)
        Dim k_existing As Dictionary(Of String, Long) = ReadArticleIds(k_cn, k_transaction)
        Dim k_new As List(Of Resolved) = k_toWrite.Where(Function(k_r) Not k_existing.ContainsKey(AccessKey(k_r.Row.IdUnitate, k_r.Row.Ids))).ToList()

        Dim k_headers As New List(Of AvcBulkRow)()
        For Each k_item In k_new
            Dim k_values = HeaderValues(k_item)
            k_values("IdUnitateAccess") = k_item.Row.IdUnitate
            k_values("IdArticolAccess") = k_item.Row.Ids
            k_headers.Add(New AvcBulkRow(ArticleName(k_context, k_item), k_values))
        Next
        AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, "TZ_SablonSalarii", HeaderColumns.Concat(HeaderKeyColumns).ToArray(), k_headers,
                       "«TZ_SablonSalarii»: articole", k_cancel)

        Dim k_ids As Dictionary(Of String, Long) = ReadArticleIds(k_cn, k_transaction)
        Dim k_columns As String() = LineColumns.Concat(LineKeyColumns).ToArray()
        Dim k_first As New List(Of AvcBulkRow)()
        Dim k_later As New List(Of (Item As Resolved, Line As ResolvedLine, IdArticol As Long, Position As Integer))()
        For Each k_item In k_new
            Dim k_idArticol As Long = k_ids(AccessKey(k_item.Row.IdUnitate, k_item.Row.Ids))
            Dim k_order As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
            For Each k_line In InWriteOrder(k_item)
                k_order(k_line.Source.Tip) = If(k_order.ContainsKey(k_line.Source.Tip), k_order(k_line.Source.Tip), 0) + 1
                If k_line.Source.Tip = "RETINERE" Then
                    k_first.Add(LineRow(k_context, k_item, k_line, k_idArticol, Nothing, k_order(k_line.Source.Tip)))
                Else
                    k_later.Add((k_item, k_line, k_idArticol, k_order(k_line.Source.Tip)))
                End If
            Next
        Next
        AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, "TZ_SablonSalariiLinie", k_columns, k_first, "«TZ_SablonSalariiLinie»: linii VA", k_cancel)

        Dim k_parents As Dictionary(Of String, Long) = ReadParentIds(k_cn, k_transaction)
        Dim k_second As New List(Of AvcBulkRow)()
        For Each k_entry In k_later
            Dim k_parent As Long? = Nothing
            Dim k_found As Long = 0
            If k_entry.Line.Source.Tip = "VIRAMENT" AndAlso k_entry.Line.Source.IdParinteAccess > 0 AndAlso
               k_parents.TryGetValue(ParentKey(k_entry.IdArticol, k_entry.Line.Source.IdParinteAccess), k_found) Then k_parent = k_found
            k_second.Add(LineRow(k_context, k_entry.Item, k_entry.Line, k_entry.IdArticol, k_parent, k_entry.Position))
        Next
        AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, "TZ_SablonSalariiLinie", k_columns, k_second, "«TZ_SablonSalariiLinie»: linii PC și PN", k_cancel)

        k_dump.FlushAll()
        Dim k_skipped As Integer = k_toWrite.Count - k_new.Count
        Dim k_lines As Integer = k_first.Count + k_second.Count
        If k_skipped > 0 Then k_progress.Report($"«TZ_SablonSalarii»: {k_skipped} articole existau deja și au rămas neschimbate.")
        k_progress.Report($"«TZ_SablonSalarii»: {k_new.Count} articole, {k_lines} linii (confirmate la COMMIT).")
        Return New List(Of AvcWritten) From {New AvcWritten("TZ_SablonSalarii", k_new.Count), New AvcWritten("TZ_SablonSalariiLinie", k_lines)}
    End Function

    Private Shared Function LineRow(k_context As AvcContext, k_item As Resolved, k_line As ResolvedLine, k_idArticol As Long, k_parent As Long?,
                                    k_position As Integer) As AvcBulkRow
        Dim k_values = LineValues(k_line, k_idArticol, k_parent, k_position)
        k_values("IdLinieAccess") = k_line.Source.IdAccess
        Return New AvcBulkRow($"{ArticleName(k_context, k_item)}, linia «{k_line.Source.Explicatie}» ({KindCode(k_line.Source.Tip)} {k_line.Source.IdAccess.ToString(CultureInfo.InvariantCulture)})", k_values)
    End Function

    ' The articles the target holds that came from Access: "unit|Access IDS" to the target IDS.
    Private Shared Function ReadArticleIds(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Dictionary(Of String, Long)
        Dim k_result As New Dictionary(Of String, Long)(StringComparer.Ordinal)
        Using k_cmd As New MySqlCommand("SELECT `IDS`, `IdUnitateAccess`, `IdArticolAccess` FROM `TZ_SablonSalarii` " &
                                        "WHERE `IdUnitateAccess` IS NOT NULL AND `IdArticolAccess` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result(AccessKey(k_reader.GetInt32(1), k_reader.GetInt64(2))) = k_reader.GetInt64(0)
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' The VA lines that came from Access: "target IDS|IDVA" to IDL.
    Private Shared Function ReadParentIds(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Dictionary(Of String, Long)
        Dim k_result As New Dictionary(Of String, Long)(StringComparer.Ordinal)
        Using k_cmd As New MySqlCommand("SELECT `IDL`, `IDS`, `IdLinieAccess` FROM `TZ_SablonSalariiLinie` " &
                                        "WHERE `Tip` = 'RETINERE' AND `IdLinieAccess` IS NOT NULL", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result(ParentKey(k_reader.GetInt64(1), k_reader.GetInt64(2))) = k_reader.GetInt64(0)
                End While
            End Using
        End Using
        Return k_result
    End Function

    Private Shared Function ParentKey(k_idArticol As Long, k_idAccess As Long) As String
        Return k_idArticol.ToString(CultureInfo.InvariantCulture) & "|" & k_idAccess.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function AccessKey(k_idUnitate As Integer, k_ids As Long) As String
        Return k_idUnitate.ToString(CultureInfo.InvariantCulture) & "|" & k_ids.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function ArticleName(k_context As AvcContext, k_item As Resolved) As String
        Return $"unitatea {k_context.UnitLabel(k_item.Row.IdUnitate)}, articolul «{k_item.Row.Clsf}» {k_item.Row.Explicatie} (IDS {k_item.Row.Ids.ToString(CultureInfo.InvariantCulture)})"
    End Function

End Class
