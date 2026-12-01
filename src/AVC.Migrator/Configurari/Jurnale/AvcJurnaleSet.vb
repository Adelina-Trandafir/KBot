Imports KBot.Common
Imports KBot.Migrator

''' <summary>One journal of the Access <c>Jurnale</c> of one unit.</summary>
Friend NotInheritable Class AvcJurnalRow
    Public Property IdUnitate As Integer
    ''' <summary>The code as Access holds it (trimmed); the target writes it in capitals.</summary>
    Public Property Cod As String = String.Empty
    Public Property Denumire As String = String.Empty
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow

    Public ReadOnly Property CodTinta As String
        Get
            Return Cod.ToUpperInvariant()
        End Get
    End Property
End Class

''' <summary>Everything read from the Access <c>Jurnale</c> of the ticked units.</summary>
Friend NotInheritable Class AvcJurnaleSet
    Public ReadOnly Property Rows As New List(Of AvcJurnalRow)()
    Public ReadOnly Property UnitsWithoutTable As New List(Of Integer)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
End Class

''' <summary>Reads the <c>Jurnale</c> of every ticked unit's file.</summary>
Friend NotInheritable Class AvcJurnaleReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "Jurnale"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcJurnaleSet
        Try
            Dim k_result As New AvcJurnaleSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_table = AccessSchema.ResolveTableName(k_cn, AccessTable)
                    If k_table Is Nothing Then
                        k_result.UnitsWithoutTable.Add(k_unit.IdUnitate)
                        Continue For
                    End If
                    Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_table)
                        For Each k_column In {"CodJurnal", "DenumireJurnal"}
                            If Not k_reader.HasColumn(k_column) AndAlso Not k_result.MissingColumns.Contains(k_column) Then
                                k_result.MissingColumns.Add(k_column)
                            End If
                        Next
                        While k_reader.Read()
                            Dim k_cod As String = AvcSql.AsText(k_reader.ValueOrMissing("CodJurnal")).Trim()
                            If k_cod.Length = 0 Then Continue While
                            k_result.Rows.Add(New AvcJurnalRow() With {
                                .IdUnitate = k_unit.IdUnitate, .Cod = k_cod,
                                .Denumire = AvcSql.AsText(k_reader.ValueOrMissing("DenumireJurnal")).Trim(),
                                .SourceRow = k_reader.Row()})
                        End While
                    End Using
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcJurnaleReader.Read", ex)
            Throw
        End Try
    End Function

End Class
