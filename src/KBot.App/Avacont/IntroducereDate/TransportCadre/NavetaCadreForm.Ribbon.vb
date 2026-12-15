Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Controls

' Slices SC01-06 / SC01-07: the buttons of this window at the right end of the main ribbon (the window is modal; slice 0113-02
' keeps that end usable). The buttons themselves are made in the designer of AvacontMain.
Partial Friend Class NavetaCadreForm
    Implements IViewRibbon, IRibbonActionsView

    Friend Const KeyPersoanaNoua As String = "naveta_persoana_noua"
    Friend Const KeyNomenclatoare As String = "naveta_nomenclatoare"
    Friend Const KeyAdauga As String = "naveta_adauga_rand"        ' slice SC01-13: «Adaugă» of the page on screen (a person / a settlement)
    Friend Const KeyReincarca As String = "naveta_reincarca"       ' slice SC01-13

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyPersoanaNoua, KeyNomenclatoare, KeyAdauga, KeyReincarca}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Select Case k_key
            ' Slice AV02-16: both work on a subunit; they wait for the pick when the window was opened on «Toate».
            Case KeyPersoanaNoua, KeyNomenclatoare : Return If(_sid > 0, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            ' Slice SC01-13: the buttons that were in the window.
            Case KeyAdauga : Return If(_sid > 0 AndAlso Editable(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyReincarca : Return If(_sid > 0 AndAlso Not _busy, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case Else : Return ViewButtonState.Hidden
        End Select
    End Function

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this window takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    ' Slice RBB0-01: «Adaugare» is «Adauga luna»; «Persoana noua» keeps its own button.
    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Select Case e.Action
            Case KBotRibbonAction.Add
                e.Show(CanAddMonth(), "Adaugă lună", "Adaugă luna care urmează după ultima din anul de lucru. Dacă anul nu are nicio lună, o scrieți dumneavoastră.")
            Case KBotRibbonAction.Save   ' slice SC01-13
                e.Show(Editable() AndAlso _dirty, "Salvează luna", "Salvează pontajul și deconturile lunii. Luna se salvează pe loc, rând cu rând.")
        End Select
    End Sub

    ' UI boundary (ribbon command).
    Private Async Sub Actions_Add(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.AddClicked
        Try
            If _busy OrElse _sid <= 0 Then Return
            Await AddMonthAsync()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.Actions_Add")
        End Try
    End Sub

    ' Slice SC01-13: «Adauga» says what it adds on the page on screen.
    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        If k_key = KeyAdauga Then Return If(navPagini.SelectedKey = PrezentaKey, "Adaugă pontaj", "Adaugă decont")
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If _busy OrElse _sid <= 0 Then Return
            Select Case k_key
                Case KeyPersoanaNoua
                    Using k_box As New NavetaPersonForm(_api, _gate, _sid)
                        Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                        If Not IsDisposed AndAlso k_box.DialogResult = DialogResult.OK Then PersonAdded(k_box.Result)
                    End Using
                Case KeyAdauga
                    Await OpenRowAsync(navPagini.SelectedKey = PrezentaKey, Nothing)
                Case KeyReincarca
                    Await LoadMonthAsync(_month, _group, True)
                Case KeyNomenclatoare
                    ' Slice SC01-08: through the main window, so the right end of the ribbon follows this window («Descarca nomenclatoare», «Iesire»).
                    Using k_box As New NavetaNomenclatoareForm(_api, _gate, _sid, _month, _robotReport)
                        Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                    End Using
                    If Not IsDisposed Then Await RefreshCalendarAsync()   ' slice SC01-12: holidays may have been downloaded there
                Case Else
                    Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.RunRibbonButton")
        End Try
    End Sub
End Class
