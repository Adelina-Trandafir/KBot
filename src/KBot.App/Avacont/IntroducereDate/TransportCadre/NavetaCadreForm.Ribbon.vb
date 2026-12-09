Option Strict On
Imports System.Collections.Generic

' Slices SC01-06 / SC01-07: the buttons of this window at the right end of the main ribbon (the window is modal; slice 0113-02
' keeps that end usable). The buttons themselves are made in the designer of AvacontMain.
Partial Friend Class NavetaCadreForm
    Implements IViewRibbon

    Friend Const KeyLunaNoua As String = "naveta_luna_noua"
    Friend Const KeyPersoanaNoua As String = "naveta_persoana_noua"
    Friend Const KeyNomenclatoare As String = "naveta_nomenclatoare"

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyLunaNoua, KeyPersoanaNoua, KeyNomenclatoare}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Select Case k_key
            Case KeyLunaNoua : Return If(CanAddMonth(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
            ' Slice AV02-16: both work on a subunit; they wait for the pick when the window was opened on «Toate».
            Case KeyPersoanaNoua, KeyNomenclatoare : Return If(_sid > 0, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case Else : Return ViewButtonState.Hidden
        End Select
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If _busy OrElse _sid <= 0 Then Return
            Select Case k_key
                Case KeyLunaNoua
                    Await AddMonthAsync()
                Case KeyPersoanaNoua
                    Using k_box As New NavetaPersonForm(_api, _gate, _sid)
                        k_box.ShowDialog(Me)
                    End Using
                Case KeyNomenclatoare
                    Using k_box As New NavetaNomenclatoareForm(_api, _gate, _sid, _month)
                        k_box.ShowDialog(Me)
                    End Using
                Case Else
                    Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.RunRibbonButton")
        End Try
    End Sub
End Class
