Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

' Slice AV03-04: «Salveaza», «Renunta» and the question of unsaved work; AV03-06: «Stat nou», «Modifica denumire», «Sterge stat».
' After a save the saved pay roll stays on screen, read again.
Partial Public Class SalariiPage

    Private Const MesajIncert As String = "Rezultatul salvării este incert. Apăsați «Renunță» și deschideți din nou statul din arbore înainte de a relua."

    Private Async Function SaveAsync() As Task(Of Boolean)
        If Not _bound OrElse _stat Is Nothing OrElse _salvareIncerta Then Return False
        Dim k_waiting As Boolean = False
        Try
            ' An amount still being worked on is finished first; a refused one stops the save.
            If _calcul IsNot Nothing AndAlso Not _calcul.IsCompleted Then
                If Not Await _calcul.ConfigureAwait(True) Then Return False
            End If
            If IsDisposed OrElse _busy OrElse _stat Is Nothing Then Return False
            Dim k_loaded As SalariiStat = _stat
            ' The explanation is chosen in the box of a new pay roll and changed with «Modifica denumire».
            Dim k_text As String = k_loaded.Antet.Explicatie.Trim()
            If k_text.Length = 0 Then
                Const k_missing As String = "Statul nu are explicație. Scrieți-o cu butonul «Modifică denumire»."
                SetStatus(k_missing)
                KBotMessage.Show(Me, k_missing, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return False
            End If
            Dim k_header As New SalariiAntet() With {
                .IdStat = k_loaded.Antet.IdStat, .IdSubunitate = k_loaded.Antet.IdSubunitate, .ClsfF = k_loaded.Antet.ClsfF, .An = k_loaded.Antet.An,
                .Luna = k_loaded.Antet.Luna, .Explicatie = k_text, .Zecimale = k_loaded.Antet.Zecimale}
            Dim k_amounts As Dictionary(Of String, Decimal?) = CurrentAmounts()
            Do
                Dim k_question As SalariiConfirmareException = Nothing
                Dim k_result As SalariiSalvare = Nothing
                Dim k_codes As List(Of String) = _confirmari.ToList()
                SetBusy(True)
                k_waiting = True
                Try
                    k_result = Await _gate.RunAsync(
                        Function() _api.SalveazaStatSalariiAsync(k_header, k_loaded.Versiune, k_amounts, k_codes, CancellationToken.None)).ConfigureAwait(True)
                    k_waiting = False
                Catch ex As SalariiConfirmareException
                    k_waiting = False
                    k_question = ex
                Finally
                    If Not IsDisposed Then SetBusy(False)
                End Try
                If IsDisposed Then Return k_question Is Nothing
                If k_question IsNot Nothing Then
                    If KBotMessage.Show(Me, k_question.Message, Titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return False
                    _confirmari.Add(k_question.Cod)
                    Continue Do
                End If
                KBotMessage.Show(Me, "Salvare efectuată cu succes!", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
                If k_result.Mesaj.Length > 0 Then KBotMessage.Show(Me, k_result.Mesaj, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ResetStat()
                Await LoadContextAsync().ConfigureAwait(True)
                Await OpenStatAsync(k_result.IdStat).ConfigureAwait(True)
                Return True
            Loop
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.SaveAsync", ex)
            If IsDisposed Then Return False
            _salvareIncerta = k_waiting AndAlso (Not ex.StatusCode.HasValue OrElse ex.StatusCode.Value >= 500)
            Dim k_message As String = If(_salvareIncerta, MesajIncert, ex.Message)
            SetStatus(k_message)
            RefreshState()
            KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.SaveAsync", ex)
            If IsDisposed Then Return False
            _salvareIncerta = k_waiting
            Dim k_message As String = If(_salvareIncerta, MesajIncert, "Statul nu a putut fi salvat. Detalii în jurnalul de erori.")
            SetStatus(k_message)
            RefreshState()
            KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    ' «Renunta»: the loaded pay roll is closed; unsaved work is asked about first.
    Private Sub DiscardStat()
        If _stat Is Nothing Then Return
        If HasPending AndAlso KBotMessage.Show(Me, "Renunțați la statul în lucru? Ce nu este salvat se pierde.", Titlu,
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Dim k_reload As Boolean = _salvareIncerta
        ResetStat()
        SetStatus(String.Empty)
        If k_reload Then ReloadAfterUncertainSave()
    End Sub

    ' UI boundary: started without await. The save may have gone through, so the list of pay rolls is read again.
    Private Async Sub ReloadAfterUncertainSave()
        Try
            Await LoadContextAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ReloadAfterUncertainSave", ex)
        End Try
    End Sub

    ' ── New, rename, delete (ribbon) ────────────────────────────────────────────

    ' UI boundary: started without await.
    Private Async Sub NewFromRibbon()
        Try
            If Not _bound OrElse _busy Then Return
            FlushTyped()
            If _context Is Nothing OrElse _context.Forme.Count = 0 Then
                KBotMessage.Show(Me, "Capitolul subunității nu are clasificații pe acest an și sursă.", Titlu,
                                 MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_form As String = ChosenForm()
            If Not Await CommitAsync().ConfigureAwait(True) OrElse IsDisposed OrElse _busy Then Return
            Dim k_request As SalariiAntet
            Using k_box As New SalariiStatNouForm()
                k_box.PrepareNew(_context.Forme, k_form)
                If k_box.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                k_request = New SalariiAntet() With {
                    .IdSubunitate = _idSubunitate, .ClsfF = k_box.ClsfF, .An = k_box.An, .Luna = k_box.Luna, .Explicatie = k_box.Explicatie}
            End Using
            Await LoadStatAsync(k_request).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.NewFromRibbon", ex)
        End Try
    End Sub

    ' UI boundary: started without await. As Access: month, year and explanation, after a question asked in the box.
    Private Async Sub RenameFromRibbon()
        Try
            If _busy OrElse _stat Is Nothing OrElse Not _stat.Antet.IdStat.HasValue Then Return
            Dim k_id As Integer = _stat.Antet.IdStat.Value
            FlushTyped()
            If Not Await CommitAsync().ConfigureAwait(True) OrElse IsDisposed OrElse _busy Then Return
            Dim k_entry As SalariiStatArbore = EntryOf(k_id)
            If k_entry Is Nothing Then Return
            Dim k_month As Integer
            Dim k_year As Integer
            Dim k_text As String
            Using k_box As New SalariiStatNouForm()
                k_box.PrepareRename(k_entry.Antet)
                If k_box.ShowDialog(FindForm()) <> DialogResult.OK Then
                    If _stat Is Nothing Then Await OpenStatAsync(k_id).ConfigureAwait(True)
                    Return
                End If
                k_month = k_box.Luna
                k_year = k_box.An
                k_text = k_box.Explicatie
            End Using
            If Not Await ChangeSavedAsync(Function() RenameAsync(k_id, k_month, k_year, k_text)).ConfigureAwait(True) Then
                ' The pay roll may have been closed by the «Nu» of the question above: it comes back as it is saved.
                If Not IsDisposed AndAlso _stat Is Nothing Then Await OpenStatAsync(k_id).ConfigureAwait(True)
                Return
            End If
            ResetStat()
            Await LoadContextAsync().ConfigureAwait(True)
            Await OpenStatAsync(k_id).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.RenameFromRibbon", ex)
        End Try
    End Sub

    Private Async Function RenameAsync(k_idStat As Integer, k_month As Integer, k_year As Integer, k_text As String) As Task(Of Boolean)
        Await _api.RedenumesteStatSalariiAsync(k_idStat, k_month, k_year, k_text, CancellationToken.None).ConfigureAwait(True)
        Return True
    End Function

    ' UI boundary: started without await. The server refuses a pay roll with operations or EDUSAL payments.
    Private Async Sub DeleteFromRibbon()
        Try
            If _busy OrElse _stat Is Nothing OrElse Not _stat.Antet.IdStat.HasValue Then Return
            Dim k_header As SalariiAntet = _stat.Antet
            Dim k_id As Integer = k_header.IdStat.Value
            Dim k_question As String = String.Format(CultureInfo.InvariantCulture, "Dorești ștergerea ștatului: {0:00}/{1}?",
                                                     k_header.Luna, k_header.An)
            If KBotMessage.Show(Me, k_question, "CONFIRMARE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            If Not Await ChangeSavedAsync(Function() DeleteAsync(k_id)).ConfigureAwait(True) Then Return
            ResetStat()
            Await LoadContextAsync().ConfigureAwait(True)
            If Not IsDisposed Then SetStatus("Statul a fost șters.")
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.DeleteFromRibbon", ex)
        End Try
    End Sub

    Private Async Function DeleteAsync(k_idStat As Integer) As Task(Of Boolean)
        Await _api.StergeStatSalariiAsync(k_idStat, CancellationToken.None).ConfigureAwait(True)
        Return True
    End Function

    ' A change of a saved pay roll on the server. False = refused or failed, already told to the operator.
    Private Async Function ChangeSavedAsync(k_work As Func(Of Task(Of Boolean))) As Task(Of Boolean)
        Try
            SetBusy(True)
            Return Await _gate.RunAsync(k_work).ConfigureAwait(True) AndAlso Not IsDisposed
        Catch ex As ApiException
            GlobalErrorLog.Write("SalariiPage.ChangeSavedAsync", ex)
            If IsDisposed Then Return False
            SetStatus(ex.Message)
            KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.ChangeSavedAsync", ex)
            If IsDisposed Then Return False
            Const k_message As String = "Operația nu a putut fi făcută. Detalii în jurnalul de erori."
            SetStatus(k_message)
            KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── The window's questions (ISablonPagina) ──────────────────────────────────

    ' Something would be lost: a new pay roll not saved yet, an amount still being calculated, or changed amounts.
    Public ReadOnly Property HasPending As Boolean Implements ISablonPagina.HasPending
        Get
            If _stat Is Nothing OrElse _salvareIncerta Then Return False
            Return Not _stat.Antet.IdStat.HasValue OrElse _dirty OrElse (_calcul IsNot Nothing AndAlso Not _calcul.IsCompleted)
        End Get
    End Property

    Public Async Function CommitAsync() As Task(Of Boolean) Implements ISablonPagina.CommitAsync
        Try
            ' An amount still being worked on counts: it is finished first.
            If _calcul IsNot Nothing AndAlso Not _calcul.IsCompleted Then Await _calcul.ConfigureAwait(True)
            If IsDisposed OrElse Not HasPending Then Return True
            Dim k_question As String = If(_stat.Antet.IdStat.HasValue, "Statul de salarii are modificări nesalvate.",
                                          "Statul de salarii nou nu a fost salvat.")
            Dim k_answer As DialogResult = KBotMessage.Show(Me, k_question & vbLf & "Îl salvați?", Titlu,
                                                            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
            If k_answer = DialogResult.Cancel Then Return False
            If k_answer = DialogResult.Yes Then Return Await SaveAsync().ConfigureAwait(True)
            ResetStat()
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.CommitAsync", ex)
            Return False
        End Try
    End Function

End Class
