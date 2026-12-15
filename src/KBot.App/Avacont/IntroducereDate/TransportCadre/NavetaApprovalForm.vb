Option Strict On
Imports System.Collections.Generic
Imports KBot.Controls

''' <summary>The board decision written when a month is closed (slices SC01-02 / SC01-06). Slice SC01-13: no buttons in the window; «Salvare»
''' and «Renunță» are the ribbon's own.</summary>
Friend Class NavetaApprovalForm
    Implements IViewRibbon, IRibbonActionsView

    Private ReadOnly _ribbon As NavetaDialogRibbon

    Public Sub New()
        InitializeComponent()
        _ribbon = New NavetaDialogRibbon(Me, "Închide luna", "Închide luna cu hotărârea scrisă aici. Luna închisă nu se mai modifică.",
                                         AddressOf Confirm, Function() True)
    End Sub

    Public ReadOnly Property Approval As String
        Get
            Return txtHotarare.Text.Trim()
        End Get
    End Property

    ' UI boundary (ribbon «Salvare»).
    Private Sub Confirm()
        Try
            If Approval.Length = 0 Then
                Avertizeaza(Me, "Completați numărul și data hotărârii consiliului de administrație.")
                Return
            End If
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaApprovalForm.Apply")
        End Try
    End Sub

    ' ── Ribbon (slice SC01-13): only the default Save / Discard ─────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return Array.Empty(Of String)()
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Return ViewButtonState.Hidden
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
    End Sub

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _ribbon.Actions
        End Get
    End Property
End Class
