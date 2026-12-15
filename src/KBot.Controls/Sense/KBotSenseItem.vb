Option Strict On

''' <summary>What a <see cref="KBotSenseItem"/> stands for: it picks the letter and the colour in front of the row.</summary>
Public Enum KBotSenseKind
    ''' <summary>A table (T).</summary>
    Table = 0
    ''' <summary>A column (C).</summary>
    Column = 1
    ''' <summary>A word of the language (K).</summary>
    Keyword = 2
End Enum

''' <summary>
''' One suggestion of <see cref="KBotSense"/> (SLICE-ME23-04): what the row shows (<see cref="Text"/>, the <see cref="Detail"/> on its right) and what is written when it is chosen
''' (<see cref="InsertText"/>; the text itself when empty).
''' </summary>
Public NotInheritable Class KBotSenseItem

    Public Sub New(k_text As String, k_kind As KBotSenseKind, Optional k_detail As String = "", Optional k_insertText As String = "")
        ArgumentException.ThrowIfNullOrEmpty(k_text)
        Text = k_text
        Kind = k_kind
        Detail = If(k_detail, String.Empty)
        InsertText = If(k_insertText, String.Empty)
    End Sub

    ''' <summary>The name shown in the row.</summary>
    Public ReadOnly Property Text As String

    ''' <summary>The kind of the row.</summary>
    Public ReadOnly Property Kind As KBotSenseKind

    ''' <summary>Dimmed text on the right of the row (the type of a column, for instance).</summary>
    Public ReadOnly Property Detail As String

    ''' <summary>What replaces the word being typed when the row is chosen; empty = <see cref="Text"/>.</summary>
    Public ReadOnly Property InsertText As String

    ''' <summary>The text that is written when the row is chosen.</summary>
    Public ReadOnly Property Inserted As String
        Get
            Return If(InsertText.Length > 0, InsertText, Text)
        End Get
    End Property

End Class
