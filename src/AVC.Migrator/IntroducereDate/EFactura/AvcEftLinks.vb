Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator

' Slice ME01-44: no link between an accounting operation and its received e-invoice is lost. The links are the Access table EFT_O (one row per
' invoice and operation, with its amount and classification); the importer brings them into EF_PrimiteOperatii, but it silently leaves aside a
' row whose invoice does not come, keeps unattached a row without a unit or without its operation, and writes 0 for an empty amount. Access
' also keeps one invoice number on the operation itself (Oper.IDEFT): it is not copied as a column, so it must be among the links that come.

''' <summary>One row of the Access table <c>EFT_O</c>, as far as the checks need it.</summary>
Friend NotInheritable Class AvcEftLinkRow
    Public Property IdEfto As String = String.Empty
    Public Property IdEft As Integer?
    Public Property IdOperatie As Integer?
    Public Property IdUnitate As Integer?
    Public Property Sursa As String = String.Empty
    Public Property Suma As String = String.Empty
    Public Property SourceRow As AvcSourceRow
End Class

Friend NotInheritable Class AvcEftLinks

    Private Sub New()
    End Sub

    Private Const Area As String = "EF_PrimiteOperatii"

    ''' <summary>The links of the received e-invoice store; none when it has no <c>EFT_O</c> (the importer reports that). Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_log As AvcReadLog, k_cn As OleDbConnection) As List(Of AvcEftLinkRow)
        Try
            Dim k_result As New List(Of AvcEftLinkRow)()
            Dim k_table As String = AccessSchema.ResolveTableName(k_cn, "EFT_O")
            If k_table Is Nothing Then Return k_result
            Using k_reader = AvcAccessReader.Open(k_log, k_cn, 0, k_table)
                While k_reader.Read()
                    k_result.Add(New AvcEftLinkRow() With {
                        .IdEfto = AvcSql.AsText(k_reader.ValueOrMissing("IDEFTO")), .IdEft = Number(k_reader.ValueOrMissing("IDEFT")),
                        .IdOperatie = Number(k_reader.ValueOrMissing("IdOperatie")), .IdUnitate = Number(k_reader.ValueOrMissing("IdUnitate")),
                        .Sursa = AvcSql.AsText(k_reader.ValueOrMissing("Sursa")), .Suma = AvcSql.AsText(k_reader.ValueOrMissing("Suma")),
                        .SourceRow = k_reader.Row()})
                End While
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEftLinks.Read", ex)
            Throw
        End Try
    End Function

    ' A number other than 0; Nothing for an empty cell, 0 or anything else.
    Private Shared Function Number(k_value As Object) As Integer?
        Dim k_parsed As Integer
        If Integer.TryParse(AvcSql.AsText(k_value), NumberStyles.Integer, CultureInfo.InvariantCulture, k_parsed) AndAlso k_parsed <> 0 Then Return k_parsed
        Return Nothing
    End Function

    ''' <summary>
    ''' The BLOCKING findings: every link of an operation of a ticked unit must be among the ones the import writes (<paramref name="k_written"/>),
    ''' name an operation and carry an amount; every <c>Oper.IDEFT</c> must be among them too. A written link whose operation is not in Access
    ''' <c>Oper</c> is only a WARNING (operator): it arrives with its invoice, amount and Access operation number, without an accounting operation.
    ''' </summary>
    ''' <param name="k_unitBySursa">The ticked units by source, as the importer uses them for a link without a unit.</param>
    Public Shared Function Check(k_context As AvcContext, k_rows As IEnumerable(Of AvcEftLinkRow), k_written As IEnumerable(Of EfOperationLink),
                                 k_set As AvcOperatiiSet, k_unitBySursa As IDictionary(Of String, List(Of Integer))) As List(Of Finding)
        Try
            Dim k_refused As New AvcRefusals()
            Dim k_noOperation As New List(Of String)()
            Dim k_noOperationSources As New List(Of AvcSourceRow)()
            Dim k_ticked As New HashSet(Of Integer)(k_context.Units.Where(Function(k_u) k_u.HasUnitFile).Select(Function(k_u) k_u.IdUnitate))
            Dim k_operations As New HashSet(Of (IdUnitate As Integer, Id As Integer))(k_set.Operatii.Select(Function(k_o) (k_o.IdUnitate, k_o.IdOperatie)))
            Dim k_numbers As New HashSet(Of Integer)(k_set.Operatii.Select(Function(k_o) k_o.IdOperatie))
            Dim k_coming As New HashSet(Of (IdUnitate As Integer, Operatie As Integer, IdEft As Integer))(
                k_written.Where(Function(k_l) k_l.IdUnitate.HasValue).Select(Function(k_l) (k_l.IdUnitate.Value, k_l.IdOperatieAccess, k_l.IdEft)))

            For Each k_row In k_rows
                Dim k_unit As Integer? = k_row.IdUnitate
                If Not k_unit.HasValue AndAlso k_row.Sursa.Length > 0 Then
                    Dim k_units As List(Of Integer) = Nothing
                    If k_unitBySursa.TryGetValue(k_row.Sursa, k_units) AndAlso k_units.Count = 1 Then k_unit = k_units(0)
                End If
                Dim k_what As String = $"IDEFTO {k_row.IdEfto}: factura IDEFT {Text(k_row.IdEft)}, operația {Text(k_row.IdOperatie)}, Sursa «{k_row.Sursa}», suma {k_row.Suma}"
                If Not k_unit.HasValue Then
                    If k_row.IdOperatie.HasValue AndAlso k_numbers.Contains(k_row.IdOperatie.Value) Then
                        k_refused.Add("Legături factură – operație fără unitate: nu se știe cărei operații îi aparțin", k_what, k_row.SourceRow)
                    End If
                    Continue For
                End If
                If Not k_ticked.Contains(k_unit.Value) Then Continue For
                k_what &= $" (unitatea {k_context.UnitLabel(k_unit.Value)})"
                If Not k_row.IdOperatie.HasValue Then
                    k_refused.Add("Legături factură – operație fără număr de operație", k_what, k_row.SourceRow)
                ElseIf Not k_row.IdEft.HasValue OrElse Not k_coming.Contains((k_unit.Value, k_row.IdOperatie.Value, k_row.IdEft.Value)) Then
                    k_refused.Add("Legături factură – operație care s-ar pierde: factura lor nu se aduce", k_what, k_row.SourceRow)
                ElseIf Not k_operations.Contains((k_unit.Value, k_row.IdOperatie.Value)) Then
                    k_noOperation.Add(k_what)
                    If k_row.SourceRow IsNot Nothing Then k_noOperationSources.Add(k_row.SourceRow)
                End If
                If k_row.Suma.Length = 0 Then k_refused.Add("Legături factură – operație fără sumă (ar deveni 0)", k_what, k_row.SourceRow)
            Next

            For Each k_op In k_set.Operatii.Where(Function(k_o) k_o.IdEft.HasValue)
                If k_coming.Contains((k_op.IdUnitate, k_op.IdOperatie, k_op.IdEft.Value)) Then Continue For
                k_refused.Add("Operații cu e-factură în «Oper.IDEFT» a căror legătură nu vine prin «EFT_O»",
                              $"operația {k_op.IdOperatie.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_op.IdUnitate)}), IDEFT {Text(k_op.IdEft)}: {k_op.Explicatie}",
                              k_op.SourceRow)
            Next

            Dim k_findings As New List(Of Finding)()
            k_refused.AddFindings(k_findings, k_context, Area)
            If k_noOperation.Count > 0 Then
                Dim k_detail As String = String.Join(vbLf, k_noOperation.Take(200)) &
                    If(k_noOperation.Count > 200, vbLf & $"… și încă {(k_noOperation.Count - 200).ToString(CultureInfo.InvariantCulture)}.", String.Empty)
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Area, String.Empty,
                    $"{k_noOperation.Count} legături factură – operație către operații care nu există în «Oper»: se aduc fără operație contabilă, cu numărul operației din Access.",
                    k_noOperation.Count).WithDetail(k_detail), k_noOperationSources))
            End If
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEftLinks.Check", ex)
            Throw
        End Try
    End Function

    Private Shared Function Text(k_number As Integer?) As String
        Return If(k_number.HasValue, k_number.Value.ToString(CultureInfo.InvariantCulture), "(gol)")
    End Function

End Class
