Imports System.Data.OleDb
Imports KBot.Common
Imports KBot.Migrator

''' <summary>
''' Slice ME01-40: the reader every step uses on an Access table. It copies each row as it is read, so «Tabele citite» shows exactly what was
''' read and «Randuri cu probleme» the rows behind a finding, without a second reading of the file.
''' </summary>
Friend NotInheritable Class AvcAccessReader
    Implements IDisposable

    ''' <summary>Shown in the cell of a value the provider could not hand over; the details are in the error log.</summary>
    Private Const Unreadable As String = "(valoare necitibilă)"

    Private ReadOnly _reader As AccessTableReader
    Private ReadOnly _table As AvcSourceTable
    ''' <summary>Where the rows go for «Tabele citite»; Nothing when an earlier reader already kept the whole table.</summary>
    Private ReadOnly _kept As AvcReadTable
    Private _row As AvcSourceRow
    Private _logged As Boolean

    Private Sub New(k_log As AvcReadLog, k_reader As AccessTableReader, k_idUnitate As Integer, k_tableName As String, k_allColumns As Boolean)
        _reader = k_reader
        _table = New AvcSourceTable(k_idUnitate, k_tableName, k_reader.ColumnNames)
        _kept = k_log.Start(_table, k_allColumns)
    End Sub

    ''' <summary>
    ''' A reader over every column of one table. <paramref name="k_idUnitate"/> is 0 for a file that belongs to no unit.
    ''' Access I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Open(k_log As AvcReadLog, k_cn As OleDbConnection, k_idUnitate As Integer, k_tableName As String) As AvcAccessReader
        Return Wrap(k_log, AccessSchema.OpenReader(k_cn, k_tableName), k_idUnitate, k_tableName, True)
    End Function

    ''' <summary>A reader over the named columns only. Access I/O: logs and rethrows.</summary>
    Public Shared Function OpenColumns(k_log As AvcReadLog, k_cn As OleDbConnection, k_idUnitate As Integer, k_tableName As String,
                                       k_columns As IEnumerable(Of String)) As AvcAccessReader
        Return Wrap(k_log, AccessSchema.OpenKeyReader(k_cn, k_tableName, k_columns), k_idUnitate, k_tableName, False)
    End Function

    Private Shared Function Wrap(k_log As AvcReadLog, k_reader As AccessTableReader, k_idUnitate As Integer, k_tableName As String,
                                 k_allColumns As Boolean) As AvcAccessReader
        Try
            Return New AvcAccessReader(k_log, k_reader, k_idUnitate, k_tableName, k_allColumns)
        Catch ex As Exception
            k_reader.Dispose()
            GlobalErrorLog.Write("AvcAccessReader.Open", ex)
            Throw
        End Try
    End Function

    ''' <summary>Advances to the next row and keeps it. False at the end. Access I/O: logs and rethrows.</summary>
    Public Function Read() As Boolean
        Try
            _row = Nothing
            If Not _reader.Read() Then
                If _kept IsNot Nothing Then _kept.Complete = True
                Return False
            End If
            If _kept IsNot Nothing Then _kept.Rows.Add(Row())
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("AvcAccessReader.Read", ex)
            Throw
        End Try
    End Function

    Public Function HasColumn(k_name As String) As Boolean
        Return _reader.HasColumn(k_name)
    End Function

    ''' <summary>The value of one column, or Nothing when the table does not have the column (Access NULL is <see cref="DBNull.Value"/>).</summary>
    Public Function ValueOrMissing(k_name As String) As Object
        Return _reader.ValueOrMissing(k_name)
    End Function

    ''' <summary>
    ''' The current row with every column the reader asked for. A value of a column the step does not use must not stop the reading: it is
    ''' shown as unreadable and logged once per table. Call it only while <see cref="Read"/> has returned True.
    ''' </summary>
    Public Function Row() As AvcSourceRow
        If _row IsNot Nothing Then Return _row
        Dim k_values(_table.Columns.Count - 1) As Object
        For k_index = 0 To _table.Columns.Count - 1
            Try
                k_values(k_index) = _reader.Value(_table.Columns(k_index))
            Catch ex As Exception
                If Not _logged Then
                    _logged = True
                    GlobalErrorLog.Write($"AvcAccessReader.Row.{_table.Name}.{_table.Columns(k_index)}", ex)
                End If
                k_values(k_index) = Unreadable
            End Try
        Next
        _row = New AvcSourceRow(_table, k_values)
        Return _row
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        _reader.Dispose()
    End Sub

End Class
