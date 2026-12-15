Option Strict On
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
Imports System.Text.RegularExpressions

''' <summary>
''' SLICE-ME12-01: the certificate K-BOT keeps for the CJ Prahova site (the download of the transport tariffs, slice SC01-09) has a
''' last day. A few days before it, KBotAdmin says so at start-up, so the file is replaced before the download stops working.
''' The date is read from the file itself (the earliest end date of the certificates in it), never written by hand.
''' </summary>
Public Module CertificateWatch

    ''' <summary>The file, relative to the folder pushed to the server (the PYTHON folder).</summary>
    Public Const ChainRelativePath As String = "routes/avacont/introducere_date/transport_cadre/cjph_chain.txt"

    ''' <summary>How many days before the end the warning starts (and goes on at every start-up until the file is replaced).</summary>
    Public Const WarnDays As Integer = 30

    Private ReadOnly Block As New Regex("-----BEGIN CERTIFICATE-----[\s\S]+?-----END CERTIFICATE-----", RegexOptions.Compiled)

    ''' <summary>
    ''' The message to show the operator, or an empty text when nothing is to be said: no folder known, or the certificate is good for
    ''' more than <see cref="WarnDays"/> days. A missing or unreadable file IS said, because the download would then fail.
    ''' </summary>
    ''' <param name="k_localRoot">The folder pushed to the server.</param>
    Public Function ExpiryWarning(k_localRoot As String, k_today As Date) As String
        Try
            If String.IsNullOrWhiteSpace(k_localRoot) OrElse Not Directory.Exists(k_localRoot) Then Return String.Empty
            Dim k_path As String = Path.Combine(k_localRoot, ChainRelativePath.Replace("/"c, Path.DirectorySeparatorChar))
            Dim k_where As String = "PYTHON\routes\avacont\introducere_date\transport_cadre\cjph_chain.txt"
            If Not File.Exists(k_path) Then
                Return $"Lipsește fișierul cu certificatul pe care K-BOT îl păstrează pentru site-ul CJ Prahova ({k_where}). Fără el, descărcarea tarifelor de transport nu merge."
            End If
            Dim k_end As Date = Date.MaxValue
            For Each k_match As Match In Block.Matches(File.ReadAllText(k_path))
                Using k_cert As X509Certificate2 = X509Certificate2.CreateFromPem(k_match.Value)
                    If k_cert.NotAfter.Date < k_end Then k_end = k_cert.NotAfter.Date
                End Using
            Next
            If k_end = Date.MaxValue Then
                Return $"Fișierul cu certificatul pentru site-ul CJ Prahova ({k_where}) nu conține niciun certificat. Fără el, descărcarea tarifelor de transport nu merge."
            End If
            Dim k_days As Integer = CInt((k_end - k_today.Date).TotalDays)
            If k_days > WarnDays Then Return String.Empty
            Dim k_when As String = If(k_days < 0, $"a expirat pe {k_end:dd.MM.yyyy}",
                                      If(k_days = 0, $"expiră azi, {k_end:dd.MM.yyyy}", $"expiră pe {k_end:dd.MM.yyyy} (peste {k_days} zile)"))
            Return $"Certificatul pe care K-BOT îl păstrează pentru site-ul CJ Prahova {k_when}. " &
                   "După această dată, descărcarea tarifelor de la «Transport cadre» nu mai merge." & vbCrLf & vbCrLf &
                   $"Ce trebuie făcut: fișierul {k_where} se înlocuiește cu certificatul nou al site-ului, apoi se publică pe server."
        Catch ex As Exception
            GlobalErrorLog.Write("CertificateWatch.ExpiryWarning", ex)
            Throw
        End Try
    End Function

End Module
