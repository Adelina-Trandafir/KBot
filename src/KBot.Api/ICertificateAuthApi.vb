Option Strict On
Imports System.Collections.Generic
Imports System.Security.Cryptography.X509Certificates
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Domain

''' <summary>
''' Slice 0097-13: sign-in with the certificate of the ANAF token, and the enrolment of that certificate.
''' The calls that carry a certificate go to the certificate host (<see cref="ApiOptions.CertificateBaseUrl"/>);
''' the token's own software asks for the PIN during the connection. Every refusal is an
''' <see cref="ApiException"/> with a message for the operator.
''' </summary>
Public Interface ICertificateAuthApi

    ''' <summary>Who the enrolled certificate belongs to and the units of that user.</summary>
    Function SignInAsync(certificate As X509Certificate2, ct As CancellationToken) As Task(Of CertificateSignIn)

    ''' <summary>The K-BOT session on one unit: what a password login answers.</summary>
    Function OpenSessionAsync(certificate As X509Certificate2, dc As String, machine As String,
                              ct As CancellationToken) As Task(Of LoginResult)

    ''' <summary>First step of managing the enrolment: the password, after which a code is e-mailed.</summary>
    Function StartEnrolSessionAsync(email As String, password As String, ct As CancellationToken) As Task(Of PortalSignInStep)

    ''' <summary>Second step: the e-mailed code. Returns the session that manages the enrolment.</summary>
    Function ConfirmEnrolCodeAsync(pending As String, code As String, ct As CancellationToken) As Task(Of String)

    Function GetEnrolledAsync(enrolToken As String, ct As CancellationToken) As Task(Of IReadOnlyList(Of EnrolledCertificate))

    ''' <summary>Enrols the certificate for the user of the session; the user's older one is switched off.</summary>
    Function EnrolAsync(enrolToken As String, certificate As X509Certificate2, ct As CancellationToken) As Task

    Function DisableAsync(enrolToken As String, id As Integer, ct As CancellationToken) As Task

End Interface
