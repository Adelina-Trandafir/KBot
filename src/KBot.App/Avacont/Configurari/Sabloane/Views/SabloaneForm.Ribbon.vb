Option Strict On
Imports KBot.Common

' Slice AV01-20: the window's buttons in the ribbon of the main window (it is modal; slice 0113-02 keeps the right end of the ribbon usable).
' They belong to the page in front, which says how each one looks and does the work.
Partial Public Class SabloaneForm
    Implements IViewRibbon

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Șabloane"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return SablonRibbon.Keys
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
            GlobalErrorLog.Write("SabloaneForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (event of a page). Only the page in front owns the buttons.
    Private Sub Page_RibbonStateChanged(sender As Object, e As EventArgs) Handles viewOperatiiM.RibbonStateChanged,
        viewOperatiiA.RibbonStateChanged, viewSalarii.RibbonStateChanged
        Try
            If _session Is Nothing OrElse Not ReferenceEquals(sender, ActivePage) Then Return
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SabloaneForm.Page_RibbonStateChanged", ex)
        End Try
    End Sub

End Class
