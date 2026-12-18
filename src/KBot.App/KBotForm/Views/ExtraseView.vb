Option Strict On
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' The Extrase view (slice 0080-02): the bank statements -- the operations whose <c>FX_Extrase.CodContract</c> is
''' the code of the angajament selected in the main tree, and their headers. Data from GET /api/forexe/extrase/lista,
''' always through the shell's re-login net; the tree, the grids and the detail are <see cref="ExtrasePanel"/>.
'''
''' <para><b>One view, two hosts</b> (slice EXT0-03): the shell hosts it with <see cref="ExtrasePanelMode.Angajament"/>
''' (the tree's angajament filters the statements; <see cref="SetContext"/>); the «Extrase de cont» window
''' (<see cref="ExtraseForm"/>) hosts it with <see cref="ExtrasePanelMode.Toate"/> (every statement of the database,
''' loaded by <see cref="Reincarca"/>; the main tree's context is ignored). The host tells the view which one it is; the
''' view cannot know. Everything else -- loading, empty texts, the tabs «Vizualizare» / «Documente», the right-click
''' «Deschide / Tipărește extrasul» -- is written once, here.</para>
'''
''' <para>The tree footer has NO download icon any more (operator, 17.10.2026): the statements are downloaded
''' from the «Descarca extrase» button of the ribbon, which is there while the Extrase window or the shell is
''' on screen (<c>KbotForm.DescarcaExtraseDinRibbon</c>, which reloads this view after an import).</para>
'''
''' <para>Slice EXT0-02: «Vizualizare» / «Documente» tabs above the first grid, as in DDF and ORD. «Documente» shows
''' the original PDF of the selected statement in PDFV2 -- the server copy through the cache, else the file on this
''' computer. Put away with the view (<see cref="IPutAway"/>), like the other document views.</para>
''' </summary>
Public Class ExtraseView
    Implements IAngajamentView, IThemedControl, IReleasesDocument, IPutAway

    Private _apiClient As IApiClient
    Private _withReauth As Func(Of Func(Of Task(Of ExtraseInfo)), Task(Of ExtraseInfo))

    ' The code asked for last: what Reincarca reloads in «Angajament» mode.
    Private _requestedCod As String
    ' Stale guard of LoadAsync: the latest request wins (a code, a reload or a cleared context bumps it).
    Private _loadToken As Integer

    ''' <summary>The statement count of the last load, as a short line («N antete, M operațiuni.»); empty when none.
    ''' For a host that has a line for it (the window).</summary>
    Public Event StatusChanged As Action(Of String)

    ''' <summary>For the designer of a host: <see cref="Initialize"/> gives the API afterwards.</summary>
    Public Sub New()
        InitializeComponent()
        panel.Mode = ExtrasePanelMode.Angajament
        panel.ShowDownloadIcon = False   ' the download is the ribbon button, not a tree icon
        ' Slice EXT0-02: the tabs and where the PDF of a statement comes from.
        panel.DocumentResolver = Function(k_antet As ExtrasAntet) ResolveDocumentAsync(k_antet)
        panel.ShowDocumentNav = True
        ShowEmpty("Selectați un angajament din arbore.")
    End Sub

    Public Sub New(apiClient As IApiClient,
                   withReauth As Func(Of Func(Of Task(Of ExtraseInfo)), Task(Of ExtraseInfo)))
        Me.New()
        Initialize(apiClient, withReauth)
    End Sub

    ''' <summary>Gives the view its API and its re-login net (the host's designer cannot pass constructor arguments).</summary>
    Public Sub Initialize(apiClient As IApiClient,
                          withReauth As Func(Of Func(Of Task(Of ExtraseInfo)), Task(Of ExtraseInfo)))
        ArgumentNullException.ThrowIfNull(apiClient)
        ArgumentNullException.ThrowIfNull(withReauth)
        _apiClient = apiClient
        _withReauth = withReauth
    End Sub

    ''' <summary>Angajament (the shell's view) or Toate (the «Extrase de cont» window). Chooses what is loaded, the grids'
    ''' column layouts and the detail rows.</summary>
    <ComponentModel.DefaultValue(GetType(ExtrasePanelMode), "Angajament")>
    Public Property Mode As ExtrasePanelMode
        Get
            Return panel.Mode
        End Get
        Set(k_value As ExtrasePanelMode)
            panel.Mode = k_value
        End Set
    End Property

    Private Function ResolveDocumentAsync(k_antet As ExtrasAntet) As Task(Of String)
        If _apiClient Is Nothing Then Throw New InvalidOperationException("ExtraseView.Initialize was not called.")
        Return ExtrasPdfActions.ResolveAsync(_apiClient, k_antet)
    End Function

    ''' <summary>The shell put this view away: the PDF is let go (Adobe closes).</summary>
    Public Sub ReleaseDocument() Implements IReleasesDocument.ReleaseDocument
        Try
            panel.ReleaseDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.ReleaseDocument", ex)
        End Try
    End Sub

    ''' <summary>Slice 0113-01: back to «Vizualizare» and the document let go, while nobody looks at it.</summary>
    Public Sub PutAway() Implements IPutAway.PutAway
        Try
            panel.PutAwayDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.PutAway", ex)
            Throw
        End Try
    End Sub

    Public ReadOnly Property ViewKey As String Implements IAngajamentView.ViewKey
        Get
            Return "extrase"
        End Get
    End Property

    ''' <summary>The angajament chosen in the main tree. Ignored in «Toate» mode: that one shows every statement.</summary>
    Public Sub SetContext(info As AngajamentTreeInfo) Implements IAngajamentView.SetContext
        Try
            If panel.Mode = ExtrasePanelMode.Toate Then Return
            Dim k_cod As String = info?.CodAngajament
            If String.IsNullOrWhiteSpace(k_cod) Then
                _requestedCod = Nothing
                Interlocked.Increment(_loadToken)   ' what is on its way is no longer wanted
                panel.ClearData()
                ShowEmpty("Selectați un angajament din arbore.")
                RaiseEvent StatusChanged(String.Empty)
                Return
            End If
            _requestedCod = k_cod
            ' Slice KM01-02: the view keeps its layout while the server answers; only the data of
            ' the previous angajament goes away.
            panel.ClearData()
            ShowContent()
            ' Fire-and-forget on purpose (synchronous shell handler): LoadAsync handles ALL of
            ' its errors itself, as in the other views.
            LoadAsync(k_cod)
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.SetContext", ex)
            Throw
        End Try
    End Sub

    ''' <summary>Loads (or reloads) the statements: every one in «Toate» mode, the current angajament's in «Angajament»
    ''' mode (nothing while none is chosen). The window calls it when it opens; both hosts, after an import.</summary>
    Public Sub Reincarca()
        Try
            If panel.Mode = ExtrasePanelMode.Toate Then
                ShowEmpty("Se încarcă extrasele…")
                LoadAsync(Nothing)
                Return
            End If
            If String.IsNullOrWhiteSpace(_requestedCod) Then Return
            ShowEmpty("Se încarcă extrasele…")
            LoadAsync(_requestedCod)
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.Reincarca", ex)
            Throw
        End Try
    End Sub

    ' UI boundary: logs and SHOWS the error (started without await, nobody else can catch it).
    ' k_cod = Nothing asks for every statement («Toate» mode).
    Private Async Sub LoadAsync(k_cod As String)
        Dim k_token As Integer = Interlocked.Increment(_loadToken)
        SetBusy(True)
        Try
            Dim data As ExtraseInfo = Await _withReauth(
                Function() _apiClient.GetExtraseListaAsync(k_cod, CancellationToken.None)).ConfigureAwait(True)
            If k_token <> _loadToken OrElse IsDisposed Then Return

            If data Is Nothing OrElse (data.Antete.Count = 0 AndAlso data.Operatiuni.Count = 0) Then
                panel.ClearData()
                ShowEmpty(If(panel.Mode = ExtrasePanelMode.Toate,
                             "Baza nu are extrase de cont. «Descarcă extrase», din ribbon, le aduce din FOREXE.",
                             "Angajamentul nu are extrase de cont."))
                RaiseEvent StatusChanged(String.Empty)
                Return
            End If
            panel.SetData(data)
            ShowContent()
            RaiseEvent StatusChanged($"{data.Antete.Count} antete, {data.Operatiuni.Count} operațiuni.")
        Catch ex As ApiException
            GlobalErrorLog.Write("ExtraseView.LoadAsync", ex)
            If k_token <> _loadToken OrElse IsDisposed Then Return
            panel.ClearData()
            ShowEmpty(ex.Message)   ' the server's Romanian «error» field
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.LoadAsync", ex)
            If k_token <> _loadToken OrElse IsDisposed Then Return
            panel.ClearData()
            ShowEmpty("Extrasele nu au putut fi încărcate. Detalii în jurnalul de erori.")
        Finally
            If k_token = _loadToken AndAlso Not IsDisposed Then SetBusy(False)
        End Try
    End Sub

    ' The window shows a wait cursor while it loads; the shell's view never did.
    Private Sub SetBusy(k_busy As Boolean)
        If panel.Mode = ExtrasePanelMode.Toate Then UseWaitCursor = k_busy
    End Sub

    ' Slice EXT0-01: «Deschide / Tipărește extrasul» from the panel's right-click menu.
    Private Sub Panel_ExtrasPdfRequested(sender As Object, e As ExtrasPdfEventArgs) Handles panel.ExtrasPdfRequested
        ExtrasPdfActions.Run(FindForm(), _apiClient, e)
    End Sub

    Private Sub ShowEmpty(message As String)
        lblEmpty.Text = message
        lblEmpty.Visible = True
        panel.Visible = False
    End Sub

    Private Sub ShowContent()
        lblEmpty.Visible = False
        panel.Visible = True
    End Sub

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            panel.ApplyTheme(scheme)
            lblEmpty.ForeColor = p.TextDimColor
            lblEmpty.BackColor = scheme.PanelBack()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtraseView.ApplyTheme", ex)
        End Try
    End Sub

End Class
