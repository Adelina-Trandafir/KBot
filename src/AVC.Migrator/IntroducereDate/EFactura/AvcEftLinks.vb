Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common

' Slice ME01-44: no link between an accounting operation and its received e-invoice is lost. The links are the Access table EFT_O (one row per
' invoice and operation, with its amount and classification); the importer brings them into EF_PrimiteOperatii, but it silently leaves aside a
' row whose invoice does not come, keeps unattached a row without a unit or without its operation, and writes 0 for an empty amount.
' Slice AV22-01: EF_PrimiteOperatii.IdOperatie is a foreign key to TZ_Oper, so a link without its operation is refused (blocking, named), no longer a warning.
' The link between an invoice and an operation is EFT_O and nothing else (operator, 02.12.2026): the invoice number Access also keeps on the
' operation itself (Oper.IDEFT) is neither read nor checked.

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
    ''' name an operation that is in Access <c>Oper</c> and carry an amount. Since AV22-01 (operator, 03.12.2026) a link without its operation is BLOCKING too, not a warning:
    ''' <c>EF_PrimiteOperatii.IdOperatie</c> is a foreign key to <c>TZ_Oper</c>. A link the import writes without a unit is refused as well.
    ''' </summary>
    ''' <param name="k_unitBySursa">The ticked units by source, as the importer uses them for a link without a unit.</param>
    ''' <param name="k_excluded">Slice ME01-61: the <c>IDEFTO</c> of the links the operator left out; they are not checked.</param>
    Public Shared Function Check(k_context As AvcContext, k_rows As IEnumerable(Of AvcEftLinkRow), k_written As IEnumerable(Of EfOperationLink),
                                 k_set As AvcOperatiiSet, k_unitBySursa As IDictionary(Of String, List(Of Integer)),
                                 k_excluded As ICollection(Of String)) As List(Of Finding)
        Try
            Dim k_refused As New AvcRefusals()
            Dim k_refusedRows As New HashSet(Of String)(StringComparer.Ordinal)
            Dim k_ticked As New HashSet(Of Integer)(k_context.Units.Where(Function(k_u) k_u.HasUnitFile).Select(Function(k_u) k_u.IdUnitate))
            Dim k_operations As New HashSet(Of (IdUnitate As Integer, Id As Integer))(k_set.Operatii.Select(Function(k_o) (k_o.IdUnitate, k_o.IdOperatie)))
            Dim k_numbers As New HashSet(Of Integer)(k_set.Operatii.Select(Function(k_o) k_o.IdOperatie))
            Dim k_coming As New HashSet(Of (IdUnitate As Integer, Operatie As Integer, IdEft As Integer))(
                k_written.Where(Function(k_l) k_l.IdUnitate.HasValue).Select(Function(k_l) (k_l.IdUnitate.Value, k_l.IdOperatieAccess, k_l.IdEft)))

            For Each k_row In k_rows
                ' slice ME01-61: a link the operator left out in «Legături e-factură» is not lost, it is a decision
                If k_excluded.Contains(k_row.IdEfto) Then Continue For
                Dim k_unit As Integer? = k_row.IdUnitate
                If Not k_unit.HasValue AndAlso k_row.Sursa.Length > 0 Then
                    Dim k_units As List(Of Integer) = Nothing
                    If k_unitBySursa.TryGetValue(k_row.Sursa, k_units) AndAlso k_units.Count = 1 Then k_unit = k_units(0)
                End If
                Dim k_what As String = $"IDEFTO {k_row.IdEfto}: factura IDEFT {Text(k_row.IdEft)}, operația {Text(k_row.IdOperatie)}, Sursa «{k_row.Sursa}», suma {k_row.Suma}"
                If Not k_unit.HasValue Then
                    If k_row.IdOperatie.HasValue AndAlso k_numbers.Contains(k_row.IdOperatie.Value) Then
                        k_refused.Add("Legături factură – operație fără unitate: nu se știe cărei operații îi aparțin", k_what, k_row.SourceRow)
                        k_refusedRows.Add(k_row.IdEfto)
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
                    ' slice AV22-01: EF_PrimiteOperatii.IdOperatie is a foreign key to TZ_Oper; a link without its operation is not written (it used to arrive as a warning)
                    k_refused.Add("Legături factură – operația nu există în «Oper»: fără operație legătura nu se poate scrie", k_what, k_row.SourceRow)
                End If
                If k_row.Suma.Length = 0 Then k_refused.Add("Legături factură – operație fără sumă (ar deveni 0)", k_what, k_row.SourceRow)
            Next

            ' slice AV22-01: a link that the import WRITES without a unit cannot find its operation, so it is refused too (the ones refused above are not named twice)
            Dim k_byLink As New Dictionary(Of (Integer, Integer), AvcEftLinkRow)()
            For Each k_row In k_rows
                If k_row.IdEft.HasValue AndAlso k_row.IdOperatie.HasValue Then k_byLink.TryAdd((k_row.IdEft.Value, k_row.IdOperatie.Value), k_row)
            Next
            For Each k_link In k_written.Where(Function(k_l) Not k_l.IdUnitate.HasValue)
                Dim k_found As AvcEftLinkRow = Nothing
                k_byLink.TryGetValue((k_link.IdEft, k_link.IdOperatieAccess), k_found)
                If k_found IsNot Nothing AndAlso k_refusedRows.Contains(k_found.IdEfto) Then Continue For
                If k_found Is Nothing Then
                    k_refused.Add("Legături factură – scrise fără unitate: operația lor nu se poate găsi",
                                  $"factura IDEFT {k_link.IdEft}, operația {k_link.IdOperatieAccess}")
                Else
                    k_refused.Add("Legături factură – scrise fără unitate: operația lor nu se poate găsi",
                                  $"IDEFTO {k_found.IdEfto}: factura IDEFT {Text(k_found.IdEft)}, operația {Text(k_found.IdOperatie)}, Sursa «{k_found.Sursa}», suma {k_found.Suma}", k_found.SourceRow)
                End If
            Next

            Dim k_findings As New List(Of Finding)()
            k_refused.AddFindings(k_findings, k_context, Area)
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
