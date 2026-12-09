Option Strict On
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>SLICE-AV08-10 — fereastra modală care găzduiește editorul și ribbonul notei manuale.</summary>
Public Class NotaManualaForm
    Implements IPopupCaptionContext

    ' Slice 0113-05: what the note works on, shown on the application's caption bar while the window is maximised.
    Private _captionSubunit As Integer?
    Private ReadOnly _captionYear As Integer?

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Slice AV02-16: opened on «Toate» (no subunit): the window offers the subunits in its bar, warns, and shows no values until one is picked.
    Private _picker As PopupSubunitPicker
    Private _mustPick As Boolean

    ''' <param name="sid">The subunit; Nothing = the application is on «Toate» and the operator picks it in the title bar of this window.</param>
    ''' <param name="mainBar">The application's caption bar (needed only when <paramref name="sid"/> is Nothing).</param>
    Public Sub New(api As INotaManualaApi, gate As ReauthGate, sid As Integer?, an As Integer, idOper As Integer?,
                   Optional mainBar As KBotCaptionBar = Nothing, Optional session As SessionContext = Nothing)
        Me.New()
        _captionSubunit = sid
        _captionYear = an
        notaManualaView.Configureaza(api, gate, sid.GetValueOrDefault(), an, idOper)
        If sid.HasValue OrElse mainBar Is Nothing OrElse session Is Nothing Then Return
        _picker = New PopupSubunitPicker(Me, capBar, mainBar, session, "Notă manuală",
                                         "Alegeți o subunitate în bara de titlu: nota manuală se salvează pe o subunitate.")
        _mustPick = _picker.Prepare()
        AddHandler _picker.Picked, AddressOf Picker_Picked
    End Sub

    ''' <summary>The subunit the note works on (the one picked in the window when it was opened on «Toate»); Nothing while none is chosen.</summary>
    Public ReadOnly Property Subunitate As Integer?
        Get
            Return _captionSubunit
        End Get
    End Property

    ' UI boundary (event of the picker): the note reads its lists for the subunit picked.
    Private Async Sub Picker_Picked(sender As Object, e As PopupSubunitPickedEventArgs)
        Try
            _captionSubunit = e.IdSubunitate
            _mustPick = False
            notaManualaView.SeteazaSubunitate(e.IdSubunitate)
            Await notaManualaView.IncarcaDateAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("NotaManualaForm.Picker_Picked", ex)
        End Try
    End Sub

    Private ReadOnly Property CaptionYear As Integer? Implements IPopupCaptionContext.CaptionYear
        Get
            Return _captionYear
        End Get
    End Property

    Private ReadOnly Property CaptionSubunitId As Integer? Implements IPopupCaptionContext.CaptionSubunitId
        Get
            Return _captionSubunit
        End Get
    End Property

    Public ReadOnly Property Salvat As Boolean
        Get
            Return notaManualaView.Salvat
        End Get
    End Property

    Public ReadOnly Property Rezultat As NotaManualaRezultat
        Get
            Return notaManualaView.Rezultat
        End Get
    End Property

    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        If _mustPick Then
            _picker.WarnAndDrop()
            Return
        End If
        Await notaManualaView.IncarcaDateAsync()
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If notaManualaView.SalvareInCurs Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub NotaManualaView_TextChanged(sender As Object, e As EventArgs) Handles notaManualaView.TextChanged
        If String.IsNullOrEmpty(notaManualaView.Text) Then Return
        Text = notaManualaView.Text
        capBar.Text = Text
    End Sub

    'Private Sub NotaManualaView_StareActiuniSchimbata(sender As Object, e As EventArgs) Handles notaManualaView.StareActiuniSchimbata
    '    For Each buton As KBotRibbonButton In ribbon.PinnedButtons
    '        Dim stare As ViewButtonState = notaManualaView.StareActiune(buton.Key)
    '        buton.Visible = stare <> ViewButtonState.Hidden
    '        buton.Enabled = stare = ViewButtonState.Enabled
    '    Next
    '    ribbon.InvalidateLayout()
    'End Sub

    Private Sub NotaManualaView_SalvareFinalizata(sender As Object, e As EventArgs) Handles notaManualaView.SalvareFinalizata
        DialogResult = DialogResult.OK
    End Sub

    Private Async Sub Ribbon_ItemClicked(sender As Object, e As KBotRibbonItemClickedEventArgs)
        Try
            Await notaManualaView.ExecutaActiuneAsync(e.Key)
        Catch ex As Exception
            notaManualaView.ArataEroare(ex)
        End Try
    End Sub
End Class
