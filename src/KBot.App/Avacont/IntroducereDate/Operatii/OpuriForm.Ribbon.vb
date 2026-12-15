Option Strict On
Imports System.Collections.Generic
Imports KBot.Common

' Slices AV02-10 / AV02-14: the window's buttons in the ribbon of the main window (it is modal). They belong to the page in front, which says how each one looks and does the work.
Partial Public Class OpuriForm
    Implements IViewRibbon, IRibbonActionsView

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Ordine de plată"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return OpuriRibbon.Keys
        End Get
    End Property

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            If _session Is Nothing Then Return Nothing   ' designer only
            Return pageCodBare.RibbonActions
        End Get
    End Property

    ' UI boundary (event of the page): the default commands work on the data of the order, so the PDF goes away.
    Private Sub Page_ActionPressed(sender As Object, e As EventArgs) Handles pageCodBare.ActionPressed
        Try
            HidePdf()
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.Page_ActionPressed", ex)
        End Try
    End Sub

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If _session Is Nothing Then Return ViewButtonState.Hidden   ' designer only
        Return pageCodBare.RibbonState(k_key)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click): the page logs and tells the operator; nothing is thrown.
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If _session Is Nothing Then Return
            ' every button but «Tipareste» takes the PDF away: the data of the order are what the buttons work on
            If Not String.Equals(k_key, OpuriRibbon.KeyPrint, StringComparison.Ordinal) Then HidePdf()
            pageCodBare.RunRibbon(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (event of the page).
    Private Sub Page_RibbonStateChanged(sender As Object, e As EventArgs) Handles pageCodBare.RibbonStateChanged
        Try
            If _session Is Nothing Then Return
            ' the tree is locked while an order is added or modified, and the PDF gives way to the data
            treeOpuri.Enabled = Not pageCodBare.IsEditing
            If pageCodBare.IsEditing Then HidePdf()
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriForm.Page_RibbonStateChanged", ex)
        End Try
    End Sub

End Class
