Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Controls

''' <summary>The ribbon buttons of the «Operatii contabile» window (slice AV02-09) and the rule that says how each one looks.
''' Slice RBB0-01: «Salveaza», «Renunta», adding, modifying and importing are the default commands; the keys here are the buttons the
''' pages have besides them.</summary>
Public NotInheritable Class OperatiiRibbon

    ' Slice AV03-06: only the «Salarii» page has these; the other pages do not show them.
    ''' <summary>«Stat nou» beside «Adaugare»: only while operations are on screen (otherwise it IS «Adaugare»).</summary>
    Public Const KeyNewStat As String = "operatii_stat_nou"
    Public Const KeyDeleteStat As String = "operatii_stat_sterge"
    Public Const KeyDeleteOperation As String = "operatii_stat_op_sterge"
    Public Const KeyDeleteDocument As String = "operatii_stat_doc_sterge"

    ' Slice AV20-10: takes the unticked, operated beneficiaries out of their operations.
    Public Const KeyEliminaBurse As String = "operatii_burse_elimina"

    Public Shared ReadOnly Keys As IReadOnlyList(Of String) = {KeyNewStat, KeyDeleteStat, KeyDeleteOperation, KeyDeleteDocument, KeyEliminaBurse}

    Private Sub New()
    End Sub

    ''' <summary>The page's own buttons for a page that has none of them: all hidden.</summary>
    Public Shared Function StateOf(k_key As String) As ViewButtonState
        If Not Keys.Contains(k_key) Then Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        Return ViewButtonState.Hidden
    End Function

    ''' <summary>«Salveaza» and «Renunta» stand in the ribbon as long as the window is open; one that cannot be used now is dimmed.</summary>
    Public Shared Sub Answer(e As ViewRibbonStateEventArgs, k_canSave As Boolean, k_canDiscard As Boolean)
        Select Case e.Action
            Case KBotRibbonAction.Save
                e.Show(k_canSave, "Salvează", "Înregistrează ce ați completat pe pagină: operațiile diverse sau facturile noi și plata cu ordinul ei.")
            Case KBotRibbonAction.Discard
                e.Show(k_canDiscard, "Renunță", "Renunță la ce ați completat pe pagină.")
        End Select
    End Sub

End Class
