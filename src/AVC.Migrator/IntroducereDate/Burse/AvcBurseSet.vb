Imports System.Data.OleDb
Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports KBot.Common

' Slice AV20-05 (migration): what the Access tables BURSE_LUNI, BURSE_BANCI, BURSE_COPII, BURSE_Oper and BURSE_Opuri of the ticked units hold, read into memory.
' The data is moved AS IT IS (plan PLAN_AV_BURSE.md §6): no row is skipped, merged or refused for being a double, no IBAN / CNP check (§5.4), no key added beyond
' the Access ids. Only what cannot be written whole (a month that is not a month, an amount that is not an amount, a link to nothing) is noted in BadRows.

''' <summary>One month of scholarships (Access BURSE_LUNI).</summary>
Friend NotInheritable Class AvcBurseMonthRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property YearNumber As Integer
    Public Property MonthNumber As Integer
    Public Property Total As Decimal?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One bank (Access BURSE_BANCI).</summary>
Friend NotInheritable Class AvcBurseBankRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property Name As String = String.Empty
    Public Property Bic As String = String.Empty
    Public Property PartnerCode As String = String.Empty
    Public Property Convention As Boolean
    Public Property OpmeNumber As String = String.Empty
    Public Property DocDate As Date?
    Public Property Total As Decimal?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One scholarship row (Access BURSE_COPII).</summary>
Friend NotInheritable Class AvcBurseChildRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdBank As Integer?
    Public Property IdMonth As Integer?
    Public Property PartnerCode As String = String.Empty
    Public Property SeqNo As Integer?
    Public Property ChildName As String = String.Empty
    Public Property HolderName As String = String.Empty
    Public Property Iban As String = String.Empty
    Public Property Cnp As String = String.Empty
    Public Property Amount As Decimal
    Public Property Explanation As String = String.Empty
    Public Property Fingerprint As String = String.Empty
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>A child tied to an operation (Access BURSE_Oper): Kind E = evidence, P = payment.</summary>
Friend NotInheritable Class AvcBurseOperRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdChild As Integer?
    Public Property IdOperation As Integer?
    Public Property Kind As String = String.Empty
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>A child tied to an order of payment (Access BURSE_Opuri).</summary>
Friend NotInheritable Class AvcBurseOrderRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdChild As Integer?
    Public Property IdOrder As Integer?
    Public Property SourceRow As AvcSourceRow
End Class

Friend NotInheritable Class AvcBurseSet
    Public ReadOnly Property Months As New List(Of AvcBurseMonthRow)()
    Public ReadOnly Property Banks As New List(Of AvcBurseBankRow)()
    Public ReadOnly Property Children As New List(Of AvcBurseChildRow)()
    Public ReadOnly Property Opers As New List(Of AvcBurseOperRow)()
    Public ReadOnly Property Orders As New List(Of AvcBurseOrderRow)()
    ''' <summary>What cannot be taken from Access as it is. Anything here stops the migration.</summary>
    Public ReadOnly Property BadRows As New List(Of AvcBadRow)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
    ''' <summary>The units whose file has BURSE_COPII (even empty).</summary>
    Public ReadOnly Property UnitsWithTable As New List(Of Integer)()
End Class

''' <summary>
''' The fingerprint of a scholarship row (plan §5.1, D13): SHA-256, lower-case hex, of CNP | child | IBAN | amount | explanation. The holder's name, the
''' sequence number, the sheet and the class are NOT in it. Before the hash: no diacritics, upper case, runs of spaces become one; the CNP and the IBAN lose
''' every space; the amount has two decimals with a point. The server computes the SAME text when it imports a file.
''' </summary>
Friend NotInheritable Class AvcBurseFingerprint

    Private Shared ReadOnly Spaces As New Regex("\s+", RegexOptions.Compiled)

    Private Sub New()
    End Sub

    Public Shared Function Compute(k_cnp As String, k_child As String, k_iban As String, k_amount As Decimal, k_explanation As String) As String
        Dim k_text As String = String.Join("|", {Compact(k_cnp), Words(k_child), Compact(k_iban),
                                                  k_amount.ToString("0.00", CultureInfo.InvariantCulture), Words(k_explanation)})
        Using k_sha = SHA256.Create()
            Dim k_hash As Byte() = k_sha.ComputeHash(Encoding.UTF8.GetBytes(k_text))
            Return String.Concat(k_hash.Select(Function(k_b) k_b.ToString("x2", CultureInfo.InvariantCulture)))
        End Using
    End Function

    Private Shared Function Compact(k_value As String) As String
        Return Spaces.Replace(If(k_value, String.Empty), String.Empty).ToUpperInvariant()
    End Function

    Private Shared Function Words(k_value As String) As String
        Dim k_decomposed As String = If(k_value, String.Empty).Normalize(NormalizationForm.FormD)
        Dim k_plain As New StringBuilder()
        For Each k_char In k_decomposed
            If CharUnicodeInfo.GetUnicodeCategory(k_char) <> UnicodeCategory.NonSpacingMark Then k_plain.Append(k_char)
        Next
        Return Spaces.Replace(k_plain.ToString().Normalize(NormalizationForm.FormC), " ").Trim().ToUpperInvariant()
    End Function

