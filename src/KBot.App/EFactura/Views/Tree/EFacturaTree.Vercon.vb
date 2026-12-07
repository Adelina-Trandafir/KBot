Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slices 03EF-15 / 03EF-16: the tree and the view «Trimite la Vercon» (VerconTrimitereView). The tree owns the ticks: one supplier at a time, a sent invoice ticked and
' locked, a click on it shows what was sent. Both places that hold the view attach it here, so this exists once.
Partial Public Class EFacturaTree
    Implements IVerconHost

    Private Const VerconUnFurnizor As String = "Se poate trimite un singur furnizor odată: facturile bifate la alți furnizori au fost debifate."
    Private Const VerconStariNecitite As String = "Starea trimiterilor la Vercon nu a putut fi citită. Detalii în jurnalul de erori."

    Private ReadOnly _sendings As New VerconSendings()
    Private ReadOnly _verconTicked As New HashSet(Of Integer)()
    Private _verconSupplier As String
    Private _verconView As VerconTrimitereView

    ''' <summary>The view that sends the ticked invoices; once, after <see cref="Initialize"/>.</summary>
    Friend Sub AttachVercon(k_view As VerconTrimitereView)
        ArgumentNullException.ThrowIfNull(k_view)
        _verconView = k_view
        k_view.Initialize(_api, _gate, Me)
    End Sub

    ' The list was read again: what the view knows about the invoices is old.
    Private Sub VerconListRead()
        If _verconView Is Nothing Then Return
        _verconView.ForgetStates()
        If InVercon Then
            Dim k_ignored As Task = OpenVerconAsync()
        End If
    End Sub

    ' Reads what the view needs (the accounts, once) and puts on it the sent invoice that is current, or the ticked ones. Never throws.
    Private Async Function OpenVerconAsync() As Task
        Try
            If _verconView Is Nothing Then Return
            _verconView.SetBusy(True)
            Try
                If Not _sendings.Known Then
                    Await VerconRefreshTreeAsync().ConfigureAwait(True)
                    If IsDisposed Then Return
                End If
                Await _verconView.LoadAccountsAsync().ConfigureAwait(True)
            Finally
                If Not IsDisposed Then _verconView.SetBusy(False)
            End Try
            If IsDisposed Then Return
            Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
            If CurrentId > 0 AndAlso _nodes.TryGetValue(CurrentId, k_leaf) AndAlso k_leaf.CheckLocked Then
                Await _verconView.ShowSentAsync(CurrentId).ConfigureAwait(True)
            Else
                Await _verconView.TicksChangedAsync(String.Empty).ConfigureAwait(True)
            End If
            If Not IsDisposed AndAlso Not _sendings.Known Then _verconView.ShowNotice(VerconStariNecitite, NoticeKind.Error)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("EFacturaTree.OpenVerconAsync", ex)
            If Not IsDisposed Then _verconView.ShowNotice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.OpenVerconAsync", ex)
            If Not IsDisposed Then _verconView.ShowNotice("Datele pentru Vercon nu au putut fi citite. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Function

    ' The filter «netrimise» was chosen: what was sent may have changed since the list was read. Never throws.
    Private Async Function RefreshNotSentAsync() As Task
        Try
            Await VerconRefreshTreeAsync().ConfigureAwait(True)
            If Not IsDisposed AndAlso Not _sendings.Known Then RaiseEvent Notice(VerconStariNecitite, NoticeKind.Error)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.RefreshNotSentAsync", ex)
        End Try
    End Function

    ' The row of an invoice: a tick on what can be sent; a sent one ticked and locked (grey once the Administrator took it over), the whole state in the tooltip.
    Private Sub StyleVerconLeaf(k_leaf As AdvancedTreeControl.TreeItem, k_p As EFacturaPrimita)
        Dim k_sent As Boolean = _sendings.IsSent(k_p.IdPrimita)
        k_leaf.HasCheckBox = k_sent OrElse VerconSendings.IsSendableDocument(k_p)
        Dim k_text As String = _sendings.Text(k_p.IdPrimita)
        If k_text.Length > 0 Then k_leaf.Tooltip &= vbLf & k_text
        If Not k_sent Then Return
        k_leaf.CheckLocked = True
        If _sendings.IsTakenOver(k_p.IdPrimita) Then k_leaf.NodeForeColor = ThemeManager.Current.Palette.TextDimColor
        tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Checked)
    End Sub

    ' The word that follows the number of a sent invoice, while the view is on screen.
    Private Function VerconSuffix(k_idPrimita As Integer) As String
        If Not InVercon Then Return String.Empty
        Dim k_word As String = _sendings.Word(k_idPrimita)
        Return If(k_word.Length > 0, " · " & k_word, String.Empty)
    End Function

    ' The ticks a rebuild gives back to the leaves (it runs with _treeLoading, so no event comes out of it).
    Private Sub RestoreVerconTicks()
        If Not InVercon Then Return
        For Each k_id As Integer In _verconTicked.ToList()
            Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
            If _nodes.TryGetValue(k_id, k_leaf) AndAlso k_leaf.HasCheckBox AndAlso Not k_leaf.CheckLocked Then
                tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Checked)
            Else
                _verconTicked.Remove(k_id)
            End If
        Next
    End Sub

    ' UI boundary (async Sub): a tick changed (on an invoice, or on a supplier that ticks all its invoices).
    Private Async Sub VerconTickChanged()
        Try
            If _verconView Is Nothing OrElse _verconView.Busy Then Return
            ' A tick on a supplier goes down to every invoice under it: a sent one keeps its tick.
            _treeLoading = True
            Try
                For Each k_leaf As AdvancedTreeControl.TreeItem In _nodes.Values.Where(Function(k_n) k_n.CheckLocked).ToList()
                    tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Checked)
                Next
            Finally
                _treeLoading = False
            End Try
            Await _verconView.TicksChangedAsync(KeepOneSupplier()).ConfigureAwait(True)
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.VerconTickChanged", ex)
            If Not IsDisposed Then _verconView.ShowNotice("Facturile bifate nu au putut fi citite. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

    ' UI boundary (async Sub): a click on an invoice. A sent one shows what was sent; any other, while a sent one is on screen, brings back the ticked ones.
    Private Async Sub VerconInvoicePressed(k_node As AdvancedTreeControl.TreeItem, k_idPrimita As Integer)
        Try
            If _verconView Is Nothing OrElse _verconView.Busy Then Return
            If k_node.CheckLocked Then
                Await _verconView.ShowSentAsync(k_idPrimita).ConfigureAwait(True)
            ElseIf _verconView.ViewingSent Then
                Await _verconView.TicksChangedAsync(String.Empty).ConfigureAwait(True)
            End If
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.VerconInvoicePressed", ex)
            If Not IsDisposed Then _verconView.ShowNotice("Factura trimisă nu a putut fi citită. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

    ' Only one supplier can be ticked: when a tick brought a second one, the NEWLY ticked supplier stays. Returns the notice (empty = nothing taken off).
    Private Function KeepOneSupplier() As String
        Dim k_ticked As List(Of Integer) = VerconTickedIds()
        Dim k_keys As List(Of String) = k_ticked.Select(Function(k_x) SupplierKeyOf(k_x)).Distinct(StringComparer.Ordinal).ToList()
        Dim k_note As String = String.Empty
        If k_keys.Count > 1 Then
            Dim k_keep As String = If(k_keys.FirstOrDefault(Function(k_x) Not String.Equals(k_x, _verconSupplier, StringComparison.Ordinal)), k_keys(0))
            For Each k_id As Integer In k_ticked.Where(Function(k_x) Not String.Equals(SupplierKeyOf(k_x), k_keep, StringComparison.Ordinal)).ToList()
                VerconUntick(k_id)
            Next
            k_ticked = VerconTickedIds()
            _verconSupplier = k_keep
            k_note = VerconUnFurnizor
            tree.Invalidate()
        Else
            _verconSupplier = k_keys.FirstOrDefault()
        End If
        _verconTicked.Clear()
        _verconTicked.UnionWith(k_ticked)
        Return k_note
    End Function

    ' ── What the view asks of the tree (IVerconHost) ────────────────────────────

    Private Function VerconTickedIds() As List(Of Integer) Implements IVerconHost.VerconTickedIds
        ' Off the view the tree has no such ticks (a write may still be ending): the kept set answers.
        If Not InVercon Then Return _verconTicked.ToList()
        Return _nodes.Where(Function(k_pair) k_pair.Value.HasCheckBox AndAlso Not k_pair.Value.CheckLocked AndAlso
                                             k_pair.Value.CheckState = AdvancedTreeControl.TreeCheckState.Checked).
                      Select(Function(k_pair) k_pair.Key).ToList()
    End Function

    Private Sub VerconUntick(k_idPrimita As Integer) Implements IVerconHost.VerconUntick
        _verconTicked.Remove(k_idPrimita)
        Dim k_leaf As AdvancedTreeControl.TreeItem = Nothing
        If InVercon AndAlso _nodes.TryGetValue(k_idPrimita, k_leaf) AndAlso Not k_leaf.CheckLocked Then
            tree.SetItemCheckState(k_leaf, AdvancedTreeControl.TreeCheckState.Unchecked)
        End If
    End Sub

    Private Function VerconRetick(k_idPrimita As Integer) As String Implements IVerconHost.VerconRetick
        _verconTicked.Clear()
        _verconTicked.Add(k_idPrimita)
        RebuildKeepingView()
        ' Off the view (the write ended after another page was chosen) there are no ticks to look at.
        Return If(InVercon, KeepOneSupplier(), String.Empty)
    End Function

    Private Function VerconStateText(k_idPrimita As Integer) As String Implements IVerconHost.VerconStateText
        Return _sendings.Text(k_idPrimita)
    End Function

    Private Async Function VerconRefreshTreeAsync() As Task Implements IVerconHost.VerconRefreshTreeAsync
        Await _sendings.ReadAsync(_api, _gate, _cts.Token).ConfigureAwait(True)
        If IsDisposed Then Return
        RebuildKeepingView()
    End Function

    ' The tree has no line about the ticks: the button of the view says how many invoices go.
    Private Sub VerconTicksRead() Implements IVerconHost.VerconTicksRead
    End Sub

    Private Sub VerconBusyChanged(k_busy As Boolean) Implements IVerconHost.VerconBusyChanged
        tree.Enabled = Not k_busy
    End Sub

End Class
