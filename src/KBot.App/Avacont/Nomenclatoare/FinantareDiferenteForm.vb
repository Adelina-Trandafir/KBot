Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV25-01: the window of the «Finantare.Org» button of «Clasificatii». For every classification where a version of finantare.org
''' (the initial budget or a rectification) differs from what K-BOT holds: what the version does, what K-BOT had, what finantare.org says,
''' the difference, and the difference in each quarter. Slice AV25-06: every row has a tick box (the rows that point at a classification
''' start ticked) and the button «Preia» (right end of the ribbon, like the other modal windows) writes the ticked rows into the budget / rectifications of Clasificatii, with the source
''' «din Finantare.Org». Nothing is written before that button.
''' </summary>
Public Class FinantareDiferenteForm
    Implements IViewRibbon

    ''' <summary>Slice AV25-06: the key of the ribbon button «Preia» (made in the designer of AvacontMain, right end of the ribbon).</summary>
    Public Const KeyPreia As String = "finantare_preia"

    Private Const ColClsf As String = "clsf"
    Private Const ColSs As String = "ss"
    Private Const ColSchimba As String = "schimba"
    Private Const ColData As String = "data"
    Private Const ColEra As String = "era"
    Private Const ColEste As String = "este"
    Private Const ColDiferenta As String = "diferenta"
    Private Const ColDif1 As String = "dif1"
    Private Const ColDif2 As String = "dif2"
    Private Const ColDif3 As String = "dif3"
    Private Const ColDif4 As String = "dif4"

    Private ReadOnly _rows As List(Of FinantareDiferenta)
    Private ReadOnly _an As Integer
    Private ReadOnly _api As INomenclatoareApi
    Private ReadOnly _gate As ReauthGate
    Private _taking As Boolean

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _rows = New List(Of FinantareDiferenta)()
    End Sub

    Public Sub New(k_rows As IReadOnlyList(Of FinantareDiferenta), k_an As Integer, k_api As INomenclatoareApi, k_gate As ReauthGate)
        ArgumentNullException.ThrowIfNull(k_rows)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        InitializeComponent()
        _rows = New List(Of FinantareDiferenta)(k_rows)
        _an = k_an
        _api = k_api
        _gate = k_gate
    End Sub

    ' UI boundary (form event): logs and swallows.
    Private Sub FinantareDiferenteForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            capBar.Text = $"Finantare.Org — diferențe față de Clasificații {_an.ToString(CultureInfo.InvariantCulture)}"
            FillGrid()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.FinantareDiferenteForm_Load", ex)
        End Try
    End Sub

    Private Sub FillGrid()
        gridDiferente.BeginUpdate()
        Try
            gridDiferente.ClearRows()
            For Each k_r As FinantareDiferenta In _rows
                Dim k_row As KBotDataRow = gridDiferente.AddRow()
                If k_r.IdClsf.HasValue Then k_row.Tag = k_r.IdClsf.Value
                k_row(ColClsf) = k_r.Clsf
                k_row(ColSs) = k_r.Ss
                k_row(ColSchimba) = k_r.Schimba
                ' A real date (the column is ShortDate, so no time shows): the grid groups it by day or by month.
                k_row(ColData) = k_r.DataVersiune.Date
                k_row(ColEra) = k_r.Era
                k_row(ColEste) = k_r.Este
                k_row(ColDiferenta) = k_r.Diferenta
                k_row(ColDif1) = k_r.Dif1
                k_row(ColDif2) = k_r.Dif2
                k_row(ColDif3) = k_r.Dif3
                k_row(ColDif4) = k_r.Dif4
            Next
            ' What can be taken over starts ticked; a row without a classification has nothing to be written into.
            For k_i As Integer = 0 To _rows.Count - 1
                gridDiferente.SetRowChecked(k_i, _rows(k_i).Preluabil)
            Next
        Finally
            gridDiferente.EndUpdate()
        End Try
        gridDiferente.FooterCaption = $"Diferențe: {_rows.Count}"
    End Sub

    ' The right end of the ribbon (IViewRibbon): «Preia». «Inchide» is the ribbon's own.
    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return "Finantare.Org"
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyPreia}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If Not String.Equals(k_key, KeyPreia, StringComparison.Ordinal) Then Return ViewButtonState.Hidden
        Return If(_taking OrElse _rows.Count = 0, ViewButtonState.Dimmed, ViewButtonState.Enabled)
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If String.Equals(k_key, KeyPreia, StringComparison.Ordinal) Then Preia()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' UI boundary (ribbon button): logs and swallows; what the operator must know is told in a message.
    Private Async Sub Preia()
        Try
            If _taking Then Return
            Dim k_ticked As New List(Of FinantareDiferenta)()
            Dim k_noClsf As Integer = 0
            For Each k_index As Integer In gridDiferente.GetCheckedRows()
                If k_index < 0 OrElse k_index >= _rows.Count Then Continue For
                If _rows(k_index).Preluabil Then k_ticked.Add(_rows(k_index)) Else k_noClsf += 1
            Next
            If k_ticked.Count = 0 Then
                KBotMessage.Show(Me, If(k_noClsf > 0, "Rândurile bifate nu au clasificație în K-BOT, deci nu se pot prelua.",
                                         "Nu este bifat niciun rând de preluat."),
                                 "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim k_initial As Integer = k_ticked.Where(Function(k_r) k_r.Tip = FinantareDiferenta.TipInitial).Count()
            Dim k_text As String = $"Se scriu în Clasificații {k_ticked.Count} rânduri: {k_initial} din bugetul inițial " &
                                   $"(versiune de buget la data lui; una din aceeași zi se înlocuiește) și {k_ticked.Count - k_initial} din rectificări " &
                                   "(rectificarea cu același document se înlocuiește). Valorile vor apărea cu sursa «Din Finantare.Org»."
            If k_noClsf > 0 Then k_text &= vbLf & vbLf & $"{k_noClsf} rânduri bifate nu au clasificație în K-BOT și nu se preiau."
            k_text &= vbLf & vbLf & "Continuați?"
            If KBotMessage.Show(Me, k_text, "Finantare.Org — preia", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

            _taking = True
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
            UseWaitCursor = True
            Try
                Await _gate.RunAsync(Function() _api.PreiaFinantareAsync(_an, k_ticked, CancellationToken.None)).ConfigureAwait(True)
            Finally
                _taking = False
                If Not IsDisposed Then
                    UseWaitCursor = False
                    RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
                End If
            End Try
            ' The budget views read the budgets again; the rows taken are no longer a difference.
            DataChangeBus.Raise(DataKinds.Buget)
            If IsDisposed Then Return
            For Each k_done As FinantareDiferenta In k_ticked
                _rows.Remove(k_done)
            Next
            FillGrid()
            If _rows.Count = 0 Then Close() Else RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As ApiException
            GlobalErrorLog.Write("FinantareDiferenteForm.Preia", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.Preia", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Valorile nu au putut fi preluate: " & ex.Message, "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Shows the window as a modal window of the main window (its ribbon has «Preia» and «Inchide» at the right end) and returns when the
    ''' operator closes it.
    ''' </summary>
    Public Shared Async Function ShowRowsAsync(k_owner As IWin32Window, k_rows As IReadOnlyList(Of FinantareDiferenta), k_an As Integer,
                                               k_api As INomenclatoareApi, k_gate As ReauthGate) As Task
        Try
            Using k_form As New FinantareDiferenteForm(k_rows, k_an, k_api, k_gate)
                Await AvacontMain.ShowModalAsync(TryCast(k_owner, Control), k_form,
                                                 MachetaRef.Create(KbotForm.MachetaClasificatii)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.ShowRowsAsync", ex)
            Throw
        End Try
    End Function

End Class
