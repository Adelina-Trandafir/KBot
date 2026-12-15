Option Strict On
Imports System.Collections.Generic
Imports KBot.Common

' Slice AV02-09: the window's buttons in the ribbon of the main window (it is modal; slice 0113-02 keeps the right end of the ribbon usable).
' They belong to the page in front, which says how each one looks and does the work.
Partial Public Class OperatiiSabloaneForm
    Implements IViewRibbon, IRibbonActionsView

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Operații contabile"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return OperatiiRibbon.Keys
        End Get
    End Property

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            If _session Is Nothing Then Return Nothing   ' designer only
            Return ActivePage.RibbonActions
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If _session Is Nothing Then Return ViewButtonState.Hidden   ' designer only
        Return ActivePage.RibbonState(k_key)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click): the page logs and tells the operator; nothing is thrown.
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If _session Is Nothing OrElse _switching Then Return
            ActivePage.RunRibbon(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (event of a page). Only the page in front owns the buttons.
    Private Sub Page_RibbonStateChanged(sender As Object, e As EventArgs) Handles pageDiverse.RibbonStateChanged, pageFacturi.RibbonStateChanged,
        pageSalarii.RibbonStateChanged, pageBurse.RibbonStateChanged
        Try
            If _session Is Nothing OrElse Not ReferenceEquals(sender, ActivePage) Then Return
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.Page_RibbonStateChanged", ex)
        End Try
    End Sub

End Class
