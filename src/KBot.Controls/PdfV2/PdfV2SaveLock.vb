Option Strict On
Imports KBot.Common

''' <summary>
''' The input lock of the PDFV2 viewer (slice PDFV-01): the same job as <see cref="AdobeSaveLock"/> -- after the first save
''' Adobe takes no mouse and no keyboard, because a further save would change the file after its signature -- minus what only
''' a save requested by K-BOT itself needed (letting the keys through and a timer that locked again; that request was removed
''' 10.12.2026, see PDFV-01.md). Nothing is let through, so there is NO timer and NO deadline here: locked on the trap's «Save As taken over» / «saved» event,
''' released when the document closes or the save is cancelled.
'''
''' It disables the PANEL of K-BOT that holds Adobe, not a window of Adobe (Adobe's own modal boxes enable their owner again
''' when they close). Only EnableWindow is used. UI thread only.
''' </summary>
Public NotInheritable Class PdfV2SaveLock
    Implements IDisposable

    Private Shared _nextId As Integer

    Private ReadOnly _id As Integer
    Private ReadOnly _panelHandle As Func(Of IntPtr)
    Private ReadOnly _log As Action(Of String)
    ' The disabled window; Zero = not locked.
    Private _window As IntPtr

    Public Sub New(k_panelHandle As Func(Of IntPtr), k_log As Action(Of String))
        ArgumentNullException.ThrowIfNull(k_panelHandle)
        _panelHandle = k_panelHandle
        _log = k_log
        _nextId += 1
        _id = _nextId
    End Sub

    Public ReadOnly Property IsLocked As Boolean
        Get
            Return _window <> IntPtr.Zero
        End Get
    End Property

    ''' <summary>Locks Adobe. Called again while locked, it only disables again.</summary>
    Public Sub Engage(Optional k_why As String = "trap event")
        Try
            If _window = IntPtr.Zero Then
                Dim k_window As IntPtr = _panelHandle.Invoke()
                If k_window = IntPtr.Zero Then Return
                _window = k_window
                PdfV2Log.Count("lock.engage")
                PdfV2Log.Write($"Lock#{_id}", $"ENGAGED ({k_why}) on {PdfV2Log.Hex(k_window)}")
                _log?.Invoke("Adobe blocat după «Salvare», voit: un alt clic ar putea modifica documentul semnat. " &
                             "Rămâne blocat și după răspunsul serverului, până se închide documentul sau se redeschide.")
            End If
            MoveFocusOut()
            AdobeNativeMethods.EnableWindow(_window, False)
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveLock.Engage", ex)
        End Try
    End Sub

    ''' <summary>Takes the keyboard out of the locked panel, when it is in there (a box of Adobe closing may put it back).</summary>
    Private Sub MoveFocusOut()
        Dim k_focus As IntPtr = AdobeNativeMethods.GetFocus()
        If k_focus <> _window AndAlso Not AdobeNativeMethods.IsChild(_window, k_focus) Then Return
        AdobeNativeMethods.SetFocus(AdobeNativeMethods.GetAncestor(_window, AdobeNativeMethods.GA_ROOT))
    End Sub

    ''' <summary>Unlocks Adobe; <paramref name="k_reason"/> is written in the log. Does nothing when not locked.</summary>
    Public Sub Release(Optional k_reason As String = Nothing)
        Try
            If _window = IntPtr.Zero Then Return
            Dim k_window As IntPtr = _window
            _window = IntPtr.Zero
            If AdobeNativeMethods.IsWindow(k_window) Then AdobeNativeMethods.EnableWindow(k_window, True)
            PdfV2Log.Count("lock.release")
            PdfV2Log.Write($"Lock#{_id}", $"RELEASED ({If(k_reason, "no reason")})")
            _log?.Invoke(If(k_reason Is Nothing, "Adobe deblocat.", $"Adobe deblocat: {k_reason}."))
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2SaveLock.Release", ex)
        End Try
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Release()
    End Sub

End Class
