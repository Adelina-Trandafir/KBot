Option Strict On
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Unitate» (slice 0114-31, operator 05.12.2026): the unit as the ISSUER of the E-Factura invoices, on one page of the settings
''' window. Slice 0114-32 (operator, 05.12.2026): two tabs (a horizontal nav list), «Date unitate» and «Semnare DDF».
'''
''' <para><b>Date unitate.</b> The data of the unit (name, tax code, address, series, ...) on top, and under them the grid of the unit's
''' IBAN accounts, with a splitter between them. The work is that of the two dialogs, unchanged: this page only holds
''' <see cref="DateUnitateForm"/> and <see cref="ConturiForm"/> inside its two panels (<c>EmbedIn</c>); the dialogs themselves still
''' serve the issued-invoices window. Both are built when the page is first shown, and again if the open unit changed in the meantime
''' -- what is on the page must never be saved into another unit. «Preia de la ANAF» and «Salveaza» are not on the page: they are
''' buttons of the ribbon (<see cref="ISetariRibbon"/>) while this tab is on screen; «Salveaza» writes what was changed (the data, the
''' accounts, or both). The accounts grid has a «+» and edits an account, it never deletes one. Leaving the window with unsaved changes asks.</para>
'''
''' <para><b>Semnare DDF.</b> The page <see cref="SetariSemnareDdfView"/>, as it was, now a tab of this one.</para>
''' </summary>
Public Class SetariUnitateView
    Implements ISetariView, IThemedContainer, ISetariRibbon, IRibbonActionsView

    Friend Const KeyAnaf As String = "setari_unitate_anaf"

    ' Tab keys of navPagini (authored in the designer).
    Private Const PAGE_DATE As String = "date"
    Private Const PAGE_SEMNARE As String = "semnareddf"

    Private ReadOnly _session As SessionContext
    Private ReadOnly _api As IApiClient
    Private ReadOnly _gate As ReauthGate = ReauthGate.Direct   ' slice 0097-16

    Private _date As DateUnitateForm
    Private _conturi As ConturiForm
    Private _semnare As SetariSemnareDdfView
    ' The unit the two forms were built for.
    Private _dbName As String = String.Empty
    Private _loading As Boolean

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged
    Public Event RibbonStateChanged As EventHandler Implements ISetariRibbon.RibbonStateChanged

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _session = New SessionContext()
    End Sub

    Public Sub New(k_session As SessionContext, k_api As IApiClient, Optional k_gate As ReauthGate = Nothing)
        ArgumentNullException.ThrowIfNull(k_session)
        ArgumentNullException.ThrowIfNull(k_api)
        InitializeComponent()
        _session = k_session
        _api = k_api
        _gate = If(k_gate, ReauthGate.Direct)
        ' Raises SelectionChanged, which shows the first tab.
        navPagini.SelectedKey = PAGE_DATE
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "unitate"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Try
            If _date IsNot Nothing AndAlso Not _date.IsDisposed AndAlso Not _date.CanLeave() Then Return False
            If _conturi IsNot Nothing AndAlso Not _conturi.IsDisposed AndAlso Not _conturi.CanLeave() Then Return False
            If _semnare IsNot Nothing AndAlso Not _semnare.CanClose() Then Return False
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.CanClose", ex)
            Return True
        End Try
    End Function

    ' UI boundary: the page is built here (async); every failure is told on the status band, never thrown.
    Public Sub Activated() Implements ISetariView.Activated
        If pnlSemnare.Visible AndAlso _semnare IsNot Nothing Then
            _semnare.Activated()
        Else
            BuildAsync()
        End If
    End Sub

    ' ---------------- tabs (slice 0114-32) ----------------

    Private Sub NavPagini_SelectionChanged(key As String) Handles navPagini.SelectionChanged
        Try
            Select Case key
                Case PAGE_DATE
                    pnlSemnare.Visible = False
                    pnlDate.Visible = True
                    ' Back from the other tab: the forms were built already (or the unit changed meanwhile). Not while the page is being made.
                    If _api IsNot Nothing AndAlso IsHandleCreated Then BuildAsync()
                Case PAGE_SEMNARE
                    If _semnare Is Nothing AndAlso _api IsNot Nothing Then
                        _semnare = New SetariSemnareDdfView(_api, _gate, _session)
                        AddHandler _semnare.RibbonStateChanged, AddressOf Semnare_RibbonStateChanged
                        SetariChild.Embed(pnlSemnare, _semnare,
                                          Sub(k_text) RaiseEvent StatusChanged(k_text),
                                          Sub(k_busy) RaiseEvent BusyChanged(k_busy))
                    End If
                    pnlDate.Visible = False
                    pnlSemnare.Visible = True
                    If _semnare IsNot Nothing Then _semnare.Activated()
                Case Else
                    ' No silent no-ops: a tab added in the designer and forgotten here must show.
                    Throw New ArgumentException("Pagina necunoscuta in setarile unitatii: '" & key & "'.")
            End Select
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("SetariUnitateView.NavPagini_SelectionChanged", ex)
        End Try
    End Sub

    Private Async Sub BuildAsync()
        If _loading OrElse _api Is Nothing Then Return
        _loading = True
        Try
            If String.IsNullOrWhiteSpace(_session.DbName) OrElse _session.An = 0 Then
                RaiseEvent StatusChanged("Nu există o unitate deschisă: autentificați-vă întâi.")
                Return
            End If
            ' Already built for this unit: leave it as the operator left it (unsaved edits stay).
            If _date IsNot Nothing AndAlso Not _date.IsDisposed AndAlso
               String.Equals(_dbName, _session.DbName, StringComparison.Ordinal) Then Return
            If _date IsNot Nothing OrElse _conturi IsNot Nothing Then
                ' Another unit is open now: what is on the page belongs to the old one.
                If Not CanClose() Then Return
                Release()
            End If

            Dim k_api As IEFacturaApi = TryCast(_api, IEFacturaApi)
            If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IEFacturaApi.")
            RaiseEvent BusyChanged(True)
            ' Nothing = the unit has not filled its issuer data yet; the form starts empty.
            Dim k_furnizor As EFacturaFurnizor = Await _gate.RunAsync(Function() k_api.GetFurnizorAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return

            _dbName = _session.DbName
            _date = New DateUnitateForm(k_api, _gate, k_furnizor)
            _date.EmbedIn(pnlDateHost)
            _conturi = New ConturiForm(k_api, _gate, _session.NumeUnitate)
            _conturi.EmbedIn(pnlConturiHost)
            AddHandler _date.FurnizorChanged, AddressOf Date_FurnizorChanged
            AddHandler _conturi.ConturiSaved, AddressOf Conturi_Saved
            AddHandler _date.StateChanged, AddressOf Form_StateChanged
            AddHandler _conturi.StateChanged, AddressOf Form_StateChanged
            ThemeManager.Apply(Me)
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariUnitateView.BuildAsync", ex)
            If Not IsDisposed Then RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.BuildAsync", ex)
            If Not IsDisposed Then RaiseEvent StatusChanged("Datele unității nu au putut fi încărcate. Detalii în jurnalul de erori.")
        Finally
            _loading = False
            If Not IsDisposed Then RaiseEvent BusyChanged(False)
        End Try
    End Sub

    ' The issued-invoices window, when open, hears what was saved (it keeps its own copy of the issuer and of the accounts list).
    Private Sub Date_FurnizorChanged(sender As Object, e As EventArgs)
        Try
            AvacontMain.Current?.Shell?.NotifyUnitDataSaved(_date?.Furnizor)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.Date_FurnizorChanged", ex)
        End Try
    End Sub

    Private Sub Conturi_Saved(sender As Object, e As EventArgs)
        Try
            AvacontMain.Current?.Shell?.NotifyUnitAccountsSaved()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.Conturi_Saved", ex)
        End Try
    End Sub

    ' What is dirty or on its way changed in one of the forms: the ribbon buttons follow.
    Private Sub Form_StateChanged(sender As Object, e As EventArgs)
        Try
            If IsDisposed Then Return
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.Form_StateChanged", ex)
        End Try
    End Sub

    ' Lets go of both forms (they never close by themselves: they are embedded).
    Private Sub Release()
        If _date IsNot Nothing Then
            _date.CancelPending()
            _date.Dispose()
            _date = Nothing
        End If
        If _conturi IsNot Nothing Then
            _conturi.CancelPending()
            _conturi.Dispose()
            _conturi = Nothing
        End If
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        Try
            Release()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.OnHandleDestroyed", ex)
        End Try
        MyBase.OnHandleDestroyed(e)
    End Sub

    ' ---------------- the ribbon (slice 0114-32) ----------------

    Public ReadOnly Property RibbonCaption As String Implements ISetariRibbon.RibbonCaption
        Get
            Return "Unitate"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements ISetariRibbon.RibbonKeys
        Get
            Return New String() {KeyAnaf, SetariSemnareDdfView.KeyReincarca}
        End Get
    End Property

    ' Only on the tab «Date unitate» and once the forms are built. «Salveaza» is dimmed while there is nothing to save.
    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements ISetariRibbon.RibbonButtonState
        If String.Equals(k_key, SetariSemnareDdfView.KeyReincarca, StringComparison.Ordinal) Then
            If Not pnlSemnare.Visible OrElse _semnare Is Nothing OrElse _semnare.IsDisposed Then Return ViewButtonState.Hidden
            Return If(_semnare.CanReload, ViewButtonState.Enabled, ViewButtonState.Dimmed)
        End If
        If Not pnlDate.Visible OrElse _date Is Nothing OrElse _conturi Is Nothing OrElse _date.IsDisposed OrElse _conturi.IsDisposed Then
            Return ViewButtonState.Hidden
        End If
        Dim k_working As Boolean = _date.IsWorking OrElse _conturi.IsWorking
        Select Case k_key
            Case KeyAnaf
                Return If(k_working, ViewButtonState.Dimmed, ViewButtonState.Enabled)
            Case Else
                Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        End Select
    End Function

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        If e.Action <> KBotRibbonAction.Save Then Return
        If pnlSemnare.Visible Then
            If _semnare IsNot Nothing AndAlso Not _semnare.IsDisposed Then
                e.Show(_semnare.CanSave, "Salvează", "Scrie pe server rolurile, titularii, variantele și numerele de sigiliu alese pentru compartimente.")
            End If
            Return
        End If
        If Not pnlDate.Visible OrElse _date Is Nothing OrElse _conturi Is Nothing OrElse _date.IsDisposed OrElse _conturi.IsDisposed Then Return
        e.Show(Not (_date.IsWorking OrElse _conturi.IsWorking) AndAlso (_date.IsDirty OrElse _conturi.IsDirty),
               "Salvează", "Scrie pe server datele unității și conturile ei, cele care au fost schimbate.")
    End Sub

    ' UI boundary (ribbon command): the forms tell the operator what went wrong; nothing is thrown.
    Private Async Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        Try
            If pnlSemnare.Visible Then
                If _semnare IsNot Nothing AndAlso Not _semnare.IsDisposed Then Await _semnare.SaveAsync().ConfigureAwait(True)
                Return
            End If
            If _date Is Nothing OrElse _conturi Is Nothing OrElse _date.IsDisposed OrElse _conturi.IsDisposed Then Return
            ' The data first; if that did not go through (a field is wrong), the accounts wait: the operator fixes it and presses again.
            If _date.IsDirty Then Await _date.SaveAsync().ConfigureAwait(True)
            If Not IsDisposed AndAlso Not _date.IsDirty AndAlso _conturi.IsDirty Then Await _conturi.SaveAsync().ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.Actions_Save", ex)
        End Try
    End Sub

    ' UI boundary (ribbon click): the forms tell the operator what went wrong; nothing is thrown.
    Public Async Sub RunRibbonButton(k_key As String) Implements ISetariRibbon.RunRibbonButton
        Try
            If String.Equals(k_key, SetariSemnareDdfView.KeyReincarca, StringComparison.Ordinal) Then
                If _semnare IsNot Nothing AndAlso Not _semnare.IsDisposed Then _semnare.Reload()
                Return
            End If
            If _date Is Nothing OrElse _conturi Is Nothing OrElse _date.IsDisposed OrElse _conturi.IsDisposed Then Return
            Select Case k_key
                Case KeyAnaf
                    Await _date.TakeFromAnafAsync(False).ConfigureAwait(True)
                Case Else
                    Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (event of the tab): the page itself has no buttons, so its ribbon ones follow it.
    Private Sub Semnare_RibbonStateChanged(sender As Object, e As EventArgs)
        Try
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.Semnare_RibbonStateChanged", ex)
        End Try
    End Sub

    ' ---------------- theme ----------------

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            pnlDate.BackColor = scheme.PanelBack()
            pnlSemnare.BackColor = scheme.PanelBack()
            splitUnitate.BackColor = scheme.PanelBack()
            splitUnitate.Panel1.BackColor = scheme.PanelBack()
            splitUnitate.Panel2.BackColor = scheme.PanelBack()
            pnlDateHost.BackColor = scheme.PanelBack()
            pnlConturiHost.BackColor = scheme.PanelBack()
            For Each k_caption As Label In New Label() {lblDate, lblConturi}
                k_caption.ForeColor = p.TextColor
                k_caption.BackColor = Color.Transparent
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("SetariUnitateView.ApplyTheme", ex)
        End Try
    End Sub

End Class
