Option Strict On
Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls

' The commands of this window at the right end of the main ribbon («Adaugare», «Import» and its own «Nomenclatoare»), and the popup under
' «Adaugare» (slices BRS0-03 / BRS0-05 / RBB0-01).
Partial Friend Class BurseStatForm
    Implements IViewRibbon, IRibbonActionsView

    Friend Const KeyNomenclatoare As String = "stat_burse_nomenclatoare"
    Private Const AdaugaStatKey As String = "adauga_stat"
    Private Const AdaugaElevKey As String = "adauga_elev"

    Private _menuAdauga As CustomPopup

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return TitluStat
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyNomenclatoare}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If k_key <> KeyNomenclatoare Then Return ViewButtonState.Hidden
        Return If(CanWork, ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    Private ReadOnly Property CanWork As Boolean
        Get
            Return Not _busy AndAlso _context IsNot Nothing
        End Get
    End Property

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this window takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Select Case e.Action
            Case KBotRibbonAction.Add
                e.Show(CanWork, "Adaugă", "Adaugă statul unei luni sau un elev.")
            Case KBotRibbonAction.Import
                e.Show(CanWork, "Importă lista", "Aduce lista de elevi din fișierul Excel cu burse sau din «Burse».")
        End Select
    End Sub

    Private Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        OpenAdaugaMenu(e.Anchor, e.AnchorRect)
    End Sub

    ' UI boundary (ribbon command).
    Private Async Sub Actions_Import(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ImportClicked
        Try
            Await ImportaListaAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.Actions_Import")
        End Try
    End Sub

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (click on the window's own button in the view group).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyNomenclatoare : Await OpenNomenclatoareAsync(Nothing)
                Case Else : Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.RunRibbonButton")
        End Try
    End Sub

    ' ── «Adauga» ────────────────────────────────────────────────────────────────

    ''' <summary>The popup with «Adauga stat» and «Adauga elev», under the button that was pressed. UI boundary.</summary>
    Friend Sub OpenAdaugaMenu(k_anchor As Control, k_rect As Rectangle)
        Try
            If _menuAdauga IsNot Nothing AndAlso Not _menuAdauga.IsDisposed Then
                _menuAdauga.Close()
                Return
            End If
            If CustomPopup.ClosedJustNow OrElse k_rect.IsEmpty OrElse _busy OrElse _context Is Nothing Then Return
            _menuAdauga = New CustomPopup() With {
                .Text = "Adaugă", .MinimumPopupWidth = 200, .MaximumPopupWidth = 240,
                .FontSizeOffset = 2.0F, .IconBarVisible = True}
            _menuAdauga.Items.Add(New CustomPopupItem(AdaugaStatKey, "Adaugă stat", My.Resources.Resources.calendar))
            _menuAdauga.Items.Add(New CustomPopupItem(AdaugaElevKey, "Adaugă elev", My.Resources.Resources.plus_green))
            AddHandler _menuAdauga.ItemClicked, AddressOf MenuAdauga_ItemClicked
            _menuAdauga.ShowBelow(k_anchor, k_rect)
        Catch ex As Exception
            If _menuAdauga IsNot Nothing AndAlso Not _menuAdauga.IsDisposed Then _menuAdauga.Dispose()
            ArataEroareaBurse(Me, ex, "BurseStatForm.OpenAdaugaMenu")
        End Try
    End Sub

    ' UI boundary. The work opens windows of its own, so it starts after the popup has closed.
    Private Sub MenuAdauga_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            Dim k_key = e.Item.Key
            BeginInvoke(New Action(Sub() RunAdaugaItem(k_key)))
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.MenuAdauga_ItemClicked", ex)
        End Try
    End Sub

    ' UI boundary (deferred call, async Sub).
    Private Async Sub RunAdaugaItem(k_key As String)
        Try
            If IsDisposed Then Return
            Select Case k_key
                Case AdaugaStatKey : Await AdaugaStatAsync()
                Case AdaugaElevKey : Await OpenPupilAsync(Nothing)
                Case Else : Throw New ArgumentException($"Unknown entry of the add popup: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.RunAdaugaItem")
        End Try
    End Sub

    ' UI boundary. The button of the window of the secretary, which has no ribbon.
    Private Sub BtnAdauga_Click(sender As Object, e As EventArgs) Handles btnAdauga.Click
        Try
            OpenAdaugaMenu(btnAdauga, btnAdauga.ClientRectangle)
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.BtnAdauga_Click", ex)
        End Try
    End Sub
End Class
