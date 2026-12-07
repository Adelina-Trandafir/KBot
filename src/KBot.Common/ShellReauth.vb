Option Strict On

''' <summary>
''' Slice 0097-16: the re-login net of the open window, for code that talks to the server and has no window of its own (the FOREXE
''' page requests, the upload of a signed PDF). The window installs its gate while it is open; without one the call runs as is.
''' </summary>
Public NotInheritable Class ShellReauth

    Public Shared Property Gate As ReauthGate = ReauthGate.Direct

    ''' <summary>
    ''' Raised just before the login window opens in the middle of a call: whoever is holding the operator's click while it waits for
    ''' that call must wait longer than usual.
    ''' </summary>
    Public Shared Event LoginWindowOpening As EventHandler

    Public Shared Sub NotifyLoginWindowOpening()
        Try
            RaiseEvent LoginWindowOpening(Nothing, EventArgs.Empty)
        Catch ex As Exception
            ' A listener must not stop the login window from opening.
            GlobalErrorLog.Write("ShellReauth.NotifyLoginWindowOpening", ex)
        End Try
    End Sub

End Class
