Option Strict On
Imports System.Collections.Generic
Imports KBot.Controls

''' <summary>The ribbon buttons of the «Ordine de plata» window (slices AV02-10 / AV02-14) and the rule that says how each one looks. They stand in the
''' ribbon of the main window. Slice RBB0-01: adding, saving and dropping are the default commands.</summary>
Public NotInheritable Class OpuriRibbon

    ''' <summary>Slice AV02-15: the PDF «Ordin de plata» of the order selected.</summary>
    Public Const KeyPrint As String = "opuri_tipareste"

    Public Shared ReadOnly Keys As IReadOnlyList(Of String) = {KeyPrint}

    Private Sub New()
    End Sub

    Public Shared Function StateOf(k_key As String, k_canPrint As Boolean) As ViewButtonState
        If Not String.Equals(k_key, KeyPrint, StringComparison.Ordinal) Then Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        Return If(k_canPrint, ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    ''' <summary>Like Access (EnableDisable): «Adauga» while the tree works, «Salveaza» and «Renunta» while an order is added or modified; the others are dimmed. Slice OP01-01: «Modifica» moved to the node of the order.</summary>
    Public Shared Sub Answer(e As ViewRibbonStateEventArgs, k_canAdd As Boolean, k_canSave As Boolean, k_canDiscard As Boolean)
        Select Case e.Action
            Case KBotRibbonAction.Add
                e.Show(k_canAdd, "Adaugă OP", "Începe un ordin de plată nou. Numărul propus este provizoriu; numărul final îl dă salvarea.")
            Case KBotRibbonAction.Save
                e.Show(k_canSave, "Salvează OP", "Înregistrează ordinul de plată și facturile plătite de el.")
            Case KBotRibbonAction.Discard
                e.Show(k_canDiscard, "Renunță", "Renunță la ordinul de plată în lucru.")
        End Select
    End Sub

End Class
