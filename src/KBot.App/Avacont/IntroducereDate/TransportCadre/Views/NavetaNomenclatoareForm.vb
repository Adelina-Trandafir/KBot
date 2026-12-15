Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' The nomenclatures of «Transport cadre», only for reading: routes with tariffs, and people (slice SC01-07).
''' Slice SC01-08: the window has its own buttons at the right end of the main ribbon («Descarca nomenclatoare»; «Iesire» is the
''' ribbon's own close button for any modal window); it is opened through AvacontMain.ShowModalAsync so the ribbon follows it.
''' </summary>
Friend Class NavetaNomenclatoareForm
    Implements IViewRibbon

    Friend Const KeyDescarca As String = "naveta_nomenclatoare_descarca"
    Friend Const KeyZileLibere As String = "naveta_zile_libere_descarca"   ' slice SC01-12
    Private Const TarifeKey As String = "tarife"
    Private Const PersoaneKey As String = "persoane"
    Private Const ZileKey As String = "zile"   ' slice SC01-12

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _month As Date
    Private ReadOnly _report As RobotWorkReport
    Private _downloading As Boolean

    ' Required by IViewRibbon; the buttons of this window never change state while it is open.
    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Nomenclatoare"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyDescarca, KeyZileLibere}
        End Get
    End Property

    ' Slice SC01-09: dimmed while a download runs.
    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        Select Case k_key
            Case KeyDescarca, KeyZileLibere : Return If(_downloading, ViewButtonState.Dimmed, ViewButtonState.Enabled)
            Case Else : Return ViewButtonState.Hidden
        End Select
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    ' UI boundary (ribbon click).
    Public Async Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyDescarca
                    Await DownloadAsync()
                Case KeyZileLibere
                    Await DownloadHolidaysAsync()
                Case Else
                    Throw New ArgumentException($"Unknown ribbon key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaNomenclatoareForm.RunRibbonButton")
        End Try
    End Sub

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date, Optional k_report As RobotWorkReport = Nothing)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _month = k_month
        _report = k_report
        viewTarife.Bind(k_api, k_gate, k_sid, k_month)
        viewPersoane.Bind(k_api, k_gate, k_sid)
        viewZile.Bind(k_api, k_gate, k_sid, k_month.Year)
        AddHandler navNomenclatoare.SelectionChanged, AddressOf Nav_SelectionChanged
    End Sub

    ''' <summary>
    ''' Slice SC01-09: asks the server for the tariffs of the month this window was opened on (it downloads them from the CJ Prahova site
    ''' unless the month is already published), shows the progress in the robot's bar of the shell, then loads the tariffs again with the
    ''' month selected. A second download is refused by the server («Descărcarea nomenclatoarelor este în curs»). Called from an async Sub
    ''' that logs and shows the error.
    ''' </summary>
    Private Async Function DownloadAsync() As Task
        If _downloading OrElse _api Is Nothing Then Return
        _downloading = True
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        UseWaitCursor = True
        Try
            ShowProgress("Nomenclatoare: pornesc descărcarea", 1)
            Dim k_start As NavetaDescarcarePornire = Await _gate.RunAsync(
                Function() _api.StartNavetaDescarcareAsync(_sid, _month, CancellationToken.None)).ConfigureAwait(True)
            Dim k_warning As String = ""
            If String.Equals(k_start.Stare, "pornita", StringComparison.Ordinal) Then k_warning = Await WaitForDownloadAsync().ConfigureAwait(True)
            If IsDisposed Then Return
            Await viewTarife.ReloadAsync(_month).ConfigureAwait(True)
            ' Slice SC01-09: what was brought is on screen first; then what is still missing is told (after the bars are free).
            If k_warning.Length > 0 Then
                EndProgress()
                Avertizeaza(Me, k_warning)
            End If
        Finally
            EndProgress()   ' also on a failure: the bars must never stay on
            _downloading = False
            If Not IsDisposed Then
                UseWaitCursor = False
                RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            End If
        End Try
    End Function

    ' Slice SC01-12: the legal holidays of the year of the month this window was opened on. A success is silent (only warnings and
    ' errors reach the operator); the working days are read again by the attendance window when this one closes.
    Private Async Function DownloadHolidaysAsync() As Task
        If _downloading OrElse _api Is Nothing Then Return
        _downloading = True
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        UseWaitCursor = True
        Try
            ShowProgress($"Zile libere {_month.Year}: pornesc descărcarea", 1)
            Await _gate.RunAsync(Function() _api.DescarcaNavetaZileLibereAsync(_sid, _month.Year, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            Await viewZile.ReloadAsync().ConfigureAwait(True)
        Finally
            EndProgress()
            _downloading = False
            If Not IsDisposed Then
                UseWaitCursor = False
                RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            End If
        End Try
    End Function

    ' The progress goes to the footer of the tree and to the shell's bar (the same two places as for Finantare.Org in the classifications).
    Private Sub ShowProgress(k_text As String, k_percent As Integer)
        _report?.Show.Invoke(k_text, k_percent)
        viewTarife.ShowProgress($"{k_text} ({k_percent}%)")
    End Sub

    ' The work is over, with success or with an error: the footer is empty again and the shell's bar is free. Safe to call twice.
    Private Sub EndProgress()
        _report?.Finish.Invoke()
        If Not IsDisposed Then viewTarife.ShowProgress(Nothing)
    End Sub

    ' Asks every second and a half how far the server is; ends when it is done (returns what the operator must still be told, or an empty
    ' text), throws the server's own text when it failed.
    Private Async Function WaitForDownloadAsync() As Task(Of String)
        Dim k_from As Integer = 0
        Do
            Await Task.Delay(1500).ConfigureAwait(True)
            If IsDisposed Then Return ""
            Dim k_from_now As Integer = k_from
            Dim k_state As NavetaDescarcareStare = Await _gate.RunAsync(
                Function() _api.GetNavetaDescarcareAsync(_sid, k_from_now, CancellationToken.None)).ConfigureAwait(True)
            k_from = k_state.JurnalTotal
            Dim k_last As String = k_state.Jurnal.LastOrDefault()
            If Not String.IsNullOrEmpty(k_last) Then ShowProgress("Nomenclatoare: " & k_last, k_state.Procent)
            Select Case k_state.Stare
                Case "gata"
                    Return If(k_state.Avertisment, "")
                Case "eroare"
                    Throw New ArgumentException(If(String.IsNullOrEmpty(k_state.Eroare), "Descărcarea nomenclatoarelor a eșuat.", k_state.Eroare))
                Case "in lucru"
                    ' keep asking
                Case Else
                    Throw New InvalidOperationException($"Starea descărcării este necunoscută: {k_state.Stare}.")
            End Select
        Loop
    End Function

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            Await viewTarife.LoadOnceAsync()
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaNomenclatoareForm.OnShown")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub Nav_SelectionChanged(k_key As String)
        Try
            If k_key <> TarifeKey AndAlso k_key <> PersoaneKey AndAlso k_key <> ZileKey Then
                Throw New ArgumentException($"Unknown nomenclature page: {k_key}.", NameOf(k_key))
            End If
            viewTarife.Visible = k_key = TarifeKey
            viewPersoane.Visible = k_key = PersoaneKey
            viewZile.Visible = k_key = ZileKey
            Select Case k_key
                Case PersoaneKey : Await viewPersoane.LoadOnceAsync()
                Case ZileKey : Await viewZile.LoadOnceAsync()
                Case Else : Await viewTarife.LoadOnceAsync()
            End Select
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaNomenclatoareForm.Nav_SelectionChanged")
        End Try
    End Sub
End Class
