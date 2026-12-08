Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Imports System.Text.Json

''' <summary>
''' Slice 0133-01: remembers on this PC the last subunit chosen on each unit database
''' (<c>%APPDATA%\AVACONT\KBot\last_subunit.json</c>, database name -&gt; IdSubunitate, 0 = «Toate»). A convenience file:
''' a missing or broken one means «nothing remembered».
''' </summary>
Public NotInheritable Class LastSubunitStore

    Public Const FileName As String = "last_subunit.json"

    Private Sub New()
    End Sub

    Private Shared Function FilePath(k_dir As String) As String
        Return Path.Combine(If(String.IsNullOrEmpty(k_dir), SetariFoldere.DirectorSetari(), k_dir), FileName)
    End Function

    Private Shared Function ReadAll(k_dir As String) As Dictionary(Of String, Integer)
        Dim k_empty As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Try
            Dim k_file As String = FilePath(k_dir)
            If Not File.Exists(k_file) Then Return k_empty
            Dim k_read As Dictionary(Of String, Integer) = JsonSerializer.Deserialize(Of Dictionary(Of String, Integer))(File.ReadAllText(k_file))
            Return If(k_read Is Nothing, k_empty, New Dictionary(Of String, Integer)(k_read, StringComparer.OrdinalIgnoreCase))
        Catch ex As Exception
            GlobalErrorLog.Write("LastSubunitStore.ReadAll", ex)
            Return k_empty
        End Try
    End Function

    ''' <summary>Nothing = nothing remembered for this database. Never throws.</summary>
    Public Shared Function Load(k_db As String, Optional k_dir As String = Nothing) As Integer?
        If String.IsNullOrWhiteSpace(k_db) Then Return Nothing
        Dim k_id As Integer
        Return If(ReadAll(k_dir).TryGetValue(k_db, k_id), CType(k_id, Integer?), Nothing)
    End Function

    ''' <remarks>I/O boundary: logs and rethrows.</remarks>
    Public Shared Sub Save(k_db As String, k_idSubunitate As Integer, Optional k_dir As String = Nothing)
        Try
            If String.IsNullOrWhiteSpace(k_db) Then Throw New ArgumentException("Database name is empty.", NameOf(k_db))
            Dim k_all As Dictionary(Of String, Integer) = ReadAll(k_dir)
            k_all(k_db) = k_idSubunitate
            Dim k_file As String = FilePath(k_dir)
            Directory.CreateDirectory(Path.GetDirectoryName(k_file))
            File.WriteAllText(k_file, JsonSerializer.Serialize(k_all, New JsonSerializerOptions With {.WriteIndented = True}), New UTF8Encoding(False))
        Catch ex As Exception
            GlobalErrorLog.Write("LastSubunitStore.Save", ex)
            Throw
        End Try
    End Sub
End Class
