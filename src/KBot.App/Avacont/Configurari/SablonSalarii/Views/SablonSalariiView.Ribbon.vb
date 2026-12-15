Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV01-20: the buttons of the page in the ribbon. «Adauga» on a chapter of the tree, «Modifica» on an article, «Salveaza» and «Renunta»
' while something is open for typing or waits to be saved.
Partial Public Class SablonSalariiView

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Dim k_leaf As SablonSalariiArticolInfo = SelectedArticle()
        SablonRibbon.Answer(e, _loaded, _busy, SelectedChapter() IsNot Nothing, k_leaf IsNot Nothing,
                            _editing AndAlso k_leaf Is _current,
                            _editing OrElse _changed.Count > 0 OrElse _deleted.Count > 0)
    End Sub

    ' The article the tree has selected; Nothing on any other node.
    Private Function SelectedArticle() As SablonSalariiArticolInfo
        Dim k_node As AdvancedTreeControl.TreeItem = tree.SelectedNode
        Dim k_article As SablonSalariiArticolInfo = TryCast(k_node?.Tag, SablonSalariiArticolInfo)
        If k_article Is Nothing Then Return Nothing
        Dim k_own As AdvancedTreeControl.TreeItem = Nothing
        Return If(_nodeOf.TryGetValue(k_article, k_own) AndAlso k_own Is k_node, k_article, Nothing)
    End Function

    ' The chapter the tree has selected; Nothing on any other node.
    Private Function SelectedChapter() As SablonSubunitInfo
        Dim k_chapter As SablonSubunitInfo = TryCast(tree.SelectedNode?.Tag, SablonSubunitInfo)
        Return If(k_chapter IsNot Nothing AndAlso _shownSubunits.Contains(k_chapter), k_chapter, Nothing)
    End Function

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            AddArticle(SelectedChapter())
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.Actions_Add", ex)
        End Try
    End Sub

    ' UI boundary (ribbon command): log and swallow.
    Private Sub Actions_Modify(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ModifyClicked
        Try
            ArticleMenu_ItemClicked(SelectedArticle(), MenuModify)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.Actions_Modify", ex)
        End Try
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveFromRibbon()
    End Sub

    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        DiscardFromRibbon()
    End Sub

    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
        Try
            If Not _loaded OrElse _busy Then Return
            FlushCurrent()
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.FlushTyped", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub SaveFromRibbon()
        Try
            Await SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.SaveFromRibbon", ex)
        End Try
    End Sub

    ' «Renunta»: everything not saved on this page is dropped, after a question when there is something to lose; with nothing typed, the tables just
    ' lock again.
    ' UI boundary: started without await.
    Private Async Sub DiscardFromRibbon()
        Try
            ' A cell that refuses what was typed in it is something to lose too.
            Dim k_accepted As Boolean = True
            For Each k_grid As KBotDataView In Grids()
                If Not k_grid.CommitPendingEdit() Then k_accepted = False
            Next
            FlushTyped()
            If k_accepted AndAlso Not HasPending Then
                ShowArticle(_current)
                Return
            End If
            If KBotMessage.Show(Me, "Șabloanele de salarii au modificări nesalvate." & vbLf & "Renunțați la toate?", "Șabloane de salarii",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Await LoadAsync(_current).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.DiscardFromRibbon", ex)
        End Try
    End Sub

    ' UI boundary (events of the tree): the buttons follow the selection. «SelectedNodesChanged» is not used: a tree with single selection does
    ' not raise it on a click. The press of a row, its release (the expander) and a released key (the arrows) cover every way of moving.
    Private Sub Tree_SelectionMoved() Handles tree.NodeMouseDown, tree.NodeMouseUp, tree.KeyUp
        Try
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SablonSalariiView.Tree_SelectionMoved", ex)
        End Try
    End Sub

End Class
