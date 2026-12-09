Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice ME01-53 / 0133-05 / ME01-56: the program code, the year and the treasury code (<c>SursaCont</c>) of a subunit. The step «Clasificații» fills what the subunit does not
''' have yet (program from the Access <c>UNIT</c> row, else the sector rule); a value already there is never changed.
''' </summary>
Friend NotInheritable Class AvcProgramStore

    Private Sub New()
    End Sub

    ''' <summary>The columns of <c>TZ_Subunitati</c> the step needs besides the parent link.</summary>
    Public Shared ReadOnly Columns As String() = {"CodProgram", "An", "SursaCont"}

    ''' <summary>IdUnitateAccess -> what the subunit holds. Server I/O: logs and rethrows.</summary>
    Public Shared Function ReadSubunits(k_cn As MySqlConnection, Optional k_transaction As MySqlTransaction = Nothing) _
        As Dictionary(Of Integer, (Program As String, Year As Integer?, SursaCont As String))
        Return ReadPairs(k_cn, k_transaction, "SELECT `IdUnitateAccess`, `CodProgram`, `An`, `SursaCont` FROM `TZ_Subunitati` WHERE `IdUnitateAccess` IS NOT NULL")
    End Function

    ''' <summary>Fills the empty program code and year of the unit's subunit, inside the caller's transaction. Server I/O: logs and rethrows.</summary>
    Public Shared Sub Fill(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_idUnitate As Integer, k_program As String, k_year As Integer, k_sursaCont As String,
                           k_journal As Action(Of String, Dictionary(Of String, Object)))
        Try
            Dim k_sql = "UPDATE `TZ_Subunitati` SET `CodProgram` = COALESCE(NULLIF(`CodProgram`, ''), @p), `An` = COALESCE(`An`, @an), " &
                        "`SursaCont` = COALESCE(NULLIF(`SursaCont`, ''), NULLIF(@s, '')) WHERE `IdUnitateAccess` = @u"
            Dim k_values As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase) From {{"p", k_program}, {"an", k_year}, {"s", If(k_sursaCont, String.Empty)}, {"u", k_idUnitate}}
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                For Each k_entry In k_values
                    k_cmd.Parameters.AddWithValue("@" & k_entry.Key, k_entry.Value)
                Next
                k_cmd.ExecuteNonQuery()
            End Using
            k_journal?.Invoke(k_sql, k_values)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcProgramStore.Fill", ex)
            Throw
        End Try
    End Sub

    Private Shared Function ReadPairs(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String) _
        As Dictionary(Of Integer, (Program As String, Year As Integer?, SursaCont As String))
        Try
            Dim k_result As New Dictionary(Of Integer, (Program As String, Year As Integer?, SursaCont As String))()
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        Dim k_program As String = If(k_reader.IsDBNull(1), String.Empty, k_reader.GetString(1).Trim())
                        Dim k_year As Integer? = Nothing
                        If Not k_reader.IsDBNull(2) Then k_year = Convert.ToInt32(k_reader.GetValue(2), CultureInfo.InvariantCulture)
                        k_result(k_reader.GetInt32(0)) = (k_program, k_year, If(k_reader.IsDBNull(3), String.Empty, k_reader.GetString(3).Trim()))
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcProgramStore.ReadPairs", ex)
            Throw
        End Try
    End Function

End Class