End Class

''' <summary>Reads the five BURSE_ tables of every ticked unit's file.</summary>
Friend NotInheritable Class AvcBurseReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "BURSE_COPII"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcBurseSet
        Try
            Dim k_result As New AvcBurseSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_children As String = AccessSchema.ResolveTableName(k_cn, "BURSE_COPII")
                    If k_children Is Nothing Then Continue For
                    k_result.UnitsWithTable.Add(k_unit.IdUnitate)
                    Dim k_months As String = AccessSchema.ResolveTableName(k_cn, "BURSE_LUNI")
                    Dim k_banks As String = AccessSchema.ResolveTableName(k_cn, "BURSE_BANCI")
                    If k_months Is Nothing OrElse k_banks Is Nothing Then
                        k_result.BadRows.Add(New AvcBadRow() With {
                            .IdUnitate = k_unit.IdUnitate, .Reason = "Fișiere Access cu BURSE_COPII, dar fără luni sau bănci",
                            .What = "lipsesc " & String.Join(", ", {If(k_months Is Nothing, "BURSE_LUNI", Nothing), If(k_banks Is Nothing, "BURSE_BANCI", Nothing)}.Where(Function(k_n) k_n IsNot Nothing))})
                        Continue For
                    End If
                    ReadMonths(k_context.ReadLog, k_cn, k_months, k_unit.IdUnitate, k_result)
                    ReadBanks(k_context.ReadLog, k_cn, k_banks, k_unit.IdUnitate, k_result)
                    ReadChildren(k_context.ReadLog, k_cn, k_children, k_unit.IdUnitate, k_result)
                    Dim k_opers As String = AccessSchema.ResolveTableName(k_cn, "BURSE_Oper")
                    If k_opers IsNot Nothing Then ReadOpers(k_context.ReadLog, k_cn, k_opers, k_unit.IdUnitate, k_result)
                    Dim k_orders As String = AccessSchema.ResolveTableName(k_cn, "BURSE_Opuri")
                    If k_orders IsNot Nothing Then ReadOrders(k_context.ReadLog, k_cn, k_orders, k_unit.IdUnitate, k_result)
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBurseReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Sub ReadMonths(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcBurseSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "BURSE_LUNI", {"IdLuna", "Luna", "An", "Total"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("IdLuna"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "BURSE_LUNI: rând fără IdLuna", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_month = Int(k_reader.ValueOrMissing("Luna"))
                Dim k_year = Int(k_reader.ValueOrMissing("An"))
                If Not k_month.HasValue OrElse k_month.Value < 1 OrElse k_month.Value > 12 Then k_wrong.Add("Luna")
                If Not k_year.HasValue OrElse k_year.Value < 0 Then k_wrong.Add("An")
                ' Access keeps the year as two digits ("26"); a four-digit year stays as it is
                Dim k_row As New AvcBurseMonthRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .MonthNumber = k_month.GetValueOrDefault(),
                    .YearNumber = If(k_year.HasValue AndAlso k_year.Value < 100, 2000 + k_year.Value, k_year.GetValueOrDefault()),
                    .Total = KeptAmount(k_reader, "Total", k_wrong), .SourceRow = k_reader.Row()}
                WrongCells(k_result, k_unit, $"luna cu IdLuna {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Months.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadBanks(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcBurseSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "BURSE_BANCI", {"IdBanca", "Banca", "BBIC", "CodPartener", "Conventie", "NrOPME", "DataDoc", "Total"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("IdBanca"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "BURSE_BANCI: rând fără IdBanca", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcBurseBankRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .Name = AvcSql.AsText(k_reader.ValueOrMissing("Banca")), .Bic = AvcSql.AsText(k_reader.ValueOrMissing("BBIC")),
                    .PartnerCode = AvcSql.AsText(k_reader.ValueOrMissing("CodPartener")), .Convention = Yes(k_reader.ValueOrMissing("Conventie")),
                    .OpmeNumber = AvcSql.AsText(k_reader.ValueOrMissing("NrOPME")), .DocDate = Dat(k_reader.ValueOrMissing("DataDoc")),
                    .Total = KeptAmount(k_reader, "Total", k_wrong), .SourceRow = k_reader.Row()}
                WrongCells(k_result, k_unit, $"banca cu IdBanca {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Banks.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadChildren(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcBurseSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "BURSE_COPII", {"IdBursa", "IdBanca", "IdLuna", "CodPartener", "NrCrt", "NumeCopil", "NumeTitular", "ContIBAN", "CNP", "SUMA", "Explicatie"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("IdBursa"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "BURSE_COPII: rând fără IdBursa", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcBurseChildRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdBank = Pos(k_reader.ValueOrMissing("IdBanca")), .IdMonth = Pos(k_reader.ValueOrMissing("IdLuna")),
                    .PartnerCode = AvcSql.AsText(k_reader.ValueOrMissing("CodPartener")), .SeqNo = KeptNumber(k_reader, "NrCrt", k_wrong),
                    .ChildName = AvcSql.AsText(k_reader.ValueOrMissing("NumeCopil")), .HolderName = AvcSql.AsText(k_reader.ValueOrMissing("NumeTitular")),
                    .Iban = AvcSql.AsText(k_reader.ValueOrMissing("ContIBAN")), .Cnp = AvcSql.AsText(k_reader.ValueOrMissing("CNP")),
                    .Amount = Needed(k_reader, "SUMA", k_wrong), .Explanation = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .SourceRow = k_reader.Row()}
                If k_row.ChildName.Length > 255 Then k_wrong.Add("NumeCopil (peste 255 de caractere)")
                If k_row.HolderName.Length > 255 Then k_wrong.Add("NumeTitular (peste 255 de caractere)")
                If k_row.Explanation.Length > 255 Then k_wrong.Add("Explicatie (peste 255 de caractere)")
                If k_row.Iban.Length > 34 Then k_wrong.Add("ContIBAN (peste 34 de caractere)")
                If k_row.Cnp.Length > 20 Then k_wrong.Add("CNP (peste 20 de caractere)")
                k_row.Fingerprint = AvcBurseFingerprint.Compute(k_row.Cnp, k_row.ChildName, k_row.Iban, k_row.Amount, k_row.Explanation)
                WrongCells(k_result, k_unit, $"bursa cu IdBursa {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Children.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadOpers(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcBurseSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "BURSE_Oper", {"ID", "IdBursa", "IdOperatie", "Tip"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("ID"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "BURSE_Oper: rând fără ID", k_reader.Row())
                    Continue While
                End If
                k_result.Opers.Add(New AvcBurseOperRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdChild = Pos(k_reader.ValueOrMissing("IdBursa")), .IdOperation = Pos(k_reader.ValueOrMissing("IdOperatie")),
                    .Kind = AvcSql.AsText(k_reader.ValueOrMissing("Tip")).ToUpperInvariant(), .SourceRow = k_reader.Row()})
            End While
        End Using
    End Sub

    Private Shared Sub ReadOrders(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcBurseSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "BURSE_Opuri", {"ID", "IdBursa", "IDOP"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("ID"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "BURSE_Opuri: rând fără ID", k_reader.Row())
                    Continue While
                End If
                k_result.Orders.Add(New AvcBurseOrderRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdChild = Pos(k_reader.ValueOrMissing("IdBursa")), .IdOrder = Pos(k_reader.ValueOrMissing("IDOP")),
                    .SourceRow = k_reader.Row()})
            End While
        End Using
    End Sub

    ' ── what cannot go as it is ────────────────────────────────────────────────

    Private Shared Sub NoNumber(k_result As AvcBurseSet, k_unit As Integer, k_what As String, k_source As AvcSourceRow)
        k_result.BadRows.Add(New AvcBadRow() With {.IdUnitate = k_unit, .Reason = "Rânduri fără număr de identificare", .What = k_what, .Source = k_source})
    End Sub

    Private Shared Sub WrongCells(k_result As AvcBurseSet, k_unit As Integer, k_what As String, k_wrong As List(Of String), k_source As AvcSourceRow)
        If k_wrong.Count = 0 Then Return
        k_result.BadRows.Add(New AvcBadRow() With {
            .IdUnitate = k_unit, .Reason = "Lună, sumă sau număr gol ori care nu se poate aduce exact", .What = $"{k_what}: {String.Join(", ", k_wrong)}", .Source = k_source})
    End Sub

    Private Shared Sub CheckMissing(k_reader As AvcAccessReader, k_table As String, k_columns As String(), k_result As AvcBurseSet)
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) Then
                Dim k_label As String = k_table & "." & k_column
                If Not k_result.MissingColumns.Contains(k_label) Then k_result.MissingColumns.Add(k_label)
            End If
        Next
    End Sub

    ' ── cell values ─────────────────────────────────────────────────────────────

    ' An amount that must be there; empty or unreadable is named in k_wrong.
    Private Shared Function Needed(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Decimal
        Dim k_bad As Boolean = False
        Dim k_value As Decimal? = AvcCells.Amount(k_reader.ValueOrMissing(k_column), k_bad)
        If k_bad OrElse Not k_value.HasValue Then k_wrong.Add(k_column)
        Return k_value.GetValueOrDefault()
    End Function

    ' An amount that may be empty (it stays empty); unreadable is named in k_wrong.
    Private Shared Function KeptAmount(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Decimal?
        Dim k_bad As Boolean = False
        Dim k_value As Decimal? = AvcCells.Amount(k_reader.ValueOrMissing(k_column), k_bad)
        If k_bad Then k_wrong.Add(k_column)
        Return k_value
    End Function

    ' A whole number as it is (empty stays empty); anything else in the cell is named in k_wrong.
    Private Shared Function KeptNumber(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Integer?
        Dim k_text As String = AvcSql.AsText(k_reader.ValueOrMissing(k_column))
        If k_text.Length = 0 Then Return Nothing
        Dim k_number As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) OrElse
           k_number <> Math.Truncate(k_number) OrElse k_number < Integer.MinValue OrElse k_number > Integer.MaxValue Then
            k_wrong.Add(k_column)
            Return Nothing
        End If
        Return CInt(k_number)
    End Function

    Private Shared Function Int(k_value As Object) As Integer?
        Dim k_parsed As Integer
        If k_value IsNot Nothing AndAlso k_value IsNot DBNull.Value AndAlso
           Integer.TryParse(AvcSql.AsText(k_value), NumberStyles.Integer, CultureInfo.InvariantCulture, k_parsed) Then Return k_parsed
        If k_value IsNot Nothing AndAlso k_value IsNot DBNull.Value Then
            Dim k_double As Double
            If Double.TryParse(AvcSql.AsText(k_value), NumberStyles.Float, CultureInfo.InvariantCulture, k_double) Then Return CInt(Math.Round(k_double))
        End If
        Return Nothing
    End Function

    ' A positive number, or Nothing (Access writes 0 for "none").
    Private Shared Function Pos(k_value As Object) As Integer?
        Dim k_number = Int(k_value)
        Return If(k_number.HasValue AndAlso k_number.Value > 0, k_number, Nothing)
    End Function

    Private Shared Function Dat(k_value As Object) As Date?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date)
        Dim k_date As Date
        If Date.TryParse(AvcSql.AsText(k_value), CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
        Return Nothing
    End Function

    Private Shared Function Yes(k_value As Object) As Boolean
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return False
        If TypeOf k_value Is Boolean Then Return DirectCast(k_value, Boolean)
        Dim k_text As String = AvcSql.AsText(k_value)
        Return String.Equals(k_text, "-1", StringComparison.Ordinal) OrElse String.Equals(k_text, "1", StringComparison.Ordinal) OrElse
               String.Equals(k_text, "True", StringComparison.OrdinalIgnoreCase)
    End Function

End Class
