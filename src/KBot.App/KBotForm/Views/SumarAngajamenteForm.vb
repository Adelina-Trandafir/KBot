Option Strict On
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' «Sumar Angajamente» (slice 0097-14, a modal window since 0097-15): the history of the list of ACTIVE angajamente as FOREXE reports it, next to what K-BOT holds.
''' A window of its own over the main window (opened from the ribbon, tab «Angajamente», group «Navigare», through <c>ShowModalAsync</c>), with the tree of versions on the
''' left (half as wide as it was on the page this window replaced) and the SAME grid the «Sumar» view of the main window shows with no angajament selected
''' (<see cref="SumarAngajamenteView.CompactGrid"/>). The window only hosts the view and hands over what it works with (<see cref="Bind"/>).
''' </summary>
Public Class SumarAngajamenteForm
    Implements IViewRibbon

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>The view in the window: the shell tells it when a version was stored and when a download failed.</summary>
    Friend ReadOnly Property View As SumarAngajamenteView
        Get
            Return sumarView
        End Get
    End Property

    ''' <summary>See <see cref="SumarAngajamenteView.Bind"/>.</summary>
    Friend Sub Bind(k_api As ISumarAngajamenteApi,
                    k_syncAngajament As Func(Of String, Task),
                    k_redownload As Func(Of Task),
                    k_selectInKbot As Action(Of String))
        Try
            sumarView.Bind(k_api, k_syncAngajament, k_redownload, k_selectInKbot)
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteForm.Bind", ex)
            Throw
        End Try
    End Sub

    ' ---- The right end of the ribbon (IViewRibbon): the manual download of the list, as in the «Sumar» view of the main window. «Inchide» is the ribbon's own. ----

    ' Nothing here changes while the window is open.
    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Sumar"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {AvacontMain.KeySumarDescarcaLista}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Return If(String.Equals(k_key, AvacontMain.KeySumarDescarcaLista, StringComparison.Ordinal), ViewButtonState.Enabled, ViewButtonState.Hidden)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary: the view logs and tells the operator what it must.
    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If String.Equals(k_key, AvacontMain.KeySumarDescarcaLista, StringComparison.Ordinal) Then sumarView.Redownload()
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteForm.RunRibbonButton", ex)
        End Try
    End Sub
End Class
