Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>The monthly attendance of one person (slices SC01-02 / SC01-06). Slice SC01-13: no buttons in the window; «Caută» is its
''' own ribbon button, «Salvare» and «Renunță» are the ribbon's own.</summary>
Friend Class NavetaPresenceForm
    Implements IViewRibbon, IRibbonActionsView

    Friend Const KeyCauta As String = "naveta_cauta_persoana"

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _maxDays As Integer
    Private ReadOnly _year As Integer
    Private ReadOnly _used As HashSet(Of Integer)
    Private ReadOnly _existing As NavetaPrezenta
    Private ReadOnly _ribbon As NavetaDialogRibbon
    Private ReadOnly _searchable As Boolean
    Private _busy As Boolean

    Public Property Result As NavetaPrezenta

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date, k_calendar As NavetaCalendar,
                   k_people As IEnumerable(Of NavetaPrezenta), k_existing As NavetaPrezenta, k_readOnly As Boolean)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _existing = k_existing
        ' Slice SC01-12: at most the working days of the month; 0 = the holidays of the year were not downloaded.
        _maxDays = If(k_calendar IsNot Nothing AndAlso k_calendar.Descarcat, k_calendar.Maxim, 0)
        _year = k_month.Year
        _used = New HashSet(Of Integer)(k_people.Select(Function(k_item) k_item.IdOm))
        _searchable = k_existing Is Nothing
        _ribbon = New NavetaDialogRibbon(Me, "Salvează pontajul", "Păstrează zilele scrise pentru cadrul didactic ales.",
                                         AddressOf Confirm, Function() Not _busy)
        cmbPersoana.CaptionSelector = AddressOf PersoanaCaption
        If k_existing Is Nothing Then Return

        cmbPersoana.Items.Add(k_existing)
        cmbPersoana.SelectedIndex = 0
        cmbPersoana.Enabled = False
        ' An existing row keeps its person: the search rows are folded away.
        lblCautare.Visible = False
        txtCautare.Visible = False
        tlyCampuri.RowStyles(1).Height = 0
        txtProgram.Text = k_existing.ZileProgram.ToString(Ro)
        txtPrezente.Text = k_existing.ZilePrezente.ToString(Ro)
        txtConcediu.Text = k_existing.ZileConcediu.ToString(Ro)
        txtSuspendare.Text = k_existing.ZileSuspendate.ToString(Ro)
        If k_readOnly Then
            DoarCitire(tlyCampuri)
            _ribbon.ReadOnlyFiche = True
        End If
    End Sub

    ' UI boundary: Enter in the search box searches, as the ribbon button does.
    Private Async Sub TxtCautare_FieldKeyDown(sender As Object, e As KeyEventArgs) Handles txtCautare.FieldKeyDown
        Try
            If e.KeyCode <> Keys.Enter Then Return
            e.SuppressKeyPress = True
            Await SearchAsync()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaPresenceForm.TxtCautare_FieldKeyDown")
        End Try
    End Sub

    Private Async Function SearchAsync() As Task
        Dim k_name = txtCautare.Text.Trim()
        If k_name.Length = 0 OrElse _busy OrElse Not _searchable Then Return
        Try
            _busy = True
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            UseWaitCursor = True
            cmbPersoana.Items.Clear()
            Dim k_found = Await _gate.RunAsync(Function() _api.GetNavetaPersoaneAsync(_sid, k_name, CancellationToken.None))
            If IsDisposed Then Return
            cmbPersoana.Items.AddRange(k_found.Where(Function(k_item) Not _used.Contains(k_item.IdOm)).
                                       OrderBy(Function(k_item) k_item.Nume, Alfabetic))
            If cmbPersoana.Items.Count = 1 Then cmbPersoana.SelectedIndex = 0
            If cmbPersoana.Items.Count = 0 Then
                Avertizeaza(Me, "Nu există persoane noi cu acest nume. O persoană care lipsește se adaugă cu «Persoană nouă» din ribbon, după închiderea fișei.")
            End If
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaPresenceForm.Search")
        Finally
            _busy = False
            If Not IsDisposed Then
                UseWaitCursor = False
                RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            End If
        End Try
    End Function

    ' UI boundary (ribbon «Salvare»).
    Private Sub Confirm()
        Try
            Dim k_person = TryCast(cmbPersoana.SelectedItem, NavetaPersoana)
            If k_person Is Nothing Then Throw New ArgumentException("Alegeți cadrul didactic din nomenclatorul Persoane.")
            If _maxDays = 0 Then
                Throw New ArgumentException($"Zilele libere din {_year} nu sunt descărcate. Apăsați «Descarcă zile libere» în Nomenclatoare.")
            End If
            Dim k_working = ReadInt(txtProgram, "Zilele din program", 1, _maxDays)
            Dim k_active = ReadInt(txtPrezente, "Zilele de prezență", 0, k_working)
            Dim k_leave = ReadInt(txtConcediu, "Zilele de concediu", 0, k_working)
            Dim k_suspended = ReadInt(txtSuspendare, "Zilele de suspendare", 0, k_working)
            If k_active + k_leave + k_suspended > k_working Then
                Throw New ArgumentException("Prezența, concediul și suspendarea depășesc zilele din program.")
            End If
            Result = New NavetaPrezenta With {.IdPontaj = If(_existing Is Nothing, 0, _existing.IdPontaj), .IdOm = k_person.IdOm,
                .Nume = k_person.Nume, .Cnp = k_person.Cnp, .Oras = k_person.Oras, .ZileProgram = k_working, .ZilePrezente = k_active,
                .ZileConcediu = k_leave, .ZileSuspendate = k_suspended}
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaPresenceForm.Apply")
        End Try
    End Sub

    ' ── Ribbon (slice SC01-13) ──────────────────────────────────────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Titlu
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyCauta}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If k_key <> KeyCauta OrElse Not _searchable Then Return ViewButtonState.Hidden
        Return If(_busy, ViewButtonState.Dimmed, ViewButtonState.Enabled)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyCauta : Await SearchAsync()
                Case Else : Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaPresenceForm.RunRibbonButton")
        End Try
    End Sub

    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _ribbon.Actions
        End Get
    End Property
End Class
