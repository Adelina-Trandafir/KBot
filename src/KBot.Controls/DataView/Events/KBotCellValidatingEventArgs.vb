Option Strict On

''' <summary>
''' Ridicat ÎNAINTE de a scrie în rând valoarea propusă de editor. Handler-ul poate:
''' <list type="bullet">
''' <item>să o RESPINGĂ (<c>Cancel = True</c>) — editorul rămâne deschis și focalizat;</item>
''' <item>să o CORECTEZE, rescriind <see cref="ProposedValue"/> (normalizare, conversie de tip,
''' trim) — valoarea scrisă în rând e cea de după handler.</item>
''' </list>
''' </summary>
Public NotInheritable Class KBotCellValidatingEventArgs
    Inherits EventArgs

    ''' <summary>Cheia coloanei editate.</summary>
    Public ReadOnly Property ColumnKey As String

    ''' <summary>Indexul rândului editat.</summary>
    Public ReadOnly Property RowIndex As Integer

    ''' <summary>Valoarea propusă de editor. Poate fi rescrisă de handler (coerciție).</summary>
    Public Property ProposedValue As Object

    ''' <summary>True => commit-ul se abandonează, editorul rămâne deschis.</summary>
    Public Property Cancel As Boolean

    ''' <summary>Motivul respingerii, afișat atunci când valoarea provine din clipboard.</summary>
    Public Property ErrorMessage As String

    ''' <summary>True la validarea în cadrul unei lipiri de rânduri.</summary>
    Public ReadOnly Property IsRowPaste As Boolean

    Public Sub New(p_columnKey As String, p_rowIndex As Integer, p_proposedValue As Object)
        Me.New(p_columnKey, p_rowIndex, p_proposedValue, False)
    End Sub

    Friend Sub New(p_columnKey As String, p_rowIndex As Integer, p_proposedValue As Object, p_isRowPaste As Boolean)
        ColumnKey = p_columnKey
        RowIndex = p_rowIndex
        ProposedValue = p_proposedValue
        IsRowPaste = p_isRowPaste
    End Sub

End Class
