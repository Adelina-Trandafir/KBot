Option Strict On
Imports System.Collections.Generic

''' <summary>
''' Asked of the host by <see cref="KBotSense"/> (SLICE-ME23-04): the text of the editor and the place of the caret in; the rows and the part of the text they replace out.
''' Leave <see cref="Items"/> empty to show nothing.
''' </summary>
Public NotInheritable Class KBotSenseRequestEventArgs
    Inherits EventArgs

    Public Sub New(k_text As String, k_caret As Integer, k_forced As Boolean)
        Text = If(k_text, String.Empty)
        Caret = k_caret
        Forced = k_forced
    End Sub

    ''' <summary>The whole text of the editor.</summary>
    Public ReadOnly Property Text As String

    ''' <summary>Index of the caret in <see cref="Text"/>.</summary>
    Public ReadOnly Property Caret As Integer

    ''' <summary>True when the operator asked for the list (Ctrl+Space); False when it is the automatic check after typing.</summary>
    Public ReadOnly Property Forced As Boolean

    ''' <summary>The rows, in the order they are shown.</summary>
    Public ReadOnly Property Items As New List(Of KBotSenseItem)()

    ''' <summary>Index in <see cref="Text"/> where the word to replace starts.</summary>
    Public Property ReplaceStart As Integer

    ''' <summary>Length of the word to replace (0 = the rows are inserted at <see cref="ReplaceStart"/>).</summary>
    Public Property ReplaceLength As Integer

End Class
