Imports System.IO
Imports System.IO.Compression
Imports System.Text.Json

''' <summary>Reads or writes the data an individual migration step kept from Access.</summary>
Friend NotInheritable Class AvcReadState
    Private ReadOnly _archive As ZipArchive
    Private ReadOnly _folder As String
    Private ReadOnly _options As JsonSerializerOptions

    Public Sub New(p_archive As ZipArchive, p_folder As String, p_options As JsonSerializerOptions, p_isLoading As Boolean)
        _archive = p_archive
        _folder = p_folder
        _options = p_options
        IsLoading = p_isLoading
    End Sub

    Public ReadOnly Property IsLoading As Boolean

    Public Sub Value(Of p_T)(p_name As String, ByRef p_value As p_T)
        Dim entryName = _folder & "/" & p_name & ".json"
        If IsLoading Then
            Using stream = OpenEntry(_archive, entryName)
                p_value = JsonSerializer.Deserialize(Of p_T)(stream, _options)
            End Using
            If CObj(p_value) Is Nothing Then Throw New InvalidDataException($"Secțiunea «{entryName}» este goală.")
        Else
            Using stream = _archive.CreateEntry(entryName, CompressionLevel.Fastest).Open()
                JsonSerializer.Serialize(stream, p_value, _options)
            End Using
        End If
    End Sub

    Public Sub PartnerRows(p_name As String, ByRef p_rows As Dictionary(Of String, AvcPartnerRow))
        Value(p_name, p_rows)
        If IsLoading Then p_rows = New Dictionary(Of String, AvcPartnerRow)(p_rows, StringComparer.OrdinalIgnoreCase)
    End Sub

    Public Shared Function OpenEntry(p_archive As ZipArchive, p_name As String) As Stream
        Dim entry = p_archive.GetEntry(p_name)
        If entry Is Nothing Then Throw New InvalidDataException($"Fișierul de citire nu conține secțiunea «{p_name}».")
        Return entry.Open()
    End Function
End Class
