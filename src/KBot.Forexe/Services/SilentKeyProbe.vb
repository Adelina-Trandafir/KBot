Option Strict On
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography.X509Certificates
Imports KBot.Common

''' <summary>
''' Slice 0097-13: can the private key of a certificate be opened WITHOUT Windows showing a window?
''' Opening a key whose token is not plugged in, or whose cloud account is not signed in, makes Windows ask
''' for it. The picker looks at every certificate of the store, so it must never ask: such a certificate is
''' left out of the list until its token is available.
''' <para>The key is only opened and released at once. Nothing is signed and no PIN is asked.</para>
''' </summary>
Friend NotInheritable Class SilentKeyProbe

    Private Const CRYPT_ACQUIRE_SILENT_FLAG As UInteger = &H40UI
    ' CNG keys are accepted too; the key spec then says which kind of handle came back.
    Private Const CRYPT_ACQUIRE_ALLOW_NCRYPT_KEY_FLAG As UInteger = &H10000UI
    Private Const CERT_NCRYPT_KEY_SPEC As UInteger = &HFFFFFFFFUI

    Private Sub New()
    End Sub

    ''' <summary>
    ''' True = the key opens silently. False = it does not, and <paramref name="k_errorCode"/> is the Windows
    ''' code that says why. Interop boundary: logs and rethrows.
    ''' </summary>
    Public Shared Function CanOpen(cert As X509Certificate2, ByRef k_errorCode As Integer) As Boolean
        ArgumentNullException.ThrowIfNull(cert)
        Try
            Dim k_handle As IntPtr = IntPtr.Zero
            Dim k_keySpec As UInteger = 0UI
            Dim k_mustFree As Boolean = False
            If Not CryptAcquireCertificatePrivateKey(cert.Handle,
                    CRYPT_ACQUIRE_SILENT_FLAG Or CRYPT_ACQUIRE_ALLOW_NCRYPT_KEY_FLAG,
                    IntPtr.Zero, k_handle, k_keySpec, k_mustFree) Then
                k_errorCode = Marshal.GetLastWin32Error()
                Return False
            End If
            k_errorCode = 0
            If k_mustFree Then
                ' Released at once, so the card is not held and the PIN is not locked. The results of the two
                ' release calls are not read: there is nothing to do about a handle that cannot be released.
                If k_keySpec = CERT_NCRYPT_KEY_SPEC Then
                    NCryptFreeObject(k_handle)
                Else
                    CryptReleaseContext(k_handle, 0UI)
                End If
            End If
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("SilentKeyProbe.CanOpen", ex)
            Throw
        End Try
    End Function

    <DllImport("crypt32.dll", SetLastError:=True)>
    Private Shared Function CryptAcquireCertificatePrivateKey(pCert As IntPtr, dwFlags As UInteger, pvParameters As IntPtr,
                                                              ByRef phCryptProvOrNCryptKey As IntPtr,
                                                              ByRef pdwKeySpec As UInteger,
                                                              <MarshalAs(UnmanagedType.Bool)> ByRef pfCallerFree As Boolean) _
        As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("advapi32.dll", SetLastError:=True)>
    Private Shared Function CryptReleaseContext(hProv As IntPtr, dwFlags As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("ncrypt.dll")>
    Private Shared Function NCryptFreeObject(hObject As IntPtr) As Integer
    End Function

End Class
