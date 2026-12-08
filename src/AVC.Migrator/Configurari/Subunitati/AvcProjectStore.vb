Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>What a unit database holds about project units (slice ME01-52).</summary>
Friend NotInheritable Class AvcProjectState

    Public Property HasUnitColumn As Boolean
    Public Property HasSubunitColumn As Boolean
    ''' <summary>IdUnitate -> <c>Unitati.Proiect</c>.</summary>
    Public ReadOnly Property Units As New Dictionary(Of Integer, Boolean)()
    ''' <summary>IdUnitateAccess -> <c>TZ_Subunitati.Proiect</c>.</summary>
    Public ReadOnly Property Subunits As New Dictionary(Of Integer, Boolean)()

End Class

''' <summary>
''' Slice ME01-52: the project mark of a unit. It does not exist in Access: the operator ticks it in the unit grid. It lives in
''' <c>TZ_Subunitati.Proiect</c> and, while the database still has the old unit table, in <c>Unitati.Proiect</c> too.
''' </summary>
Friend NotInheritable Class AvcProjectStore

    Private Sub New()
    End Sub

    ''' <summary>The marks of the open database; a table without the column gives an empty map. Server I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_cn As MySqlConnection, k_database As String, Optional k_transaction As MySqlTransaction = Nothing) As AvcProjectState
        Try
            Dim k_state As New AvcProjectState() With {
                .HasUnitColumn = HasColumn(k_cn, k_database, "Unitati", k_transaction),
                .HasSubunitColumn = HasColumn(k_cn, k_database, "TZ_Subunitati", k_transaction)}
            If k_state.HasUnitColumn Then
                ReadMarks(k_cn, k_transaction, "SELECT `IdUnitate`, `Proiect` FROM `Unitati`", k_state.Units)
            End If
            If k_state.HasSubunitColumn Then
                ReadMarks(k_cn, k_transaction, "SELECT `IdUnitateAccess`, `Proiect` FROM `TZ_Subunitati` WHERE `IdUnitateAccess` IS NOT NULL", k_state.Subunits)
            End If
            Return k_state
        Catch ex As Exception
            GlobalErrorLog.Write("AvcProjectStore.Read", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Sets the mark of one unit in both tables, inside the caller's transaction. A unit that has no row in a table is not an
    ''' error there. Server I/O: logs and rethrows.
    ''' </summary>
    ''' <param name="k_journal">Called with the table, the statement and its values for the SQL journal.</param>
    Public Shared Sub Write(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_idUnitate As Integer, k_isProject As Boolean,
                            k_hasUnitTable As Boolean, k_journal As Action(Of String, String, Dictionary(Of String, Object)))
        Try
            Dim k_values As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {
                {"v", If(k_isProject, 1, 0)},
                {"u", k_idUnitate}
            }
            Dim k_statements = {
                (Table:="TZ_Subunitati", Sql:="UPDATE `TZ_Subunitati` SET `Proiect` = @v WHERE `IdUnitateAccess` = @u"),
                (Table:="Unitati", Sql:="UPDATE `Unitati` SET `Proiect` = @v WHERE `IdUnitate` = @u")}
            For Each k_statement In k_statements.Where(Function(k_s) k_hasUnitTable OrElse k_s.Table = "TZ_Subunitati")
                Using k_cmd As New MySqlCommand(k_statement.Sql, k_cn, k_transaction)
                    For Each k_entry In k_values
                        k_cmd.Parameters.AddWithValue("@" & k_entry.Key, k_entry.Value)
                    Next
                    k_cmd.ExecuteNonQuery()
                End Using
                k_journal?.Invoke(k_statement.Table, k_statement.Sql, k_values)
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvcProjectStore.Write", ex)
            Throw
        End Try
    End Sub

    Private Shared Function HasColumn(k_cn As MySqlConnection, k_database As String, k_table As String, k_transaction As MySqlTransaction) As Boolean
        Using k_cmd As New MySqlCommand(
            "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @t AND COLUMN_NAME = 'Proiect'", k_cn, k_transaction)
            k_cmd.Parameters.AddWithValue("@db", k_database)
            k_cmd.Parameters.AddWithValue("@t", k_table)
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0
        End Using
    End Function

    Private Shared Sub ReadMarks(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String, k_into As Dictionary(Of Integer, Boolean))
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_into(k_reader.GetInt32(0)) = Not k_reader.IsDBNull(1) AndAlso Convert.ToInt32(k_reader.GetValue(1), CultureInfo.InvariantCulture) <> 0
                End While
            End Using
        End Using
    End Sub

End Class
