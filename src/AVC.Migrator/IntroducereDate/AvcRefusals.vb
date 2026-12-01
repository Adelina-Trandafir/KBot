Imports System.Globalization
Imports KBot.Migrator

' Slice ME01-44: the data steps lose no Access row without saying it and invent no value. Shared by «Operatii» and «Plati»: a row that
' cannot go as it is, and the reading of an amount.

''' <summary>An Access row the reader cannot take as it is; the step turns it into a refusal.</summary>
Friend NotInheritable Class AvcBadRow
    Public Property IdUnitate As Integer
    Public Property Reason As String = String.Empty
    Public Property What As String = String.Empty
    ''' <summary>Nothing when the problem is not one row (a table the unit file does not have).</summary>
    Public Property Source As AvcSourceRow
End Class

''' <summary>Why something cannot be migrated -> what, and the Access rows. Anything here stops the migration.</summary>
Friend NotInheritable Class AvcRefusals

    Public ReadOnly Property Reasons As New SortedDictionary(Of String, List(Of String))(StringComparer.Ordinal)
    Public ReadOnly Property Sources As New Dictionary(Of String, List(Of AvcSourceRow))(StringComparer.Ordinal)

    Public ReadOnly Property Count As Integer
        Get
            Return Reasons.Values.Sum(Function(k_list) k_list.Count)
        End Get
    End Property

    Public Sub Add(k_reason As String, k_what As String, ParamArray k_sources As AvcSourceRow())
        Dim k_list As List(Of String) = Nothing
        If Not Reasons.TryGetValue(k_reason, k_list) Then
            k_list = New List(Of String)()
            Reasons(k_reason) = k_list
            Sources(k_reason) = New List(Of AvcSourceRow)()
        End If
        k_list.Add(k_what)
        Sources(k_reason).AddRange(k_sources.Where(Function(k_source) k_source IsNot Nothing))
    End Sub

    ''' <summary>One BLOCKING finding per reason, with up to 200 rows in its detail.</summary>
    Public Sub AddFindings(k_findings As List(Of Finding), k_context As AvcContext, k_table As String)
        For Each k_pair In Reasons
            Dim k_detail As String = String.Join(vbLf, k_pair.Value.Take(200)) &
                If(k_pair.Value.Count > 200, vbLf & $"… și încă {(k_pair.Value.Count - 200).ToString(CultureInfo.InvariantCulture)}.", String.Empty)
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, k_table, String.Empty,
                $"{k_pair.Value.Count} rânduri NU se pot migra: {k_pair.Key}", k_pair.Value.Count).WithDetail(k_detail), Sources(k_pair.Key)))
        Next
    End Sub

    ''' <summary>The first reason with its first row, for the error that stops a write.</summary>
    Public Function FirstText() As String
        If Reasons.Count = 0 Then Return String.Empty
        Dim k_first = Reasons.First()
        Return $"{k_first.Key} ({k_first.Value.Count} rânduri, primul: {k_first.Value(0)})"
    End Function

End Class

''' <summary>Access cells that must arrive exactly.</summary>
Friend NotInheritable Class AvcCells

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The amount as it is, never rounded and never replaced: Nothing when the cell is empty. <paramref name="k_bad"/> = the cell holds
    ''' something that is not a number with at most two decimals.
    ''' </summary>
    Public Shared Function Amount(k_value As Object, ByRef k_bad As Boolean) As Decimal?
        k_bad = False
        Dim k_text As String = AvcSql.AsText(k_value)
        If k_text.Length = 0 Then Return Nothing
        Dim k_number As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) Then
            k_bad = True
            Return Nothing
        End If
        ' A Double carries noise far below a thousandth of a ban; only a real third decimal is refused.
        Dim k_cents As Decimal = Math.Round(k_number, 2, MidpointRounding.AwayFromZero)
        If Math.Abs(k_number - k_cents) > 0.000001D Then k_bad = True
        Return k_cents
    End Function

End Class
