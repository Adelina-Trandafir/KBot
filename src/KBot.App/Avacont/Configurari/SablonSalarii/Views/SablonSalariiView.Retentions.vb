Option Strict On
Imports System.Collections.Generic
Imports KBot.Controls
Imports KBot.Theming

' The retentions against the rest of the article (slice AV01-19): nothing the operator did not do changes without being said.
Partial Public Class SablonSalariiView

    ' The operator changed the credit account or partner of the article: the debit cells of the retentions follow it, and the status line says how many.
    Private Sub MirrorRetentionDebit()
        If gridAng.RowCount = 0 Then Return
        Dim k_account As String = CellText(gridAng.Rows(0), ColContC)
        Dim k_partner As String = CellText(gridAng.Rows(0), ColPartC)
        Dim k_was As Boolean = _filling
        Dim k_changed As Integer = 0
        _filling = True
        Try
            For k_i As Integer = 0 To gridRet.RowCount - 1
                Dim k_row As KBotDataRow = gridRet.Rows(k_i)
                If IsBlankRow(k_row) Then Continue For
                If String.Equals(CellText(k_row, ColContD), k_account, StringComparison.Ordinal) AndAlso
                   String.Equals(CellText(k_row, ColPartD), k_partner, StringComparison.Ordinal) Then Continue For
                k_row(ColContD) = k_account
                k_row(ColPartD) = k_partner
                FollowArticleCredit(k_row)
                k_changed += 1
            Next
        Finally
            _filling = k_was
        End Try
        gridRet.Invalidate()
        If k_changed > 0 Then SetStatus($"Debitul s-a schimbat după creditul articolului la {k_changed} rânduri din «Rețineri».")
    End Sub

    ' A retention some viraments pay is about to be deleted: the operator is told which ones and decides. True = go on (their link is cleared).
    Private Function ReleasePayingViraments(k_retention As KBotDataRow) As Boolean
        Dim k_ref As Integer = CellInt(k_retention, ColRef)
        Dim k_paying As New List(Of KBotDataRow)()
        For k_i As Integer = 0 To gridVir.RowCount - 1
            Dim k_row As KBotDataRow = gridVir.Rows(k_i)
            If Not IsBlankRow(k_row) AndAlso CellInt(k_row, ColPar) = k_ref Then k_paying.Add(k_row)
        Next
        If k_paying.Count = 0 Then Return True
        Dim k_names As New List(Of String)()
        For Each k_row As KBotDataRow In k_paying
            k_names.Add($"«{CellText(k_row, ColExpl)}»")
        Next
        Dim k_question As String = $"Reținerea «{CellText(k_retention, ColExpl)}» este plătită de viramentul {String.Join(", ", k_names)}." & vbLf &
                                   "Ștergeți reținerea? Viramentul rămâne, dar fără legătură cu o reținere."
        If KBotMessage.Show(Me, k_question, "Șabloane de salarii", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return False
        For Each k_row As KBotDataRow In k_paying
            k_row(ColPar) = 0
        Next
        Return True
    End Function

End Class
