Option Strict On

''' <summary>
''' DIR1-05: which unit database the client talks to now. Something kept on this computer for later (a signed PDF that did not
''' reach the server) has to remember it, because document keys repeat from one unit database to another. Kept out of
''' <see cref="IApiClient"/> on purpose, like <see cref="IDdfSendApi"/>: the test fakes of the big interface need not learn it.
''' </summary>
Public Interface ISessionUnit
    ''' <summary>The database of the session's unit; empty when there is no session.</summary>
    ReadOnly Property UnitDb As String
End Interface

Partial Public Class ApiClient
    Implements ISessionUnit

    Public ReadOnly Property UnitDb As String Implements ISessionUnit.UnitDb
        Get
            Return If(_session?.DbName, String.Empty)
        End Get
    End Property

End Class
