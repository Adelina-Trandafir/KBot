Option Strict On
Imports System.Collections.Generic

''' <summary>The ribbon buttons of the «Ordine de plata» window (slices AV02-10 / AV02-14) and the rule that says how each one looks. They stand in the ribbon of the main window.</summary>
Public NotInheritable Class OpuriRibbon

    Public Const KeyAdd As String = "opuri_adauga"
    Public Const KeySave As String = "opuri_salveaza"
    Public Const KeyDiscard As String = "opuri_renunta"
    ''' <summary>Slice AV02-15: the PDF «Ordin de plata» of the order selected.</summary>
    Public Const KeyPrint As String = "opuri_tipareste"

    Public Shared ReadOnly Keys As IReadOnlyList(Of String) = {KeyAdd, KeySave, KeyDiscard, KeyPrint}

    Private Sub New()
    End Sub

    ''' <summary>Like Access (EnableDisable): «Adauga» while the tree works, «Salveaza» and «Renunta» while an order is added or modified; the others are dimmed. Slice OP01-01: «Modifica» moved to the node of the order.</summary>
    Public Shared Function StateOf(k_key As String, k_canAdd As Boolean, k_canSave As Boolean, k_canDiscard As Boolean, k_canPrint As Boolean) As ViewButtonState
        Select Case k_key
            Case KeyAdd
                Return If(k_canAdd, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeySave
                Return If(k_canSave, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyDiscard
                Return If(k_canDiscard, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyPrint
                Return If(k_canPrint, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case Else
                Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        End Select
    End Function

End Class
