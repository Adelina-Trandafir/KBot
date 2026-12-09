Option Strict On
Imports System.Collections.Generic
Imports KBot.Domain

''' <summary>Slice OP02-01 -- the list of the orders was read: the window builds its tree from <see cref="Lines"/> and says in <see cref="Selected"/> which order the tree selected.</summary>
Public NotInheritable Class OpuriListEventArgs
    Inherits EventArgs

    ''' <summary>Every order of the list (all kinds of beneficiary: the tree shows one kind at a time).</summary>
    Public ReadOnly Property Lines As IReadOnlyList(Of OpuriLinie)

    ''' <summary>The order the page wants selected (0 = the first one of the tree).</summary>
    Public ReadOnly Property SelectId As Integer

    ''' <summary>True after a new order was saved: it is one of a supplier, so the tree shows the suppliers.</summary>
    Public ReadOnly Property ResetKind As Boolean

    ''' <summary>Set by the window: the order the tree ended up with selected; Nothing = none.</summary>
    Public Property Selected As OpuriLinie

    Public Sub New(k_lines As IReadOnlyList(Of OpuriLinie), k_selectId As Integer, k_resetKind As Boolean)
        Lines = k_lines
        SelectId = k_selectId
        ResetKind = k_resetKind
    End Sub
End Class

''' <summary>Slice OP02-01 -- the PDF «Ordin de plata» of the order selected was written to <see cref="Path"/>: the window shows it over the data.</summary>
Public NotInheritable Class OpuriPdfEventArgs
    Inherits EventArgs

    Public ReadOnly Property Path As String

    Public Sub New(k_path As String)
        Path = k_path
    End Sub
End Class
