Imports System.Threading
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The shell's year choice and the period catalogue (slice 0086 split out of KbotForm.vb; slice 0097-03 moved the year drop-down
''' into the caption bar). The catalogue (year / source) comes from /api/auth/periods. Slice 0133-01: the source and the program
''' are NOT chosen here -- they come from the subunit (KbotForm.Subunit.vb).
''' </summary>
Partial Public Class KbotForm

    ' The year chosen in the caption bar (Nothing = not read yet).
    Private Function AnulAles() As Integer?
        Dim key As String = capBar.GetSelectorKey(KBotCaptionBar.SelectorYear)
        Dim an As Integer
        Return If(Integer.TryParse(key, an), CType(an, Integer?), Nothing)
    End Function

    ''' <summary>
    ''' Puts «Toate» in force (a new sort of the tree starts from every source). The caller reloads the tree.
    ''' </summary>
    Private Sub PuneSursaPeToate()
        ApplySubunitChoice(0)
    End Sub

    ''' <summary>
    ''' Fetches the year / source catalogue of the current database, fills the year selector (the highest year selected),
    ''' reads the subunits and puts the first choice in force. A read failure does not block the window.
    ''' </summary>
    Private Async Function LoadPeriodsAsync() As Task
        Try
            Try
                _state.Periods = Await _authApi.GetPeriodsAsync(_session.Token, _session.DbName, CancellationToken.None)
            Catch ex As Exception
                ' The window is not blocked, but nothing is swallowed silently: the operator is
                ' told WHY the selectors are missing (the server's Romanian message, not
                ' raw JSON). The full detail goes to the shell's error log, not the FOREXE console.
                GlobalErrorLog.Write("MainForm.LoadPeriodsAsync.GetPeriods", ex)
                capBar.ClearSelector(KBotCaptionBar.SelectorYear)
                KBotMessage.Show(Me,
                    "Nu s-au putut citi perioadele (an/SS): " & ex.Message,
                    "Perioade", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End Try

            If _state.Periods Is Nothing OrElse _state.Periods.Count = 0 Then
                ' The unit has no configured periods -- not an error, a missing configuration.
                ' The bar without the selectors shows it; it is not the FOREXE console's business.
                capBar.ClearSelector(KBotCaptionBar.SelectorYear)
                Return
            End If

            Dim years As List(Of Integer) = _state.Periods.Select(Function(p) p.AN).Distinct().OrderByDescending(Function(y) y).ToList()
            ' The highest year is the first one, and the one selected.
            capBar.SetSelectorItems(KBotCaptionBar.SelectorYear,
                years.Select(Function(y) New KeyValuePair(Of String, String)(CStr(y), CStr(y))),
                CStr(years(0)))

            If Not Await ReadSubunitsAsync().ConfigureAwait(True) Then
                KBotMessage.Show(Me,
                    "Lista de subunități nu a putut fi citită, așa că se văd toate sursele. Detalii în jurnalul de erori.",
                    "Subunități", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            ApplySubunitChoice(FirstWish())
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.LoadPeriodsAsync", ex)
            Throw
        End Try
    End Function

    ' Fire-and-forget: remembering the SS must not block the user; a failure is logged.
    ' Async Sub with try/catch = cannot bring the application down.
    Private Async Sub PersistLastSs(ss As String)
        Try
            Await _authApi.SaveLastSsAsync(_session.Token, ss, CancellationToken.None)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.PersistLastSs", ex)
        End Try
    End Sub

    ' The operator picked another year or subunit in the caption bar. A year change keeps the choice when the new year has it
    ' and RE-READS the tree: the year is a server-side filter, so the old data is no longer valid. The unit selector is handled
    ' in KbotForm.Units.vb.
    Private Async Sub CapBar_PeriodChanged(sender As Object, e As CaptionSelectorChangedEventArgs) Handles capBar.SelectorChanged
        Try
            If e Is Nothing OrElse _schimbaUnitatea Then Return
            Select Case e.Selector
                Case KBotCaptionBar.SelectorYear
                    ' Slice 0097-18: an open page with unsaved work may keep the year as it is (the selector has not moved yet).
                    Dim k_mayChange As Boolean
                    Try
                        k_mayChange = Await ConfirmContextChangeAsync(ContextKinds.Year).ConfigureAwait(True)
                    Catch ex As Exception
                        GlobalErrorLog.Write("MainForm.CapBar_PeriodChanged.Confirm", ex)
                        KBotMessage.Show(Me, "Anul nu a putut fi schimbat. Detalii în jurnalul de erori.",
                                         "Schimbă anul", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End Try
                    If Not k_mayChange Then Return
                    capBar.SetSelectorKey(KBotCaptionBar.SelectorYear, e.Key)
                    ' Slice 0097-18: the windows hear the year when the tree of that year is read too.
                    Using k_hold As IDisposable = _session.HoldEvents()
                        ApplySubunitChoice(CurrentWish())
                        Await LoadTreeAsync()
                    End Using
                Case KBotCaptionBar.SelectorSubunit
                    ' Slice AV01-06: the «Plan de conturi» window moves its own selector once the pick went through.
                    Await OnSubunitPickedAsync(e.Key)
            End Select
        Catch ex As Exception
            ' UI boundary: a handler cannot re-throw (it would bring the process down) -- log and swallow.
            GlobalErrorLog.Write("MainForm.CapBar_PeriodChanged", ex)
            KBotMessage.Show(Me, "Schimbarea din bara de titlu nu a putut fi făcută. Detalii în jurnalul de erori.",
                             "Bara de titlu", MessageBoxButtons.OK, MessageBoxIcon.Warning)   ' slice 0097-20: never a silent failure
        End Try
    End Sub
End Class
