Imports System.Globalization
Imports System.Text.RegularExpressions
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>Small SQL and value helpers every step uses (the KBot.Migrator ones are not public).</summary>
Friend NotInheritable Class AvcSql

    Private Sub New()
    End Sub

    Private Shared ReadOnly ParameterRegex As New Regex("@(\w+)", RegexOptions.CultureInvariant)

    ''' <summary>A backtick-quoted identifier.</summary>
    Public Shared Function Quote(k_identifier As String) As String
        Return "`" & k_identifier.Replace("`", "``") & "`"
    End Function

    ''' <summary>
    ''' The statement with its <c>@Name</c> parameters replaced by literals, for the journal file. A reconstruction, never a
    ''' transcript: the driver sends parameters, not text.
    ''' </summary>
    Public Shared Function RenderStatement(k_sql As String, k_values As IReadOnlyDictionary(Of String, Object)) As String
        Return ParameterRegex.Replace(k_sql, Function(k_match)
                                                 Dim k_value As Object = Nothing
                                                 If k_values.TryGetValue(k_match.Groups(1).Value, k_value) Then
                                                     Return ValueConverter.ToLiteral(k_value)
                                                 End If
                                                 Return k_match.Value
                                             End Function)
    End Function

    ''' <summary>The session refuses a value that does not fit its column (STRICT_ALL_TABLES) instead of cutting it. Server I/O: logs and rethrows.</summary>
    Public Shared Sub UseStrictMode(k_cn As MySqlConnection, k_transaction As MySqlTransaction)
        Try
            Using k_cmd As New MySqlCommand("SET SESSION sql_mode = CONCAT(@@SESSION.sql_mode, ',STRICT_ALL_TABLES')", k_cn, k_transaction)
                k_cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.UseStrictMode", ex)
            Throw
        End Try
    End Sub

    ''' <summary>The cell as trimmed text (empty for NULL / missing).</summary>
    Public Shared Function AsText(k_value As Object) As String
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return String.Empty
        Return Convert.ToString(k_value, CultureInfo.InvariantCulture).Trim()
    End Function

    ''' <summary>An empty Access cell is written as NULL.</summary>
    Public Shared Function NullIfEmpty(k_value As String) As Object
        Return If(String.IsNullOrEmpty(k_value), Nothing, k_value)
    End Function

    ''' <summary>
    ''' One INSERT inside the run's transaction, written to the journal first; Nothing in <paramref name="k_values"/> becomes NULL. Returns the new
    ''' key. Server I/O: the caller logs.
    ''' </summary>
    Public Shared Function InsertRow(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_table As String,
                                     k_values As Dictionary(Of String, Object)) As Long
        Dim k_columns As List(Of String) = k_values.Keys.ToList()
        Dim k_sql As String = $"INSERT INTO {Quote(k_table)} ({String.Join(", ", k_columns.Select(AddressOf Quote))}) VALUES ({String.Join(", ", k_columns.Select(Function(k_c) "@" & k_c))})"
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            For Each k_column In k_columns
                k_cmd.Parameters.AddWithValue("@" & k_column, If(k_values(k_column), DBNull.Value))
            Next
            k_dump.WriteStatement(k_table, RenderStatement(k_sql, k_values))
            k_cmd.ExecuteNonQuery()
            Return k_cmd.LastInsertedId
        End Using
    End Function

    ''' <summary>True when <paramref name="k_table"/> exists in <paramref name="k_database"/>. Inside a transaction (the write) the command must carry it. Server I/O: logs and rethrows.</summary>
    Public Shared Function TableExists(k_cn As MySqlConnection, k_database As String, k_table As String, Optional k_transaction As MySqlTransaction = Nothing) As Boolean
        Try
            Using k_cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t", k_cn, k_transaction)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                k_cmd.Parameters.AddWithValue("@t", k_table)
                Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.TableExists", ex)
            Throw
        End Try
    End Function

    ''' <summary>The names in <paramref name="k_columns"/> that <paramref name="k_table"/> does not have. Server I/O: logs and rethrows.</summary>
    Public Shared Function MissingColumns(k_cn As MySqlConnection, k_database As String, k_table As String,
                                          k_columns As IEnumerable(Of String)) As List(Of String)
        Try
            Dim k_have As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using k_cmd As New MySqlCommand(
                "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t", k_cn)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                k_cmd.Parameters.AddWithValue("@t", k_table)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_have.Add(k_reader.GetString(0))
                    End While
                End Using
            End Using
            Return k_columns.Where(Function(k_c) Not k_have.Contains(k_c)).ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.MissingColumns", ex)
            Throw
        End Try
    End Function

    ''' <summary>True when the column is there and takes NULL. Server I/O: logs and rethrows.</summary>
    Public Shared Function IsNullableColumn(k_cn As MySqlConnection, k_database As String, k_table As String, k_column As String) As Boolean
        Try
            Using k_cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t AND COLUMN_NAME = @c AND IS_NULLABLE = 'YES'", k_cn)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                k_cmd.Parameters.AddWithValue("@t", k_table)
                k_cmd.Parameters.AddWithValue("@c", k_column)
                Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.IsNullableColumn", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' True when <paramref name="k_table"/> has a unique index (the primary key counts) on exactly these columns, in this order.
    ''' Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function HasUniqueIndex(k_cn As MySqlConnection, k_database As String, k_table As String, ParamArray k_columns As String()) As Boolean
        Try
            Using k_cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM (SELECT INDEX_NAME FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t AND NON_UNIQUE = 0 " &
                "GROUP BY INDEX_NAME HAVING GROUP_CONCAT(COLUMN_NAME ORDER BY SEQ_IN_INDEX SEPARATOR ',') = @cols) i", k_cn)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                k_cmd.Parameters.AddWithValue("@t", k_table)
                k_cmd.Parameters.AddWithValue("@cols", String.Join(",", k_columns))
                Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.HasUniqueIndex", ex)
            Throw
        End Try
    End Function

    ''' <summary>True when the column takes part in a foreign key of <paramref name="k_table"/>. Server I/O: logs and rethrows.</summary>
    Public Shared Function HasForeignKey(k_cn As MySqlConnection, k_database As String, k_table As String, k_column As String) As Boolean
        Try
            Using k_cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t " &
                "AND COLUMN_NAME = @c AND REFERENCED_TABLE_NAME IS NOT NULL", k_cn)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                k_cmd.Parameters.AddWithValue("@t", k_table)
                k_cmd.Parameters.AddWithValue("@c", k_column)
                Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.HasForeignKey", ex)
            Throw
        End Try
    End Function

    ''' <summary>Rows in <paramref name="k_table"/>, or -1 when the table does not exist. Server I/O: logs and rethrows.</summary>
    Public Shared Function CountRows(k_cn As MySqlConnection, k_database As String, k_table As String) As Long
        Try
            If Not TableExists(k_cn, k_database, k_table) Then Return -1
            Using k_cmd As New MySqlCommand($"SELECT COUNT(*) FROM {Quote(k_table)}", k_cn)
                Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSql.CountRows", ex)
            Throw
        End Try
    End Function

End Class
