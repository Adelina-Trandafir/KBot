Option Strict On
Imports System.Collections.Generic
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' The retentions against the rest of the article (slice AV01-19): nothing the operator did not do changes without being said.
Partial Public Class SablonSalariiView

    ' Slice ME10-01: the stored retentions (by IDL) whose debit is not the credit of their article, as brought from Access. Their debit is their own:
    ' it never follows the article.
    Private ReadOnly _ownDebit As New HashSet(Of Integer)()

    ' Called with the articles just read from the server, before anything is typed.
    Private Sub RememberOwnDebits()
        _ownDebit.Clear()
        For Each k_article As SablonSalariiArticolInfo In _all
            For Each k_line As SablonSalariiLinieInfo In k_article.Linii
                If GridOf(k_line.Tip) IsNot gridRet Then Continue For
                If k_line.ContDebit = k_article.ContCredit AndAlso Nullable.Equals(k_line.IdPartDebit, k_article.IdPartCredit) Then Continue For
                _ownDebit.Add(k_line.IDL)
            Next
        Next
    End Sub

    ' The operator changed the credit account or partner of the article: the debit cells of the retentions follow it, except the retentions that keep
    ' their own debit, and the status line says how many of each.
    Private Sub MirrorRetentionDebit()
        If gridAng.RowCount = 0 Then Return
        Dim k_account As String = CellText(gridAng.Rows(0), ColContC)
        Dim k_partner As String = CellText(gridAng.Rows(0), ColPartC)
        Dim k_was As Boolean = _filling
        Dim k_changed As Integer = 0
        Dim k_own As Integer = 0
        _filling = True
        Try
            For k_i As Integer = 0 To gridRet.RowCount - 1
                Dim k_row As KBotDataRow = gridRet.Rows(k_i)
                If IsBlankRow(k_row) Then Continue For
                If _ownDebit.Contains(CellInt(k_row, ColRef)) Then
                    k_own += 1
                    Continue For
                End If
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
        Dim k_said As New List(Of String)()
        If k_changed > 0 Then k_said.Add($"Debitul s-a schimbat după creditul articolului la {k_changed} rânduri din «Rețineri».")
        If k_own > 0 Then k_said.Add($"{k_own} rânduri din «Rețineri» își păstrează debitul lor, diferit de creditul articolului.")
        If k_said.Count > 0 Then SetStatus(String.Join(" ", k_said))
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
