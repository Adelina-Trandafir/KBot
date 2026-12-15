Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The nomenclatures of «Stat burse» (slices BRS0-03 / BRS0-05). Page «Valori si reguli»: the editions of the national values, with the
''' legal ground of every value and what it was before -- only for reading, an edition is published by the operator, for all the units at
''' once. Pages «Vacante» and «Clase»: BurseValoriForm.Calendar.vb.
''' </summary>
Friend Class BurseValoriForm

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _year As Integer
    Private ReadOnly _wanted As Integer?          ' the edition to show first; Nothing = the one of the month
    Private _values As StatBurseValori
    Private _filling As Boolean

    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_anScolar As Integer, k_when As Date, k_edition As Integer?,
                   k_context As StatBurseContext)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _year = k_anScolar
        _vacations = k_context.Vacante.ToList()
        _classes = k_context.Clase.ToList()
        _wanted = k_edition
        ' The months of the school year around the chosen one, and today.
        Dim k_months = Enumerable.Range(0, 12).Select(Function(k_i) New Date(k_anScolar, 9, 1).AddMonths(k_i)).ToList()
        If Not k_months.Any(Function(k_m) k_m.Year = k_when.Year AndAlso k_m.Month = k_when.Month) Then k_months.Insert(0, New Date(k_when.Year, k_when.Month, 1))
        _filling = True
        BurseAlegere.Fill(cmbLuna, k_months.Select(Function(k_m) New BurseAlegere(k_m.ToString("yyyy-MM", RoBurse), LunaEticheta(k_m.Year, k_m.Month))),
                          k_when.ToString("yyyy-MM", RoBurse))
        _filling = False
        AddHandler cmbLuna.SelectedIndexChanged, AddressOf CmbLuna_SelectedIndexChanged
        AddHandler navPagini.SelectionChanged, AddressOf Nav_SelectionChanged
        FillVacations()
        FillClasses()
        CancelButton = btnRenunta
        ShowPage()
    End Sub

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            Await LoadAsync(_wanted)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseValoriForm.OnShown")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub CmbLuna_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            If Not _filling Then Await LoadAsync(Nothing)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseValoriForm.CmbLuna_SelectedIndexChanged")
        End Try
    End Sub

    Private Async Function LoadAsync(k_edition As Integer?) As Task
        Dim k_key = BurseAlegere.Selected(cmbLuna)
        If k_key = "" Then Return
        Dim k_an = Integer.Parse(k_key.Substring(0, 4), RoBurse)
        Dim k_luna = Integer.Parse(k_key.Substring(5, 2), RoBurse)
        UseWaitCursor = True
        cmbLuna.Enabled = False
        Try
            Dim k_values = Await _gate.RunAsync(Function() _api.GetStatBurseValoriAsync(_sid, k_an, k_luna, CancellationToken.None))
            If IsDisposed Then Return
            _values = k_values
            FillEditions(If(k_edition, k_values.Aplicabila))
            If Not k_values.Aplicabila.HasValue AndAlso Not k_edition.HasValue Then AvertizeazaBurse(Me, k_values.Motiv)
        Finally
            If Not IsDisposed Then
                UseWaitCursor = False
                cmbLuna.Enabled = True
            End If
        End Try
    End Function

    ' The newest edition first.
    Private Sub FillEditions(k_select As Integer?)
        Dim k_chosen = -1
        _filling = True
        gridEditii.BeginUpdate()
        Try
            gridEditii.ClearRows()
            For Each k_edition In _values.Editii.OrderByDescending(Function(k_e) k_e.Dela).ThenByDescending(Function(k_e) k_e.IdEditie)
                Dim k_row = gridEditii.AddRow()
                k_row.Tag = k_edition
                k_row("dela") = DataText(k_edition.Dela)
                k_row("panala") = DataText(k_edition.Panala)
                k_row("dataact") = DataText(k_edition.DataAct)
                k_row("descriere") = k_edition.Descriere
                k_row("aplicata") = If(_values.Aplicabila.HasValue AndAlso k_edition.IdEditie = _values.Aplicabila.Value, "Da", "")
                If k_select.HasValue AndAlso k_edition.IdEditie = k_select.Value Then k_chosen = gridEditii.Rows.Count - 1
            Next
        Finally
            gridEditii.EndUpdate()
            _filling = False
        End Try
        If k_chosen < 0 AndAlso gridEditii.Rows.Count > 0 Then k_chosen = 0
        If k_chosen >= 0 Then gridEditii.CurrentRowIndex = k_chosen
        FillValues()
    End Sub

    ' UI boundary.
    Private Sub GridEditii_SelectionChanged(sender As Object, e As EventArgs) Handles gridEditii.SelectionChanged
        Try
            If Not _filling Then FillValues()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseValoriForm.GridEditii_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub FillValues()
        gridValori.BeginUpdate()
        Try
            gridValori.ClearRows()
            Dim k_edition = TryCast(gridEditii.CurrentRow?.Tag, StatBurseEditie)
            If k_edition Is Nothing Then Return
            ' «Inainte» = the value of the edition this one follows or corrects, only when it differs.
            Dim k_previous = _values.Editii.FirstOrDefault(Function(k_e) k_edition.IdAnterioara.HasValue AndAlso k_e.IdEditie = k_edition.IdAnterioara.Value)
            For Each k_value In k_edition.Valori
                Dim k_row = gridValori.AddRow()
                k_row("nume") = ValueName(k_value.Cod)
                k_row("valoare") = k_value.Valoare
                k_row("unitate") = k_value.Unitate
                Dim k_before = k_previous?.Valori.FirstOrDefault(Function(k_v) k_v.Cod = k_value.Cod)
                If k_before IsNot Nothing AndAlso k_before.Valoare <> k_value.Valoare Then k_row("inainte") = k_before.Valoare
                k_row("act") = k_value.Act
                k_row("articol") = k_value.Articol
                k_row("sursa") = k_value.Sursa
            Next
        Finally
            gridValori.EndUpdate()
        End Try
    End Sub

    Private Shared Function ValueName(k_code As String) As String
        Select Case k_code
            Case "CUANTUM_ME" : Return "Bursa de merit, pe lună"
            Case "CUANTUM_SO" : Return "Bursa socială, pe lună"
            Case "CUANTUM_TE" : Return "Bursa tehnologică, pe lună"
            Case "CUANTUM_MM" : Return "Bursa pentru mame minore, pe lună"
            Case "PRAG_ABSENTE_ME" : Return "Absențe nemotivate pe lună care opresc bursa de merit"
            Case "PRAG_ABSENTE_SO" : Return "Absențe nemotivate pe lună care opresc bursa socială"
            Case "PRAG_ABSENTE_TE" : Return "Absențe nemotivate pe lună care opresc bursa tehnologică"
            Case "PRAG_ABSENTE_MM" : Return "Absențe nemotivate pe lună care opresc bursa de mame minore"
            Case "TERMEN_MOTIVARE_ZILE" : Return "Termen pentru motivarea medicală, de la revenire"
            Case "VARA_DISCIPLINE" : Return "Fără socială vara: corigențe la peste atâtea discipline"
            Case "VARA_ABSENTE_AN" : Return "... și peste atâtea absențe nemotivate pe an"
            Case "ZI_PLATA" : Return "Ziua plății pentru luna precedentă"
            Case "PLATA_SEPT_OCT_LUNA" : Return "Luna în care se plătesc septembrie și octombrie"
            Case "MERIT_PROCENT" : Return "Merit: din efectivul clasei"
            Case "MERIT_MEDIE_MINIMA" : Return "Merit: media minimă"
            Case "SOCIAL_VENIT_PROCENT" : Return "Socială: venit sub această parte din salariul minim net"
            Case "SOCIAL_VENIT_LUNI" : Return "Socială: venituri socotite pe"
            Case "SOCIAL_CERERE_ZILE" : Return "Socială: termen pentru cerere, de la începutul cursurilor"
            Case Else : Return k_code
        End Select
    End Function
End Class
