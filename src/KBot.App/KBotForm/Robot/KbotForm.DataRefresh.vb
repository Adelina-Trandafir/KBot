Option Strict On
Imports System.Threading
Imports KBot.Common

''' <summary>
''' Slice AV23-01: every download from FOREXE, whatever started it, brings every open screen up to date. All of them run as tasks of the
''' robot queue and all of them write through the server, so one place is enough: <see cref="DataChangeBus"/> says what a write touched, the
''' end of the queue task says when to look again. A download added later is covered as long as it goes through the queue and its write route
''' has a rule in <see cref="DataChangeBus.Classify"/>.
''' What is NOT reloaded on purpose: the editors (DDF, ordonantare, asociere, nota CAB) -- a reload would throw away what the operator typed.
''' </summary>
Partial Public Class KbotForm

    ' Writes announced by the bus (the DataKinds bits) since the running queue task started. Written from any thread.
    Private _pendingKinds As Integer
    ' Counts the announced writes; _treeSeenWrites is its value when the tree on screen was asked for (LoadTreeAsync). Different = the tree is behind.
    Private _dataWrites As Integer
    Private _treeSeenWrites As Integer
    ' The queue task being followed; 0 = none.
    Private _refreshTaskId As Integer

    ' Called from BindRobotQueue / UnbindRobotQueue: the bus is static, so the handler must be taken off when the shell closes.
    Private Sub BindDataRefresh()
        AddHandler DataChangeBus.Changed, AddressOf DataRefresh_Changed
        AddHandler _robotQueue.Changed, AddressOf DataRefresh_QueueChanged
    End Sub

    Private Sub UnbindDataRefresh()
        RemoveHandler DataChangeBus.Changed, AddressOf DataRefresh_Changed
        RemoveHandler _robotQueue.Changed, AddressOf DataRefresh_QueueChanged
    End Sub

    ' Raised on whatever thread finished the request: counts, and touches no control from here.
    Private Sub DataRefresh_Changed(sender As Object, e As DataChangedEventArgs)
        Try
            Interlocked.Or(_pendingKinds, CInt(e.Kinds))
            Interlocked.Increment(_dataWrites)
            ' A budget saved or a classification added in «Clasificatii» (by hand, outside the queue) changes K-BOT's budget column of the summary lists.
            If (e.Kinds And DataKinds.Buget) <> DataKinds.None AndAlso Not IsDisposed AndAlso IsHandleCreated Then
                BeginInvoke(New Action(AddressOf RefreshSumarViews))
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DataRefresh_Changed", ex)
        End Try
    End Sub

    ' A new task starts with a clean slate (a write made outside the queue has its own refresh); when it ends, the screens are told.
    Private Sub DataRefresh_QueueChanged(sender As Object, e As EventArgs)
        Try
            If IsDisposed OrElse Disposing Then Return
            Dim k_current As RobotQueue.RobotTask = _robotQueue.Current
            If k_current IsNot Nothing Then
                If k_current.Id <> _refreshTaskId Then
                    _refreshTaskId = k_current.Id
                    Interlocked.Exchange(_pendingKinds, 0)
                End If
                Return
            End If
            If _refreshTaskId = 0 Then Return
            _refreshTaskId = 0
            Dim k_kinds As DataKinds = CType(Interlocked.Exchange(_pendingKinds, 0), DataKinds)
            ' Posted, so the queue can start its next task meanwhile.
            If k_kinds <> DataKinds.None AndAlso IsHandleCreated Then BeginInvoke(New Action(Sub() RefreshOpenScreens(k_kinds)))
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DataRefresh_QueueChanged", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): logs and swallows; each screen shows its own failure.
    Private Async Sub RefreshOpenScreens(k_kinds As DataKinds)
        Try
            If IsDisposed OrElse Disposing Then Return

            ' The ingest of an angajament has already reloaded the tree (and with it the view on screen): not twice. A download that did
            ' not (bank statements, an operation only noted from the FOREXE page, ...) gets it here.
            If Volatile.Read(_dataWrites) <> _treeSeenWrites Then
                Await LoadTreeAsync(pastreazaSelectia:=True)
                KeRobot.AnuntaDateSchimbate(String.Empty)   ' the E-Factura reception pages, whatever angajament they are on
            End If

            If (k_kinds And DataKinds.Plati) <> DataKinds.None AndAlso
               _extraseForm IsNot Nothing AndAlso Not _extraseForm.IsDisposed Then _extraseForm.Reincarca()

            ' Last: this one asks the server with a POST, which waits while the next robot task runs.
            RefreshSumarViews()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.RefreshOpenScreens", ex)
        End Try
    End Sub

    ' The summary lists that exist now read K-BOT's figures again. Also called after a save made by hand, outside the robot queue, that
    ' changes them (the receptie links, the rebuild from the history, «Reanalizeaza rezervarile», a budget). Async Sub on purpose: nobody waits
    ' behind a request the robot may hold.
    Private Async Sub RefreshSumarViews()
        Try
            For Each k_view As SumarAngajamenteView In VederileSumarAngajamente()
                Await k_view.RefreshKbotAsync()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.RefreshSumarViews", ex)
        End Try
    End Sub

End Class
