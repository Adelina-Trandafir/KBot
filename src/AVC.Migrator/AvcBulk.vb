Imports System.Text
Imports System.Threading
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>One row waiting to be written with others: its values by column, and the words that name it when the server refuses it.</summary>
Friend NotInheritable Class AvcBulkRow
    Public Sub New(k_label As String, k_values As Dictionary(Of String, Object))
        Label = k_label
        Values = k_values
    End Sub

    Public ReadOnly Property Label As String
    Public ReadOnly Property Values As Dictionary(Of String, Object)
End Class

''' <summary>
''' Slice AV04-01: many rows of one table sent in one INSERT. Each statement is one trip to the server (about 40 ms from the operator's PC), so
''' sending them in groups makes the time of a migration stop growing with every row.
''' </summary>
''' <remarks>
''' <para>
''' When the server refuses a group because of what a row holds, it has undone that statement only; the group is then sent again one row at a time, so
''' the refused row can be named, and the error rolls the whole run back as before.
''' </para>
''' <para>
''' The rows are written in STRICT mode: a value a column cannot hold is refused, never adjusted by the server (without it, an INSERT of several rows is
''' treated more loosely than an INSERT of one).
''' </para>
''' </remarks>
Friend NotInheritable Class AvcBulk

    Private Const RowsPerStatement As Integer = 200

    ' Errors that refuse a statement because of a row (empty, duplicate, too long, wrong value, foreign key, check). After these the transaction is
    ' still open, so the group may be sent again; after any other error (a deadlock closes the transaction) nothing more is sent.
    Private Shared ReadOnly RowErrors As New HashSet(Of Integer) From {1048, 1062, 1169, 1216, 1217, 1264, 1265, 1292, 1364, 1366, 1406, 1451, 1452, 3819, 4025}

    Private Sub New()
    End Sub

    ''' <summary>Writes <paramref name="k_rows"/> inside the run's transaction, each group to the journal first. Returns how many rows. Server I/O: logs and rethrows.</summary>
    Public Shared Function Insert(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                  k_table As String, k_columns As String(), k_rows As IReadOnlyList(Of AvcBulkRow), k_what As String,
                                  k_cancel As CancellationToken) As Integer
        Try
            If k_rows.Count = 0 Then Return 0
            Using k_cmd As New MySqlCommand("SET SESSION sql_mode = CONCAT(@@SESSION.sql_mode, ',STRICT_ALL_TABLES')", k_cn, k_transaction)
                k_cmd.ExecuteNonQuery()
            End Using
            Dim k_done As Integer = 0
            For Each k_group In k_rows.Chunk(RowsPerStatement)
                k_cancel.ThrowIfCancellationRequested()
                Try
                    Send(k_cn, k_transaction, k_dump, k_table, k_columns, k_group)
                Catch ex As MySqlException When RowErrors.Contains(ex.Number)
                    ThrowForRefusedRow(k_cn, k_transaction, k_dump, k_table, k_columns, k_group, ex)
                End Try
                k_done += k_group.Length
                k_dump.FlushAll()
                k_context.Tick(k_done, k_rows.Count, k_what)
            Next
            Return k_done
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBulk.Insert", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice ME01-43: fills one text cell of rows that exist, found by their number key, and only where the cell is EMPTY (a value already
    ''' there is never replaced). Sent in groups, like <see cref="Insert"/>; a group that does not reach every one of its rows stops the run.
    ''' Returns how many rows. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function FillEmpty(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                                     k_table As String, k_keyColumn As String, k_column As String, k_cells As IReadOnlyList(Of (Key As Long, Value As String)),
                                     k_what As String, k_cancel As CancellationToken) As Integer
        Try
            If k_cells.Count = 0 Then Return 0
            Using k_cmd As New MySqlCommand("SET SESSION sql_mode = CONCAT(@@SESSION.sql_mode, ',STRICT_ALL_TABLES')", k_cn, k_transaction)
                k_cmd.ExecuteNonQuery()
            End Using
            Dim k_key As String = AvcSql.Quote(k_keyColumn)
            Dim k_cell As String = AvcSql.Quote(k_column)
            Dim k_done As Integer = 0
            For Each k_group In k_cells.Chunk(RowsPerStatement)
                k_cancel.ThrowIfCancellationRequested()
                Using k_cmd As New MySqlCommand() With {.Connection = k_cn, .Transaction = k_transaction}
                    Dim k_cases As New StringBuilder()
                    Dim k_journal As New StringBuilder()
                    For k_rowNo As Integer = 0 To k_group.Length - 1
                        k_cmd.Parameters.AddWithValue($"@k{k_rowNo}", k_group(k_rowNo).Key)
                        k_cmd.Parameters.AddWithValue($"@v{k_rowNo}", k_group(k_rowNo).Value)
                        k_cases.Append($" WHEN @k{k_rowNo} THEN @v{k_rowNo}")
                        k_journal.AppendLine().Append($"  WHEN {ValueConverter.ToLiteral(k_group(k_rowNo).Key)} THEN {ValueConverter.ToLiteral(k_group(k_rowNo).Value)}")
                    Next
                    Dim k_head As String = $"UPDATE {AvcSql.Quote(k_table)} SET {k_cell} = CASE {k_key}"
                    Dim k_tail As String = $" END WHERE {k_key} IN ({{0}}) AND ({k_cell} IS NULL OR {k_cell} = '')"
                    k_cmd.CommandText = k_head & k_cases.ToString() &
                                        String.Format(k_tail, String.Join(", ", Enumerable.Range(0, k_group.Length).Select(Function(k_n) $"@k{k_n}")))
                    k_dump.WriteStatement(k_table, k_head & k_journal.ToString() & Environment.NewLine &
                                          String.Format(k_tail, String.Join(", ", k_group.Select(Function(k_c) ValueConverter.ToLiteral(k_c.Key)))))
                    Dim k_changed As Integer = k_cmd.ExecuteNonQuery()
                    If k_changed <> k_group.Length Then
                        Throw New InvalidOperationException(
                            $"«{k_table}».«{k_column}»: din {k_group.Length} rânduri de completat serverul a atins {k_changed}; baza s-a schimbat între timp. Verificați din nou.")
                    End If
                End Using
                k_done += k_group.Length
                k_dump.FlushAll()
                k_context.Tick(k_done, k_cells.Count, k_what)
            Next
            Return k_done
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBulk.FillEmpty", ex)
            Throw
        End Try
    End Function

    Private Shared Sub Send(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_table As String,
                            k_columns As String(), k_rows As AvcBulkRow())
        Dim k_head As String = $"INSERT INTO {AvcSql.Quote(k_table)} ({String.Join(", ", k_columns.Select(AddressOf AvcSql.Quote))}) VALUES"
        Dim k_sql As New StringBuilder(k_head)
        Dim k_journal As New StringBuilder(k_head)
        Using k_cmd As New MySqlCommand() With {.Connection = k_cn, .Transaction = k_transaction}
            For k_rowNo As Integer = 0 To k_rows.Length - 1
                Dim k_names(k_columns.Length - 1) As String
                Dim k_literals(k_columns.Length - 1) As String
                For k_colNo As Integer = 0 To k_columns.Length - 1
                    Dim k_value As Object = k_rows(k_rowNo).Values(k_columns(k_colNo))
                    k_names(k_colNo) = $"@p{k_rowNo}_{k_colNo}"
                    k_cmd.Parameters.AddWithValue(k_names(k_colNo), If(k_value, DBNull.Value))
                    k_literals(k_colNo) = ValueConverter.ToLiteral(k_value)
                Next
                Dim k_separator As String = If(k_rowNo = 0, String.Empty, ",")
                k_sql.Append(k_separator).Append(" (").Append(String.Join(", ", k_names)).Append(")"c)
                k_journal.Append(k_separator).AppendLine().Append("  (").Append(String.Join(", ", k_literals)).Append(")"c)
            Next
            k_cmd.CommandText = k_sql.ToString()
            k_dump.WriteStatement(k_table, k_journal.ToString())
            k_cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' The refused group again, one row at a time, to say which row it is. Always throws, so the run is rolled back.
    Private Shared Sub ThrowForRefusedRow(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_table As String,
                                          k_columns As String(), k_rows As AvcBulkRow(), k_refusal As MySqlException)
        k_dump.WriteComment(k_table, "Grupul de mai sus a fost refuzat; se reia rând cu rând ca să fie numit rândul (totul se anulează).")
        For Each k_row In k_rows
            Try
                Send(k_cn, k_transaction, k_dump, k_table, k_columns, {k_row})
            Catch ex As MySqlException
                Throw New InvalidOperationException($"«{k_table}»: serverul a refuzat rândul {k_row.Label}: {ex.Message}", ex)
            End Try
        Next
        Throw New InvalidOperationException(
            $"«{k_table}»: serverul a refuzat un grup de {k_rows.Length} rânduri, deși fiecare rând trimis singur a trecut: {k_refusal.Message}", k_refusal)
    End Sub

End Class
