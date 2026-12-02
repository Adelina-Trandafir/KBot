
' Slice ME01-40: the Access rows behind the errors and warnings. The reader (AvcAccessReader) copies every row it reads; a step
' attaches those rows to the finding at the very place where it refuses (or questions) them. The window «Randuri cu probleme» shows them.

''' <summary>The columns of one Access table of one unit file, shared by the rows read from it.</summary>
Friend NotInheritable Class AvcSourceTable

    Public Sub New(k_idUnitate As Integer, k_name As String, k_columns As IReadOnlyList(Of String))
        IdUnitate = k_idUnitate
        Name = k_name
        Columns = k_columns
    End Sub

    Public ReadOnly Property IdUnitate As Integer
    ''' <summary>The table name as the reader asked for it.</summary>
    Public ReadOnly Property Name As String
    ''' <summary>Every column of the table, in the order and spelling of the file.</summary>
    Public ReadOnly Property Columns As IReadOnlyList(Of String)

End Class

''' <summary>One Access row exactly as read: the value of every column of its table (Access NULL is <see cref="DBNull.Value"/>).</summary>
Friend NotInheritable Class AvcSourceRow

    Private ReadOnly _table As AvcSourceTable
    Private ReadOnly _values As Object()
    Private _original As AvcSourceRow

    Public Sub New(k_table As AvcSourceTable, k_values As Object())
        _table = k_table
        _values = k_values
    End Sub

    Public Sub New()
    End Sub

    Friend Sub RestoreReference(p_row As AvcSourceRow)
        _original = p_row
    End Sub

    Friend ReadOnly Property Original As AvcSourceRow
        Get
            Return If(_original, Me)
        End Get
    End Property

    Public ReadOnly Property Table As AvcSourceTable
        Get
            Return Original._table
        End Get
    End Property

    ''' <summary>The value of the column at <paramref name="k_index"/> of <see cref="AvcSourceTable.Columns"/>.</summary>
    Public Function ValueAt(k_index As Integer) As Object
        Return Original._values(k_index)
    End Function

End Class

''' <summary>
''' What the window «Randuri cu probleme» knows about a finding beyond its text: the step that raised it and the Access rows it is about.
''' Keyed by the finding object itself; it lives as long as the <see cref="AvcContext"/> (a new reading starts a new one).
''' </summary>
Friend NotInheritable Class AvcFindingRows

    Private ReadOnly _steps As New Dictionary(Of Finding, String)()
    Private ReadOnly _rows As New Dictionary(Of Finding, List(Of AvcSourceRow))()

    Public Sub SetStep(k_finding As Finding, k_stepTitle As String)
        _steps(k_finding) = k_stepTitle
    End Sub

    ''' <summary>The title of the step that raised the finding; empty when no step did.</summary>
    Public Function StepOf(k_finding As Finding) As String
        Dim k_title As String = Nothing
        Return If(_steps.TryGetValue(k_finding, k_title), k_title, String.Empty)
    End Function

    ''' <summary>
    ''' Attaches Access rows to a finding and returns the same finding, for one-line use. A row given twice is kept once; Nothing is skipped
    ''' (an object that did not come from a row, such as a partner Access does not have).
    ''' </summary>
    Public Function Link(k_finding As Finding, k_sources As IEnumerable(Of AvcSourceRow)) As Finding
        Dim k_list As List(Of AvcSourceRow) = Nothing
        If Not _rows.TryGetValue(k_finding, k_list) Then
            k_list = New List(Of AvcSourceRow)()
            _rows(k_finding) = k_list
        End If
        Dim k_seen As New HashSet(Of AvcSourceRow)(k_list)
        For Each k_source In k_sources
            Dim original = k_source?.Original
            If original IsNot Nothing AndAlso k_seen.Add(original) Then k_list.Add(original)
        Next
        Return k_finding
    End Function

    ''' <summary>The rows of the finding, in the order they were attached; empty when it has none.</summary>
    Public Function RowsOf(k_finding As Finding) As IReadOnlyList(Of AvcSourceRow)
        Dim k_list As List(Of AvcSourceRow) = Nothing
        If _rows.TryGetValue(k_finding, k_list) Then Return k_list
        Return Array.Empty(Of AvcSourceRow)()
    End Function

End Class
