Option Strict On
Imports System.IO
Imports System.Text
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Xfa

''' <summary>
''' Slice 0088 -- where a correction note's PDF lives on this computer, the same two places as the
''' DDF / ORD documents:
''' <list type="bullet">
''' <item>the WORK copy, in <see cref="TempPdfStore"/> (wiped at start): the one K-BOT generates
''' and shows while it is unsigned;</item>
''' <item>the CACHE copy, <c>...\PDF\NC\NOTA_CAB_{nr}_{an}.PDF</c> next to the ORD root: the copy
''' of what the server holds once it is signed.</item>
''' </list>
''' </summary>
Public NotInheritable Class CabNoteFiles

    Private Sub New()
    End Sub

    Public Const DocType As String = "NC"

    ' Slice CAB0-07: the name of the note's form on the server (GET /api/mfp/templates/cab).
    Private Const TemplateKind As String = "CAB"

    ''' <summary>The generated (unsigned) copy.</summary>
    Public Shared Function WorkPath(note As CabCorrectionNote) As String
        If note Is Nothing Then Return Nothing
        Return TempPdfStore.PathFor(note.FileName)
    End Function

    ''' <summary>The signed copy's cache: the folder «NC» beside the ORD root.</summary>
    Public Shared Function CachePath(note As CabCorrectionNote) As String
        If note Is Nothing Then Return Nothing
        Dim ordRoot As String = If(KBotPaths.Current.OrdPdfRoot, KBotPaths.DefaultOrdPdfRoot).TrimEnd("\"c, "/"c)
        Dim parent As String = Path.GetDirectoryName(ordRoot)
        If String.IsNullOrEmpty(parent) Then parent = ordRoot
        Return Path.Combine(parent, "NC", note.FileName)
    End Function

    ''' <summary>
    ''' Slice 0088-04: the receipt's copy on this computer, <c>...\PDF\NC\Recipise\RECIPISA_{index}{ext}</c>
    ''' -- the extension of the file FOREXE served (a PDF so far), «.pdf» when it has none.
    ''' </summary>
    Public Shared Function ReceiptPath(note As CabCorrectionNote, index As String, fileName As String) As String
        If note Is Nothing OrElse String.IsNullOrWhiteSpace(index) Then Return Nothing
        Dim ext As String = Path.GetExtension(If(fileName, String.Empty))
        If String.IsNullOrEmpty(ext) OrElse ext.Length > 6 Then ext = ".pdf"
        Return Path.Combine(Path.GetDirectoryName(CachePath(note)), "Recipise", $"RECIPISA_{index.Trim()}{ext.ToLowerInvariant()}")
    End Function

    ''' <summary>Writes a receipt to <paramref name="target"/> (.part + move, as the PDF cache).</summary>
    Public Shared Sub WriteReceipt(target As String, content As Byte())
        Try
            If String.IsNullOrWhiteSpace(target) Then Throw New ArgumentException("No receipt path.", NameOf(target))
            If content Is Nothing OrElse content.Length = 0 Then Throw New ArgumentException("Empty receipt.", NameOf(content))
            Directory.CreateDirectory(Path.GetDirectoryName(target))
            File.WriteAllBytes(target & ".part", content)
            File.Move(target & ".part", target, overwrite:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteFiles.WriteReceipt", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Generates the note's PDF into its work copy and returns the path. Slice CAB0-07: the note is written
    ''' into the prepared F1135 form of the server (saved by Adobe, so Adobe still accepts the second
    ''' signature after the document was closed). No fallback to another form: without it, an error.
    ''' Call from a worker thread (it may download the form).
    ''' </summary>
    Public Shared Function Generate(note As CabCorrectionNote) As String
        Try
            Dim k_template As String = TemplateDownloader.GetTemplatePath(TemplateKind)
            If k_template Is Nothing Then Throw New InvalidOperationException("Șablonul notei nu a putut fi luat de pe server.")
            Dim k_bytes As Byte()
            Try
                Dim k_summary As String = String.Empty
                k_bytes = CabNotePdf.FillDataOnly(File.ReadAllBytes(k_template), note, k_summary)
            Catch ex As InvalidOperationException
                Throw New InvalidOperationException(
                    $"Șablonul notei de pe server («{Path.GetFileName(k_template)}») nu are forma așteptată.", ex)
            End Try
            TempPdfStore.EnsureRoot()
            Dim target As String = WorkPath(note)
            ' .part + move: a half-written file must never look like a valid note.
            File.WriteAllBytes(target & ".part", k_bytes)
            File.Move(target & ".part", target, overwrite:=True)
            Return target
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteFiles.Generate", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slice CAB0-02: writes the note's «f1135.xml» to <paramref name="k_target"/> -- the same bytes as
    ''' the attachment of its PDF (UTF-8 without BOM), which the form's «IMPORT XML» reads.
    ''' </summary>
    Public Shared Sub WriteXml(note As CabCorrectionNote, k_target As String)
        Try
            ArgumentNullException.ThrowIfNull(note)
            If String.IsNullOrWhiteSpace(k_target) Then Throw New ArgumentException("No XML path.", NameOf(k_target))
            File.WriteAllText(k_target, CabCorrectionNoteRules.ExportXml(note), New UTF8Encoding(False))
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteFiles.WriteXml", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Slice CAB0-09: removes the work and cache copies of a deleted note. The file name carries only number and
    ''' year, so a later note with the same number must not find them. A file Adobe still holds is tried again for a
    ''' few seconds, then logged and left. Never throws: the note is already deleted.
    ''' </summary>
    Public Shared Async Function DeleteCopiesAsync(note As CabCorrectionNote) As Task
        Try
            If note Is Nothing Then Return
            For Each k_path As String In {WorkPath(note), CachePath(note)}
                For k_attempt As Integer = 1 To 20
                    Try
                        If File.Exists(k_path) Then File.Delete(k_path)
                        Exit For
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                        If k_attempt = 20 Then GlobalErrorLog.Write("CabNoteFiles.DeleteCopiesAsync", ex)
                    End Try
                    Await Threading.Tasks.Task.Delay(250).ConfigureAwait(True)
                Next
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteFiles.DeleteCopiesAsync", ex)
        End Try
    End Function

    ''' <summary>Does the file carry at least one signature? False when it cannot be read.</summary>
    Public Shared Function IsSigned(path As String) As Boolean
        Try
            If String.IsNullOrWhiteSpace(path) OrElse Not File.Exists(path) Then Return False
            Return PdfSignatures.Read(SignedPdfFiles.ReadShared(path), DocType).IsSigned
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteFiles.IsSigned", ex)
            Return False
        End Try
    End Function

End Class
