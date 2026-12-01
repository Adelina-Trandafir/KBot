Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice AV04-01: many keys asked from the database in one query instead of one query each. The DATABASE compares them, with the collation of the
''' columns, exactly as the one-key query does; nothing is matched in memory.
''' </summary>
Friend NotInheritable Class AvcKeyLookup

    Private Const KeysPerStatement As Integer = 300

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The columns of <c>Parteneri</c> for the (<c>IdUnitate</c>, <c>CodPartener</c>) keys that the target holds: position of the key in
    ''' <paramref name="k_keys"/> to the values, as trimmed text (empty for NULL). A key that is not there is not in the result. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Partners(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_keys As IReadOnlyList(Of (Unit As Integer, Code As String)),
                                    k_columns As String()) As Dictionary(Of Integer, List(Of String))
        Try
            Dim k_result As New Dictionary(Of Integer, List(Of String))()
            Dim k_list As String = String.Join(", ", k_columns.Select(Function(k_c) "p." & AvcSql.Quote(k_c)))
            For k_from As Integer = 0 To k_keys.Count - 1 Step KeysPerStatement
                Using k_cmd As New MySqlCommand() With {.Connection = k_cn, .Transaction = k_transaction}
                    Dim k_parts As New List(Of String)()
                    For k_index As Integer = k_from To Math.Min(k_from + KeysPerStatement, k_keys.Count) - 1
                        k_cmd.Parameters.AddWithValue($"@u{k_index}", k_keys(k_index).Unit)
                        k_cmd.Parameters.AddWithValue($"@c{k_index}", k_keys(k_index).Code)
                        k_parts.Add($"SELECT {k_index} AS i, @u{k_index} AS u, CONVERT(@c{k_index} USING utf8mb3) COLLATE utf8mb3_general_ci AS c")
                    Next
                    k_cmd.CommandText = $"SELECT k.i, {k_list} FROM ({String.Join(" UNION ALL ", k_parts)}) k " &
                                        "JOIN `Parteneri` p ON p.`IdUnitate` = k.u AND p.`CodPartener` = k.c"
                    Using k_reader = k_cmd.ExecuteReader()
                        While k_reader.Read()
                            Dim k_values As New List(Of String)()
                            For k_field As Integer = 1 To k_reader.FieldCount - 1
                                k_values.Add(If(k_reader.IsDBNull(k_field), String.Empty, Convert.ToString(k_reader.GetValue(k_field), CultureInfo.InvariantCulture).Trim()))
                            Next
                            k_result(Convert.ToInt32(k_reader.GetValue(0), CultureInfo.InvariantCulture)) = k_values
                        End While
                    End Using
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcKeyLookup.Partners", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Puts into <paramref name="k_cache"/> («IdUnitate|CodPartener» to <c>IdPartener</c>, Nothing = not there) every fixed partner the template marks name
    ''' (empty and «XXX» name none). Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Sub PrimePartnerIds(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_marks As IEnumerable(Of (Unit As Integer, Mark As String)),
                                      k_cache As Dictionary(Of String, Long?))
        Try
            Dim k_keys As New List(Of (Unit As Integer, Code As String))()
            Dim k_seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each k_mark In k_marks
                Dim k_code As String = k_mark.Mark.Trim()
                If k_code.Length = 0 OrElse String.Equals(k_code, "XXX", StringComparison.OrdinalIgnoreCase) Then Continue For
                If k_seen.Add(PartnerKey(k_mark.Unit, k_code)) Then k_keys.Add((k_mark.Unit, k_code))
            Next
            Dim k_found = Partners(k_cn, k_transaction, k_keys, {"IdPartener"})
            For k_index As Integer = 0 To k_keys.Count - 1
                Dim k_values As List(Of String) = Nothing
                Dim k_id As Long? = Nothing
                If k_found.TryGetValue(k_index, k_values) Then k_id = Long.Parse(k_values(0), CultureInfo.InvariantCulture)
                k_cache(PartnerKey(k_keys(k_index).Unit, k_keys(k_index).Code)) = k_id
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvcKeyLookup.PrimePartnerIds", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' The <c>Clasificatii</c> rows of the (<c>IdUnitate</c>, <c>IdClsfAcc</c>) keys: position of the key to its rows, each as
    ''' (<c>ClsfX</c>, <c>Subcapitol</c>, <c>IDClsf</c>). A key without a row is not in the result. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Classes(k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                   k_keys As IReadOnlyList(Of (Unit As Integer, IdAcc As Long))) As Dictionary(Of Integer, List(Of (Code As String, Form As String, IdClsf As Long)))
        Try
            Dim k_result As New Dictionary(Of Integer, List(Of (Code As String, Form As String, IdClsf As Long)))()
            For k_from As Integer = 0 To k_keys.Count - 1 Step KeysPerStatement
                Using k_cmd As New MySqlCommand() With {.Connection = k_cn, .Transaction = k_transaction}
                    Dim k_parts As New List(Of String)()
                    For k_index As Integer = k_from To Math.Min(k_from + KeysPerStatement, k_keys.Count) - 1
                        k_cmd.Parameters.AddWithValue($"@u{k_index}", k_keys(k_index).Unit)
                        k_cmd.Parameters.AddWithValue($"@a{k_index}", k_keys(k_index).IdAcc)
                        k_parts.Add($"SELECT {k_index} AS i, @u{k_index} AS u, @a{k_index} AS a")
                    Next
                    k_cmd.CommandText = $"SELECT k.i, c.`ClsfX`, c.`Subcapitol`, c.`IDClsf` FROM ({String.Join(" UNION ALL ", k_parts)}) k " &
                                        "JOIN `Clasificatii` c ON c.`IdClsfAcc` = k.a AND c.`IdUnitate` = k.u"
                    Using k_reader = k_cmd.ExecuteReader()
                        While k_reader.Read()
                            Dim k_position As Integer = Convert.ToInt32(k_reader.GetValue(0), CultureInfo.InvariantCulture)
                            Dim k_rows As List(Of (Code As String, Form As String, IdClsf As Long)) = Nothing
                            If Not k_result.TryGetValue(k_position, k_rows) Then
                                k_rows = New List(Of (Code As String, Form As String, IdClsf As Long))()
                                k_result(k_position) = k_rows
                            End If
                            k_rows.Add((Convert.ToString(k_reader.GetValue(1), CultureInfo.InvariantCulture), Convert.ToString(k_reader.GetValue(2), CultureInfo.InvariantCulture),
                                        Convert.ToInt64(k_reader.GetValue(3), CultureInfo.InvariantCulture)))
                        End While
                    End Using
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcKeyLookup.Classes", ex)
            Throw
        End Try
    End Function

    ' The same shape the template steps give their partner cache.
    Private Shared Function PartnerKey(k_unit As Integer, k_code As String) As String
        Return k_unit.ToString(CultureInfo.InvariantCulture) & "|" & k_code
    End Function

End Class
