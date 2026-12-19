Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Controls

' SLICE-PDF01-03: the commands of the window in the right end of the ribbon of the main window (the window is modal):
' «Macheta implicita» and «Config. in Adobe» are its own buttons, «Salvare» is the default command of the ribbon.
Partial Public Class CfpSignatureForm
    Implements IViewRibbon, IRibbonActionsView

    Public Const KeyDefault As String = "cfp_macheta_implicita"
    Public Const KeyAdobe As String = "cfp_config_adobe"

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Private WithEvents _actions As New ViewRibbonActions()

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Semnătura CFPP"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyDefault, KeyAdobe}
        End Get
    End Property

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If Not String.Equals(k_key, KeyDefault, StringComparison.Ordinal) AndAlso Not String.Equals(k_key, KeyAdobe, StringComparison.Ordinal) Then
            Return ViewButtonState.Hidden
        End If
        Return If(_busy OrElse _layout Is Nothing, ViewButtonState.Dimmed, ViewButtonState.Enabled)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click): the work logs and tells the operator; nothing is thrown.
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If _busy OrElse _layout Is Nothing Then Return
            Select Case k_key
                Case KeyDefault : ResetLayout()
                Case KeyAdobe : ConfigureAdobe()
                Case Else : Throw New ArgumentException($"The signature window has no ribbon button '{k_key}'.", NameOf(k_key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("CfpSignatureForm.RunRibbonButton", ex)
        End Try
    End Sub

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        If e.Action = KBotRibbonAction.Save Then
            e.Show(IsDirty AndAlso Not _busy, "Salvare", "Salvează macheta semnăturii, pentru acest rol, titular și variantă.")
        End If
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveLayout()
    End Sub

End Class
