Option Strict On

''' <summary>One foreign key as <c>db-keys</c> reports it: where it starts, which columns, where it points.</summary>
Public Class DbKeyEntry
    Public Property FromDb As String = String.Empty
    Public Property FromTable As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property Columns As New List(Of String)()
    Public Property RefDb As String = String.Empty
    Public Property RefTable As String = String.Empty
    Public Property RefColumns As New List(Of String)()
    Public Property OnUpdate As String
    Public Property OnDelete As String
End Class

Public Class DbKeysResult
    Public Property Db As String = String.Empty
    Public Property Keys As New List(Of DbKeyEntry)()
End Class

''' <summary>
''' Slice ME02-11: the foreign keys of each database, read from the server ONCE (verb <c>db-keys</c>) and kept in memory until the page's «Reîncarcă»
''' forgets that database. From them every table gets its own keys and the keys of other tables that point at it, without one more query on the
''' server's <c>information_schema</c> per table (the expensive part of opening a table).
''' </summary>
Public NotInheritable Class DbKeyCatalog

    Private ReadOnly _byDb As New Dictionary(Of String, List(Of DbKeyEntry))(StringComparer.OrdinalIgnoreCase)

    Public Function Has(k_db As String) As Boolean
        Return _byDb.ContainsKey(k_db)
    End Function

    Public Sub Store(k_result As DbKeysResult)
        _byDb(k_result.Db) = k_result.Keys
    End Sub

    Public Sub Remove(k_db As String)
        _byDb.Remove(k_db)
    End Sub

    ''' <summary>Puts the keys of the table and the keys that point at it into the answer of <c>db-table --no-keys</c>.</summary>
    Public Sub Fill(k_db As String, k_result As DbTableResult)
        Dim k_keys As List(Of DbKeyEntry) = Nothing
        If Not _byDb.TryGetValue(k_db, k_keys) Then Throw New ArgumentException("Cheile bazei nu au fost citite: " & k_db, NameOf(k_db))
        Dim k_table As String = k_result.Info.Name
        k_result.ForeignKeys = k_keys.
            Where(Function(k_k) String.Equals(k_k.FromDb, k_db, StringComparison.OrdinalIgnoreCase) AndAlso String.Equals(k_k.FromTable, k_table, StringComparison.OrdinalIgnoreCase)).
            OrderBy(Function(k_k) k_k.Name, StringComparer.Ordinal).
            Select(Function(k_k) New DbForeignKey With {.Name = k_k.Name, .Columns = k_k.Columns, .RefDb = k_k.RefDb, .RefTable = k_k.RefTable,
                                                         .RefColumns = k_k.RefColumns, .OnUpdate = k_k.OnUpdate, .OnDelete = k_k.OnDelete}).ToList()
        k_result.ReferencedBy = k_keys.
            Where(Function(k_k) String.Equals(k_k.RefDb, k_db, StringComparison.OrdinalIgnoreCase) AndAlso String.Equals(k_k.RefTable, k_table, StringComparison.OrdinalIgnoreCase)).
            OrderBy(Function(k_k) k_k.FromTable, StringComparer.Ordinal).ThenBy(Function(k_k) k_k.Name, StringComparer.Ordinal).
            Select(Function(k_k) New DbReference With {.Name = k_k.Name, .FromDb = k_k.FromDb, .Table = k_k.FromTable,
                                                        .Columns = k_k.Columns, .RefColumns = k_k.RefColumns}).ToList()
    End Sub

End Class
