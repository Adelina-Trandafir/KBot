Imports System.Globalization

''' <summary>
''' Slice ME10-01: what the template step knows about ONE Access template row: the article it belongs to and why the row is not brought. The findings of
''' the pay-roll step print it, so that a refused pay-roll row can be understood from the findings file alone.
''' </summary>
Friend NotInheritable Class AvcSalRowNote
    ''' <summary>The article: «Clsf» and name as Access holds them; empty when <c>DefaSalarii</c> does not hold it.</summary>
    Public Property Article As String = String.Empty
    ''' <summary>Why the row is not brought; empty = this run brings it (unless the target already holds its article).</summary>
    Public Property Why As String = String.Empty
End Class

Partial Friend NotInheritable Class AvcSablonSalariiStep

    ' Fills the notes of every template row Access holds, hidden and orphan ones too. A saved reading older than this slice has no catalogue: no note is
    ' written then, and the pay-roll step says that it does not know.
    Private Sub DescribeRows(k_context As AvcContext, k_resolved As List(Of Resolved))
        If Not _set.HasCatalog Then Return
        Dim k_articles As New Dictionary(Of (IdUnitate As Integer, Ids As Long), AvcSalCatalogRow)()
        For Each k_row In _set.Catalog.Where(Function(k_r) k_r.Fel = "ANG")
            k_articles.TryAdd((k_row.IdUnitate, k_row.Id), k_row)
        Next
        Dim k_checked As New Dictionary(Of (IdUnitate As Integer, Ids As Long), Resolved)()
        For Each k_item In k_resolved
            k_checked.TryAdd((k_item.Row.IdUnitate, k_item.Row.Ids), k_item)
        Next
        For Each k_row In _set.Catalog
            Dim k_article As AvcSalCatalogRow = Nothing
            k_articles.TryGetValue((k_row.IdUnitate, k_row.IdArticol), k_article)
            Dim k_item As Resolved = Nothing
            k_checked.TryGetValue((k_row.IdUnitate, k_row.IdArticol), k_item)
            Dim k_note As New AvcSalRowNote() With {
                .Article = If(k_article Is Nothing, String.Empty, $"«{k_article.Clsf}» {k_article.Explicatie}"),
                .Why = WhyNotBrought(k_row, k_article, k_item)}
            k_context.SalaryRowNotes.TryAdd((k_row.IdUnitate, k_row.Fel, k_row.Id), k_note)
        Next
    End Sub

    Private Shared Function WhyNotBrought(k_row As AvcSalCatalogRow, k_article As AvcSalCatalogRow, k_item As Resolved) As String
        Dim k_isArticle As Boolean = k_row.Fel = "ANG"
        If k_row.Hidden Then Return If(k_isArticle, "articolul este ascuns în Access (Ascuns)", "linia este ascunsă în Access (Ascuns)")
        If k_article Is Nothing Then
            Return $"articolul liniei (IDD {k_row.IdArticol.ToString(CultureInfo.InvariantCulture)}) nu există în «DefaSalarii»"
        End If
        If k_article.Hidden Then Return "articolul liniei este ascuns în Access (Ascuns)"
        If k_item Is Nothing Then Return "articolul nu a fost verificat de «Șabloane de salarii»"
        If k_item.Problems.Count > 0 Then Return "articolul este lăsat pe dinafară de «Șabloane de salarii»: " & String.Join("; ", k_item.Problems)
        If Not k_isArticle AndAlso Not k_item.Linii.Any(Function(k_l) KindCode(k_l.Source.Tip) = k_row.Fel AndAlso k_l.Source.IdAccess = k_row.Id) Then
            Return "linia nu se aduce: la articolul 10.03.06 se aduce doar partea normală"
        End If
        Return String.Empty
    End Function

End Class
