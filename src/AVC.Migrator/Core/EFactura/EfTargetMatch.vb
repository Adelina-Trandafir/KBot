Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice ME01-42. What the unit database already holds of the received invoices, matched to the Access store BEFORE anything is copied.
''' </summary>
''' <remarks>
''' <para>
''' A received message and a received invoice are recognised by <c>id_sol</c> (<c>IdSol</c>), never by the Access number alone: most units were moved by the old
''' KBot.Migrator, and K-BOT has made rows of its own since. An invoice that is already there is left as it is, with its lines, notes and messages; only its links
''' to the accounting operations (EFT_O) are written, under the id the invoice has in MariaDB.
''' </para>
''' <para>
''' Several invoices on one <c>id_sol</c> are told apart by number and supplier tax code, as the K-BOT import from Access does
''' (<c>routes/efactura/primite_access.py</c>). What stays ambiguous is refused with the rows named; nothing is guessed.
''' </para>
''' <para>
''' A NEW row keeps its Access number when it is free; when another row of the target has it, it gets the next free one, and the rows below follow it.
''' </para>
''' </remarks>
Friend NotInheritable Class EfTargetMatch

    Friend Const Messages As String = "EF_Mesaje"
    Friend Const Invoices As String = "EF_Primite"
    Friend Const Lines As String = "EF_PrimiteLinii"
    Friend Const Notes As String = "EF_PrimiteNote"
    Friend Const InvoiceMessages As String = "EF_PrimiteMesaje"
    Friend Const Links As String = "EF_PrimiteOperatii"

    ' target table, its key, the Access table and the Access key
    Private Shared ReadOnly KeyedTables As (Target As String, Key As String, Source As String, SourceKey As String)() = {
        (Messages, "IdMesaj", "EF", "IDEF"),
        (Invoices, "IdPrimita", "EFT", "IDEFT"),
        (Lines, "IdLinie", "EFS", "IDEFS"),
        (Notes, "IdNota", "EFT_C", "IDEFTC"),
        (InvoiceMessages, "IdMsg", "EFT_M", "IDMSG"),
        (Links, "IdOperatiePrimita", "EFT_O", "IDEFTO")}

    Private NotInheritable Class TableKeys
        Public ReadOnly Taken As New HashSet(Of Integer)()
        Public ReadOnly Map As New Dictionary(Of Integer, Integer)()
        Public Property Last As Integer
        Public Property Renumbered As Integer
    End Class

    Private NotInheritable Class InvoiceRow
        Public Property Id As Integer
        Public Property IdSol As String = String.Empty
        Public Property NrFact As String = String.Empty
        Public Property Cui As String = String.Empty
    End Class

    Private ReadOnly _keys As New Dictionary(Of String, TableKeys)(StringComparer.Ordinal)
    Private ReadOnly _messages As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>Access IDEFT -> IdPrimita of the invoice that is already in the target.</summary>
    Private ReadOnly _existing As New Dictionary(Of Integer, Integer)()
    ''' <summary>Access IDEFT -> why it cannot be told which target invoice it is.</summary>
    Private ReadOnly _ambiguous As New Dictionary(Of Integer, String)()
    ''' <summary>IdOperatiePrimita -> IdPrimita of the links that did not come from this import (IdOperatieAccess empty): they stay.</summary>
    Private ReadOnly _keptLinks As New Dictionary(Of Integer, Integer)()

    Private Sub New()
        For Each k_table In KeyedTables
            _keys(k_table.Target) = New TableKeys()
        Next
    End Sub

    ''' <summary>Nothing of the target and nothing of Access: used when the received invoices are not imported.</summary>
    Public Shared Function NoRows() As EfTargetMatch
        Return New EfTargetMatch()
    End Function

    ''' <summary>Reads the target and the Access store and matches them. Server and Access I/O: logs and rethrows.</summary>
    Public Shared Function Load(k_access As OleDbConnection, k_cn As MySqlConnection, k_tx As MySqlTransaction, k_unitCui As String) As EfTargetMatch
        Try
            Dim k_result As New EfTargetMatch()
            Dim k_target As New Dictionary(Of String, List(Of InvoiceRow))(StringComparer.OrdinalIgnoreCase)
            If k_cn IsNot Nothing Then k_result.ReadTarget(k_cn, k_tx, k_target)
            k_result.ReadAccessKeys(k_access)
            k_result.Match(ReadAccessInvoices(k_access, k_unitCui), k_target)
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("EfTargetMatch.Load", ex)
            Throw
        End Try
    End Function

    ' ---- what the importer asks ---------------------------------------------------------------------------------

    Public Function HasMessage(k_idSol As String) As Boolean
        Return _messages.Contains(k_idSol.Trim())
    End Function

    Public Function IsExisting(k_accessInvoice As Integer) As Boolean
        Return _existing.ContainsKey(k_accessInvoice)
    End Function

    ''' <summary>The refusal text of an invoice that matches no single target invoice; Nothing when there is none.</summary>
    Public Function AmbiguityOf(k_accessInvoice As Integer) As String
        Dim k_text As String = Nothing
        _ambiguous.TryGetValue(k_accessInvoice, k_text)
        Return k_text
    End Function

    ''' <summary>The id an Access invoice has in the target: the one found, or the one claimed for it as a new row.</summary>
    Public Function InvoiceId(k_accessInvoice As Integer) As Integer
        Dim k_id As Integer
        If _existing.TryGetValue(k_accessInvoice, k_id) Then Return k_id
        Return KeyOf(Invoices, k_accessInvoice)
    End Function

    ''' <summary>Gives a NEW row its key: the Access one when free, otherwise the next free number.</summary>
    Public Function Claim(k_table As String, k_accessKey As Integer) As Integer
        Dim k_set = _keys(k_table)
        Dim k_result As Integer
        If k_set.Map.TryGetValue(k_accessKey, k_result) Then Return k_result
        k_result = k_accessKey
        If Not k_set.Taken.Add(k_result) Then
            Do
                k_set.Last += 1
            Loop Until k_set.Taken.Add(k_set.Last)
            k_result = k_set.Last
            k_set.Renumbered += 1
        End If
        k_set.Map(k_accessKey) = k_result
        Return k_result
    End Function

    ''' <summary>The claimed key of an Access row (the Access number itself when nothing was claimed for it).</summary>
    Public Function KeyOf(k_table As String, k_accessKey As Integer) As Integer
        Dim k_result As Integer
        Return If(_keys(k_table).Map.TryGetValue(k_accessKey, k_result), k_result, k_accessKey)
    End Function

    ''' <summary>True: a link that stays in the target has this number ON THE SAME invoice, so writing the Access one could count the amount twice.</summary>
    Public Function LinkClashes(k_accessLink As Integer, k_targetInvoice As Integer) As Boolean
        Dim k_invoice As Integer
        Return _keptLinks.TryGetValue(k_accessLink, k_invoice) AndAlso k_invoice = k_targetInvoice
    End Function

    ''' <summary>
    ''' ME01-46 (02.12.2026): a link that clashes (same number, same invoice) is deleted from the target and replaced by the Access one, so its number is
    ''' free for the new row and it no longer counts as one that stays.
    ''' </summary>
    Public Sub ReleaseLink(k_link As Integer)
        _keptLinks.Remove(k_link)
        _keys(Links).Taken.Remove(k_link)
    End Sub

    ''' <summary>Table -> how many new rows got another number than in Access.</summary>
    Public Iterator Function Renumbered() As IEnumerable(Of (Table As String, Rows As Integer))
        For Each k_table In KeyedTables
            Dim k_rows As Integer = _keys(k_table.Target).Renumbered
            If k_rows > 0 Then Yield (k_table.Target, k_rows)
        Next
    End Function

    ' ---- reading ------------------------------------------------------------------------------------------------

    Private Sub ReadTarget(k_cn As MySqlConnection, k_tx As MySqlTransaction, k_invoices As Dictionary(Of String, List(Of InvoiceRow)))
        For Each k_table In KeyedTables
            If Not EfImporter.TableExists(k_cn, k_table.Target, k_tx) Then Continue For
            ' the links that came from Access are deleted and written again: only the others hold their number
            Dim k_isLinks As Boolean = String.Equals(k_table.Target, Links, StringComparison.Ordinal)
            Dim k_hasAccessColumn As Boolean = k_isLinks AndAlso EfImporter.ColumnExists(k_cn, Links, "IdOperatieAccess", k_tx)
            Dim k_sql As String = If(k_isLinks,
                "SELECT `IdOperatiePrimita`, `IdPrimita`, " & If(k_hasAccessColumn, "`IdOperatieAccess`", "NULL") & " FROM `EF_PrimiteOperatii`",
                "SELECT " & TargetServer.Quote(k_table.Key) & " FROM " & TargetServer.Quote(k_table.Target))
            Dim k_set = _keys(k_table.Target)
            Using k_cmd As New MySqlCommand(k_sql, k_cn, k_tx)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        Dim k_key As Integer = k_reader.GetInt32(0)
                        k_set.Last = Math.Max(k_set.Last, k_key)
                        If k_isLinks Then
                            If Not k_reader.IsDBNull(2) Then Continue While
                            _keptLinks(k_key) = k_reader.GetInt32(1)
                        End If
                        k_set.Taken.Add(k_key)
                    End While
                End Using
            End Using
        Next
        If EfImporter.TableExists(k_cn, Messages, k_tx) Then
            Using k_cmd As New MySqlCommand("SELECT `IdSol` FROM `EF_Mesaje`", k_cn, k_tx)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        _messages.Add(k_reader.GetString(0).Trim())
                    End While
                End Using
            End Using
        End If
        If Not EfImporter.TableExists(k_cn, Invoices, k_tx) Then Return
        Using k_cmd As New MySqlCommand("SELECT `IdPrimita`, `IdSol`, `NrFact`, `CuiNormalizat` FROM `EF_Primite` ORDER BY `IdPrimita`", k_cn, k_tx)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    Dim k_row As New InvoiceRow() With {
                        .Id = k_reader.GetInt32(0), .IdSol = k_reader.GetString(1).Trim(),
                        .NrFact = If(k_reader.IsDBNull(2), String.Empty, k_reader.GetString(2).Trim()),
                        .Cui = If(k_reader.IsDBNull(3), String.Empty, EfCui.Normalize(k_reader.GetString(3)))}
                    Dim k_list As List(Of InvoiceRow) = Nothing
                    If Not k_invoices.TryGetValue(k_row.IdSol, k_list) Then
                        k_list = New List(Of InvoiceRow)()
                        k_invoices(k_row.IdSol) = k_list
                    End If
                    k_list.Add(k_row)
                End While
            End Using
        End Using
    End Sub

    ' the largest Access number of every table: a number given to a new row must not be one a later Access row has
    Private Sub ReadAccessKeys(k_access As OleDbConnection)
        For Each k_table In KeyedTables
            Dim k_name As String = FindTable(k_access, k_table.Source, {k_table.SourceKey})
            If k_name Is Nothing Then Continue For   ' the copy of that table reports what is missing
            Dim k_set = _keys(k_table.Target)
            Using k_reader = AccessSchema.OpenKeyReader(k_access, k_name, {k_table.SourceKey})
                While k_reader.Read()
                    Dim k_key = EfImporter.ToInt(k_reader.ValueOrMissing(k_table.SourceKey))
                    If k_key.HasValue Then k_set.Last = Math.Max(k_set.Last, k_key.Value)
                End While
            End Using
        Next
    End Sub

    ' the Access invoices that travel: those whose message belongs to this unit (the filter of the copy itself)
    Private Shared Function ReadAccessInvoices(k_access As OleDbConnection, k_unitCui As String) As List(Of InvoiceRow)
        Dim k_result As New List(Of InvoiceRow)()
        Dim k_messagesTable As String = FindTable(k_access, "EF", {"id_sol", "cui_unit"})
        Dim k_invoicesTable As String = FindTable(k_access, "EFT", {"IDEFT", "id_sol", "NrFact", "CUI"})
        If k_messagesTable Is Nothing OrElse k_invoicesTable Is Nothing Then Return k_result
        Dim k_wanted As String = EfCui.Normalize(k_unitCui)
        Dim k_own As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using k_reader = AccessSchema.OpenKeyReader(k_access, k_messagesTable, {"id_sol", "cui_unit"})
            While k_reader.Read()
                If String.Equals(EfCui.Normalize(Text(k_reader.ValueOrMissing("cui_unit"))), k_wanted, StringComparison.Ordinal) Then
                    k_own.Add(Text(k_reader.ValueOrMissing("id_sol")))
                End If
            End While
        End Using
        Using k_reader = AccessSchema.OpenKeyReader(k_access, k_invoicesTable, {"IDEFT", "id_sol", "NrFact", "CUI"})
            While k_reader.Read()
                Dim k_id = EfImporter.ToInt(k_reader.ValueOrMissing("IDEFT"))
                Dim k_sol As String = Text(k_reader.ValueOrMissing("id_sol"))
                If Not k_id.HasValue OrElse Not k_own.Contains(k_sol) Then Continue While
                k_result.Add(New InvoiceRow() With {
                    .Id = k_id.Value, .IdSol = k_sol, .NrFact = Text(k_reader.ValueOrMissing("NrFact")),
                    .Cui = EfCui.Normalize(Text(k_reader.ValueOrMissing("CUI")))})
            End While
        End Using
        Return k_result
    End Function

    Private Shared Function FindTable(k_access As OleDbConnection, k_table As String, k_columns As String()) As String
        Dim k_name As String = AccessSchema.ResolveTableName(k_access, k_table)
        If k_name Is Nothing Then Return Nothing
        Dim k_present As New HashSet(Of String)(AccessSchema.Columns(k_access, k_name).Select(Function(k_c) k_c.Name), StringComparer.OrdinalIgnoreCase)
        Return If(k_columns.All(AddressOf k_present.Contains), k_name, Nothing)
    End Function

    Private Shared Function Text(k_value As Object) As String
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return String.Empty
        Return Convert.ToString(k_value, CultureInfo.InvariantCulture).Trim()
    End Function

    ' ---- matching -----------------------------------------------------------------------------------------------

    Private Shared Function SameInvoice(k_a As InvoiceRow, k_b As InvoiceRow) As Boolean
        Return String.Equals(k_a.NrFact, k_b.NrFact, StringComparison.OrdinalIgnoreCase) AndAlso
               (k_a.Cui.Length = 0 OrElse k_b.Cui.Length = 0 OrElse String.Equals(k_a.Cui, k_b.Cui, StringComparison.Ordinal))
    End Function

    Private Sub Match(k_access As List(Of InvoiceRow), k_target As Dictionary(Of String, List(Of InvoiceRow)))
        For Each k_group In k_access.GroupBy(Function(k_i) k_i.IdSol, StringComparer.OrdinalIgnoreCase)
            Dim k_candidates As List(Of InvoiceRow) = Nothing
            If Not k_target.TryGetValue(k_group.Key, k_candidates) Then Continue For   ' not in the target: new
            Dim k_rows = k_group.ToList()
            Dim k_claimed As New HashSet(Of Integer)()
            ' 1. same number and supplier AND the same id: the copy an earlier migration made
            For Each k_row In k_rows
                If k_candidates.Any(Function(k_c) k_c.Id = k_row.Id AndAlso SameInvoice(k_row, k_c)) Then
                    _existing(k_row.Id) = k_row.Id
                    k_claimed.Add(k_row.Id)
                End If
            Next
            ' 2. same number and supplier: exactly one free target invoice
            For Each k_row In k_rows.Where(Function(k_r) Not _existing.ContainsKey(k_r.Id))
                Dim k_same = k_candidates.Where(Function(k_c) SameInvoice(k_row, k_c)).ToList()
                If k_same.Count = 0 Then Continue For
                Dim k_free = k_same.Where(Function(k_c) Not k_claimed.Contains(k_c.Id)).ToList()
                If k_free.Count = 1 Then
                    _existing(k_row.Id) = k_free(0).Id
                    k_claimed.Add(k_free(0).Id)
                Else
                    _ambiguous(k_row.Id) = Refusal(k_row, k_candidates)
                End If
            Next
            ' 3. no invoice with its number: one invoice on each side is the same by id_sol; with no free one it is new
            For Each k_row In k_rows.Where(Function(k_r) Not _existing.ContainsKey(k_r.Id) AndAlso Not _ambiguous.ContainsKey(k_r.Id))
                If k_rows.Count = 1 AndAlso k_candidates.Count = 1 Then
                    _existing(k_row.Id) = k_candidates(0).Id
                    k_claimed.Add(k_candidates(0).Id)
                ElseIf k_candidates.Any(Function(k_c) Not k_claimed.Contains(k_c.Id)) Then
                    _ambiguous(k_row.Id) = Refusal(k_row, k_candidates)
                End If
            Next
        Next
    End Sub

    Private Shared Function Refusal(k_row As InvoiceRow, k_candidates As List(Of InvoiceRow)) As String
        Return $"IDEFT {k_row.Id.ToString(CultureInfo.InvariantCulture)}, id_sol {k_row.IdSol}, factura «{k_row.NrFact}»: nu se poate spune care factură din MariaDB este. " &
               "Pe acest id_sol sunt: " & String.Join("; ", k_candidates.Select(Function(k_c) $"IdPrimita {k_c.Id.ToString(CultureInfo.InvariantCulture)} «{k_c.NrFact}»")) & "."
    End Function

End Class
