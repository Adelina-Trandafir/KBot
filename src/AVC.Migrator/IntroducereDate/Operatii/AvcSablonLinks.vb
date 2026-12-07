Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' Slice AV04-01: ties a migrated operation to its template and to the line of that template. Access keeps the template number on the operation
' (Oper.IDA) but not the line: the line is the one of that template in DefaNote with the same debit account and the same credit account as the
' operation. Everything else is an exact key: the target template by (Access unit, IDA), the target line by (template, DefaNote.ID), which
' the template step keeps. An operation that does not give exactly one line keeps the line empty and is listed; nothing is chosen for it.

''' <summary>The Access templates of the ticked units and the target keys that stand for them.</summary>
Friend NotInheritable Class AvcSablonLinks

    Private ReadOnly _access As New Dictionary(Of (IdUnitate As Integer, Ida As Long), AvcSablonRow)()
    ''' <summary>(unit, <c>IDA</c>) -> <c>Sablon_Operatii.IdSablon</c>.</summary>
    Private ReadOnly _templates As New Dictionary(Of (IdUnitate As Integer, Ida As Long), Integer)()
    ''' <summary>(<c>IdSablon</c>, <c>DefaNote.ID</c>) -> <c>Sablon_OperatiiLinie.IdLinie</c>.</summary>
    Private ReadOnly _lines As New Dictionary(Of (IdSablon As Integer, IdAccess As Long), Integer)()
    ''' <summary>Slice ME01-48: (unit, <c>IDA</c>) -> Access line ids of the templates this run will write; set by the verification only, Nothing at the write.</summary>
    Private _planned As Dictionary(Of (IdUnitate As Integer, Ida As Long), HashSet(Of Long))
    ''' <summary>Slice ME01-48: stands for the target key of a planned template or line; it exists only in the verification plan and is never written.</summary>
    Private Const PLANNED_ID As Integer = -1

    ''' <summary>
    ''' Reads the target keys. <paramref name="k_needed"/> is False when no Access operation has a template: nothing is read then, so the key
    ''' columns are not asked for. <paramref name="k_planned"/> (verification only) lists the templates the same run will write, which have no
    ''' target key yet; the write passes Nothing and reads only the target. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Load(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_set As AvcSablonSet, k_needed As Boolean,
                                Optional k_planned As Dictionary(Of (IdUnitate As Integer, Ida As Long), HashSet(Of Long)) = Nothing) As AvcSablonLinks
        Try
            Dim k_result As New AvcSablonLinks()
            k_result._planned = k_planned
            For Each k_row In k_set.Rows
                k_result._access((k_row.IdUnitate, k_row.Ida)) = k_row
            Next
            If Not k_needed Then Return k_result
            Using k_cmd As New MySqlCommand("SELECT `IdSablon`, `IdUnitateAccess`, `IdSablonAccess` FROM `Sablon_Operatii` " &
                                            "WHERE `IdUnitateAccess` IS NOT NULL AND `IdSablonAccess` IS NOT NULL", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result._templates((Convert.ToInt32(k_reader.GetValue(1), CultureInfo.InvariantCulture),
                                             Convert.ToInt64(k_reader.GetValue(2), CultureInfo.InvariantCulture))) = k_reader.GetInt32(0)
                    End While
                End Using
            End Using
            Using k_cmd As New MySqlCommand("SELECT `IdSablon`, `IdLinieAccess`, `IdLinie` FROM `Sablon_OperatiiLinie` WHERE `IdLinieAccess` IS NOT NULL",
                                            k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result._lines((k_reader.GetInt32(0), Convert.ToInt64(k_reader.GetValue(1), CultureInfo.InvariantCulture))) = k_reader.GetInt32(2)
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonLinks.Load", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Puts the template and the template line on a planned operation that is kept. What cannot be tied stays empty and is noted in the plan
    ''' with the reason. An operation made by hand in Access (no <c>IDA</c>) is not looked at.
    ''' </summary>
    Public Sub Apply(k_operation As AvcPlanOper, k_debit As List(Of AvcLinieRow), k_credit As List(Of AvcLinieRow), k_plan As AvcOperatiiPlan)
        Dim k_row As AvcOperRow = k_operation.Row
        If Not k_row.Ida.HasValue Then Return
        Dim k_key = (k_row.IdUnitate, CLng(k_row.Ida.Value))
        Dim k_accounts As String = $"debit {SymbolsOf(k_debit)} / credit {SymbolsOf(k_credit)}"
        Dim k_template As AvcSablonRow = Nothing
        If Not _access.TryGetValue(k_key, k_template) Then
            k_plan.Untied("șablonul operației nu mai este în «DefaNoteA»: operația rămâne fără șablon și fără rând",
                          $"{k_plan.Describe(k_row)} – IDA {k_row.Ida.Value.ToString(CultureInfo.InvariantCulture)}, {k_accounts}", k_row.SourceRow)
            Return
        End If
        Dim k_what As String = $"{k_plan.Describe(k_row)} – șablonul «{k_template.Explicatie}», operația are {k_accounts}"
        Dim k_idSablon As Integer
        Dim k_plannedLines As HashSet(Of Long) = Nothing
        If Not _templates.TryGetValue(k_key, k_idSablon) Then
            ' slice ME01-48: the template step of this same run writes it before this step (verification only)
            If _planned Is Nothing OrElse Not _planned.TryGetValue(k_key, k_plannedLines) Then
                k_plan.Untied("șablonul operației nu este în bază cu numărul din Access: operația rămâne fără șablon și fără rând", k_what, k_row.SourceRow)
                Return
            End If
            k_idSablon = PLANNED_ID
        End If
        k_operation.IdSablon = k_idSablon
        If k_debit.Count <> 1 OrElse k_credit.Count <> 1 Then
            k_plan.Untied("operația are mai multe linii de debit sau de credit: primește șablonul, nu și rândul", k_what, k_row.SourceRow)
            Return
        End If
        Dim k_found As List(Of AvcSablonLinieRow) = k_template.Linii.Where(
            Function(k_line) SameSymbol(k_line.ContDebit, k_debit(0).SimbolCont) AndAlso SameSymbol(k_line.ContCredit, k_credit(0).SimbolCont)).ToList()
        If k_found.Count <> 1 Then
            Dim k_reason As String = If(k_found.Count = 0,
                "niciun rând al șablonului nu are conturile operației: primește șablonul, nu și rândul",
                "mai multe rânduri ale șablonului au conturile operației: primește șablonul, nu și rândul")
            Dim k_templateLines As String = String.Join("; ", k_template.Linii.Select(Function(k_line) $"debit {k_line.ContDebit} / credit {k_line.ContCredit}"))
            k_plan.Untied(k_reason, $"{k_what}; șablonul are: {k_templateLines}", k_row.SourceRow)
            Return
        End If
        Dim k_idLine As Integer
        If k_plannedLines IsNot Nothing Then
            If Not k_plannedLines.Contains(k_found(0).IdAccess) Then
                k_plan.Untied("rândul șablonului nu este în bază cu numărul din Access: operația primește șablonul, nu și rândul", k_what, k_row.SourceRow)
                Return
            End If
            k_idLine = PLANNED_ID
        ElseIf Not _lines.TryGetValue((k_idSablon, k_found(0).IdAccess), k_idLine) Then
            k_plan.Untied("rândul șablonului nu este în bază cu numărul din Access: operația primește șablonul, nu și rândul", k_what, k_row.SourceRow)
            Return
        End If
        k_operation.IdSablonLinie = k_idLine
    End Sub

    Private Shared Function SameSymbol(k_first As String, k_second As String) As Boolean
        Return String.Equals(k_first.Trim(), k_second.Trim(), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function SymbolsOf(k_lines As List(Of AvcLinieRow)) As String
        Return String.Join(", ", k_lines.Select(Function(k_line) k_line.SimbolCont))
    End Function

End Class
