Imports System.Collections.Generic
Imports System.Text.Json.Serialization

' Slice 0097-13: sign-in with the certificate of the ANAF token, and its enrolment. The wire names are the
' ones of the portal routes (PYTHON/routes/portal).

''' <summary>Who a certificate belongs to and the units that user may open.</summary>
Public NotInheritable Class CertificateSignIn
    Public Sub New(email As String, units As IReadOnlyList(Of UnitInfo))
        Me.Email = email
        Me.Units = units
    End Sub

    Public ReadOnly Property Email As String
    Public ReadOnly Property Units As IReadOnlyList(Of UnitInfo)
End Class

''' <summary>
''' Answer of /api/portal/login: either a one-time code was e-mailed (<see cref="Pending"/> names it) or the
''' session is already open (<see cref="Token"/>).
''' </summary>
Public NotInheritable Class PortalSignInStep
    <JsonPropertyName("pending")> Public Property Pending As String
    <JsonPropertyName("email_masked")> Public Property EmailMasked As String
    <JsonPropertyName("token")> Public Property Token As String
End Class

''' <summary>One certificate the user has enrolled, as /api/portal/certificat/stare lists it.</summary>
Public NotInheritable Class EnrolledCertificate
    <JsonPropertyName("id")> Public Property Id As Integer
    <JsonPropertyName("subiect")> Public Property Subject As String
    <JsonPropertyName("emitent")> Public Property Issuer As String
    ''' <summary>ISO date and time; Nothing when the server could not read it.</summary>
    <JsonPropertyName("valid_pana")> Public Property ValidUntil As String
    <JsonPropertyName("activ")> Public Property Active As Boolean
End Class
