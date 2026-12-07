Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>The monthly attendance of one person (slices SC01-02 / SC01-06).</summary>
Friend Class NavetaPresenceForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _maxDays As Integer
    Private ReadOnly _used As HashSet(Of Integer)
    Private ReadOnly _existing As NavetaPrezenta

    Public Property Result As NavetaPrezenta

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date,
                   k_people As IEnumerable(Of NavetaPrezenta), k_existing As NavetaPrezenta, k_readOnly As Boolean)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _existing = k_existing
        _maxDays = Date.DaysInMonth(k_month.Year, k_month.Month)
        _used = New HashSet(Of Integer)(k_people.Select(Function(k_item) k_item.IdOm))
        cmbPersoana.CaptionSelector = AddressOf PersoanaCaption
        If k_existing Is Nothing Then Return

        cmbPersoana.Items.Add(k_existing)
        cmbPersoana.SelectedIndex = 0
        cmbPersoana.Enabled = False
        ' An existing row keeps its person: the search rows are folded away.
        lblCautare.Visible = False
        txtCautare.Visible = False
        btnCauta.Visible = False
        tlyCampuri.RowStyles(1).Height = 0
        tlyCampuri.RowStyles(2).Height = 0
        txtProgram.Text = k_existing.ZileProgram.ToString(Ro)
        txtPrezente.Text = k_existing.ZilePrezente.ToString(Ro)
        txtConcediu.Text = k_existing.ZileConcediu.ToString(Ro)
        txtSuspendare.Text = k_existing.ZileSuspendate.ToString(Ro)
        If k_readOnly Then DoarCitire(tlyCampuri, btnConfirma, btnRenunta)
    End Sub

    ' UI boundary.
    Private Async Sub BtnCauta_Click(sender As Object, e As EventArgs) Handles btnCauta.Click
        Dim k_name = txtCautare.Text.Trim()
        If k_name.Length = 0 Then Return
        Try
            btnCauta.Enabled = False
            btnConfirma.Enabled = False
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
            If Not IsDisposed Then
                UseWaitCursor = False
                btnCauta.Enabled = True
                btnConfirma.Enabled = True
            End If
        End Try
    End Sub

    ' UI boundary.
    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            Dim k_person = TryCast(cmbPersoana.SelectedItem, NavetaPersoana)
            If k_person Is Nothing Then Throw New ArgumentException("Alegeți cadrul didactic din nomenclatorul Persoane.")
            Dim k_working = ReadInt(txtProgram, "Zilele din program", 1, _maxDays)
            Dim k_active = ReadInt(txtPrezente, "Zilele de prezență", 0, k_working)
            Dim k_leave = ReadInt(txtConcediu, "Zilele de concediu", 0, k_working)
            Dim k_suspended = ReadInt(txtSuspendare, "Zilele de suspendare", 0, k_working)
            If k_active + k_leave + k_suspended > k_working Then
                Throw New ArgumentException("Prezența, concediul și suspendarea depășesc zilele din program.")
            End If
            Result = New NavetaPrezenta With {.IdPontaj = If(_existing Is Nothing, 0, _existing.IdPontaj), .IdOm = k_person.IdOm,
                .Nume = k_person.Nume, .Cnp = k_person.Cnp, .ZileProgram = k_working, .ZilePrezente = k_active,
                .ZileConcediu = k_leave, .ZileSuspendate = k_suspended}
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaPresenceForm.Apply")
        End Try
    End Sub
End Class
