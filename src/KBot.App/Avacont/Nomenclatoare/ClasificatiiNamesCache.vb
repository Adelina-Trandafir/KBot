Option Strict On
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice CC00-01: the names of the upper levels of the classification tree (chapter, sub-chapter, title, article, source), read once from the same catalog the
''' "Clasificatii" window shows, and shared by every <see cref="ClasificatiiCombo"/> / classification grid column of the application. The windows pass
''' <see cref="Names"/> to their combo (the one instance, filled in place) and call <see cref="EnsureLoaded"/>; until the read has finished the headers show codes
''' only, and they show the names the next time the list opens. The shell tells where to read from (<see cref="Configure"/>) once, with the session.
''' </summary>
Public NotInheritable Class ClasificatiiNamesCache

    Private Shared _loader As Func(Of Task(Of ClasificatiiCatalog))
    Private Shared _state As Integer     ' 0 = not read, 1 = reading, 2 = read

    Private Sub New()
    End Sub

    ''' <summary>The shared names. Filled in place when the read finishes; a window may also add what it knows (TryAdd) while it waits.</summary>
    Public Shared ReadOnly Names As New ClasificatiiComboNames()

    ''' <summary>Tells where the catalog is read from (called once by the shell). A new loader means a new session: the names are read again.</summary>
    Public Shared Sub Configure(k_loader As Func(Of Task(Of ClasificatiiCatalog)))
        _loader = k_loader
        _state = 0
    End Sub

    ''' <summary>Starts the read when it has not been done (and is not running). UI boundary: never throws; a failed read is tried again the next time.</summary>
    Public Shared Async Sub EnsureLoaded()
        Try
            If _loader Is Nothing OrElse _state <> 0 Then Return
            _state = 1
            Dim k_catalog As ClasificatiiCatalog = Await _loader().ConfigureAwait(True)
            If k_catalog Is Nothing Then
                _state = 0
                Return
            End If
            Fill(Names.Capitol, k_catalog.CapitolNames)
            Fill(Names.Subcapitol, k_catalog.SubcapitolNames)
            Fill(Names.Titlu, k_catalog.TitluNames)
            Fill(Names.Articol, k_catalog.ArticolNames)
            Fill(Names.Ss, k_catalog.SsNames)
            _state = 2
        Catch ex As Exception
            _state = 0
            GlobalErrorLog.Write("ClasificatiiNamesCache.EnsureLoaded", ex)
        End Try
    End Sub

    ' Replaces what the target holds with the catalog's names.
    Private Shared Sub Fill(k_target As Dictionary(Of String, String), k_source As Dictionary(Of String, String))
        k_target.Clear()
        If k_source Is Nothing Then Return
        For Each k_pair As KeyValuePair(Of String, String) In k_source
            k_target(k_pair.Key) = k_pair.Value
        Next
    End Sub
End Class
