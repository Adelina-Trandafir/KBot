Imports KBot.Common

' Slice ME01-46: what the step «Unitati si clasificatii» reads from the Access files of the ticked units: the unit's own <c>UNIT</c> row and its <c>Clasificatii</c>.

''' <summary>The <c>UNIT</c> row of one unit file (the little the target needs from it).</summary>
Friend NotInheritable Class AvcUnitRow
    Public Property IdUnitate As Integer
    ''' <summary><c>UNIT.Detalii</c>, trimmed; empty = the registry's <c>AlteDetalii</c>, then the name, stand in.</summary>
    Public Property Detalii As String = String.Empty
    ''' <summary><c>UNIT.CodProgram</c>, trimmed; empty = the rule of the source.</summary>
    Public Property CodProgram As String = String.Empty
    ''' <summary>Slice ME01-56: <c>UNIT.SursaCont</c> (treasury code of the unit, e.g. 24A), trimmed and upper case; empty = the file has none.</summary>
    Public Property SursaCont As String = String.Empty
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One row of the Access <c>Clasificatii</c> of one unit (the columns the target keeps; the budget columns are left out).</summary>
Friend NotInheritable Class AvcClasificatieRow
    Public Property IdUnitate As Integer
    ''' <summary>The Access <c>IDClsf</c>; the target keeps it in <c>IdClsfAcc</c>.</summary>
    Public Property IdClsfAcc As Long
    Public Property Capitol As String = String.Empty
    Public Property Subcapitol As String = String.Empty
    Public Property Articol As String = String.Empty
    Public Property Alineat As String = String.Empty
    Public Property Denumire As String = String.Empty
    ''' <summary>The Access <c>Sursa</c> as it is (the letter is decided by <see cref="ClasificatieDerived"/>).</summary>
    Public Property Sursa As String = String.Empty
    Public Property SourceRow As AvcSourceRow

    Public Function Derived() As ClasificatieDerived
        Return New ClasificatieDerived(Capitol, Subcapitol, Articol, Alineat, Sursa)
    End Function
End Class

''' <summary>Everything read for the step.</summary>
Friend NotInheritable Class AvcUnitatiSet
    Public ReadOnly Property Units As New List(Of AvcUnitRow)()
    Public ReadOnly Property Classifications As New List(Of AvcClasificatieRow)()
    ''' <summary>Units whose file has no <c>UNIT</c> table.</summary>
    Public ReadOnly Property UnitsWithoutUnitTable As New List(Of Integer)()
    ''' <summary>Units whose file has no <c>Clasificatii</c> table.</summary>
    Public ReadOnly Property UnitsWithoutClassifications As New List(Of Integer)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
End Class

''' <summary>Reads <c>UNIT</c> and <c>Clasificatii</c> of every ticked unit's file.</summary>
Friend NotInheritable Class AvcUnitatiReader

    Private Sub New()
    End Sub

    Public Const UnitTable As String = "UNIT"
    Public Const ClassificationTable As String = "Clasificatii"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcUnitatiSet
        Try
            Dim k_result As New AvcUnitatiSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    ReadUnitRow(k_context, k_cn, k_unit.IdUnitate, k_result)
                    ReadClassifications(k_context, k_cn, k_unit.IdUnitate, k_result)
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcUnitatiReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Sub ReadUnitRow(k_context As AvcContext, k_cn As System.Data.OleDb.OleDbConnection, k_idUnitate As Integer, k_result As AvcUnitatiSet)
        Dim k_table = AccessSchema.ResolveTableName(k_cn, UnitTable)
        If k_table Is Nothing Then
            k_result.UnitsWithoutUnitTable.Add(k_idUnitate)
            Return
        End If
        Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_idUnitate, k_table)
            If Not k_reader.Read() Then Return
            k_result.Units.Add(New AvcUnitRow() With {
                .IdUnitate = k_idUnitate,
                .Detalii = AvcSql.AsText(k_reader.ValueOrMissing("Detalii")).Trim(),
                .CodProgram = AvcSql.AsText(k_reader.ValueOrMissing("CodProgram")).Trim(),
                .SursaCont = AvcSql.AsText(k_reader.ValueOrMissing("SursaCont")).Trim().ToUpperInvariant(),
                .SourceRow = k_reader.Row()})
        End Using
    End Sub

    Private Shared Sub ReadClassifications(k_context As AvcContext, k_cn As System.Data.OleDb.OleDbConnection, k_idUnitate As Integer, k_result As AvcUnitatiSet)
        Dim k_table = AccessSchema.ResolveTableName(k_cn, ClassificationTable)
        If k_table Is Nothing Then
            k_result.UnitsWithoutClassifications.Add(k_idUnitate)
            Return
        End If
        Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_idUnitate, k_table)
            For Each k_column In {"IDClsf", "Capitol", "Subcapitol", "Articol", "Alineat", "Denumire"}
                If Not k_reader.HasColumn(k_column) AndAlso Not k_result.MissingColumns.Contains(k_column) Then k_result.MissingColumns.Add(k_column)
            Next
            While k_reader.Read()
                Dim k_id As Long = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDClsf"))
                If k_id = 0 Then Continue While
                k_result.Classifications.Add(New AvcClasificatieRow() With {
                    .IdUnitate = k_idUnitate, .IdClsfAcc = k_id,
                    .Capitol = AvcSql.AsText(k_reader.ValueOrMissing("Capitol")).Trim(),
                    .Subcapitol = AvcSql.AsText(k_reader.ValueOrMissing("Subcapitol")).Trim(),
                    .Articol = AvcSql.AsText(k_reader.ValueOrMissing("Articol")).Trim(),
                    .Alineat = AvcSql.AsText(k_reader.ValueOrMissing("Alineat")).Trim(),
                    .Denumire = AvcSql.AsText(k_reader.ValueOrMissing("Denumire")).Trim(),
                    .Sursa = AvcSql.AsText(k_reader.ValueOrMissing("Sursa")).Trim(),
                    .SourceRow = k_reader.Row()})
            End While
        End Using
    End Sub

End Class
