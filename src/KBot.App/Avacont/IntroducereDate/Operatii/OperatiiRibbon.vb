Option Strict On
Imports System.Collections.Generic

''' <summary>The ribbon buttons of the «Operatii contabile» window (slice AV02-09) and the rule that says how each one looks.</summary>
Public NotInheritable Class OperatiiRibbon

    Public Const KeySave As String = "operatii_salveaza"
    Public Const KeyDiscard As String = "operatii_renunta"

    ' Slice AV03-06: only the «Salarii» page has these; the other pages do not show them.
    Public Const KeyNewStat As String = "operatii_stat_nou"
    Public Const KeyRenameStat As String = "operatii_stat_redenumeste"
    Public Const KeyDeleteStat As String = "operatii_stat_sterge"
    Public Const KeyAddDocument As String = "operatii_stat_doc_adauga"
    Public Const KeyEditOperation As String = "operatii_stat_op_modifica"
    Public Const KeyDeleteOperation As String = "operatii_stat_op_sterge"
    Public Const KeyDeleteDocument As String = "operatii_stat_doc_sterge"

    ' Slice AV20-08: only the «Burse» page has this one.
    Public Const KeyImportBurse As String = "operatii_burse_importa"
    ' Slice AV20-10: takes the unticked, operated beneficiaries out of their operations.
    Public Const KeyEliminaBurse As String = "operatii_burse_elimina"

    Public Shared ReadOnly Keys As IReadOnlyList(Of String) = {KeyNewStat, KeySave, KeyDiscard, KeyRenameStat, KeyDeleteStat, KeyAddDocument, KeyEditOperation,
                                                                KeyDeleteOperation, KeyDeleteDocument, KeyImportBurse, KeyEliminaBurse}

    Private Sub New()
    End Sub

    ''' <summary>«Salveaza» and «Renunta» stand in the ribbon as long as the window is open; one that cannot be used now is dimmed. The buttons of
    ''' the pay rolls are hidden: the «Salarii» page answers for them itself.</summary>
    Public Shared Function StateOf(k_key As String, k_canSave As Boolean, k_canDiscard As Boolean) As ViewButtonState
        Select Case k_key
            Case KeySave
                Return If(k_canSave, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyDiscard
                Return If(k_canDiscard, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyNewStat, KeyRenameStat, KeyDeleteStat, KeyAddDocument, KeyEditOperation, KeyDeleteOperation, KeyDeleteDocument, KeyImportBurse, KeyEliminaBurse
                Return ViewButtonState.Hidden
            Case Else
                Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        End Select
    End Function

End Class
