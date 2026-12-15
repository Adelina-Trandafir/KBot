Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Forexe

''' <summary>
''' The bank statements (slices 0057 / 0080 / 0095-02) -- the ribbon's «Descarca extrase» (direct download;
''' the tree footer icon is gone, 17.10.2026), «Meniu → Extrase» (the «Extrase de cont» window), and the download +
''' import shared with the Extrase view and that window (slice 0086 split out of KbotForm.vb).
''' </summary>
Partial Public Class KbotForm

    ' The «Extrase de cont» window opened from the header menu (slice 0095-02); one at a time.
    Private _extraseForm As ExtraseForm

    ' Slice DISP-08: what the last download leaves for the budget credit orders (done AFTER the robot task, so a question does not hold the queue):
    ' Nothing = the download did not get that far; else the new «DB» lines it wrote (possibly none).
    Private _liniiDbNoi As List(Of Integer)

    ' The tree footers carry NO download icon any more (operator, 17.10.2026): the download is the «Descarca extrase»
    ' button of the ribbon (DescarcaExtraseDinRibbon), there while the Extrase window or the shell is on screen.

    ''' <summary>
    ''' «Meniu → Extrase» (slice 0095-02): the «Extrase de cont» window, standalone (modeless) like
    ''' the nomenclatoare windows; asking again brings the open one to the front. When it closes,
    ''' the open Extrase view reloads -- the window may have imported statements.
    ''' </summary>
    Private Sub DeschideExtrasele()
        Try
            If _extraseForm IsNot Nothing AndAlso Not _extraseForm.IsDisposed Then
                ' Open already (maybe put away behind another page): back to the front.
                If Not ShowMachetaPage(_extraseForm, MachetaRef.Create(MachetaExtrase)) Then _extraseForm.Activate()
                Return
            End If
            _extraseForm = New ExtraseForm(_apiClient, Function(op) WithReauth(Of ExtraseInfo)(op))
            AddHandler _extraseForm.FormClosed,
                Sub()
                    _extraseForm = Nothing
                    ReloadExtraseView()
                End Sub
            ' Step 2 pilot: inside the main window the window is a page of the work area.
            Dim k_main As AvacontMain = TryCast(HostForm, AvacontMain)
            If k_main IsNot Nothing Then
                If Not k_main.ShowPage(_extraseForm, MachetaRef.Create(MachetaExtrase)) Then
                    _extraseForm.Dispose()   ' another page refused to close: stay where we are
                    _extraseForm = Nothing
                End If
            Else
                _extraseForm.Show(Me)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.DeschideExtrasele", ex)
            KBotMessage.Show(Me, "Fereastra extraselor de cont nu s-a putut deschide: " & ex.Message,
                            "Extrase de cont", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' The «Descarca extrase» button of the ribbon's Extrase tab (on the ribbon only while the Extrase window or the
    ''' shell is on screen): the download + import. The open screens reload when the queue task ends (slice AV23-01,
    ''' KbotForm.DataRefresh.vb).
    ''' </summary>
    Friend Async Sub DescarcaExtraseDinRibbon()
        Try
            Await DescarcaExtraseAsync(Me)
        Catch ex As Exception
            ' UI boundary (async void): log and swallow; DescarcaExtraseAsync told the operator.
            GlobalErrorLog.Write("MainForm.DescarcaExtraseDinRibbon", ex)
        End Try
    End Sub

    ' The open Extrase view (if any) follows the closing of the Extrase window.
    Private Sub ReloadExtraseView()
        If IsDisposed Then Return
        Dim vedere As IAngajamentView = Nothing
        If _state.Views.TryGetValue("extrase", vedere) Then TryCast(vedere, ExtraseView)?.Reincarca()
    End Sub

    ''' <summary>
    ''' Download the SNM bank statements from FOREXE and send them to the import (slice 0057;
    ''' shared since 0080-02 by the Extrase view and the «Extrase de cont» window). Returns
    ''' True when the import wrote at least one statement or operation, so the caller knows to
    ''' reload. Every failure is told to the operator here, over <paramref name="owner"/>.
    ''' </summary>
    ''' <remarks>
    ''' Two steps, like downloading one angajament: the robot brings the PDFs and unwraps
    ''' the XML from them, then the server reads the XML and writes FX_Extrase_F / _H /
    ''' FX_Extrase. The first step does not depend on the second -- if the import falls
    ''' over, the PDFs stay on disk and can be retried; the second run skips what is
    ''' already written.
    ''' </remarks>
    Friend Async Function DescarcaExtraseAsync(owner As IWin32Window) As Task(Of Boolean)
        Try
            ' Slice 0098: through the robot queue, in the order the operator asked.
            _liniiDbNoi = Nothing
            Dim k_wrote As Boolean = Await _robotQueue.RunWithResultAsync(Of Boolean)("extrase", "Extrase de cont",
                                                               Function() DescarcaExtraseAcumAsync(owner))
            If _liniiDbNoi IsNot Nothing Then
                Dim k_lines As List(Of Integer) = _liniiDbNoi
                _liniiDbNoi = Nothing
                Await LeagaDispozitiiDupaExtraseAsync(k_lines, owner)
            End If
            Return k_wrote
        Catch ex As RobotTaskDroppedException
            ' Duplicate or taken out of the queue: the console already said it.
            Return False
        Catch ex As Exception
            ' DescarcaExtraseAcumAsync tells and returns; this is only the queue itself failing.
            GlobalErrorLog.Write("MainForm.DescarcaExtraseAsync", ex)
            KBotMessage.Show(owner, "Descărcarea extraselor de cont a eșuat: " & ex.Message,
                            "Extrase de cont", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    ''' <summary>The statements download + import, run as one robot queue task (slice 0098).</summary>
    Private Async Function DescarcaExtraseAcumAsync(owner As IWin32Window) As Task(Of Boolean)
        Try
            Dim extrase As List(Of ExtrasDescarcat)
            busyBar.Running = True
            Try
                ' The last imported statement's date stops the walk through the inbox.
                ' Read through the same re-login net as the rest of the shell; if that
                ' read fails, the robot takes the whole inbox (slower, but correct).
                extrase = Await _controller.DownloadExtraseAsync(
                    Function(ct) WithReauth(Of Date?)(Function() _apiClient.GetUltimaDataExtrasAsync(ct)))
            Finally
                busyBar.Running = False
            End Try

            ' Nothing = the robot did not start, or it failed. LastFailure is empty only
            ' when the operator gave up themselves -- no box for that.
            If extrase Is Nothing Then
                ShowForexeFailure("Extrase de cont")
                Return False
            End If
            If extrase.Count = 0 Then
                ' Nothing new is not an error: no box (operator, 28.09.2026).
                OperatorLog.Write("MainForm.DescarcaExtraseAsync", "Extrase de cont",
                                  "Nu există extrase noi de descărcat.")
                _liniiDbNoi = New List(Of Integer)()   ' DISP-08: what is already there is still linked
                Return False
            End If

            Return Await ImportaExtraseAsync(extrase, owner)
        Catch ex As Exception
            ' Called from UI handlers that cannot re-throw: log it and say why.
            GlobalErrorLog.Write("MainForm.DescarcaExtraseAcumAsync", ex)
            KBotMessage.Show(owner, "Descărcarea extraselor de cont a eșuat: " & ex.Message,
                            "Extrase de cont", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' The statements' second step: the downloaded package goes to
    ''' <c>/api/forexe/extrase/import</c>, and the server reads the XML and writes the
    ''' tables. Its warnings (missing nomenclatoare) are SHOWN, not swallowed: without
    ''' those lookups every account header stays without a unit, and that has to be seen
    ''' now rather than months later.
    ''' </summary>
    Private Async Function ImportaExtraseAsync(extrase As List(Of ExtrasDescarcat),
                                               owner As IWin32Window) As Task(Of Boolean)
        Try
            Dim pentruServer As New List(Of ExtrasPentruImport)()
            For Each x As ExtrasDescarcat In extrase
                pentruServer.Add(New ExtrasPentruImport() With {
                    .PdfFisier = x.PdfFisier,
                    .DataFisier = x.DataFisier,
                    .XmlContent = x.XmlContent,
                    .CaleLocala = x.CaleLocala
                })
            Next

            Dim rezultat As ImportExtraseRezultat
            busyBar.Running = True
            Try
                rezultat = Await WithReauth(Of ImportExtraseRezultat)(
                    Function() _apiClient.ImportaExtraseAsync(pentruServer, CancellationToken.None))
            Finally
                busyBar.Running = False
            End Try

            ' Slice EXT0-01: the original PDF of every statement written now goes to the server.
            Await IncarcaPdfExtraseAsync(pentruServer, rezultat)

            Dim mesaj As New Text.StringBuilder()
            mesaj.AppendLine($"Extrase descărcate: {extrase.Count}.")
            mesaj.AppendLine($"Importate: {rezultat.Importate} · sărite (deja cunoscute): {rezultat.Sarite}.")
            mesaj.AppendLine($"Operațiuni scrise: {rezultat.Randuri}.")
            ' A clean import is SILENT (operator, 28.09.2026): the figures go to the operator
            ' log only. The box appears only when there are warnings.
            If rezultat.Avertismente.Count > 0 Then
                mesaj.AppendLine()
                mesaj.AppendLine("Avertismente:")
                For Each a As String In rezultat.Avertismente
                    mesaj.AppendLine(" - " & a)
                Next
                KBotMessage.Show(owner, mesaj.ToString(), "Extrase de cont",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                OperatorLog.Write("MainForm.ImportaExtraseAsync", "Extrase de cont", mesaj.ToString())
            End If
            _liniiDbNoi = rezultat.LiniiDbNoi
            Return rezultat.Importate > 0 OrElse rezultat.Randuri > 0
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ImportaExtraseAsync", ex)
            KBotMessage.Show(owner,
                "Importul extraselor a eșuat: " & ex.Message & Environment.NewLine &
                "PDF-urile au rămas pe disc — o nouă apăsare reia doar ce lipsește.",
                "Extrase de cont", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Slice EXT0-01: uploads the PDF of each statement the import has just written (and of no
    ''' other: older statements stay without a server copy). A file that cannot go up does not
    ''' undo the import -- the failures end up as ONE warning in the result.
    ''' </summary>
    Private Async Function IncarcaPdfExtraseAsync(trimise As List(Of ExtrasPentruImport),
                                                  rezultat As ImportExtraseRezultat) As Task
        If rezultat.Noi.Count = 0 Then Return

        Dim esecuri As Integer = 0
        Dim primulMotiv As String = String.Empty
        busyBar.Running = True
        Try
            For Each nou As ExtrasImportat In rezultat.Noi
                Try
                    Dim api As IExtrasPdfApi = TryCast(_apiClient, IExtrasPdfApi)
                    If api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IExtrasPdfApi.")
                    Dim k_path As String = trimise(nou.Pozitie).CaleLocala
                    Dim octeti As Byte() = IO.File.ReadAllBytes(k_path)
                    Dim idexf As Integer = nou.IdExf
                    Await WithReauth(Of PutPdfResponse)(
                        Function() api.UploadExtrasPdfAsync(idexf, octeti, CancellationToken.None))
                Catch ex As Exception
                    ' Not re-thrown: the import is written, and the other files must still go up.
                    GlobalErrorLog.Write("MainForm.IncarcaPdfExtraseAsync", ex)
                    esecuri += 1
                    If primulMotiv.Length = 0 Then primulMotiv = ex.Message
                End Try
            Next
        Finally
            busyBar.Running = False
        End Try

        If esecuri > 0 Then
            rezultat.Avertismente.Add(
                $"{esecuri} din {rezultat.Noi.Count} PDF-uri nu au ajuns pe server (au rămas pe acest calculator). " &
                primulMotiv)
        End If
    End Function
End Class
