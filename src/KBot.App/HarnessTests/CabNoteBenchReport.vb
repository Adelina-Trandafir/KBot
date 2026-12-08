Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Xml
Imports iTextSharp.text.pdf
Imports KBot.Common
Imports KBot.Xfa

''' <summary>What the note bench needs to know about one F1135 file. POCO.</summary>
Friend NotInheritable Class CabPdfAnatomy
    Public Property Length As Integer
    Public Property Revisions As Integer
    Public Property UsageRights As Boolean
    ''' <summary>Packet names of the /XFA array; empty when the XFA is one single stream.</summary>
    Public Property Packets As New List(Of String)()
    Public Property SingleStream As Boolean
    ''' <summary>The template packet is byte for byte the ministry's.</summary>
    Public Property TemplateUntouched As Boolean
    Public Property HasForm As Boolean
    Public Property FormChecksum As String = String.Empty
    Public Property FormRows As Integer
    Public Property HasDatasets As Boolean
    Public Property DataRows As Integer
    Public Property Attachments As New List(Of String)()
End Class

''' <summary>
''' Slice CAB0-05: reads the structure of an F1135 PDF, so every step of the bench says what changed
''' in the file. Bench only.
''' </summary>
Friend NotInheritable Class CabNoteBenchReport

    Private Sub New()
    End Sub

    ''' <summary>Risky (iText, XML): logs and rethrows.</summary>
    Public Shared Function Read(k_bytes As Byte()) As CabPdfAnatomy
        Try
            Dim k_result As New CabPdfAnatomy With {.Length = k_bytes.Length}
            k_result.Revisions = Regex.Matches(Encoding.Latin1.GetString(k_bytes), "%%EOF").Count
            Dim reader As New PdfReader(k_bytes)
            Try
                Dim k_perms As PdfDictionary = reader.Catalog.GetAsDict(PdfName.PERMS)
                k_result.UsageRights = k_perms IsNot Nothing AndAlso k_perms.Get(New PdfName("UR3")) IsNot Nothing
                ReadAttachments(reader, k_result)

                Dim k_acroForm As PdfDictionary = reader.Catalog.GetAsDict(PdfName.ACROFORM)
                If k_acroForm Is Nothing Then Return k_result
                Dim k_xfa As PdfObject = PdfReader.GetPdfObject(k_acroForm.Get(PdfName.XFA))
                Dim k_array As PdfArray = TryCast(k_xfa, PdfArray)
                If k_array IsNot Nothing Then
                    For k_i As Integer = 0 To k_array.Size - 2 Step 2
                        Dim k_name As String = k_array.GetAsString(k_i).ToUnicodeString()
                        k_result.Packets.Add(k_name)
                        Dim k_stream As PRStream = TryCast(PdfReader.GetPdfObject(k_array.GetPdfObject(k_i + 1)), PRStream)
                        If k_stream Is Nothing Then Continue For
                        Dim k_content As Byte() = PdfReader.GetStreamBytes(k_stream)
                        Select Case k_name
                            Case "template"
                                k_result.TemplateUntouched = k_content.AsSpan().SequenceEqual(MinistryTemplatePacket())
                            Case "form"
                                ReadForm(Encoding.UTF8.GetString(k_content), k_result)
                            Case "datasets"
                                ReadDatasets(Encoding.UTF8.GetString(k_content), k_result)
                        End Select
                    Next
                    Return k_result
                End If

                Dim k_single As PRStream = TryCast(k_xfa, PRStream)
                If k_single Is Nothing Then Return k_result
                k_result.SingleStream = True
                Dim k_doc As New XmlDocument()
                Using k_input As New MemoryStream(PdfReader.GetStreamBytes(k_single))
                    k_doc.Load(k_input)
                End Using
                For Each k_node As XmlNode In k_doc.DocumentElement.ChildNodes
                    If k_node.NodeType <> XmlNodeType.Element Then Continue For
                    k_result.Packets.Add(k_node.LocalName)
                    If k_node.LocalName = "form" Then ReadForm(k_node.OuterXml, k_result)
                    If k_node.LocalName = "datasets" Then ReadDatasets(k_node.OuterXml, k_result)
                Next
                Return k_result
            Finally
                reader.Close()
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteBenchReport.Read", ex)
            Throw
        End Try
    End Function

    ''' <summary>The same, as Romanian log lines. Never throws.</summary>
    Public Shared Function Lines(k_label As String, k_bytes As Byte()) As List(Of String)
        Dim k_lines As New List(Of String)()
        Try
            Dim k_a As CabPdfAnatomy = Read(k_bytes)
            k_lines.Add($"{k_label}: {k_a.Length:N0} octeți, {k_a.Revisions} salvări în fișier, drepturi extinse " &
                        If(k_a.UsageRights, "prezente", "LIPSĂ") & ", atașamente: " &
                        If(k_a.Attachments.Count = 0, "niciunul", String.Join(", ", k_a.Attachments)) & ".")
            k_lines.Add($"{k_label}:   formular " &
                        If(k_a.SingleStream, "într-un SINGUR bloc (șablonul a fost rescris)",
                           "în bucăți [" & String.Join(", ", k_a.Packets) & "], șablon " &
                           If(k_a.TemplateUntouched, "neatins (ca la MF)", "DIFERIT de al MF")) &
                        "; element «form»: " & If(k_a.HasForm, $"da, {k_a.FormRows} rânduri, suma {k_a.FormChecksum}", "nu") &
                        "; date: " & If(k_a.HasDatasets, $"da, {k_a.DataRows} rânduri", "nu") & ".")
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteBenchReport.Lines", ex)
            k_lines.Add($"{k_label}: structura fișierului nu a putut fi citită: {ex.Message}")
        End Try
        Return k_lines
    End Function

    Private Shared Sub ReadForm(k_xml As String, k_result As CabPdfAnatomy)
        k_result.HasForm = True
        k_result.FormChecksum = Regex.Match(k_xml, "checksum=""([^""]*)""").Groups(1).Value
        k_result.FormRows = Regex.Matches(k_xml, "<subform\s+name=""rowNC""").Count
    End Sub

    Private Shared Sub ReadDatasets(k_xml As String, k_result As CabPdfAnatomy)
        k_result.HasDatasets = True
        k_result.DataRows = Regex.Matches(k_xml, "<rowNC[\s>/]").Count
    End Sub

    Private Shared Sub ReadAttachments(k_reader As PdfReader, k_result As CabPdfAnatomy)
        Dim k_names As PdfDictionary = k_reader.Catalog.GetAsDict(PdfName.NAMES)
        Dim k_tree As PdfDictionary = If(k_names Is Nothing, Nothing, k_names.GetAsDict(PdfName.EMBEDDEDFILES))
        If k_tree Is Nothing Then Return
        For Each k_pair As KeyValuePair(Of String, PdfObject) In PdfNameTree.ReadTree(k_tree)
            Dim k_spec As PdfDictionary = TryCast(PdfReader.GetPdfObject(k_pair.Value), PdfDictionary)
            Dim k_file As PdfString = If(k_spec Is Nothing, Nothing, If(k_spec.GetAsString(PdfName.UF), k_spec.GetAsString(PdfName.F)))
            k_result.Attachments.Add(If(k_file Is Nothing, k_pair.Key, k_file.ToUnicodeString()))
        Next
    End Sub

    ' The template packet of the form as the ministry published it (the embedded blank).
    Private Shared Function MinistryTemplatePacket() As Byte()
        Dim reader As New PdfReader(CabNotePdf.TemplateBytes())
        Try
            Dim k_array As PdfArray = CType(PdfReader.GetPdfObject(reader.Catalog.GetAsDict(PdfName.ACROFORM).Get(PdfName.XFA)), PdfArray)
            For k_i As Integer = 0 To k_array.Size - 2 Step 2
                If k_array.GetAsString(k_i).ToUnicodeString() = "template" Then
                    Return PdfReader.GetStreamBytes(CType(PdfReader.GetPdfObject(k_array.GetPdfObject(k_i + 1)), PRStream))
                End If
            Next
            Throw New InvalidOperationException("The F1135 template has no «template» packet.")
        Finally
            reader.Close()
        End Try
    End Function

End Class
