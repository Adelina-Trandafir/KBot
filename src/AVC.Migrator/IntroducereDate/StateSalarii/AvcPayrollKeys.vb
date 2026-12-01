Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' Slice AV03-10: the keys that tie the three salary steps together. The template rows come from the target (by their Access keys, slice AV04-01) or
' from the template step of the same run, the pay-roll step says which pay rolls and rows it writes, the operations step puts those keys on the
' documents and operations.

''' <summary>One row of the salary template a pay roll can link to (ANG article, or VA / PC / PN line): held by the target, or brought by this run.</summary>
Friend NotInheritable Class AvcSalTemplateRef
    ''' <summary>The Access key of the article (<c>IDS</c>) the row belongs to.</summary>
    Public Property ArticleAccessId As Long
    ''' <summary><c>TZ_SablonSalarii.IDS</c>; Nothing for a row this run will write, during the verification.</summary>
    Public Property IDS As Long?
    ''' <summary><c>TZ_SablonSalariiLinie.IDL</c> of a VA / PC / PN line; Nothing for an article, and for a row this run will write, during the verification.</summary>
    Public Property IDL As Long?
    ''' <summary>Position of a line inside its article and kind, as written in the template; 0 for a row this run will write, during the verification.</summary>
    Public Property Ordine As Integer
    ''' <summary>The «CM» mark of the template line (Access reads it from there for its pay rolls too); always False for PN.</summary>
    Public Property EsteCM As Boolean

    ''' <summary>
    ''' Slice AV04-01: the template rows the target holds with their Access keys: (unit, «ANG», <c>IDS</c>) for an
    ''' article, (unit, VA / PC / PN, <c>IDVA</c> / <c>IDPC</c> / <c>IDPN</c>) for a line. Empty when the key columns are not there. A key
    ''' held by two rows stops the run. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function LoadByAccessKeys(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_database As String) _
        As Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalTemplateRef)
        Try
            Dim k_result As New Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalTemplateRef)()
            ' Asked here, inside the transaction of the write when there is one.
            Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND " &
                                            "((TABLE_NAME = 'TZ_SablonSalarii' AND COLUMN_NAME IN ('IdUnitateAccess', 'IdArticolAccess')) OR " &
                                            "(TABLE_NAME = 'TZ_SablonSalariiLinie' AND COLUMN_NAME = 'IdLinieAccess'))", k_cn, k_transaction)
                k_cmd.Parameters.AddWithValue("@db", k_database)
                If Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) < 3 Then Return k_result
            End Using
            Using k_cmd As New MySqlCommand(
                "SELECT a.`IdUnitateAccess`, a.`IdArticolAccess`, a.`IDS`, l.`IDL`, l.`Tip`, l.`IdLinieAccess`, l.`Ordine`, l.`EsteCM` " &
                "FROM `TZ_SablonSalarii` a LEFT JOIN `TZ_SablonSalariiLinie` l ON l.`IDS` = a.`IDS` AND l.`IdLinieAccess` IS NOT NULL " &
                "WHERE a.`IdUnitateAccess` IS NOT NULL AND a.`IdArticolAccess` IS NOT NULL", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        Dim k_unit As Integer = Convert.ToInt32(k_reader.GetValue(0), CultureInfo.InvariantCulture)
                        Dim k_article As Long = Convert.ToInt64(k_reader.GetValue(1), CultureInfo.InvariantCulture)
                        Dim k_idArticol As Long = Convert.ToInt64(k_reader.GetValue(2), CultureInfo.InvariantCulture)
                        ' One row per line, so the article comes again with each of its lines.
                        k_result((k_unit, "ANG", k_article)) = New AvcSalTemplateRef() With {.ArticleAccessId = k_article, .IDS = k_idArticol}
                        If k_reader.IsDBNull(3) Then Continue While
                        Dim k_kind As String = AvcPayrollKeys.KindOfLine(k_reader.GetString(4))
                        Dim k_line As Long = Convert.ToInt64(k_reader.GetValue(5), CultureInfo.InvariantCulture)
                        If Not k_result.TryAdd((k_unit, k_kind, k_line), New AvcSalTemplateRef() With {
                                .ArticleAccessId = k_article, .IDS = k_idArticol, .IDL = Convert.ToInt64(k_reader.GetValue(3), CultureInfo.InvariantCulture),
                                .Ordine = Convert.ToInt32(k_reader.GetValue(6), CultureInfo.InvariantCulture),
                                .EsteCM = Convert.ToBoolean(k_reader.GetValue(7), CultureInfo.InvariantCulture)}) Then
                            Throw New InvalidOperationException(
                                $"«TZ_SablonSalariiLinie» are două linii {k_kind} cu numărul Access {k_line.ToString(CultureInfo.InvariantCulture)} " &
                                $"la unitatea {k_unit.ToString(CultureInfo.InvariantCulture)}; ștatele nu se pot lega de șablon.")
                        End If
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSalTemplateRef.LoadByAccessKeys", ex)
            Throw
        End Try
    End Function
End Class

''' <summary>
''' Pay rolls and pay-roll rows by their Access identity: (unit, <c>IdSalarii</c>) and (unit, <c>IdSalarii</c>, ANG / VA / PC / PN, template key =
''' <c>Oper.IDX</c>). The value is the target key; Nothing for something the verified pay-roll step will write.
''' </summary>
Friend NotInheritable Class AvcPayrollKeys

    ''' <summary>(unit, Access <c>IdSalarii</c>) -> <c>TZ_Salarii.IdSalariiH</c>.</summary>
    Public ReadOnly Property Headers As New Dictionary(Of (IdUnitate As Integer, Stat As Integer), Integer?)()

    ''' <summary>(unit, stat, kind, template key) -> <c>TZ_Salarii_Stat.IdSalarii</c> for ANG, <c>TZ_Salarii_Stat_Linii.IdSalariiLinie</c> for VA / PC / PN.</summary>
    Public ReadOnly Property Rows As New Dictionary(Of (IdUnitate As Integer, Stat As Integer, Fel As String, Idx As Long), Integer?)()

    Public Sub Clear()
        Headers.Clear()
        Rows.Clear()
    End Sub

    ''' <summary>Adds what is only planned; what the target already holds keeps its key.</summary>
    Public Sub AddPlanned(k_planned As AvcPayrollKeys)
        For Each k_pair In k_planned.Headers
            Headers.TryAdd(k_pair.Key, k_pair.Value)
        Next
        For Each k_pair In k_planned.Rows
            Rows.TryAdd(k_pair.Key, k_pair.Value)
        Next
    End Sub

    ''' <summary>The kind as the keys use it: trimmed, upper case.</summary>
    Public Shared Function Kind(k_fel As String) As String
        Return If(k_fel, String.Empty).Trim().ToUpperInvariant()
    End Function

    ''' <summary>True for the four salary kinds of <c>Oper.Fel</c>.</summary>
    Public Shared Function IsSalaryKind(k_fel As String) As Boolean
        Dim k_kind As String = Kind(k_fel)
        Return k_kind = "ANG" OrElse k_kind = "VA" OrElse k_kind = "PC" OrElse k_kind = "PN"
    End Function

    ''' <summary>The value of <c>Tip</c> / <c>Fel</c> in the line tables for VA, PC or PN.</summary>
    Public Shared Function LineType(k_fel As String) As String
        Select Case Kind(k_fel)
            Case "VA" : Return "RETINERE"
            Case "PC" : Return "VIRAMENT"
            Case "PN" : Return "NUMERAR"
            Case Else : Throw New ArgumentException($"Fel de linie necunoscut: {k_fel}", NameOf(k_fel))
        End Select
    End Function

    ''' <summary>The kind (VA, PC or PN) of a line by its <c>Tip</c>: the reverse of <see cref="LineType"/>.</summary>
    Public Shared Function KindOfLine(k_type As String) As String
        Select Case Kind(k_type)
            Case "RETINERE" : Return "VA"
            Case "VIRAMENT" : Return "PC"
            Case "NUMERAR" : Return "PN"
            Case Else : Throw New ArgumentException($"Tip de linie necunoscut: {k_type}", NameOf(k_type))
        End Select
    End Function

    ''' <summary>What the target already holds of the migrated pay rolls (empty when the tables are not there). Server I/O: logs and rethrows.</summary>
    Public Shared Function Load(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As AvcPayrollKeys
        Try
            Dim k_result As New AvcPayrollKeys()
            For Each k_table In {"TZ_Salarii", "TZ_Salarii_Stat", "TZ_Salarii_Stat_Linii"}
                If Not AvcSql.TableExists(k_cn, k_cn.Database, k_table, k_transaction) Then Return k_result
            Next
            Using k_cmd As New MySqlCommand("SELECT `IdUnitateAccess`, `IdSalariiAccess`, `IdSalariiH` FROM `TZ_Salarii` " &
                                            "WHERE `IdUnitateAccess` IS NOT NULL AND `IdSalariiAccess` IS NOT NULL", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result.Headers((k_reader.GetInt32(0), k_reader.GetInt32(1))) = k_reader.GetInt32(2)
                    End While
                End Using
            End Using
            Dim k_sql As String =
                "SELECT h.`IdUnitateAccess`, h.`IdSalariiAccess`, 'ANG', s.`IdxAccess`, s.`IdSalarii` FROM `TZ_Salarii_Stat` s " &
                "JOIN `TZ_Salarii` h ON h.`IdSalariiH` = s.`IdSalariiH` " &
                "WHERE h.`IdUnitateAccess` IS NOT NULL AND h.`IdSalariiAccess` IS NOT NULL AND s.`IdxAccess` IS NOT NULL " &
                "UNION ALL " &
                "SELECT h.`IdUnitateAccess`, h.`IdSalariiAccess`, CASE l.`Fel` WHEN 'RETINERE' THEN 'VA' WHEN 'VIRAMENT' THEN 'PC' ELSE 'PN' END, " &
                "l.`IdxAccess`, l.`IdSalariiLinie` FROM `TZ_Salarii_Stat_Linii` l JOIN `TZ_Salarii_Stat` s ON s.`IdSalarii` = l.`IdSalarii` " &
                "JOIN `TZ_Salarii` h ON h.`IdSalariiH` = s.`IdSalariiH` " &
                "WHERE h.`IdUnitateAccess` IS NOT NULL AND h.`IdSalariiAccess` IS NOT NULL AND l.`IdxAccess` IS NOT NULL"
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result.Rows((k_reader.GetInt32(0), k_reader.GetInt32(1), Kind(k_reader.GetString(2)), CLng(k_reader.GetInt32(3)))) = k_reader.GetInt32(4)
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPayrollKeys.Load", ex)
            Throw
        End Try
    End Function

End Class
