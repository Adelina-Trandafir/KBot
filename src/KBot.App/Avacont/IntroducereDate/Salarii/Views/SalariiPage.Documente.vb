Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV03-06: the two bars of the page, with the accounting documents of the pay roll on screen. On top: «Angajamente» and, on the right, the ANG
' documents. Under the ANG grid, beside the list of kinds: the documents of the kind shown. A document is a button (number and date) with a menu:
' modify, delete. The «+» at the right end of each bar adds a document of that kind.
Partial Public Class SalariiPage

    ' The operations view (.Operatii.vb: «Stat Salarii» / «Operatii Contabile», the grids filled with operations) is kept but put away
    ' (operator, 30.11.2026): True brings it back.
    Private Shared ReadOnly OperationsViewEnabled As Boolean = False

    Private Const KeyPlus As String = "plus"
    Private Const MenuModify As String = "modifica"
    Private Const MenuDelete As String = "sterge"

    ' What was read about the documents of the pay roll on screen, by kind.
    Private ReadOnly _docs As New Dictionary(Of String, SalariiDocumente)(StringComparer.Ordinal)
    Private ReadOnly _docsLoading As New HashSet(Of String)(StringComparer.Ordinal)
    ' Goes up with every other pay roll: an answer asked for before is dropped.
    Private _docsVersion As Integer
    ' The bar whose «+» shows its tooltip now.
    Private _plusTip As KBotNavList

    Private Function SavedStat() As Integer?
        If _stat Is Nothing Then Return Nothing
        Return _stat.Antet.IdStat
    End Function

    ' ── What the bars show ──────────────────────────────────────────────────────

    ' Another pay roll (or none): what was read about documents is no longer about it.
    Private Sub ForgetDocuments()
        _docsVersion += 1
        _docs.Clear()
        _docsLoading.Clear()
    End Sub

    Private Sub LoadDocumentBars()
        ShowBar(navDocAng, KindAng)
        ShowBar(navDocFel, _fel)
        LoadDocuments(KindAng)
        LoadDocuments(_fel)
    End Sub

    Private Sub ShowBar(k_nav As KBotNavList, k_kind As String)
        HidePlusTip()
        k_nav.ClearSelection()
        k_nav.Items.Clear()
        Dim k_data As SalariiDocumente = Nothing
        If SavedStat().HasValue AndAlso _docs.TryGetValue(k_kind, k_data) Then
            For Each k_document As SalariiDocument In k_data.Documente
                k_nav.AddItem(DocumentKey(k_document), String.Format(CultureInfo.InvariantCulture, "{0} - {1:dd.MM.yyyy}",
                                                                     k_document.Numar, k_document.Data), KBotNavAlign.Far)
            Next
        End If
        ' Added last, so it stays at the right end; as wide as its picture.
        k_nav.Items.Add(New KBotNavItem(KeyPlus, String.Empty, KBotNavAlign.Far) With {.Image = Icon(KeyPlus), .AutoSize = True})
        EnableBar(k_nav)
    End Sub

    ' The documents while nothing is being done; «+» once a pay roll is on screen, and only while there is something to add.
    Private Sub EnableBar(k_nav As KBotNavList)
        Dim k_kind As String = If(ReferenceEquals(k_nav, navDocAng), KindAng, _fel)
        For Each k_item As KBotNavItem In k_nav.Items
            k_nav.SetItemEnabled(k_item.Key, Not _busy AndAlso (_stat IsNot Nothing OrElse k_item.Key <> KeyPlus))
            If k_item.Key = KeyPlus Then k_nav.SetItemVisible(KeyPlus, PlusShown(k_kind))
        Next
    End Sub

    ' «+» is gone once every row of the kind has all its operations (operator, 30.11.2026), and while that is being read. A new or changed pay roll
    ' shows it (saving it may bring rows to book), and so does one whose documents could not be read.
    Private Function PlusShown(k_kind As String) As Boolean
        If Not SavedStat().HasValue OrElse _dirty Then Return True
        Dim k_data As SalariiDocumente = Nothing
        If _docs.TryGetValue(k_kind, k_data) Then Return k_data.Nou.Count > 0
        Return Not _docsLoading.Contains(k_kind)
    End Function

    ' The bar (or bars) of a kind, after what is known about it changed.
    Private Sub RefreshBar(k_kind As String)
        If String.Equals(k_kind, KindAng, StringComparison.Ordinal) Then EnableBar(navDocAng)
        If String.Equals(k_kind, _fel, StringComparison.Ordinal) Then EnableBar(navDocFel)
    End Sub

    ' Reads the documents of a kind of the saved pay roll on screen, once. UI boundary: started without await.
    Private Async Sub LoadDocuments(k_kind As String)
        Dim k_version As Integer = _docsVersion
        Try
            Dim k_id As Integer? = SavedStat()
            If Not _bound OrElse Not k_id.HasValue OrElse _docs.ContainsKey(k_kind) OrElse Not _docsLoading.Add(k_kind) Then Return
            Try
                RefreshBar(k_kind)
                Dim k_stat As Integer = k_id.Value
                Dim k_data As SalariiDocumente = Await _gate.RunAsync(
                    Function() _api.GetDocumenteSalariiAsync(k_stat, k_kind, _session.An, CancellationToken.None)).ConfigureAwait(True)
                If IsDisposed OrElse k_version <> _docsVersion Then Return
                _docs(k_kind) = k_data
                If String.Equals(k_kind, KindAng, StringComparison.Ordinal) Then ShowBar(navDocAng, KindAng)
                If String.Equals(k_kind, _fel, StringComparison.Ordinal) Then ShowBar(navDocFel, _fel)
            Finally
                If Not IsDisposed AndAlso k_version = _docsVersion Then
                    _docsLoading.Remove(k_kind)
                    RefreshBar(k_kind)
                End If
            End Try
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.LoadDocuments", ex)
            If Not IsDisposed AndAlso k_version = _docsVersion Then SetStatus(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.LoadDocuments", ex)
            If Not IsDisposed AndAlso k_version = _docsVersion Then SetStatus("Documentele nu au putut fi citite. Detalii în jurnalul de erori.")
        End Try
    End Sub

    ' ── Clicks ──────────────────────────────────────────────────────────────────

    ' UI boundary (event handler): «Angajamente» is the title of the top bar; a click goes to its grid.
    Private Sub NavAng_MouseUp(sender As Object, e As MouseEventArgs) Handles navAng.MouseUp
        Try
            If gridAng.Enabled Then gridAng.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavAng_MouseUp", ex)
        End Try
    End Sub

    Private Sub NavDocAng_SelectionChanged(k_key As String) Handles navDocAng.SelectionChanged
        BarClicked(navDocAng, KindAng, k_key)
    End Sub

    Private Sub NavDocFel_SelectionChanged(k_key As String) Handles navDocFel.SelectionChanged
        BarClicked(navDocFel, _fel, k_key)
    End Sub

    ' UI boundary (event handler): the buttons of a bar are actions, none of them stays chosen.
    Private Sub BarClicked(k_nav As KBotNavList, k_kind As String, k_key As String)
        Try
            If String.IsNullOrEmpty(k_key) Then Return
            HidePlusTip()
            If _busy Then
                k_nav.ClearSelection()
                Return
            End If
            If String.Equals(k_key, KeyPlus, StringComparison.Ordinal) Then
                BeginInvoke(New Action(Sub() AddDocument(k_nav, k_kind)))   ' after the click is over
                Return
            End If
            Dim k_data As SalariiDocumente = Nothing
            If Not _docs.TryGetValue(k_kind, k_data) Then Return
            Dim k_document As SalariiDocument = k_data.Documente.FirstOrDefault(
                Function(k_d) String.Equals(DocumentKey(k_d), k_key, StringComparison.Ordinal))
            If k_document Is Nothing Then Return
            ShowDocumentMenu(k_nav, k_kind, k_document.IdDocument)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.BarClicked", ex)
        End Try
    End Sub

    Private Sub ShowDocumentMenu(k_nav As KBotNavList, k_kind As String, k_idDocument As Integer)
        Dim k_items As New List(Of CustomPopupItem) From {
            New CustomPopupItem(MenuModify, "Modifică document"), New CustomPopupItem(MenuDelete, "Șterge document")}
        Dim k_menu As New CustomPopup(k_items)
        AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) DocumentMenuClicked(k_args.Item.Key, k_kind, k_idDocument)
        AddHandler k_menu.FormClosed, Sub(k_sender As Object, k_args As FormClosedEventArgs) ReleaseBar(k_nav)
        k_menu.ShowAt(k_nav, Control.MousePosition)
    End Sub

    ' UI boundary (menu closed).
    Private Sub ReleaseBar(k_nav As KBotNavList)
        Try
            If Not IsDisposed Then k_nav.ClearSelection()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ReleaseBar", ex)
        End Try
    End Sub

    ' UI boundary (menu click): the action starts once the menu is gone.
    Private Sub DocumentMenuClicked(k_action As String, k_kind As String, k_idDocument As Integer)
        Try
            If String.Equals(k_action, MenuModify, StringComparison.Ordinal) Then
                BeginInvoke(New Action(Sub() ModifyDocument(k_kind, k_idDocument)))
            ElseIf String.Equals(k_action, MenuDelete, StringComparison.Ordinal) Then
                BeginInvoke(New Action(Sub() DeleteDocument(k_kind, k_idDocument)))
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.DocumentMenuClicked", ex)
        End Try
    End Sub

    ' ── The tooltip of «+» ──────────────────────────────────────────────────────

    ' UI boundary (event handler).
    Private Sub NavDoc_MouseMove(sender As Object, e As MouseEventArgs) Handles navDocAng.MouseMove, navDocFel.MouseMove
        Try
            Dim k_nav As KBotNavList = DirectCast(sender, KBotNavList)
            If Not String.Equals(k_nav.ItemKeyAt(e.Location), KeyPlus, StringComparison.Ordinal) Then
                HidePlusTip()
            ElseIf Not ReferenceEquals(_plusTip, k_nav) Then
                _plusTip = k_nav
                Dim k_kind As String = If(ReferenceEquals(k_nav, navDocAng), KindAng, _fel)
                tips.ShowAt(k_nav, New KBotToolTipContent() With {.Text = "Document nou: " & KindName(k_kind)},
                            k_nav.PointToScreen(New Point(e.X, k_nav.Height)))
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavDoc_MouseMove", ex)
        End Try
    End Sub

    ' UI boundary (event handler).
    Private Sub NavDoc_MouseLeave(sender As Object, e As EventArgs) Handles navDocAng.MouseLeave, navDocFel.MouseLeave
        Try
            HidePlusTip()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NavDoc_MouseLeave", ex)
        End Try
    End Sub

    Private Sub HidePlusTip()
        If _plusTip Is Nothing Then Return
        _plusTip = Nothing
        tips.HideNow()
    End Sub

    ' ── Add, modify, delete ─────────────────────────────────────────────────────

    ' A document works on the saved pay roll: unsaved work is asked about first. Nothing = do not go on.
    Private Async Function SavedStatForActionAsync() As Task(Of Integer?)
        If Not _bound OrElse _busy OrElse _stat Is Nothing Then Return Nothing
        Dim k_before As Integer? = _stat.Antet.IdStat
        FlushTyped()
        If Not Await CommitAsync().ConfigureAwait(True) OrElse IsDisposed OrElse _busy Then Return Nothing
        ' «Nu» to the question: the changes were given up and the saved pay roll comes back as it is.
        If _stat Is Nothing AndAlso k_before.HasValue Then Await OpenStatAsync(k_before.Value).ConfigureAwait(True)
        Return SavedStat()
    End Function

    ' The documents of a kind as they are now.
    Private Async Function ReadDocumentsAsync(k_idStat As Integer, k_kind As String) As Task(Of SalariiDocumente)
        SetBusy(True)
        Try
            Return Await _gate.RunAsync(
                Function() _api.GetDocumenteSalariiAsync(k_idStat, k_kind, _session.An, CancellationToken.None)).ConfigureAwait(True)
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    Private Function DocumentTitle(k_kind As String) As String
        If _stat Is Nothing Then Return KindName(k_kind)
        Dim k_header As SalariiAntet = _stat.Antet
        Dim k_entry As SalariiStatArbore = EntryOf(k_header.IdStat.GetValueOrDefault())
        Dim k_text As String = If(k_entry Is Nothing, k_header.Explicatie, k_entry.Antet.Explicatie)
        Return $"{FormCode(k_header.ClsfF)} · {MonthCaption(k_header.Luna, k_header.An)} · {k_text} · {KindName(k_kind)}"
    End Function

    ' The box of a document; True = it was saved. k_document = Nothing for a new one.
    Private Function ShowDocumentBox(k_data As SalariiDocumente, k_kind As String, k_document As SalariiDocument) As Boolean
        Using k_box As New SalariiDocumentForm()
            k_box.Prepare(k_data, DocumentTitle(k_kind), _session.An, k_document)
            k_box.SaveDocument = Function(k_request) _gate.RunAsync(
                Function() If(k_request.IdDocument.HasValue,
                              _api.ModificaDocumentSalariiAsync(k_request, CancellationToken.None),
                              _api.AdaugaDocumentSalariiAsync(k_request, CancellationToken.None)))
            Return k_box.ShowDialog(FindForm()) = DialogResult.OK
        End Using
    End Function

    ' After a change in the accounting: the tree, the pay roll and its documents again, on the same article and kind.
    Private Async Function ReloadStatAsync(k_idStat As Integer) As Task
        Dim k_article As Integer = If(_articol Is Nothing, 0, _articol.Ids)
        Dim k_kind As String = _fel
        Await LoadContextAsync().ConfigureAwait(True)
        If IsDisposed Then Return
        Await OpenStatAsync(k_idStat).ConfigureAwait(True)
        If IsDisposed OrElse SavedStat().GetValueOrDefault() <> k_idStat Then Return
        For k_index As Integer = 0 To gridAng.Rows.Count - 1
            Dim k_found As SalariiArticol = TryCast(gridAng.Rows(k_index).Tag, SalariiArticol)
            If k_found Is Nothing OrElse k_found.Ids <> k_article Then Continue For
            gridAng.CurrentRowIndex = k_index
            SelectArticle(k_found)
            ShowFel(k_kind)
            Exit For
        Next
    End Function

    ' UI boundary: started without await.
    Private Async Sub AddDocument(k_nav As KBotNavList, k_kind As String)
        Try
            If IsDisposed Then Return
            k_nav.ClearSelection()
            Dim k_id As Integer? = Await SavedStatForActionAsync().ConfigureAwait(True)
            If Not k_id.HasValue Then Return
            Dim k_data As SalariiDocumente = Await ReadDocumentsAsync(k_id.Value, k_kind).ConfigureAwait(True)
            If IsDisposed Then Return
            If k_data.RefuzNou.Length > 0 Then
                KBotMessage.Show(Me, k_data.RefuzNou, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If k_data.Nou.Count = 0 Then
                KBotMessage.Show(Me, "Nu există înregistrări cărora le poți genera operații contabile!", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If Not ShowDocumentBox(k_data, k_kind, Nothing) Then
                RereadDocuments()
                Return
            End If
            Await ReloadStatAsync(k_id.Value).ConfigureAwait(True)
            If Not IsDisposed Then SetStatus("Documentul a fost adăugat.")
        Catch ex As Exception
            DocumentFailed("SalariiPage.AddDocument", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub ModifyDocument(k_kind As String, k_idDocument As Integer)
        Try
            If IsDisposed Then Return
            Dim k_id As Integer? = Await SavedStatForActionAsync().ConfigureAwait(True)
            If Not k_id.HasValue Then Return
            Dim k_data As SalariiDocumente = Await ReadDocumentsAsync(k_id.Value, k_kind).ConfigureAwait(True)
            If IsDisposed Then Return
            Dim k_document As SalariiDocument = k_data.Documente.FirstOrDefault(Function(k_d) k_d.IdDocument = k_idDocument)
            If k_document Is Nothing Then
                RereadDocuments()
                KBotMessage.Show(Me, "Documentul nu mai există.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If k_document.An <> _session.An Then
                KBotMessage.Show(Me, $"Documentul este din anul {k_document.An}. Alegeți anul respectiv ca an de lucru.", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not ShowDocumentBox(k_data, k_kind, k_document) Then
                RereadDocuments()
                Return
            End If
            Await ReloadStatAsync(k_id.Value).ConfigureAwait(True)
            If Not IsDisposed Then SetStatus("Documentul a fost modificat.")
        Catch ex As Exception
            DocumentFailed("SalariiPage.ModifyDocument", ex)
        End Try
    End Sub

    ' UI boundary: started without await.
    Private Async Sub DeleteDocument(k_kind As String, k_idDocument As Integer)
        Try
            If IsDisposed Then Return
            Dim k_id As Integer? = Await SavedStatForActionAsync().ConfigureAwait(True)
            If Not k_id.HasValue Then Return
            Dim k_data As SalariiDocumente = Await ReadDocumentsAsync(k_id.Value, k_kind).ConfigureAwait(True)
            If IsDisposed OrElse _stat Is Nothing Then Return
            Dim k_document As SalariiDocument = k_data.Documente.FirstOrDefault(Function(k_d) k_d.IdDocument = k_idDocument)
            If k_document Is Nothing Then
                RereadDocuments()
                KBotMessage.Show(Me, "Documentul nu mai există.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim k_month As String = String.Format(CultureInfo.InvariantCulture, "{0:00}/{1}", _stat.Antet.Luna, _stat.Antet.An)
            Dim k_question As String = $"Dorești ștergerea documentului contabil: {k_document.Numar} ștatul {k_month}?" & vbCrLf & vbCrLf &
                "!!!ATENȚIE!!! Ștergerea documentului selectat presupune și ștergerea operațiilor contabile asociate acestuia!"
            If KBotMessage.Show(Me, k_question, "CONFIRMARE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            If Not Await ChangeSavedAsync(Async Function() As Task(Of Boolean)
                                              Await _api.StergeDocumentSalariiAsync(k_idDocument, CancellationToken.None).ConfigureAwait(True)
                                              Return True
                                          End Function).ConfigureAwait(True) Then Return
            Await ReloadStatAsync(k_id.Value).ConfigureAwait(True)
            If Not IsDisposed Then SetStatus("Documentul a fost șters.")
        Catch ex As Exception
            DocumentFailed("SalariiPage.DeleteDocument", ex)
        End Try
    End Sub

    ' Nothing was saved from here, but the bars may be old (a box given up after an unclear answer, a document gone).
    Private Sub RereadDocuments()
        If IsDisposed Then Return
        ForgetDocuments()
        LoadDocumentBars()
    End Sub

    ' Transitively inside the boundaries above: logged, and told to the operator.
    Private Sub DocumentFailed(k_source As String, k_error As Exception)
        GlobalErrorLog.Write(k_source, k_error)
        If IsDisposed Then Return
        Dim k_message As String = If(TypeOf k_error Is ApiException, k_error.Message,
                                     "Operația nu a putut fi făcută. Detalii în jurnalul de erori.")
        SetStatus(k_message)
        KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Class
