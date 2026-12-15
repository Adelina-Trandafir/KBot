Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' Slice DISP-09: the migrated orders are linked to the bank statement lines the target already holds. The same rules as K-BOT
' (PYTHON/routes/avacont/introducere_date/dispozitii/extrase.py), kept in step with it: a line «DB<number>» and a title meet on number, year, sector+source of
' the statement's unit and the title in the account (characters 10-11); the line's amount is the one side (debit / credit) that holds a positive value; the
' date must be the same. Two orders, two lines, or anything that does not fit = nothing is linked and it is said. A line with another date is left for
' K-BOT, which asks the operator.

''' <summary>One title of an order (or an order with no title) that a statement line could be for.</summary>
Friend NotInheritable Class AvcDispCandidate
    ''' <summary>Tells one order from another.</summary>
    Public Property OrderKey As String = String.Empty
    Public Property Number As String = String.Empty
    Public Property OrderDate As Date
    Public Property Account As String = String.Empty
    Public Property Title As String = String.Empty
    Public Property Amount As Decimal
    ''' <summary>0 = a title this run has not written yet (verification only).</summary>
    Public Property IdTitle As Integer
    ''' <summary>A candidate that already has its line.</summary>
    Public Property IdFxe As Integer?
    ''' <summary>True for an order that came from Access: only these are linked and reported here.</summary>
    Public Property Migrated As Boolean
End Class

Friend NotInheritable Class AvcDispMatch
    Public ReadOnly Property Links As New List(Of (IdFxe As Integer, IdTitle As Integer))()
    Public ReadOnly Property OtherDate As New List(Of String)()
    Public ReadOnly Property NotLinked As New List(Of String)()
End Class

Friend NotInheritable Class AvcDispExtrase

    Private Sub New()
    End Sub

    Private NotInheritable Class StatementLine
        Public Property IdFxe As Integer
        Public Property NrDoc As String = String.Empty
        Public Property DocDate As Date?
        Public Property Amount As Decimal?
        Public Property Unit As Integer?
        Public Property Title As String = String.Empty
    End Class

    ''' <summary>The titles of the orders the target holds. Server I/O: logs and rethrows.</summary>
    Public Shared Function ReadStored(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of AvcDispCandidate)
        Try
            Dim k_result As New List(Of AvcDispCandidate)()
            Using k_cmd As New MySqlCommand("SELECT d.`IdDisp`, d.`IdDispAccess`, d.`Numar`, d.`Data`, d.`CCB`, t.`IDDispTitlu`, t.`Titlu`, t.`Suma`, t.`IDFXE` " &
                                            "FROM `TZ_Disp_Capitol` d LEFT JOIN `TZ_Disp_Titlu` t ON t.`IDDisp` = d.`IdDisp`", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result.Add(New AvcDispCandidate() With {
                            .OrderKey = "S|" & k_reader.GetInt32(0).ToString(CultureInfo.InvariantCulture), .Migrated = Not k_reader.IsDBNull(1),
                            .Number = k_reader.GetString(2), .OrderDate = k_reader.GetDateTime(3), .Account = k_reader.GetString(4),
                            .IdTitle = If(k_reader.IsDBNull(5), 0, k_reader.GetInt32(5)), .Title = If(k_reader.IsDBNull(6), String.Empty, k_reader.GetString(6)),
                            .Amount = If(k_reader.IsDBNull(7), 0D, k_reader.GetDecimal(7)), .IdFxe = If(k_reader.IsDBNull(8), CType(Nothing, Integer?), k_reader.GetInt32(8))})
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispExtrase.ReadStored", ex)
            Throw
        End Try
    End Function

    ' The one positive side of a line, or Nothing.
    Private Shared Function AmountOf(k_reader As MySqlDataReader, k_debit As Integer, k_credit As Integer) As Decimal?
        Dim k_sides As New List(Of Decimal)()
        For Each k_index As Integer In {k_debit, k_credit}
            If k_reader.IsDBNull(k_index) Then Continue For
            Dim k_value As Decimal = Math.Round(Convert.ToDecimal(k_reader.GetValue(k_index), CultureInfo.InvariantCulture), 2)
            If k_value <> 0D Then k_sides.Add(k_value)
        Next
        If k_sides.Count = 1 AndAlso k_sides(0) > 0D Then Return k_sides(0)
        Return Nothing
    End Function

    Private Shared Function ReadLines(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As List(Of StatementLine)
        Dim k_result As New List(Of StatementLine)()
        Using k_cmd As New MySqlCommand("SELECT e.`IDFXE`, e.`NrDoc`, e.`DataDoc`, e.`suma_debit`, e.`suma_credit`, h.`IdUnitate`, h.`Cont` " &
                                        "FROM `FX_Extrase` e JOIN `FX_Extrase_H` h ON h.`IDEXH` = e.`IDFXH` " &
                                        "WHERE e.`NrDoc` REGEXP '^DB[0-9]' AND NOT EXISTS (SELECT 1 FROM `TZ_Disp_Titlu` t WHERE t.`IDFXE` = e.`IDFXE`) " &
                                        "ORDER BY e.`DataDoc`, e.`IDFXE`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_account As String = If(k_reader.IsDBNull(6), String.Empty, k_reader.GetString(6))
                    k_result.Add(New StatementLine() With {
                        .IdFxe = k_reader.GetInt32(0), .NrDoc = k_reader.GetString(1).Trim(),
                        .DocDate = If(k_reader.IsDBNull(2), CType(Nothing, Date?), k_reader.GetDateTime(2)), .Amount = AmountOf(k_reader, 3, 4),
                        .Unit = If(k_reader.IsDBNull(5), CType(Nothing, Integer?), k_reader.GetInt32(5)),
                        .Title = If(k_account.Length >= 11, k_account.Substring(9, 2), String.Empty)})
                End While
            End Using
        End Using
        Return k_result
    End Function

    ''' <summary>
    ''' Sorts the unlinked «DB» lines of the target against the candidates. <paramref name="k_sourceOfUnit"/> = sector+source of each Access unit.
    ''' Only what concerns a migrated order is linked or said. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Match(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_candidates As List(Of AvcDispCandidate),
                                 k_sourceOfUnit As IDictionary(Of Integer, String)) As AvcDispMatch
        Try
            Dim k_result As New AvcDispMatch()
            Dim k_byNumber = k_candidates.ToLookup(Function(k_c) k_c.Number.Trim().ToUpperInvariant() & "|" & k_c.OrderDate.Year.ToString(CultureInfo.InvariantCulture))
            Dim k_fits As New List(Of (Line As StatementLine, Candidate As AvcDispCandidate, Label As String))()
            For Each k_line In ReadLines(k_cn, k_transaction)
                Dim k_source As String = Nothing
                If Not k_line.Unit.HasValue OrElse Not k_line.DocDate.HasValue OrElse Not k_sourceOfUnit.TryGetValue(k_line.Unit.Value, k_source) Then Continue For
                Dim k_number As String = k_line.NrDoc.Substring(2).Trim().ToUpperInvariant()
                Dim k_found = k_byNumber(k_number & "|" & k_line.DocDate.Value.Year.ToString(CultureInfo.InvariantCulture)).
                    Where(Function(k_c) String.Equals(k_c.Account, k_source, StringComparison.OrdinalIgnoreCase)).ToList()
                If Not k_found.Any(Function(k_c) k_c.Migrated) Then Continue For
                Dim k_label As String = $"linia {k_line.NrDoc} din {k_line.DocDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}, titlul {k_line.Title}"
                If k_found.Select(Function(k_c) k_c.OrderKey).Distinct().Count() > 1 Then
                    k_result.NotLinked.Add(k_label & ": sunt mai multe dispoziții cu acest număr.")
                    Continue For
                End If
                Dim k_titles = k_found.Where(Function(k_c) String.Equals(k_c.Title, k_line.Title, StringComparison.Ordinal)).ToList()
                If k_titles.Count <> 1 Then
                    k_result.NotLinked.Add(k_label & If(k_titles.Count = 0, ": titlul lipsește din dispoziție.", ": titlul apare de mai multe ori în dispoziție."))
                ElseIf k_titles(0).IdFxe.HasValue Then
                    k_result.NotLinked.Add(k_label & ": titlul are deja o linie legată.")
                ElseIf Not k_line.Amount.HasValue Then
                    k_result.NotLinked.Add(k_label & ": suma liniei nu este pe o singură parte (debit sau credit).")
                ElseIf k_line.Amount.Value <> k_titles(0).Amount Then
                    k_result.NotLinked.Add(k_label & $": în extras {k_line.Amount.Value.ToString("N2", CultureInfo.CurrentCulture)}, în dispoziție {k_titles(0).Amount.ToString("N2", CultureInfo.CurrentCulture)}.")
                Else
                    k_fits.Add((k_line, k_titles(0), k_label))
                End If
            Next
            For Each k_group In k_fits.GroupBy(Function(k_f) k_f.Candidate)
                If k_group.Count() > 1 Then
                    For Each k_fit In k_group
                        k_result.NotLinked.Add(k_fit.Label & ": două linii de extras se potrivesc pe același titlu.")
                    Next
                    Continue For
                End If
                Dim k_one = k_group.First()
                If k_one.Candidate.OrderDate.Date <> k_one.Line.DocDate.Value.Date Then
                    k_result.OtherDate.Add($"dispoziția {k_one.Candidate.Number} din {k_one.Candidate.OrderDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}, {k_one.Label}")
                Else
                    k_result.Links.Add((k_one.Line.IdFxe, k_one.Candidate.IdTitle))
                End If
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispExtrase.Match", ex)
            Throw
        End Try
    End Function

    ''' <summary>Writes the links, inside the run's transaction. Server I/O: logs and rethrows.</summary>
    Public Shared Sub Link(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter, k_match As AvcDispMatch)
        Try
            Const k_sql As String = "UPDATE `TZ_Disp_Titlu` SET `IDFXE` = @fxe WHERE `IDDispTitlu` = @titlu AND `IDFXE` IS NULL"
            For Each k_link In k_match.Links
                k_dump.WriteStatement("TZ_Disp_Titlu", AvcSql.RenderStatement(k_sql, New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"fxe", k_link.IdFxe}, {"titlu", k_link.IdTitle}}))
                Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                    k_cmd.Parameters.AddWithValue("@fxe", k_link.IdFxe)
                    k_cmd.Parameters.AddWithValue("@titlu", k_link.IdTitle)
                    k_cmd.ExecuteNonQuery()
                End Using
            Next
            k_dump.FlushAll()
        Catch ex As Exception
            GlobalErrorLog.Write("AvcDispExtrase.Link", ex)
            Throw
        End Try
    End Sub

End Class
