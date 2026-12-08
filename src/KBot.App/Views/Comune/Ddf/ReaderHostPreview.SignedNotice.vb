Option Strict On
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice ADB0-05 (operator, 08.12.2026): a document signed in this session stays locked (ADB0-04) until it is closed,
''' and EVERY click on it says so. Windows hands the mouse input of a disabled child to its parent, so a click on the
''' locked <c>pnlHost</c> arrives here, on the surface itself; a click on an unlocked one goes to Adobe and never does.
''' </summary>
Partial Public Class ReaderHostPreview

    ' The document on screen was signed in this session, in a window with a tree to reopen it from.
    Private _signedHere As Boolean

    ' Called by the Signing setter, for the session leaving and the one arriving.
    Private Sub FollowSigning(k_old As PdfSigningSession, k_new As PdfSigningSession)
        If k_old IsNot Nothing Then RemoveHandler k_old.Completed, AddressOf OnSignedOnScreen
        If k_new IsNot Nothing Then AddHandler k_new.Completed, AddressOf OnSignedOnScreen
    End Sub

    ' UI thread (the session posts back to it). UI boundary: log and swallow.
    Private Sub OnSignedOnScreen(k_session As PdfSigningSession, k_outcome As PdfSigningOutcome)
        Try
            If k_outcome Is Nothing OrElse Not k_session.ReopenFromTree Then Return
            If k_outcome.Status <> PdfSigningStatus.Uploaded AndAlso k_outcome.Status <> PdfSigningStatus.Queued Then Return
            ' The window may have put another document up before this handler ran.
            If Not String.Equals(k_session.DisplayedPath, _requestedPath, StringComparison.OrdinalIgnoreCase) Then Return
            _signedHere = True
        Catch ex As Exception
            GlobalErrorLog.Write("ReaderHostPreview.OnSignedOnScreen", ex)
        End Try
    End Sub

    ' Any mouse button. UI boundary: log and swallow.
    Private Sub ReaderHostPreview_MouseUp(sender As Object, e As MouseEventArgs) Handles Me.MouseUp
        Try
            If Not _signedHere OrElse Not pnlHost.Visible OrElse Not pnlHost.Bounds.Contains(e.Location) Then Return
            SigningMessages.ShowLockedSigned(FindForm())
        Catch ex As Exception
            GlobalErrorLog.Write("ReaderHostPreview.MouseUp", ex)
        End Try
    End Sub

End Class
