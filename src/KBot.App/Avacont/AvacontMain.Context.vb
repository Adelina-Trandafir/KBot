Imports KBot.Common
Imports KBot.Theming

' Slice 0097-18 -- the title bar's unit / year / subunit reach the open pages through ONE message of the session
' (SessionContext.ContextChanged): this window listens once and tells every page that follows it (IContextAware).
Partial Public Class AvacontMain

    ''' <summary>
    ''' Asked by the shell BEFORE a unit or year change. Every open page (put away ones too) is asked: a page that follows the title bar
    ''' may refuse (unsaved work); a page that does not, and depends on the unit, is closed -- if it will not close, the change is
    ''' refused. False = nothing may change.
    ''' </summary>
    Friend Async Function ConfirmContextChangeAsync(k_kinds As ContextKinds) As Task(Of Boolean)
        Try
            For Each k_page As Form In _pages.ToList()
                If k_page.IsDisposed Then Continue For
                Dim k_aware As IContextAware = TryCast(k_page, IContextAware)
                If k_aware IsNot Nothing Then
                    If Not Await k_aware.CanFollowAsync(k_kinds).ConfigureAwait(True) Then Return False
                ElseIf (k_kinds And ContextKinds.Unit) <> ContextKinds.None AndAlso TypeOf k_page IsNot IContextIndependent Then
                    k_page.Close()
                    If Not k_page.IsDisposed Then
                        KBotMessage.Show(Me, $"Fereastra «{k_page.Text}» nu s-a închis (are modificări nesalvate), deci unitatea nu se poate schimba. Salvați sau renunțați la ele.",
                                         "Schimbă unitatea", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return False
                    End If
                End If
            Next
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.ConfirmContextChangeAsync", ex)
            Throw
        End Try
    End Function

    ' Closes the page and opens the same macheta again (new unit / year), then puts back what was on screen: a page that was put away
    ' stays put away. A page that will not close (its own question was answered Cancel) stays as it is.
    Private Async Function RebuildPageAsync(k_page As Form) As Task
        Try
            Dim k_ref As MachetaRef = Nothing
            If Not _pageRefs.TryGetValue(k_page, k_ref) Then
                k_page.Close()   ' no reference to open it again by: closing is the safe way
                Return
            End If
            Dim k_front As Form = If(_page IsNot Nothing AndAlso Not _page.IsDisposed, _page, Nothing)
            k_page.Close()
            If Not k_page.IsDisposed Then Return
            Await _registry.OpenAsync(k_ref).ConfigureAwait(True)
            If ReferenceEquals(k_front, k_page) Then Return   ' it was the page on screen: the new one is
            If k_front Is Nothing Then
                If _baseIsShell Then ShowShell() Else ShowHome()
            ElseIf Not k_front.IsDisposed AndAlso _pages.Contains(k_front) Then
                MakeFront(k_front)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.RebuildPageAsync", ex)
            Throw
        End Try
    End Function

    ' UI boundary (async Sub): the message of the session; every page that follows it reads its data again. One that fails to follow a
    ' new unit is closed -- it would show the old unit's rows.
    Private Async Sub Session_ContextChanged(sender As Object, e As ContextChangedEventArgs)
        Try
            If e Is Nothing OrElse IsDisposed Then Return
            For Each k_page As Form In _pages.ToList()
                If k_page.IsDisposed Then Continue For
                Dim k_aware As IContextAware = TryCast(k_page, IContextAware)
                If k_aware Is Nothing Then Continue For
                Dim k_title As String = k_page.Text
                Try
                    Dim k_reaction As ContextReaction = Await k_aware.OnContextChangedAsync(e).ConfigureAwait(True)
                    Select Case k_reaction
                        Case ContextReaction.Closes
                            If Not k_page.IsDisposed Then k_page.Close()
                        Case ContextReaction.Rebuilds
                            Await RebuildPageAsync(k_page).ConfigureAwait(True)
                    End Select
                Catch ex As Exception
                    GlobalErrorLog.Write("AvacontMain.Session_ContextChanged." & k_page.GetType().Name, ex)
                    ' A page that cannot follow would keep showing the old unit's / year's rows: it is closed, and the operator is told.
                    If Not k_page.IsDisposed Then k_page.Close()
                    KBotMessage.Show(Me, $"Pagina «{k_title}» nu a putut fi reîncărcată după schimbare, așa că s-a închis. Deschideți-o din nou. Detalii în jurnalul de erori.",
                                     "Schimbare unitate / an", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.Session_ContextChanged", ex)
        End Try
    End Sub
End Class
