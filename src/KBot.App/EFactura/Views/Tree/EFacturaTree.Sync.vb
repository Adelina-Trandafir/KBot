Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 03EF-16: «Actualizează» of the footer, the update from ANAF (moved out of FacturiCumparareView).
Partial Public Class EFacturaTree

    ' ── «Actualizeaza»: the footer of the tree (slice 00EF-33; the caption and the icon are those of the angajament tree, slice 0114-17) ──

    Friend Const FooterIdleText As String = "Actualizează"
    Private Const SyncCaption As String = "Sincronizează facturi primite"
    Private Const SyncBatch As Integer = 20

    ' The rows of the popup's list, and the days each one stands for (the first is the usual one).
    Private Shared ReadOnly SyncDayChoices As Integer() = {7, 15, 30, 45, 60}

    Private Sub Tree_FooterRightIconClicked(e As MouseEventArgs) Handles tree.FooterRightIconClicked
        OpenSyncPopup()
    End Sub

    Private Const MenuZileCombo As String = "zile_combo"
    Private Const MenuZileText As String = "zile_text"
    Private Const MenuServer As String = "server"

    ' The button of the footer opens the standard popup menu with two input rows: a list of the preset periods (picking one starts the
    ' update) and a box for a number of days (Enter starts it). UI boundary: logs and swallows.
    Private Sub OpenSyncPopup()
        Try
            If _api Is Nothing OrElse _syncing Then Return
            If CustomPopup.ClosedJustNow Then Return
            Dim k_band As Rectangle = tree.FooterBandRect
            If k_band.IsEmpty Then Return
            Dim k_menu As CustomPopup = BuildSyncMenu()
            ' Over the button: above the footer, its right edge on the button's right edge.
            Dim k_icon As Rectangle = tree.FooterRightIconRect
            k_menu.ShowAboveRightAligned(tree, k_band, If(k_icon.IsEmpty, k_band.Right, k_icon.Right))
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.OpenSyncPopup", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Slice 03EF-01: the same popup, opened by the ribbon button «Sincronizeaza facturi primite»: just under the button
    ''' (<paramref name="k_rect"/> is the button in the client coordinates of <paramref name="k_anchor"/>, the ribbon). UI boundary: logs and swallows.
    ''' </summary>
    Friend Sub OpenSyncPopup(k_anchor As Control, k_rect As Rectangle)
        Try
            ArgumentNullException.ThrowIfNull(k_anchor)
            If _api Is Nothing OrElse _syncing Then Return
            If CustomPopup.ClosedJustNow OrElse k_rect.IsEmpty Then Return
            BuildSyncMenu().ShowBelow(k_anchor, k_rect)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.OpenSyncPopup", ex)
        End Try
    End Sub

    ' The popup of the update: two ANAF rows (the preset periods, a number of days), a separator, then the re-read from the K-BOT server.
    Private Function BuildSyncMenu() As CustomPopup
        Dim k_combo As CustomPopupItem = CustomPopupItem.Combo(MenuZileCombo, "Perioada de adus",
            SyncDayChoices.Select(Function(k_d) $"Ultimele {k_d.ToString(CultureInfo.InvariantCulture)} zile"))
        k_combo.Image = My.Resources.Resources.anaf
        Dim k_text As CustomPopupItem = CustomPopupItem.TextInput(MenuZileText, "Între 1 și 60 de zile", "Între 1 și 60 de zile", 2, True)
        k_text.Image = My.Resources.Resources.anaf
        ' Under the two ANAF rows, a separator, then the other way to update: read the list again from the K-BOT server.
        Dim k_items As New List(Of CustomPopupItem) From {
            k_combo, k_text, CustomPopupItem.Separator(),
            New CustomPopupItem(MenuServer, "Sincronizează cu serverul", My.Resources.Resources.refresh)}
        Dim k_menu As New CustomPopup(k_items) With {.IconBarSide = PopupIconBarSide.Right}   ' bar and text on the right, by the button
        AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) SyncMenuAnswered(k_args.Item)
        Return k_menu
    End Function

    ' The answer of the popup: the list (a preset period) or the box (days written by hand).
    Private Sub SyncMenuAnswered(k_item As CustomPopupItem)
        If String.Equals(k_item.Key, MenuZileCombo, StringComparison.Ordinal) Then
            PickedDays(k_item.ComboSelectedIndex)
        ElseIf String.Equals(k_item.Key, MenuZileText, StringComparison.Ordinal) Then
            TypedDays(k_item.InputText)
        ElseIf String.Equals(k_item.Key, MenuServer, StringComparison.Ordinal) Then
            ReloadFromServer()
        Else
            Throw New ArgumentException($"Rând necunoscut în meniul de actualizare: {k_item.Key}", NameOf(k_item))
        End If
    End Sub

    ' «Sincronizează cu serverul»: the list is read again from the K-BOT server (what ANAF brought is already there); the shown
    ' invoice stays shown. UI boundary (async Sub): LoadAsync tells the operator of a failure itself.
    Private Async Sub ReloadFromServer()
        Try
            If _syncing Then Return
            Await LoadAsync(_idDdf).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.ReloadFromServer", ex)
        End Try
    End Sub

    ' The list: the row is one of the preset periods. UI boundary (async Sub): logs and swallows.
    Private Async Sub PickedDays(k_index As Integer)
        Try
            Dim k_days As Integer = SyncDayChoices(Math.Max(0, Math.Min(SyncDayChoices.Length - 1, k_index)))
            Await SyncFromAnafAsync(k_days).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.PickedDays", ex)
            If Not IsDisposed Then
                KBotMessage.Show(FindForm(), "Sincronizarea facturilor primite nu a putut fi dusă la capăt. Detalii în jurnalul de erori.",
                                 SyncCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    ' The box: Enter with a number of days. Empty or out of 1-60 = nothing starts, the operator is told. UI boundary: logs and swallows.
    Private Async Sub TypedDays(k_text As String)
        Try
            Dim k_days As Integer
            If Not Integer.TryParse(k_text, NumberStyles.None, CultureInfo.InvariantCulture, k_days) OrElse k_days < 1 OrElse k_days > 60 Then
                KBotMessage.Show(FindForm(), "Numărul de zile trebuie să fie între 1 și 60.", SyncCaption,
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Await SyncFromAnafAsync(k_days).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.TypedDays", ex)
            If Not IsDisposed Then
                KBotMessage.Show(FindForm(), "Sincronizarea facturilor primite nu a putut fi dusă la capăt. Detalii în jurnalul de erori.",
                                 SyncCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Friend Sub SetSyncStatus(k_text As String, k_footer As String)
        If IsDisposed Then Return
        tree.FooterCaption = k_footer
        tree.Invalidate()
        RaiseEvent SyncStatus(k_text)
    End Sub

    ''' <summary>
    ''' Brings the received invoices of the last <paramref name="k_days"/> days (1 to 60) from ANAF, a batch at a time, until the server
    ''' says nothing is left; the progress is the footer's caption (and <see cref="SyncStatus"/>), then the list is read again when
    ''' something was added, and the end tells what came: a window with the NEW invoices, or «Nu există facturi noi pe serverul ANAF.».
    ''' The server skips what it already has, so it can be run again and again. One at a time (a second call returns at once).
    ''' A failure is logged and thrown to the caller.
    ''' </summary>
    Friend Async Function SyncFromAnafAsync(k_days As Integer) As Task
        Try
            If k_days < 1 OrElse k_days > 60 Then Throw New ArgumentOutOfRangeException(NameOf(k_days), "Zile între 1 și 60.")
            If _api Is Nothing OrElse _syncing Then Return
            _syncing = True
            Try
                Dim k_problems As New List(Of String)()
                Dim k_done As Integer
                Dim k_total As Integer
                Dim k_added As Boolean
                Dim k_addedCount As Integer
                ' What is new = what was not in the list before: the list is read first if it never was.
                If Not _listLoaded Then Await LoadAsync(_idDdf).ConfigureAwait(True)
                Dim k_before As New HashSet(Of Integer)(_items.Select(Function(k_x) k_x.IdPrimita))
                Dim k_baseline As Boolean = _listLoaded
                SetSyncStatus("Se citește lista de mesaje de la ANAF…", "Se citește lista de la ANAF…")
                Do
                    Dim k_answer As EFacturaSincronizare = Await _gate.RunAsync(
                        Function() _api.SyncPrimiteAsync(k_days, SyncBatch, _cts.Token)).ConfigureAwait(True)
                    If IsDisposed Then Return
                    If k_total = 0 Then k_total = k_answer.Adaugate + k_answer.Ramase + k_answer.Erori.Count
                    k_done += k_answer.Adaugate + k_answer.Erori.Count
                    If k_answer.Adaugate > 0 Then k_added = True
                    k_addedCount += k_answer.Adaugate
                    k_problems.AddRange(k_answer.Erori)
                    If k_total > 0 Then
                        Dim k_of As String = $"{Math.Min(k_done, k_total).ToString(CultureInfo.CurrentCulture)} din {k_total.ToString(CultureInfo.CurrentCulture)}"
                        SetSyncStatus("Se aduc facturile de la ANAF… " & k_of, "Se aduc… " & k_of)
                    End If
                    ' Stop when nothing is left, or when a whole batch brought nothing (the same messages would come back forever).
                    If k_answer.Ramase = 0 OrElse k_answer.Adaugate = 0 Then Exit Do
                Loop
                SetSyncStatus(If(k_problems.Count = 0, "Facturile primite sunt la zi.",
                                 "Sincronizarea s-a încheiat, dar unele mesaje nu au putut fi citite."), FooterIdleText)
                If k_added Then Await LoadAsync(_idDdf).ConfigureAwait(True)
                If IsDisposed Then Return
                If k_problems.Count > 0 Then
                    KBotMessage.Show(FindForm(), "Nu s-au putut citi:" & vbLf & String.Join(vbLf, k_problems.Take(4)) &
                                     If(k_problems.Count > 4, vbLf & "…", String.Empty),
                                     SyncCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                ShowSyncResult(k_added, k_addedCount, k_baseline, k_before, k_problems.Count > 0)
            Finally
                _syncing = False
                If Not IsDisposed Then tree.FooterCaption = FooterIdleText
            End Try
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            If Not IsDisposed Then
                If NoMessagesAnswer(ex.Message) Then
                    ' ANAF answers «there are no messages in the last N days» as an error text: that is NOT a problem, only news
                    ' (operator, 15.10.2026) -- an info message, nothing in the error log.
                    RaiseEvent SyncStatus("Facturile primite sunt la zi.")
                    KBotMessage.Show(FindForm(), "Nu există facturi noi pe serverul ANAF.", SyncCaption,
                                     MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    GlobalErrorLog.Write("EFacturaTree.SyncFromAnafAsync", ex)
                    RaiseEvent SyncStatus("Sincronizarea s-a oprit.")
                    KBotMessage.Show(FindForm(), ex.Message, SyncCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                GlobalErrorLog.Write("EFacturaTree.SyncFromAnafAsync", ex)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.SyncFromAnafAsync", ex)
            If Not IsDisposed Then RaiseEvent SyncStatus("Sincronizarea s-a oprit.")
            Throw
        End Try
    End Function

    ' ANAF's text for «no messages in the period» («Nu exista mesaje in ultimele N zile pentru cif=...»), in any case or with diacritics.
    Private Shared Function NoMessagesAnswer(k_text As String) As Boolean
        Return Not String.IsNullOrEmpty(k_text) AndAlso
               Regex.IsMatch(k_text, "nu\s+exist\w*\s+mesaje", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    End Function

    ' What the end of an update tells: a window with the NEW invoices (those not in the list before), or an info message. Nothing new
    ' and no unreadable message = «Nu există facturi noi pe serverul ANAF.»; brought but not in this list (another year than the one
    ' chosen in K-BOT, or the list could not be compared) = a message with the count.
    Private Sub ShowSyncResult(k_added As Boolean, k_addedCount As Integer, k_baseline As Boolean,
                               k_before As HashSet(Of Integer), k_hadProblems As Boolean)
        If Not k_added Then
            If Not k_hadProblems Then
                KBotMessage.Show(FindForm(), "Nu există facturi noi pe serverul ANAF.", SyncCaption,
                                 MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Return
        End If
        Dim k_new As List(Of EFacturaPrimita) = If(k_baseline,
            _items.Where(Function(k_x) Not k_before.Contains(k_x.IdPrimita)).ToList(), New List(Of EFacturaPrimita)())
        If k_new.Count = 0 Then
            KBotMessage.Show(FindForm(), $"S-au descărcat {k_addedCount.ToString(CultureInfo.CurrentCulture)} facturi noi de la ANAF" &
                             If(k_baseline, ", dar nu sunt din anul ales în K-BOT.", "."),
                             SyncCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ' Known to be new for the rest of the session: the header menu can show only them.
        For Each k_x As EFacturaPrimita In k_new
            _newIds.Add(k_x.IdPrimita)
        Next
        ' The same sentence the window shows is kept in the operator's message log (nothing the operator read is lost).
        OperatorLog.Write("EFacturaTree.SyncFromAnafAsync", SyncCaption,
                          $"S-au descărcat {k_new.Count.ToString(CultureInfo.CurrentCulture)} facturi noi: " &
                          String.Join(", ", k_new.Take(20).Select(Function(k_x) $"{k_x.NrFact} ({k_x.Furnizor})")),
                          KBotLogLevel.Info)
        Using k_dialog As New SincronizareNoiForm(k_new)
            k_dialog.ShowDialog(FindForm())
        End Using
    End Sub

    ' ── One long work at a time, shown in the footer (also «Preia din Access» / «Trimite in Access» of the received invoices) ──

    Friend ReadOnly Property Working As Boolean
        Get
            Return _syncing
        End Get
    End Property

    Friend Sub BeginWork()
        _syncing = True
    End Sub

    Friend Sub EndWork()
        _syncing = False
        If Not IsDisposed Then tree.FooterCaption = FooterIdleText
    End Sub

    Friend Sub ReportStatus(k_text As String)
        RaiseEvent SyncStatus(k_text)
    End Sub

End Class
