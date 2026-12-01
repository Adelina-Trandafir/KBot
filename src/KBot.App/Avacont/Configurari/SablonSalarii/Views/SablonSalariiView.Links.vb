Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' The link between a retention and the virament that pays it (slice AV04-04), chosen from a list in «Retineri» (column «Virament») and in «Viramente»
' (column «Retinere»). The link is stored on the virament alone (the hidden column ColPar = the Ref of the retention it pays); both list columns only
' show it. One retention is paid by one virament: a choice in «Retineri» moves the link and says what lost it, a choice in «Viramente» of a retention
' already paid is refused. Articles brought from Access with several viraments on one retention show them all and stay as they are until the operator
' chooses.
Partial Public Class SablonSalariiView

    Private Const ColLink As String = "leg"
    ' Tags of the items of the link lists besides the Ref of a row (a Ref is positive for a stored line, negative for a new one).
    Private Const LinkNone As Integer = 0
    Private Const LinkSeveral As Integer = Integer.MinValue
    ' True between the grid taking a choice of a link list and its CellValueChanged: tells a choice from the grid putting a cell back (Esc).
    Private _linkPicked As Boolean

    ' ── Showing ─────────────────────────────────────────────────────────────────

    ' Writes every link cell again from the hidden links of the viraments (rows added or removed, a text or a link changed).
    Private Sub RefreshLinkCells()
        Dim k_retentions As List(Of KBotDataRow) = LineRows(gridRet)
        Dim k_viraments As List(Of KBotDataRow) = LineRows(gridVir)
        For k_i As Integer = 0 To gridRet.RowCount - 1
            Dim k_row As KBotDataRow = gridRet.Rows(k_i)
            Dim k_ref As Integer = CellInt(k_row, ColRef)
            Dim k_paying As List(Of KBotDataRow) = If(k_ref = 0, New List(Of KBotDataRow)(),
                k_viraments.Where(Function(k_v) CellInt(k_v, ColPar) = k_ref).ToList())
            Select Case k_paying.Count
                Case 0
                    k_row(ColLink) = NoneItem(gridRet)
                Case 1
                    k_row(ColLink) = LinkItem(CellInt(k_paying(0), ColRef), LineName(k_paying(0)), String.Empty)
                Case Else
                    Dim k_names As String = String.Join("; ", k_paying.Select(Function(k_v) LineName(k_v)))
                    k_row(ColLink) = LinkItem(LinkSeveral, $"{k_paying.Count} viramente: {k_names}", String.Empty)
            End Select
        Next
        For k_i As Integer = 0 To gridVir.RowCount - 1
            Dim k_row As KBotDataRow = gridVir.Rows(k_i)
            Dim k_paid As Integer = CellInt(k_row, ColPar)
            If k_paid = 0 Then
                k_row(ColLink) = NoneItem(gridVir)
                Continue For
            End If
            Dim k_retention As KBotDataRow = k_retentions.FirstOrDefault(Function(k_r) CellInt(k_r, ColRef) = k_paid)
            ' A link to a retention that is not in the table stays visible (the server refuses such a save).
            k_row(ColLink) = LinkItem(k_paid, If(k_retention Is Nothing, "(reținere lipsă)", LineName(k_retention)), String.Empty)
        Next
        gridRet.Invalidate()
        gridVir.Invalidate()
    End Sub

    Private Shared Function LineRows(k_grid As KBotDataView) As List(Of KBotDataRow)
        Dim k_rows As New List(Of KBotDataRow)()
        For k_i As Integer = 0 To k_grid.RowCount - 1
            If Not IsBlankRow(k_grid.Rows(k_i)) Then k_rows.Add(k_grid.Rows(k_i))
        Next
        Return k_rows
    End Function

    Private Shared Function LineName(k_row As KBotDataRow) As String
        Dim k_text As String = CellText(k_row, ColExpl)
        Return If(String.IsNullOrEmpty(k_text), "(fără explicație)", k_text)
    End Function

    ' An item of a link list, and the value of a link cell: the face is the name of the other row, the tag its Ref.
    Private Shared Function LinkItem(k_ref As Integer, k_face As String, k_rowText As String) As KBotComboGroupedItem
        Return New KBotComboGroupedItem(k_face, String.Empty, k_rowText, k_ref)
    End Function

    ' «Nothing chosen»: an empty cell, with a row of its own in the list.
    Private Function NoneItem(k_grid As KBotDataView) As KBotComboGroupedItem
        Return LinkItem(LinkNone, String.Empty, If(k_grid Is gridRet, "(niciun virament)", "(nicio reținere)"))
    End Function

    ' ── The list of a cell ──────────────────────────────────────────────────────

    ' «Retineri» offers the viraments of the article, «Viramente» its retentions; each row of the list also says the accounts and whom it is tied to.
    Private Sub Grid_LinkItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridRet.ComboItemsRequested, gridVir.ComboItemsRequested
        Try
            If e.ColumnKey <> ColLink Then Return
            Dim k_grid As KBotDataView = DirectCast(sender, KBotDataView)
            If e.RowIndex < 0 OrElse e.RowIndex >= k_grid.RowCount Then Return
            Dim k_row As KBotDataRow = k_grid.Rows(e.RowIndex)
            Dim k_own As Integer = CellInt(k_row, ColRef)
            Dim k_inRetentions As Boolean = k_grid Is gridRet
            Dim k_items As New List(Of Object) From {NoneItem(k_grid)}
            For Each k_other As KBotDataRow In LineRows(If(k_inRetentions, gridVir, gridRet))
                Dim k_ref As Integer = CellInt(k_other, ColRef)
                Dim k_text As String = $"{LineName(k_other)}  ({CellText(k_other, ColContD)} = {CellText(k_other, ColContC)})"
                If k_inRetentions Then
                    Dim k_paid As Integer = CellInt(k_other, ColPar)
                    If k_paid <> 0 AndAlso k_paid <> k_own Then
                        Dim k_retention As KBotDataRow = LineRows(gridRet).FirstOrDefault(Function(k_r) CellInt(k_r, ColRef) = k_paid)
                        If k_retention IsNot Nothing Then k_text &= $" - plătește «{LineName(k_retention)}»"
                    End If
                Else
                    Dim k_payer As KBotDataRow = LineRows(gridVir).FirstOrDefault(
                        Function(k_v) CellInt(k_v, ColPar) = k_ref AndAlso CellInt(k_v, ColRef) <> k_own)
                    If k_payer IsNot Nothing Then k_text &= $" - plătită de «{LineName(k_payer)}»"
                End If
                k_items.Add(LinkItem(k_ref, LineName(k_other), k_text))
            Next
            ' What the cell holds must be a row of the list (several viraments, a missing retention), or passing through it would empty it.
            Dim k_current As Object = k_row(ColLink)
            If k_current IsNot Nothing AndAlso Not k_items.Contains(k_current) Then k_items.Add(k_current)
            e.Items = k_items
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.Grid_LinkItemsRequested", ex)
        End Try
    End Sub

    ' ── Choosing ────────────────────────────────────────────────────────────────

    ' A link cell changed: a choice of the operator is applied to the hidden links; anything else (Esc putting a row back) only shows them again.
    Private Sub LinkCellChanged(k_grid As KBotDataView, k_rowIndex As Integer)
        Dim k_picked As Boolean = _linkPicked
        _linkPicked = False
        If k_picked AndAlso k_rowIndex >= 0 AndAlso k_rowIndex < k_grid.RowCount Then
            Dim k_item As KBotComboGroupedItem = TryCast(k_grid.Rows(k_rowIndex)(ColLink), KBotComboGroupedItem)
            If k_item IsNot Nothing AndAlso TypeOf k_item.Tag Is Integer Then
                Dim k_target As Integer = DirectCast(k_item.Tag, Integer)
                If k_target <> LinkSeveral Then
                    If k_grid Is gridRet Then
                        ChoosePayment(k_rowIndex, k_target)
                    Else
                        ChooseRetention(k_rowIndex, k_target)
                    End If
                End If
            End If
        End If
        RefreshLinkCells()
    End Sub

    ' «Retineri»: the retention of the row is paid by the chosen virament (k_target = its Ref; 0 = by none). The link moves; the status line says
    ' which virament and which retention lost it.
    Private Sub ChoosePayment(k_rowIndex As Integer, k_target As Integer)
        Dim k_retention As KBotDataRow = gridRet.Rows(k_rowIndex)
        Dim k_ref As Integer = CellInt(k_retention, ColRef)
        Dim k_viraments As List(Of KBotDataRow) = LineRows(gridVir)
        Dim k_old As List(Of KBotDataRow) = If(k_ref = 0, New List(Of KBotDataRow)(),
            k_viraments.Where(Function(k_v) CellInt(k_v, ColPar) = k_ref).ToList())
        Dim k_chosen As KBotDataRow = Nothing
        If k_target <> LinkNone Then
            k_chosen = k_viraments.FirstOrDefault(Function(k_v) CellInt(k_v, ColRef) = k_target)
            If k_chosen Is Nothing Then Return
            If k_old.Count = 1 AndAlso k_old(0) Is k_chosen Then Return
        ElseIf k_old.Count = 0 Then
            Return
        End If
        If k_ref = 0 Then
            ' A choice in the empty row makes it a retention first.
            ActivateBlankRow(gridRet, k_rowIndex, ColLink)
            k_ref = CellInt(k_retention, ColRef)
        End If
        Dim k_said As New List(Of String)()
        For Each k_other As KBotDataRow In k_old
            If k_other Is k_chosen Then Continue For
            k_other(ColPar) = 0
            k_said.Add($"Viramentul «{LineName(k_other)}» a rămas fără reținere.")
        Next
        If k_chosen IsNot Nothing Then
            Dim k_before As Integer = CellInt(k_chosen, ColPar)
            If k_before <> 0 AndAlso k_before <> k_ref Then
                Dim k_left As KBotDataRow = LineRows(gridRet).FirstOrDefault(Function(k_r) CellInt(k_r, ColRef) = k_before)
                If k_left IsNot Nothing Then k_said.Add($"Reținerea «{LineName(k_left)}» a rămas fără virament.")
            End If
            k_chosen(ColPar) = k_ref
        End If
        Touch()
        SetStatus(If(k_said.Count = 0, Nothing, String.Join(" ", k_said)))
    End Sub

    ' «Viramente»: the virament of the row pays the chosen retention (k_target = its Ref; 0 = none). A retention another virament pays is refused.
    Private Sub ChooseRetention(k_rowIndex As Integer, k_target As Integer)
        Dim k_virament As KBotDataRow = gridVir.Rows(k_rowIndex)
        If CellInt(k_virament, ColPar) = k_target Then Return
        If k_target <> LinkNone Then
            Dim k_payer As KBotDataRow = LineRows(gridVir).FirstOrDefault(
                Function(k_v) k_v IsNot k_virament AndAlso CellInt(k_v, ColPar) = k_target)
            If k_payer IsNot Nothing Then
                Dim k_retention As KBotDataRow = LineRows(gridRet).FirstOrDefault(Function(k_r) CellInt(k_r, ColRef) = k_target)
                Dim k_name As String = If(k_retention Is Nothing, String.Empty, LineName(k_retention))
                Dim k_message As String = $"Reținerea «{k_name}» este deja plătită de viramentul «{LineName(k_payer)}»." & vbLf &
                                          "Alegeți întâi «(nicio reținere)» la acel virament."
                ' Shown after the grid finished its choice.
                BeginInvoke(Sub() KBotMessage.Show(Me, k_message, "Șabloane de salarii", MessageBoxButtons.OK, MessageBoxIcon.Warning))
                Return
            End If
        End If
        If IsBlankRow(k_virament) Then ActivateBlankRow(gridVir, k_rowIndex, ColLink)
        k_virament(ColPar) = k_target
        Touch()
        SetStatus(Nothing)
    End Sub

    ' A new retention is about to go (Esc twice): the viraments chosen for it stay, without a retention, and the status line names them.
    Private Sub DropLinksOf(k_retention As KBotDataRow)
        Dim k_ref As Integer = CellInt(k_retention, ColRef)
        If k_ref = 0 Then Return
        Dim k_said As New List(Of String)()
        For Each k_virament As KBotDataRow In LineRows(gridVir)
            If CellInt(k_virament, ColPar) <> k_ref Then Continue For
            k_virament(ColPar) = 0
            k_said.Add($"Viramentul «{LineName(k_virament)}» a rămas fără reținere.")
        Next
        If k_said.Count > 0 Then SetStatus(String.Join(" ", k_said))
    End Sub

End Class
