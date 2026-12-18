Option Strict On
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Extrase de cont» (slice 0080-03, operator 24.09.2026): every bank statement of the
''' database -- headers with or without an angajament, operations with CodContract, with only
''' CodContract, or with neither (those stand for something other than an angajament). Opened
''' standalone (modeless) from «Meniu → Extrase» (slice 0095-02; before that, modal from the
''' left icon of the main tree's footer); the download is the «Descarca extrase» button of the ribbon, in the group
''' of this window (slice 0114-08: the window has no download button of its own any more).
'''
''' <para>Slice EXT0-03: the window holds NO loading or statement logic of its own. Its body is the same
''' <see cref="ExtraseView"/> the shell hosts, in <see cref="ExtrasePanelMode.Toate"/> mode (every statement, the
''' window's own column layouts from «Setări → Extrase»); what stays here is the frame: «Închide», Escape, the
''' status line and being put away with its document.</para>
''' </summary>
Public Class ExtraseForm
    Implements IPutAway, IContextAware

    ' ── Slice 0097-18: follows the unit / year of the title bar ─────────────────

    ''' <summary>Asked before the unit or year changes. A read-only list: nothing to ask.</summary>
    Public Function CanFollowAsync(k_kinds As ContextKinds) As Task(Of Boolean) Implements IContextAware.CanFollowAsync
        Return Task.FromResult(True)
    End Function

    ''' <summary>Another unit or year: the page is built again (it holds the old unit's lists, accounts and clients).</summary>
    Public Function OnContextChangedAsync(k_e As ContextChangedEventArgs) As Task(Of ContextReaction) Implements IContextAware.OnContextChangedAsync
        Return Task.FromResult(If(k_e.Has(ContextKinds.Unit) OrElse k_e.Has(ContextKinds.Year), ContextReaction.Rebuilds, ContextReaction.Ignores))
    End Function

    Public Sub New(apiClient As IApiClient,
                   withReauth As Func(Of Func(Of Task(Of ExtraseInfo)), Task(Of ExtraseInfo)))
        InitializeComponent()
        panel.Initialize(apiClient, withReauth)
    End Sub

    Private Sub ExtraseForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Me.KeyPreview = True   ' Escape closes: there is no native X on a borderless window
            panel.Reincarca()
        Catch ex As Exception
            ' UI boundary (Load): log and swallow.
            GlobalErrorLog.Write("ExtraseForm.ExtraseForm_Load", ex)
        End Try
    End Sub

    ''' <summary>Reads the statements again (after the ribbon's «Descarca extrase» imported something).</summary>
    Friend Sub Reincarca()
        Try
            If Not IsDisposed Then panel.Reincarca()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseForm.Reincarca", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Slice 0113-01: the main window puts this page away: back to «Vizualizare», the document let go.</summary>
    Public Sub PutAway() Implements IPutAway.PutAway
        Try
            panel.PutAway()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseForm.PutAway", ex)
            Throw
        End Try
    End Sub

    Private Sub Panel_StatusChanged(k_text As String) Handles panel.StatusChanged
        lblStare.Text = If(k_text, String.Empty)
    End Sub

    Private Sub BtnInchide_Click(sender As Object, e As EventArgs) Handles btnInchide.Click
        Close()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        Try
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Escape Then Close()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseForm.OnKeyDown", ex)
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim scheme As ThemeScheme = ThemeManager.Current
            Dim p As ThemePalette = scheme.Palette
            ' The form background IS the 1px outline of the window (Padding(1)).
            BackColor = p.BorderColor
            tlyMain.BackColor = scheme.PanelBack()
            pnlCard.BackColor = scheme.PanelBack()
            tlySubsol.BackColor = scheme.PanelBack()
            lblStare.ForeColor = p.TextDimColor
            ButtonStyles.ApplySecondary(btnInchide, scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
