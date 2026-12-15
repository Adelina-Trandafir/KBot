Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls

''' <summary>
''' «Jurnal activitate» as a macheta of its own (it used to be a page of the settings window): the log
''' viewer of <see cref="SetariJurnalView"/> -- the application's logs and, with a server, the server's --
''' in a page of the main window. The view is the same; it needs nothing from the settings window.
''' Slice 0089-04: the buttons of the page («Deschide dosarul», «Goleste jurnale», «Exporta») are in the right group of the
''' ribbon of the main window; the page answers for them through <see cref="IViewRibbon"/> and hands the work to the view.
''' </summary>
Public Class JurnalPage
    Implements IViewRibbon, IRibbonActionsView

    Public Sub New(k_api As IApiClient)
        InitializeComponent()
        jurnalView.ApiClient = k_api
    End Sub

    Private Sub JurnalPage_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            jurnalView.Activated()   ' the first activation loads the list
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("JurnalPage.JurnalPage_Load", ex)
        End Try
    End Sub

    ' ---- The right end of the ribbon (IViewRibbon): the buttons are made in the designer of AvacontMain ----

    ''' <summary>Never raised: the buttons look the same all the time the page is on screen.</summary>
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
        Return String.Empty   ' no button of this page changes its text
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

    Private Sub JurnalPage_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If e.CloseReason = CloseReason.UserClosing AndAlso Not jurnalView.CanClose() Then e.Cancel = True
        Catch ex As Exception
            GlobalErrorLog.Write("JurnalPage.JurnalPage_FormClosing", ex)
        End Try
    End Sub
End Class
