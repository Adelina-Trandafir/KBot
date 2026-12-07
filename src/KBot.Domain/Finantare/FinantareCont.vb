Option Strict On

''' <summary>
''' What the server says about the Finantare.Org account of the unit (slice ORG0-01). The password is
''' NEVER here: only whether one is stored.
''' </summary>
Public NotInheritable Class FinantareCont
    ''' <summary>An account row exists on the unit's database.</summary>
    Public Property Configurat As Boolean
    Public Property Email As String = String.Empty
    ''' <summary>A password is stored (it is never sent back by the plain read).</summary>
    Public Property AreParola As Boolean
End Class

''' <summary>
''' The e-mail and the CLEAR password, for the robot that types them into the login page. Lives in
''' memory only for the length of one run; never written to a log, a file or the history.
''' </summary>
Public NotInheritable Class FinantareAcces
    Public Property Email As String = String.Empty
    Public Property Parola As String = String.Empty

    ''' <summary>Guards against a stray <c>ToString()</c> in a log line: the password stays out.</summary>
    Public Overrides Function ToString() As String
        Return $"FinantareAcces({Email}, ********)"
    End Function
End Class
