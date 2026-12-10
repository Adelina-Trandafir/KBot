Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV25-01: the window of the «Finantare.Org» button of «Clasificatii». For every classification where a version of finantare.org
''' (the initial budget or a rectification) differs from what K-BOT holds: what the version does, what K-BOT had, what finantare.org says,
''' the difference, and the difference in each quarter. It only SHOWS; it writes nothing into the classifications.
''' </summary>
Public Class FinantareDiferenteForm

    Private Const ColClsf As String = "clsf"
    Private Const ColDenumire As String = "denumire"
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

    Private ReadOnly _rows As IReadOnlyList(Of FinantareDiferenta)
    Private ReadOnly _an As Integer

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _rows = New List(Of FinantareDiferenta)()
    End Sub

    Public Sub New(k_rows As IReadOnlyList(Of FinantareDiferenta), k_an As Integer)
        ArgumentNullException.ThrowIfNull(k_rows)
        InitializeComponent()
        _rows = k_rows
        _an = k_an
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
                k_row(ColDenumire) = k_r.Denumire
                k_row(ColSs) = k_r.Ss
                k_row(ColSchimba) = k_r.Schimba
                ' The date as text: no date of an Avacont grid shows the time.
                k_row(ColData) = k_r.DataVersiune.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
                k_row(ColEra) = k_r.Era
                k_row(ColEste) = k_r.Este
                k_row(ColDiferenta) = k_r.Diferenta
                k_row(ColDif1) = k_r.Dif1
                k_row(ColDif2) = k_r.Dif2
                k_row(ColDif3) = k_r.Dif3
                k_row(ColDif4) = k_r.Dif4
            Next
        Finally
            gridDiferente.EndUpdate()
        End Try
        gridDiferente.FooterCaption = $"Diferențe: {_rows.Count}"
    End Sub

    ''' <summary>Shows the window over <paramref name="k_owner"/> until the operator closes it.</summary>
    Public Shared Sub ShowRows(k_owner As IWin32Window, k_rows As IReadOnlyList(Of FinantareDiferenta), k_an As Integer)
        Try
            Using k_form As New FinantareDiferenteForm(k_rows, k_an)
                k_form.ShowDialog(k_owner)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.ShowRows", ex)
            Throw
        End Try
    End Sub

    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_scheme As ThemeScheme = ThemeManager.Current
            BackColor = k_scheme.Palette.BorderColor
            ButtonStyles.ApplySecondary(btnInchide, k_scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDiferenteForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
