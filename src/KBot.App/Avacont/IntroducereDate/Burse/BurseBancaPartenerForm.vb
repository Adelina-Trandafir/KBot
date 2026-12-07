Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV20-13 -- the «Partener asociat» window of a bank of the scholarships (plan <c>PLAN_AV_BURSE.md</c> §5.6): the operator picks the partner the bank is associated with
''' (or takes the association off). The partner is the one of the operations of the bank's scholarships and, with «un singur ordin de plata», of the order of payment.
''' </summary>
Public Class BurseBancaPartenerForm

    Private Const Titlu As String = "Burse"

    Private _api As IBurseApi
    Private _gate As ReauthGate
    Private _idSubunitate As Integer
    Private _an As Integer
    Private _banca As BurseBanca
    Private _busy As Boolean

    ''' <summary>The partner the bank has now (set when the window closes with OK); Nothing = none.</summary>
    Public Property IdPartener As Integer?

    ''' <summary>The name of that partner; empty = none.</summary>
    Public Property Partener As String = String.Empty

    Public Sub New()
        InitializeComponent()
        cmbPartener.CaptionSelector = Function(k_o) CaptionOf(k_o)
    End Sub

    ''' <summary>Hands the window what it needs: the bank and the partners of the unit.</summary>
    Public Sub Prepare(k_api As IBurseApi, k_gate As ReauthGate, k_idSubunitate As Integer, k_an As Integer, k_banca As BurseBanca, k_parteneri As IReadOnlyList(Of FacturiPlatiPartener))
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_banca)
        ArgumentNullException.ThrowIfNull(k_parteneri)
        _api = k_api
        _gate = k_gate
        _idSubunitate = k_idSubunitate
        _an = k_an
        _banca = k_banca
        txtBanca.Text = k_banca.Banca
        For Each k_p As FacturiPlatiPartener In k_parteneri
            cmbPartener.Items.Add(CType(k_p, Object))
        Next
        cmbPartener.SelectedItem = CType(k_parteneri.FirstOrDefault(Function(k_p) k_banca.IdPartener.HasValue AndAlso k_p.IdPartener = k_banca.IdPartener.Value), Object)
        btnFara.Enabled = k_banca.IdPartener.HasValue
    End Sub

    Private Shared Function CaptionOf(k_item As Object) As String
        Dim k_p As FacturiPlatiPartener = TryCast(k_item, FacturiPlatiPartener)
        If k_p Is Nothing Then Return Convert.ToString(k_item, Globalization.CultureInfo.InvariantCulture)
        Return If(k_p.Cui.Length > 0, $"{k_p.Denumire} ({k_p.Cui})", k_p.Denumire)
    End Function

    ' UI boundary (event handler).
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Dim k_partner As FacturiPlatiPartener = TryCast(cmbPartener.SelectedItem, FacturiPlatiPartener)
            If k_partner Is Nothing Then
                KBotMessage.Show(Me, "Alegeți partenerul băncii din listă.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Await SaveAsync(k_partner.IdPartener).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BurseBancaPartenerForm.BtnSalveaza_Click", ex)
        End Try
    End Sub

    ' UI boundary (event handler).
    Private Async Sub BtnFara_Click(sender As Object, e As EventArgs) Handles btnFara.Click
        Try
            Await SaveAsync(Nothing).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BurseBancaPartenerForm.BtnFara_Click", ex)
        End Try
    End Sub

    Private Async Function SaveAsync(k_idPartener As Integer?) As Task
        If _busy Then Return
        Try
            _busy = True
            btnSalveaza.Enabled = False
            btnFara.Enabled = False
            Dim k_name As String = Await _gate.RunAsync(
                Function() _api.SetBurseBancaPartenerAsync(_idSubunitate, _an, _banca.IdBanca, k_idPartener, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            IdPartener = k_idPartener
            Partener = k_name
            DialogResult = DialogResult.OK
            Close()
        Catch ex As ApiException
            GlobalErrorLog.Write("BurseBancaPartenerForm.SaveAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("BurseBancaPartenerForm.SaveAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, "Asocierea nu a putut fi salvată. Detalii în jurnalul de erori.", Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            _busy = False
            If Not IsDisposed Then
                btnSalveaza.Enabled = True
                btnFara.Enabled = _banca.IdPartener.HasValue
            End If
        End Try
    End Function

End Class
