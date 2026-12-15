Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls

''' <summary>
''' «Jurnal activitate» as a modal window of the main window (slice 0089-05, a trial; it was <see cref="JurnalPage"/>, a page): the log viewer
''' of <see cref="SetariJurnalView"/> in a window with the defaults of every modal window (<c>KBotModalForm</c>: opening size and place, caption
''' bar with maximise, resize band). Its buttons -- «Deschide dosarul», «Goleste jurnale», «Exporta» -- are in the right group of the ribbon
''' while it is open (<see cref="IViewRibbon"/>); «Inchide» is the ribbon's own. The view is the same; it needs nothing from the settings window.
''' </summary>
Public Class JurnalForm
    Implements IViewRibbon, IRibbonActionsView

    Public Sub New(k_api As IApiClient)
        InitializeComponent()
        jurnalView.ApiClient = k_api
    End Sub

    Private Sub JurnalForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            jurnalView.Activated()   ' the first activation loads the list
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("JurnalForm.JurnalForm_Load", ex)
        End Try
    End Sub

    ' ---- The right end of the ribbon (IViewRibbon): the buttons are made in the designer of AvacontMain ----

    ''' <summary>Never raised: the buttons look the same all the time the window is open.</summary>
    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Jurnal activitate"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return SetariJurnalView.AllRibbonKeys
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Return If(SetariJurnalView.AllRibbonKeys.Contains(k_key), ViewButtonState.Enabled, ViewButtonState.Hidden)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty   ' no button of this window changes its text
    End Function

    ''' <summary>The default commands are those of the view (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return jurnalView.RibbonActions
        End Get
    End Property

    ''' <summary>«Deschide dosarul» and «Goleste jurnale».</summary>
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        jurnalView.RunRibbon(k_key)
    End Sub
End Class
