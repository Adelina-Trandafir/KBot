Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Imports System.Xml
Imports iTextSharp.text.pdf
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice 0088 -- makes the PDF of a «Nota contabila corectie CAB» (MF form F1135).
'''
''' <para><b>Slice CAB0-07:</b> the application uses <see cref="FillDataOnly"/> on the form the server holds,
''' already saved by Adobe. <see cref="Build"/> / <see cref="Write"/> (the blank form embedded here, filled by
''' K-BOT) are the OLD way, kept only for comparison on the bench: a note made so cannot be signed again once
''' closed.</para>
'''
''' <para><b>The template</b> is <c>Templates\F1135.pdf</c>, embedded in this assembly: the FIRST
''' revision of a real note Adobe saved («NOTA CAB 23.pdf», bytes 0..97098), i.e. the form exactly
''' as the ministry published it -- no data, no signature, with its Reader usage rights (UR3).
''' It is not downloaded: there is no public address K-BOT could take it from (the DDF / ORD
''' templates come from the MF guides page; F1135 is not on it).</para>
'''
''' <para><b>What it does is what Adobe did</b> on «VALIDARE SI GENERARE XML» in that note's second
''' revision: the XFA data (<see cref="CabCorrectionNoteRules.FormDataXml"/>) and the attachment
''' <c>f1135.xml</c> (<see cref="CabCorrectionNoteRules.ExportXml"/>, described «text/xml»), both
''' in APPEND mode, so the template's bytes and its usage rights stay untouched and Adobe Reader
''' still lets the operator sign.</para>
''' </summary>
Public NotInheritable Class CabNotePdf

    Private Sub New()
    End Sub

    ''' <summary>The resource name of the template (LogicalName in KBot.Xfa.vbproj).</summary>
    Public Const TemplateResource As String = "KBot.Xfa.Templates.F1135.pdf"

    ''' <summary>The attachment FOREXE reads.</summary>
    Public Const AttachmentName As String = "f1135.xml"

    ' iTextSharp: NUL = keep the template's PDF version (same sentinel as AdobeUtils).
    Private Const KeepPdfVersion As Char = ChrW(0)

    ''' <summary>The blank F1135 template.</summary>
    Public Shared Function TemplateBytes() As Byte()
        Try
            Using s As Stream = GetType(CabNotePdf).Assembly.GetManifestResourceStream(TemplateResource)
                If s Is Nothing Then Throw New InvalidOperationException($"The F1135 template resource «{TemplateResource}» is missing from KBot.Xfa.")
                Using ms As New MemoryStream()
                    s.CopyTo(ms)
                    Return ms.ToArray()
                End Using
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("CabNotePdf.TemplateBytes", ex)
            Throw
        End Try
    End Function

    ''' <summary>The note's PDF, unsigned. Throws on any failure (logged).</summary>
    Public Shared Function Build(note As CabCorrectionNote) As Byte()
        Try
            ArgumentNullException.ThrowIfNull(note)
            Dim formData As New XmlDocument()
            formData.LoadXml(CabCorrectionNoteRules.FormDataXml(note))
            Dim attachment As Byte() = New UTF8Encoding(False).GetBytes(CabCorrectionNoteRules.ExportXml(note))

            Dim reader As New PdfReader(TemplateBytes())
            Try
                Using output As New MemoryStream()
                    Dim stamper As New PdfStamper(reader, output, KeepPdfVersion, True)
                    Dim xfa As XfaForm = stamper.AcroFields.Xfa
                    If Not xfa.XfaPresent Then Throw New InvalidOperationException("The F1135 template has no XFA form.")
                    xfa.FillXfaForm(formData.DocumentElement)

                    Dim spec As PdfFileSpecification = PdfFileSpecification.FileEmbedded(
                        stamper.Writer, Nothing, AttachmentName, attachment, "text/plain", Nothing,
                        PdfStream.BEST_COMPRESSION)
                    stamper.AddFileAttachment("text/xml", spec)
                    stamper.Close()
                    Return output.ToArray()
                End Using
            Finally
                reader.Close()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("CabNotePdf.Build", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Slices CAB0-05 / CAB0-07: writes the note into a form Adobe has ALREADY saved (it has
    ''' its «form» and «datasets» packets, usually with placeholder rows). One appended revision; the
    ''' template is not touched. What is replaced:
    ''' <list type="bullet">
    ''' <item>in the data, the header (<c>antet</c>) and the row table (<c>tableNC</c>) -- the placeholder
    ''' values go; the rest of the data stays as Adobe saved it;</item>
    ''' <item>in the «form» packet, the number of <c>rowNC</c> instances, when it differs from the note's
    ''' (its checksum is of the template, which does not change);</item>
    ''' <item>the attached <c>f1135.xml</c>, when there is one: it holds the placeholder rows and is the
    ''' file FOREXE reads.</item>
    ''' </list>
    ''' <paramref name="k_summary"/> says in Romanian what was done. Throws when the prepared file lacks
    ''' the datasets packet or its two sections.
    ''' </summary>
    Public Shared Function FillDataOnly(k_prepared As Byte(), note As CabCorrectionNote, ByRef k_summary As String) As Byte()
        Try
            ArgumentNullException.ThrowIfNull(note)
            If k_prepared Is Nothing OrElse k_prepared.Length = 0 Then Throw New ArgumentException("Empty PDF content.", NameOf(k_prepared))
            Dim formData As New XmlDocument()
            formData.LoadXml(CabCorrectionNoteRules.FormDataXml(note))
            Dim attachment As Byte() = New UTF8Encoding(False).GetBytes(CabCorrectionNoteRules.ExportXml(note))
            Dim wantedRows As Integer = CabCorrectionNoteRules.Rows(note).Count

            Dim reader As New PdfReader(k_prepared)
            Try
                Dim xfa As New XfaForm(reader)
                If Not xfa.XfaPresent OrElse xfa.DatasetsNode Is Nothing Then
                    Throw New InvalidOperationException("The PDF has no XFA datasets.")
                End If
                Dim datasetsRef As PRIndirectReference = XfaSignedDocument.FindDatasetsRef(reader)

                Dim oldMain As XmlNode = Child(Child(Child(xfa.DatasetsNode, "data"), "form1"), "main")
                Dim newMain As XmlNode = Child(formData.DocumentElement, "main")
                SwapChild(xfa.DomDocument, oldMain, newMain, "antet")
                SwapChild(xfa.DomDocument, Child(oldMain, "nc"), Child(newMain, "nc"), "tableNC")
                Dim datasetsBytes As Byte() = XfaForm.SerializeDoc(xfa.DatasetsNode)

                Dim formRef As PRIndirectReference = FindFormRef(reader)
                Dim formBytes As Byte() = Nothing
                If formRef Is Nothing Then
                    k_summary = "formularul nu are elementul «form»"
                Else
                    formBytes = ResizeFormRows(PdfReader.GetStreamBytes(CType(PdfReader.GetPdfObject(formRef), PRStream)),
                                               wantedRows, k_summary)
                End If

                Dim attachmentRef As PRIndirectReference = XfaSignedDocument.FindEmbeddedFileRef(reader, AttachmentName)
                k_summary &= If(attachmentRef Is Nothing, "; fără " & AttachmentName & " în formular",
                                "; atașamentul " & AttachmentName & " înlocuit cu al notei") & "."

                Using output As New MemoryStream()
                    Dim stamper As New PdfStamper(reader, output, KeepPdfVersion, True)
                    ' Same order as XfaSignedDocument.FillIncremental: fetch after the stamper, mark by reference.
                    ReplaceStream(stamper, datasetsRef, datasetsBytes)
                    If formBytes IsNot Nothing Then ReplaceStream(stamper, formRef, formBytes)
                    If attachmentRef IsNot Nothing Then
                        Dim attached As PRStream = CType(PdfReader.GetPdfObject(attachmentRef), PRStream)
                        If attached.IndRef Is Nothing Then attached.IndRef = attachmentRef
                        XfaSignedDocument.SetEmbeddedFileData(attached, attachment)
                        stamper.MarkUsed(attachmentRef)
                    End If
                    stamper.Close()
                    Return output.ToArray()
                End Using
            Finally
                reader.Close()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("CabNotePdf.FillDataOnly", ex)
            Throw
        End Try
    End Function

    ' The first child element of that name; throws when it is not there. Reached from FillDataOnly (wrapped).
    Private Shared Function Child(k_parent As XmlNode, k_name As String) As XmlNode
        For Each k_node As XmlNode In k_parent.ChildNodes
            If k_node.NodeType = XmlNodeType.Element AndAlso k_node.LocalName = k_name Then Return k_node
        Next
        Throw New InvalidOperationException($"The prepared form has no «{k_name}» under «{k_parent.LocalName}».")
    End Function

    Private Shared Sub SwapChild(k_target As XmlDocument, k_oldParent As XmlNode, k_newParent As XmlNode, k_name As String)
        k_oldParent.ReplaceChild(k_target.ImportNode(Child(k_newParent, k_name), True), Child(k_oldParent, k_name))
    End Sub

    Private Shared Sub ReplaceStream(k_stamper As PdfStamper, k_ref As PRIndirectReference, k_content As Byte())
        Dim k_stream As PRStream = CType(PdfReader.GetPdfObject(k_ref), PRStream)
        If k_stream.IndRef Is Nothing Then k_stream.IndRef = k_ref
        k_stream.SetData(k_content)
        k_stamper.MarkUsed(k_ref)
    End Sub

    ' The «form» stream of the AcroForm XFA array; Nothing when the document has none.
    Private Shared Function FindFormRef(k_reader As PdfReader) As PRIndirectReference
        Dim k_array As PdfArray = TryCast(PdfReader.GetPdfObject(k_reader.Catalog.GetAsDict(PdfName.ACROFORM).Get(PdfName.XFA)), PdfArray)
        If k_array Is Nothing Then Return Nothing
        For k_i As Integer = 0 To k_array.Size - 2 Step 2
            Dim k_name As PdfString = k_array.GetAsString(k_i)
            If k_name IsNot Nothing AndAlso k_name.ToUnicodeString() = "form" Then
                Return TryCast(k_array.GetPdfObject(k_i + 1), PRIndirectReference)
            End If
        Next
        Return Nothing
    End Function

    ' Brings the «rowNC» instances of the form state to k_wanted. Adobe keeps the last row's state apart
    ' (its buttons), so the new rows are copies of the first one and the last is a copy of the last.
    ' Nothing = the count is already right (or there are no rows to copy): the stream stays as it is.
    Private Shared Function ResizeFormRows(k_content As Byte(), k_wanted As Integer, ByRef k_summary As String) As Byte()
        Dim k_doc As New XmlDocument()
        Using k_input As New MemoryStream(k_content)
            k_doc.Load(k_input)
        End Using
        Dim k_rows As New List(Of XmlNode)()
        For Each k_node As XmlNode In k_doc.SelectNodes("//*[local-name()='subform' and @name='rowNC']")
            k_rows.Add(k_node)
        Next
        k_summary = $"rânduri în «form»: {k_rows.Count}, în notă: {k_wanted}"
        If k_rows.Count = 0 OrElse k_rows.Count = k_wanted Then Return Nothing
        Dim k_parent As XmlNode = k_rows(0).ParentNode
        For k_i As Integer = 1 To k_wanted
            Dim k_source As XmlNode = If(k_i = k_wanted, k_rows(k_rows.Count - 1), k_rows(0))
            k_parent.InsertBefore(k_source.CloneNode(True), k_rows(0))
        Next
        For Each k_old As XmlNode In k_rows
            k_parent.RemoveChild(k_old)
        Next
        k_summary &= " (aduse la număr)"
        Return XfaForm.SerializeDoc(k_doc.DocumentElement)
    End Function

    ''' <summary>Writes the note's PDF to <paramref name="path"/> (the folder is created).</summary>
    Public Shared Sub Write(note As CabCorrectionNote, path As String)
        Try
            Dim bytes As Byte() = Build(note)
            Dim dir As String = IO.Path.GetDirectoryName(path)
            If Not String.IsNullOrEmpty(dir) Then Directory.CreateDirectory(dir)
            ' .part + move: a half-written file must never look like a valid note.
            File.WriteAllBytes(path & ".part", bytes)
            File.Move(path & ".part", path, overwrite:=True)
        Catch ex As Exception
            GlobalErrorLog.Write("CabNotePdf.Write", ex)
            Throw
        End Try
    End Sub

End Class
