Option Strict On

''' <summary>The window events PDFV2 listens to (slice PDFV-01).</summary>
Public Enum PdfV2EventKind
    ObjectCreate
    ObjectDestroy
    ObjectShow
    ObjectHide
    StateChange
    LocationChange
    Foreground
    DialogStart
    DialogEnd
End Enum

''' <summary>
''' One window event as the hub delivers it: what Windows reported plus how long it waited in our queue. A plain value:
''' the callback of the hook builds it and every subscriber reads it on the UI thread.
''' </summary>
Public Structure PdfV2WinEvent
    Public Kind As PdfV2EventKind
    Public Hwnd As IntPtr
    Public IdObject As Integer
    Public IdChild As Integer
    Public ThreadId As UInteger
    ''' <summary>The system tick count at which the event happened (32-bit, wraps).</summary>
    Public Timestamp As UInteger
    ''' <summary>How long the event waited before the hub saw it: a large value = the UI thread was busy that long.</summary>
    Public LagMs As Long
    ''' <summary>The value of <c>PdfV2Log.Elapsed</c> when the hub received the event.</summary>
    Public ReceivedAtMs As Long

    ''' <summary>Short name of the kind, for the log.</summary>
    Public ReadOnly Property KindName As String
        Get
            Select Case Kind
                Case PdfV2EventKind.ObjectCreate : Return "CREATE"
                Case PdfV2EventKind.ObjectDestroy : Return "DESTROY"
                Case PdfV2EventKind.ObjectShow : Return "SHOW"
                Case PdfV2EventKind.ObjectHide : Return "HIDE"
                Case PdfV2EventKind.StateChange : Return "STATECHANGE"
                Case PdfV2EventKind.LocationChange : Return "LOCATIONCHANGE"
                Case PdfV2EventKind.Foreground : Return "FOREGROUND"
                Case PdfV2EventKind.DialogStart : Return "DIALOGSTART"
                Case PdfV2EventKind.DialogEnd : Return "DIALOGEND"
                Case Else : Return Kind.ToString()
            End Select
        End Get
    End Property
End Structure

''' <summary>Whoever wants the hub's events (a trap, a viewer). Called on the UI thread, inside the hook callback.</summary>
Public Interface IPdfV2EventSink
    ''' <summary>The name the log prints for this subscriber.</summary>
    ReadOnly Property SinkName As String

    ''' <summary>
    ''' One event. Must be quick and must NOT throw (the hub logs and swallows what escapes). Anything long (a dialog to
    ''' answer, a modal box) is posted, never run inside the callback.
    ''' </summary>
    Sub OnPdfV2Event(k_event As PdfV2WinEvent)
End Interface
