Option Strict On

''' <summary>
''' Slice ADB0-06 (operator, 09.12.2026): THE LIST of documents for which Adobe's window trap (Save As taken over, script
''' alerts closed, «save changes before closing?» answered) is on. Every other PDF K-BOT shows (received invoices, Vercon /
''' Adechit reports, the CAB receipt, ...) is left to Adobe: no trap, Adobe's own windows stay on screen.
''' <para>
''' TO ADD A DOCUMENT: give it a <see cref="PdfDocKind"/> (the kind of its <see cref="PdfSigningSession"/>) and add that value
''' to <see cref="Kinds"/>. Nothing else changes: <c>ReaderHostPreview</c> asks <see cref="IsTrapped"/> at every document.
''' </para>
''' </summary>
Friend NotInheritable Class AdobeTrapDocuments

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The documents whose Adobe windows are trapped: DDF, ORD, CAB correction note, and OPME (not built yet: listed so it is
    ''' known; it takes effect the day OPME shows its PDF with a signing session of kind <see cref="PdfDocKind.Opme"/>).
    ''' </summary>
    Friend Shared ReadOnly Kinds As PdfDocKind() = {PdfDocKind.Ddf, PdfDocKind.Ord, PdfDocKind.Nc, PdfDocKind.Opme}

    ''' <summary>
    ''' True when the document about to be shown is on the list: it has a signing session and the session's kind is in
    ''' <see cref="Kinds"/>. No session (nothing to sign: no document, a file K-BOT does not sign) = not trapped.
    ''' </summary>
    Friend Shared Function IsTrapped(k_session As PdfSigningSession) As Boolean
        Return k_session IsNot Nothing AndAlso Array.IndexOf(Kinds, k_session.Kind) >= 0
    End Function

End Class
