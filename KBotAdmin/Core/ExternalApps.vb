Option Strict On
Imports System.Diagnostics
Imports System.IO

''' <summary>
''' The programs of the ribbon tab «Aplicatii» (slice ME25-01): small tools that live as .exe files at the root of the repository
''' (next to KBot.sln) and are started from here. Each one runs on its own, in its own window; KBotAdmin does not wait for it.
''' </summary>
Public NotInheritable Class ExternalApps

    ''' <summary>Ribbon key of «Icon Manager».</summary>
    Public Const KeyIconManager As String = "app-icon-manager"

    ''' <summary>Ribbon key of «XFA Extractor».</summary>
    Public Const KeyXfaExtractor As String = "app-xfa-extractor"

    ' Where the programs are when this program does not run from inside the repository (e.g. published to _Admin).
    Private Const FallbackRoot As String = "C:\Users\Adelina Trandafir\source\repos\KBOT"

    Private Sub New()
    End Sub

    ''' <summary>The file name of the program behind a ribbon key; an unknown key is a mistake in the code.</summary>
    Public Shared Function ExeNameOf(k_key As String) As String
        Select Case k_key
            Case KeyIconManager : Return "IconReader.exe"
            Case KeyXfaExtractor : Return "PDF_XML.exe"
            Case Else : Throw New ArgumentException("Aplicatie necunoscuta: " & k_key, NameOf(k_key))
        End Select
    End Function

    ''' <summary>The full path of the program: at the repository root when this program runs from inside it, else in the fixed folder.</summary>
    Public Shared Function ExePathOf(k_key As String) As String
        Dim k_name As String = ExeNameOf(k_key)
        Dim k_root As String = ScriptCatalog.FindRepoRoot()
        If k_root.Length > 0 AndAlso File.Exists(Path.Combine(k_root, k_name)) Then Return Path.Combine(k_root, k_name)
        Return Path.Combine(FallbackRoot, k_name)
    End Function

    ''' <summary>Starts the program. Raises when the file is missing, so the caller can tell the operator.</summary>
    Public Shared Sub Launch(k_key As String)
        Try
            Dim k_path As String = ExePathOf(k_key)
            If Not File.Exists(k_path) Then Throw New FileNotFoundException("Nu gasesc programul: " & k_path, k_path)
            Dim k_info As New ProcessStartInfo(k_path) With {
                .UseShellExecute = True,
                .WorkingDirectory = Path.GetDirectoryName(k_path)
            }
            Using Process.Start(k_info)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("ExternalApps.Launch", ex)
            Throw
        End Try
    End Sub

End Class
