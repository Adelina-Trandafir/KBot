Imports System.Data.OleDb
Imports System.Linq
Imports KBot.Common
Imports KBot.Migrator

''' <summary>
''' Slice ME01-39: the article 10.03.06 (medical leave paid from FNUASS) of the Access salary template. Its template mixes lines that move money out of the account
''' of the article (the normal part) with lines that move money out of the account owed to the employee. Operator, 26.11.2026: when an Access file holds pay-roll
''' rows or salary operations on it, the migration STOPS (how it was used is looked at first); when there is only the template, only the normal part is brought and
''' every line left out is named. The rules between lines are the same for every article.
''' </summary>
Friend NotInheritable Class AvcSal100306

    Private Sub New()
    End Sub

    Public Const OperationsBlock As String = "Operații de salarii pe articolul 10.03.06 în Access. Migrarea se oprește: trebuie văzut cum s-a lucrat cu el."
    Public Const PayrollBlock As String = "Articolul 10.03.06 are date de state în Access. Migrarea se oprește: trebuie văzut cum s-a lucrat cu el."

    ''' <summary>The classification, typed «10.03.06» or «100306».</summary>
    Public Shared Function IsSpecial(k_clsf As String) As Boolean
        Return String.Equals(If(k_clsf, String.Empty).Replace(".", String.Empty).Trim(), "100306", StringComparison.Ordinal)
    End Function

    ''' <summary>The normal part: a VA (retention) or PC (virament) line whose debit account and partner are the credit ones of the article.</summary>
    Public Shared Function IsNormalLine(k_article As AvcSalArticolRow, k_line As AvcSalLinieRow) As Boolean
        Return (k_line.Tip = "RETINERE" OrElse k_line.Tip = "VIRAMENT") AndAlso SameSide(k_line.ContD, k_line.PartD, k_article.ContC, k_article.PartC)
    End Function

    ''' <summary>Two sides of Access rows are the same as far as the target keeps them: the base account (first seven digits) and the partner code.</summary>
    Public Shared Function SameSide(k_account As String, k_partner As String, k_otherAccount As String, k_otherPartner As String) As Boolean
        Return String.Equals(BaseDigits(k_account), BaseDigits(k_otherAccount), StringComparison.Ordinal) AndAlso
               String.Equals(If(k_partner, String.Empty).Trim(), If(k_otherPartner, String.Empty).Trim(), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function BaseDigits(k_symbol As String) As String
        Dim k_text As String = If(k_symbol, String.Empty).Trim()
        Return If(k_text.Length > 7, k_text.Substring(0, 7), k_text)
    End Function

    ''' <summary>The 10.03.06 template keys of every ticked unit file, hidden rows included: unit, the kind as <c>Oper.Fel</c> writes it, the Access key. Access I/O: logs and rethrows.</summary>
    Public Shared Function ReadAllTemplateKeys(k_context As AvcContext) As HashSet(Of (IdUnitate As Integer, Fel As String, Id As Long))
        Try
            Dim k_result As New HashSet(Of (IdUnitate As Integer, Fel As String, Id As Long))()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    For Each k_key In ReadTemplateKeys(k_context.ReadLog, k_cn, k_unit.IdUnitate)
                        k_result.Add((k_unit.IdUnitate, k_key.Fel, k_key.Id))
                    Next
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSal100306.ReadAllTemplateKeys", ex)
            Throw
        End Try
    End Function

    ''' <summary>The 10.03.06 template keys of one unit file, hidden rows included. Access I/O: logs and rethrows.</summary>
    Public Shared Function ReadTemplateKeys(k_log As AvcReadLog, k_cn As OleDbConnection, k_idUnitate As Integer) As HashSet(Of (Fel As String, Id As Long))
        Try
            Dim k_keys As New HashSet(Of (Fel As String, Id As Long))()
            Dim k_articles = AccessSchema.ResolveTableName(k_cn, AvcSalReader.AccessTable)
            If k_articles Is Nothing Then Return k_keys
            Dim k_ids As New HashSet(Of Long)()
            Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_idUnitate, k_articles)
                Require(k_reader, k_articles, {"IDS", "Clsf"})
                While k_reader.Read()
                    If Not IsSpecial(AvcSql.AsText(k_reader.ValueOrMissing("Clsf"))) Then Continue While
                    Dim k_id As Long = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDS"))
                    k_ids.Add(k_id)
                    k_keys.Add(("ANG", k_id))
                End While
            End Using
            If k_ids.Count = 0 Then Return k_keys
            For Each k_pair In {(Fel:="VA", Table:="DefaSalariiVA", Column:="IDVA"), (Fel:="PC", Table:="DefaSalariiPC", Column:="IDPC"),
                                (Fel:="PN", Table:="DefaSalariiPN", Column:="IDPN")}
                Dim k_table = AccessSchema.ResolveTableName(k_cn, k_pair.Table)
                If k_table Is Nothing Then Continue For
                Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_idUnitate, k_table)
                    Require(k_reader, k_table, {k_pair.Column, "IDD"})
                    While k_reader.Read()
                        If k_ids.Contains(AvcSalReader.AsLong(k_reader.ValueOrMissing("IDD"))) Then
                            k_keys.Add((k_pair.Fel, AvcSalReader.AsLong(k_reader.ValueOrMissing(k_pair.Column))))
                        End If
                    End While
                End Using
            Next
            Return k_keys
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSal100306.ReadTemplateKeys", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' One entry per Access pay-roll table that holds rows of the 10.03.06 articles: the text («Salarii: 2 rânduri») and the rows themselves (slice ME01-40);
    ''' empty = no data. Access I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function ReadPayrollRows(k_log As AvcReadLog, k_cn As OleDbConnection, k_idUnitate As Integer) As List(Of (Text As String, Sources As List(Of AvcSourceRow)))
        Try
            Dim k_result As New List(Of (Text As String, Sources As List(Of AvcSourceRow)))()
            Dim k_ids As New HashSet(Of Long)(ReadTemplateKeys(k_log, k_cn, k_idUnitate).Where(Function(k_k) k_k.Fel = "ANG").Select(Function(k_k) k_k.Id))
            If k_ids.Count = 0 Then Return k_result
            For Each k_pair In {(Table:="Salarii", Column:="IDS"), (Table:="SalariiVA", Column:="IDD"), (Table:="SalariiPC", Column:="IDD"),
                                (Table:="SalariiPN", Column:="IDD"), (Table:="SalariiED", Column:="IDD")}
                Dim k_table = AccessSchema.ResolveTableName(k_cn, k_pair.Table)
                If k_table Is Nothing Then Continue For
                Dim k_sources As New List(Of AvcSourceRow)()
                Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_idUnitate, k_table)
                    Require(k_reader, k_table, {k_pair.Column})
                    While k_reader.Read()
                        If k_ids.Contains(AvcSalReader.AsLong(k_reader.ValueOrMissing(k_pair.Column))) Then k_sources.Add(k_reader.Row())
                    End While
                End Using
                If k_sources.Count > 0 Then k_result.Add(($"{k_pair.Table}: {k_sources.Count} rânduri", k_sources))
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSal100306.ReadPayrollRows", ex)
            Throw
        End Try
    End Function

    ''' <summary>The blocking finding when salary operations (Fel ANG / VA / PC / PN) sit on a line (Oper.IDX) of article 10.03.06; empty list = none.</summary>
    Public Shared Function CheckOperations(k_context As AvcContext, k_set As AvcOperatiiSet,
                                           k_keys As HashSet(Of (IdUnitate As Integer, Fel As String, Id As Long))) As List(Of Finding)
        If k_keys Is Nothing Then Throw New InvalidOperationException("Verificarea articolului 10.03.06 nu a fost citită din Access.")
        Dim k_hits As List(Of AvcOperRow) = k_set.Operatii.Where(Function(k_o) k_o.Idx.HasValue AndAlso
            k_keys.Contains((k_o.IdUnitate, If(k_o.Fel, String.Empty).Trim().ToUpperInvariant(), CLng(k_o.Idx.Value)))).ToList()
        If k_hits.Count = 0 Then Return New List(Of Finding)()
        Dim k_detail As String = String.Join(vbLf, k_hits.Take(200).Select(
            Function(k_o) $"operația {k_o.IdOperatie} (unitatea {k_context.UnitLabel(k_o.IdUnitate)}): {k_o.Explicatie}"))
        If k_hits.Count > 200 Then k_detail &= vbLf & $"… și încă {k_hits.Count - 200}."
        Dim k_finding As Finding = New Finding(AvcKinds.SABLON_INVALID, FindingClass.Blocant, "TZ_Oper", String.Empty, OperationsBlock, k_hits.Count).WithDetail(k_detail)
        Return New List(Of Finding) From {k_context.FindingRows.Link(k_finding, k_hits.Select(Function(k_o) k_o.SourceRow))}
    End Function

    ' A missing column would make the check pass without having looked: it stops the reading instead.
    Private Shared Sub Require(k_reader As AvcAccessReader, k_table As String, k_columns As IEnumerable(Of String))
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) Then
                Throw New InvalidOperationException($"10.03.06: tabelul «{k_table}» nu are coloana «{k_column}», deci nu se poate verifica dacă există date.")
            End If
        Next
    End Sub

End Class
