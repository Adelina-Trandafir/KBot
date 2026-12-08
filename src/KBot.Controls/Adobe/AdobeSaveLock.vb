Option Strict On
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice ADB0-01 / ADB0-04 (operator, 08.12.2026): from the first «Salvare» on, Adobe takes no mouse and no keyboard:
''' nothing more reaches that document, because a further save changed the file after its signature. Nothing unlocks it
''' by time or by the server's answer; only closing the document (or opening another) does, and a save K-BOT had to
''' cancel (nothing was written).
'''
''' It disables the PANEL of K-BOT that holds Adobe, not a window of Adobe: Adobe's own modal boxes enable their owner
''' again when they close. Only EnableWindow is used, so no WinForms property changes, nothing is repainted and the
''' document stays on screen. UI thread only.
''' </summary>
Public NotInheritable Class AdobeSaveLock
    Implements IDisposable

    ' K-BOT's own Ctrl+S is queued input: it has to be read by Adobe before the panel is disabled again.
    Private Const KeysReadMs As Integer = 700

    Private ReadOnly _panelHandle As Func(Of IntPtr)
    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _relock As New System.Windows.Forms.Timer() With {.Interval = KeysReadMs}
    ' The disabled window; Zero = not locked.
    Private _window As IntPtr

    Public Sub New(k_panelHandle As Func(Of IntPtr), k_log As Action(Of String))
        ArgumentNullException.ThrowIfNull(k_panelHandle)
        _panelHandle = k_panelHandle
        _log = k_log
        AddHandler _relock.Tick, AddressOf OnRelock
    End Sub

    Public ReadOnly Property IsLocked As Boolean
        Get
            Return _window <> IntPtr.Zero
        End Get
    End Property

    ''' <summary>Locks Adobe. Called again while locked, it only disables again.</summary>
    Public Sub Engage()
        Try
            If _window = IntPtr.Zero Then
                Dim k_window As IntPtr = _panelHandle.Invoke()
                If k_window = IntPtr.Zero Then Return
                _window = k_window
                _log?.Invoke("Adobe blocat după «Salvare», voit: un alt clic ar putea modifica documentul semnat. " &
                             "Rămâne blocat și după răspunsul serverului, până se închide documentul sau se redeschide.")
            End If
            _relock.Stop()
            Disable()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeSaveLock.Engage", ex)
        End Try
    End Sub

    ''' <summary>Takes the keyboard out of the locked panel, when it is in there (a box of Adobe closing may put it back).</summary>
    Public Sub MoveFocusOut()
        Try
            If _window = IntPtr.Zero Then Return
            Dim k_focus As IntPtr = AdobeNativeMethods.GetFocus()
            If k_focus <> _window AndAlso Not AdobeNativeMethods.IsChild(_window, k_focus) Then Return
            AdobeNativeMethods.SetFocus(AdobeNativeMethods.GetAncestor(_window, AdobeNativeMethods.GA_ROOT))
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeSaveLock.MoveFocusOut", ex)
        End Try
    End Sub

    ''' <summary>
    ''' For the keys K-BOT itself is about to send: the panel is enabled now and disabled again shortly after. Does nothing
    ''' when not locked.
    ''' </summary>
    Public Sub LetKeysThrough()
        Try
            If _window = IntPtr.Zero Then Return
            AdobeNativeMethods.EnableWindow(_window, True)
            _relock.Stop()
            _relock.Start()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeSaveLock.LetKeysThrough", ex)
        End Try
    End Sub

    ''' <summary>Unlocks Adobe; <paramref name="k_reason"/> is written in the log. Does nothing when not locked.</summary>
    Public Sub Release(Optional k_reason As String = Nothing)
        Try
            _relock.Stop()
            If _window = IntPtr.Zero Then Return
            Dim k_window As IntPtr = _window
            _window = IntPtr.Zero
            If AdobeNativeMethods.IsWindow(k_window) Then AdobeNativeMethods.EnableWindow(k_window, True)
            _log?.Invoke(If(k_reason Is Nothing, "Adobe deblocat.", $"Adobe deblocat: {k_reason}."))
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeSaveLock.Release", ex)
        End Try
    End Sub

    Private Sub Disable()
        MoveFocusOut()
        AdobeNativeMethods.EnableWindow(_window, False)
    End Sub

    Private Sub OnRelock(sender As Object, e As EventArgs)
        Try
            _relock.Stop()
            If _window <> IntPtr.Zero Then Disable()
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeSaveLock.OnRelock", ex)
        End Try
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Release()
        RemoveHandler _relock.Tick, AddressOf OnRelock
        _relock.Dispose()
    End Sub

End Class
