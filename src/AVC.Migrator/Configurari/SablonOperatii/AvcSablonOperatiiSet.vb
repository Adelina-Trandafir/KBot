Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator

' Slice AV04-01: the rows and the reader of the operation templates, moved out of AvcSablonOperatiiStep.vb (file size).

''' <summary>One line of the Access <c>DefaNote</c>: the accounts as Access keeps them (resolved, with sector, source and classification inside) and the partner marks.</summary>
Friend NotInheritable Class AvcSablonLinieRow
    ''' <summary>Slice AV04-01: the Access key of the line (<c>DefaNote.ID</c>).</summary>
    Public Property IdAccess As Long
    Public Property Forma As String = String.Empty
    ''' <summary>The Access <c>IDClsf</c> of the line (0 = none); the target <c>Clasificatii.IdClsfAcc</c> holds the same number.</summary>
    Public Property Clsf As Long
    Public Property ContDebit As String = String.Empty
    Public Property PartDebit As String = String.Empty
    Public Property ContCredit As String = String.Empty
    Public Property PartCredit As String = String.Empty
    Public Property PA As Boolean
    Public Property Ordonantare As Boolean
    Public Property Chelt As Boolean
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One template of the Access <c>DefaNoteA</c> (the header) with its <c>DefaNote</c> lines.</summary>
Friend NotInheritable Class AvcSablonRow
    Public Property IdUnitate As Integer
    Public Property Ida As Long
    Public Property Explicatie As String = String.Empty
    ''' <summary>The Access type: A, C or M.</summary>
    Public Property TipAccess As String = String.Empty
    Public Property Jurnal As String = String.Empty
    Public Property Fel As String = String.Empty
    Public Property Compartiment As String = String.Empty
    ''' <summary>The overloaded Access column: the classification key (type C), a partner (type M) or a mark (type A).</summary>
    Public Property CodPartener As String = String.Empty
    Public Property FelOP As String = String.Empty
    Public ReadOnly Property Linii As New List(Of AvcSablonLinieRow)()
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>Everything read from the Access <c>DefaNoteA</c> / <c>DefaNote</c> of the ticked units.</summary>
Friend NotInheritable Class AvcSablonSet
    Public ReadOnly Property Rows As New List(Of AvcSablonRow)()
    Public ReadOnly Property UnitsWithoutTable As New List(Of Integer)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
End Class

''' <summary>Reads the <c>DefaNoteA</c> + <c>DefaNote</c> of every ticked unit's file.</summary>
Friend NotInheritable Class AvcSablonReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "DefaNoteA"
    Public Const AccessLines As String = "DefaNote"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcSablonSet
        Try
            Dim k_result As New AvcSablonSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_headerTable = AccessSchema.ResolveTableName(k_cn, AccessTable)
                    Dim k_lineTable = AccessSchema.ResolveTableName(k_cn, AccessLines)
                    If k_headerTable Is Nothing OrElse k_lineTable Is Nothing Then
                        k_result.UnitsWithoutTable.Add(k_unit.IdUnitate)
                        Continue For
                    End If
                    Dim k_byIda As New Dictionary(Of Long, AvcSablonRow)()
                    Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_headerTable)
                        For Each k_column In {"IDA", "Explicatie", "Tip", "Jurnal", "Fel", "Compartiment", "CodPartener", "FelOP"}
                            If Not k_reader.HasColumn(k_column) AndAlso Not k_result.MissingColumns.Contains(k_column) Then
                                k_result.MissingColumns.Add(k_column)
                            End If
                        Next
                        While k_reader.Read()
                            Dim k_ida As Long = AsLong(k_reader.ValueOrMissing("IDA"))
                            If k_ida = 0 OrElse k_byIda.ContainsKey(k_ida) Then Continue While
                            Dim k_row As New AvcSablonRow() With {
                                .IdUnitate = k_unit.IdUnitate, .Ida = k_ida,
                                .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                                .TipAccess = AvcSql.AsText(k_reader.ValueOrMissing("Tip")).ToUpperInvariant(),
                                .Jurnal = AvcSql.AsText(k_reader.ValueOrMissing("Jurnal")),
                                .Fel = AvcSql.AsText(k_reader.ValueOrMissing("Fel")).ToUpperInvariant(),
                                .Compartiment = AvcSql.AsText(k_reader.ValueOrMissing("Compartiment")),
                                .CodPartener = AvcSql.AsText(k_reader.ValueOrMissing("CodPartener")),
                                .FelOP = AvcSql.AsText(k_reader.ValueOrMissing("FelOP")),
                                .SourceRow = k_reader.Row()}
                            k_byIda(k_ida) = k_row
                            k_result.Rows.Add(k_row)
                        End While
                    End Using
                    Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_lineTable)
                        For Each k_column In {"ID", "IDA", "Forma", "Clsf", "ContDebit", "PartDebit", "ContCredit", "PartCredit", "Ordonantare", "PA", "Chelt"}
                            If Not k_reader.HasColumn(k_column) AndAlso Not k_result.MissingColumns.Contains(k_column) Then
                                k_result.MissingColumns.Add(k_column)
                            End If
                        Next
                        While k_reader.Read()
                            Dim k_header As AvcSablonRow = Nothing
                            If Not k_byIda.TryGetValue(AsLong(k_reader.ValueOrMissing("IDA")), k_header) Then Continue While
                            k_header.Linii.Add(New AvcSablonLinieRow() With {
                                .IdAccess = AsLong(k_reader.ValueOrMissing("ID")),
                                .Forma = AvcSql.AsText(k_reader.ValueOrMissing("Forma")),
                                .Clsf = AsLong(k_reader.ValueOrMissing("Clsf")),
                                .ContDebit = AvcSql.AsText(k_reader.ValueOrMissing("ContDebit")),
                                .PartDebit = AvcSql.AsText(k_reader.ValueOrMissing("PartDebit")),
                                .ContCredit = AvcSql.AsText(k_reader.ValueOrMissing("ContCredit")),
                                .PartCredit = AvcSql.AsText(k_reader.ValueOrMissing("PartCredit")),
                                .PA = AsFlag(k_reader.ValueOrMissing("PA")),
                                .Ordonantare = AsFlag(k_reader.ValueOrMissing("Ordonantare")),
                                .Chelt = AsFlag(k_reader.ValueOrMissing("Chelt")),
                                .SourceRow = k_reader.Row()})
                        End While
                    End Using
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSablonReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Function AsLong(k_value As Object) As Long
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return 0
        Try
            Return Convert.ToInt64(k_value, CultureInfo.InvariantCulture)
        Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is InvalidCastException OrElse TypeOf ex Is OverflowException
            GlobalErrorLog.Write("AvcSablonReader.AsLong", ex)
            Return 0
        End Try
    End Function

    ' Access Yes/No (-1 / 0), a real Boolean, or the words Da / Nu.
    Private Shared Function AsFlag(k_value As Object) As Boolean
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return False
        If TypeOf k_value Is Boolean Then Return DirectCast(k_value, Boolean)
        Dim k_text As String = AvcSql.AsText(k_value)
        If k_text.Length = 0 Then Return False
        If String.Equals(k_text, "da", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(k_text, "true", StringComparison.OrdinalIgnoreCase) Then Return True
        Dim k_number As Long
        If Long.TryParse(k_text, NumberStyles.Integer, CultureInfo.InvariantCulture, k_number) Then Return k_number <> 0
        Return False
    End Function

End Class
