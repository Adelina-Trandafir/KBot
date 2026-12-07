Option Strict On
Imports KBot.Common
Imports KBot.Controls

' Slice 0114-31: two ribbon items of the tab «Aplicatie CAB» that need more than a plain click.
'   - «Adaugare Angajament» (group «Adaugare»): one button that opens a popup under it with the two ways to start a new angajament,
'     «Creeaza in FOREXE» and «Creeaza in K-BOT» (the two buttons the group used to hold, with the same work behind them);
'   - «Documente de semnat» (group «Semnare»): shown only while the open unit has documents waiting for the signature of this login.
Partial Public Class AvacontMain

    Private Const KeyAdaugaAngajament As String = "angajament_adauga"
    Private Const KeyAngajamentKbot As String = "angajament_nou"
    Private Const KeyAngajamentForexe As String = "angajament_forexe"

    Private _adaugaPopup As CustomPopup

    ' Do the documents to sign exist for the open unit? Set by RefreshToSign; read by ApplyDirectorRibbon.
    Private _hasToSign As Boolean
    ' A newer refresh makes an older answer (another unit) stale.
    Private _toSignVersion As Integer

    ' ---- «Adaugare Angajament» ----------------------------------------------------------------------------------

    ' UI boundary (ribbon click): logs and swallows.
    Private Sub OpenAdaugaPopup()
        Try
            If _adaugaPopup IsNot Nothing AndAlso Not _adaugaPopup.IsDisposed Then
                _adaugaPopup.Close()
                Return
            End If
            Dim k_bounds As Rectangle = ribbon.ButtonScreenBounds(KeyAdaugaAngajament)
            If CustomPopup.ClosedJustNow OrElse k_bounds.IsEmpty Then Return
            _adaugaPopup = New CustomPopup() With {
                .Text = "Adăugare Angajament", .MinimumPopupWidth = 220, .MaximumPopupWidth = 260,
                .FontSizeOffset = 2.0F, .IconBarVisible = True}
            _adaugaPopup.Items.Add(New CustomPopupItem(KeyAngajamentForexe, "Creează în FOREXE", My.Resources.Resources.CAB))
            _adaugaPopup.Items.Add(New CustomPopupItem(KeyAngajamentKbot, "Creează în K-BOT", My.Resources.Resources.kbot_64))
            AddHandler _adaugaPopup.ItemClicked, AddressOf AdaugaPopup_ItemClicked
            _adaugaPopup.ShowBelow(ribbon, ribbon.RectangleToClient(k_bounds))
        Catch ex As Exception
            If _adaugaPopup IsNot Nothing AndAlso Not _adaugaPopup.IsDisposed Then _adaugaPopup.Dispose()
            GlobalErrorLog.Write("AvacontMain.OpenAdaugaPopup", ex)
        End Try
    End Sub

    Private Sub AdaugaPopup_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            Dim k_key As String = e.Item.Key
            ' After the popup has closed: the work opens windows of its own.
            BeginInvoke(New MethodInvoker(Sub() RunAdauga(k_key)))
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.AdaugaPopup_ItemClicked", ex)
        End Try
    End Sub

    ' The same road the two separate buttons took: they work on the shell, so it must be what is on screen.
    Private Sub RunAdauga(k_key As String)
        Try
            If IsDisposed Then Return
            If Not ShellEntries.Contains(k_key) Then Throw New ArgumentException($"Unknown entry of the add-angajament popup: '{k_key}'.", NameOf(k_key))
            If Not ShowShell() Then Return
            _kbot.RunMenuEntry(k_key)
            RaiseEvent TutorialSignal(SignalRibbonPrefix & k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.RunAdauga", ex)
        End Try
    End Sub

    ' ---- «Documente de semnat» ----------------------------------------------------------------------------------

    ''' <summary>
    ''' Asks the server what waits for the signature of this login in the open unit and shows / hides the ribbon button accordingly.
    ''' Called when the window opens, after a change of unit and after the list was closed. UI boundary (async Sub): logs and swallows.
    ''' </summary>
    Friend Async Sub RefreshToSign()
        Try
            If IsDisposed OrElse _kbot.IsDisposed Then Return
            If Not DirectorForm.AreListaDeSemnat(_session) Then Return
            _toSignVersion += 1
            Dim k_version As Integer = _toSignVersion
            Dim k_count As Integer = Await _kbot.CountToSignAsync().ConfigureAwait(True)
            If IsDisposed OrElse k_version <> _toSignVersion Then Return
            _hasToSign = k_count > 0
            ApplyDirectorRibbon()
        Catch ex As Exception
            GlobalErrorLog.Write("AvacontMain.RefreshToSign", ex)
        End Try
    End Sub

End Class
