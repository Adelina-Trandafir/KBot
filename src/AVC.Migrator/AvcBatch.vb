Imports System.Globalization
Imports System.Text
Imports KBot.Common
Imports KBot.Migrator
Imports MySqlConnector

''' <summary>
''' The key of a row of the target: one that exists (a number), or one that an earlier statement of the same <see cref="AvcBatch"/> creates and keeps in a
''' session variable of the server. Either goes in the values of <see cref="AvcBatch.Insert"/> where a key is wanted.
''' </summary>
Friend NotInheritable Class AvcRef

    Private Sub New(k_literal As Long, k_variable As String)
        Literal = k_literal
        Variable = k_variable
    End Sub

    ''' <summary>The key of a row that is already there.</summary>
    Public Shared Function Existing(k_id As Long) As AvcRef
        Return New AvcRef(k_id, String.Empty)
    End Function

    ''' <summary>The key a statement of the batch will create, kept in the session variable <paramref name="k_variable"/>.</summary>
    Friend Shared Function Pending(k_variable As String) As AvcRef
        Return New AvcRef(0, k_variable)
    End Function

    Public ReadOnly Property Literal As Long
    Public ReadOnly Property Variable As String

    Public ReadOnly Property IsVariable As Boolean
        Get
            Return Variable.Length > 0
        End Get
    End Property

    ''' <summary>A text that tells one row from another, for the dictionaries that remember which rows exist.</summary>
    Public ReadOnly Property Token As String
        Get
            Return If(IsVariable, "@" & Variable, Literal.ToString(CultureInfo.InvariantCulture))
        End Get
    End Property

End Class

''' <summary>
''' Slice AV19-04: INSERT statements sent in groups. Each one is one trip to the server (about 30 ms from the operator's PC), and a migration of
''' operations sends thousands: grouped, it is a few dozen trips. The statements are the same, in the same order, inside the run's
''' transaction, so the keys the server gives are the same; only the waiting between them is gone.
''' </summary>
''' <remarks>
''' <para>
''' A parent row's key is kept in a session variable (<c>SET @avcN := LAST_INSERT_ID()</c>) and the children name that variable, so no key is read back
''' or guessed. Variables live as long as the connection: a child may come in a later group than its parent.
''' </para>
''' <para>
''' Every statement is written to the journal before the group goes out. If the server refuses the group, the message names the first and the last
''' row of it and carries the server's own words; the run is rolled back as always.
''' </para>
''' </remarks>
Friend NotInheritable Class AvcBatch

    Private Const StatementsPerTrip As Integer = 200

    Private ReadOnly _cn As MySqlConnection
    Private ReadOnly _transaction As MySqlTransaction
    Private ReadOnly _dump As SqlDumpWriter
    Private ReadOnly _sql As New StringBuilder()
    Private ReadOnly _parameters As New List(Of KeyValuePair(Of String, Object))()
    Private ReadOnly _journal As New List(Of (Table As String, Text As String))()
    Private _statements As Integer
    Private _serial As Integer
    Private _firstLabel As String = String.Empty
    Private _lastLabel As String = String.Empty

    Public Sub New(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter)
        _cn = k_cn
        _transaction = k_transaction
        _dump = k_dump
    End Sub

    ''' <summary>
    ''' Adds an INSERT; a value may be an <see cref="AvcRef"/>. With <paramref name="k_keepId"/> the new row's key is kept for its children and
    ''' returned. <paramref name="k_label"/> says which row it is, for the message of a refused group.
    ''' </summary>
    Public Function Insert(k_table As String, k_label As String, k_values As Dictionary(Of String, Object), Optional k_keepId As Boolean = False) As AvcRef
        _serial += 1
        Dim k_columns As List(Of String) = k_values.Keys.ToList()
        Dim k_expressions As New List(Of String)()
        Dim k_known As New Dictionary(Of String, Object)(StringComparer.Ordinal)
        For k_index As Integer = 0 To k_columns.Count - 1
            Dim k_value As Object = k_values(k_columns(k_index))
            Dim k_ref As AvcRef = TryCast(k_value, AvcRef)
            If k_ref IsNot Nothing AndAlso k_ref.IsVariable Then
                k_expressions.Add("@" & k_ref.Variable)
                Continue For
            End If
            If k_ref IsNot Nothing Then k_value = k_ref.Literal
            Dim k_name As String = $"b{_serial.ToString(CultureInfo.InvariantCulture)}_{k_index.ToString(CultureInfo.InvariantCulture)}"
            k_expressions.Add("@" & k_name)
            _parameters.Add(New KeyValuePair(Of String, Object)(k_name, If(k_value, DBNull.Value)))
            k_known(k_name) = k_value
        Next
        Dim k_sql As String = $"INSERT INTO {AvcSql.Quote(k_table)} ({String.Join(", ", k_columns.Select(AddressOf AvcSql.Quote))}) VALUES ({String.Join(", ", k_expressions)})"
        Add(k_table, k_sql, AvcSql.RenderStatement(k_sql, k_known), k_label)
        Dim k_result As AvcRef = Nothing
        If k_keepId Then
            Dim k_variable As String = "avc" & _serial.ToString(CultureInfo.InvariantCulture)
            Dim k_set As String = $"SET @{k_variable} := LAST_INSERT_ID()"
            Add(k_table, k_set, k_set, k_label)
            k_result = AvcRef.Pending(k_variable)
        End If
        If _statements >= StatementsPerTrip Then Flush()
        Return k_result
    End Function

    Private Sub Add(k_table As String, k_sql As String, k_journalText As String, k_label As String)
        _sql.Append(k_sql).AppendLine(";")
        _journal.Add((k_table, k_journalText))
        If _statements = 0 Then _firstLabel = k_label
        _lastLabel = k_label
        _statements += 1
    End Sub

    ''' <summary>Sends what is waiting. Call it before anything reads what the batch wrote, and at the end of the step. Server I/O: logs and rethrows.</summary>
    Public Sub Flush()
        If _statements = 0 Then Return
        Try
            For Each k_item In _journal
                _dump.WriteStatement(k_item.Table, k_item.Text)
            Next
            Using k_cmd As New MySqlCommand(_sql.ToString(), _cn, _transaction)
                For Each k_parameter In _parameters
                    k_cmd.Parameters.AddWithValue("@" & k_parameter.Key, k_parameter.Value)
                Next
                k_cmd.ExecuteNonQuery()
            End Using
            _dump.FlushAll()
        Catch ex As MySqlException
            GlobalErrorLog.Write("AvcBatch.Flush", ex)
            Throw New InvalidOperationException(
                $"Serverul a refuzat un grup de {_statements} instrucțiuni, între «{_firstLabel}» și «{_lastLabel}»: {ex.Message}", ex)
        Finally
            _sql.Clear()
            _parameters.Clear()
            _journal.Clear()
            _statements = 0
        End Try
    End Sub

End Class
