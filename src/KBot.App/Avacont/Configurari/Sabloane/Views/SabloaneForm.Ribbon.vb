Option Strict On
Imports KBot.Common

' Slice AV01-20: the window's commands in the ribbon of the main window (it is modal; slice 0113-02 keeps the right end of the ribbon usable).
' Slice RBB0-01: they are the default ones, and they belong to the page in front.
Partial Public Class SabloaneForm
    Implements IViewRibbon, IRibbonActionsView

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Șabloane"
        End Get
    End Property

    ''' <summary>No button of its own in the view group.</summary>
    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return Array.Empty(Of String)()
        End Get
    End Property

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            If _session Is Nothing Then Return Nothing   ' designer only
            Return ActivePage.RibbonActions
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Return ViewButtonState.Hidden
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Throw New ArgumentException($"The «Sabloane» window has no ribbon button of its own: '{k_key}'.", NameOf(k_key))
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
