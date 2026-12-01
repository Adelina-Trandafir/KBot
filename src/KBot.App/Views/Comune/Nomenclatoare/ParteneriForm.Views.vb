Option Strict On
Imports KBot.Common
Imports KBot.Controls

''' <summary>
''' Slice AV19-05: the four views of the right side of the «Parteneri» window (Conturi, Coduri angajament, Solduri inițiale, Beneficiari), chosen
''' from the list <c>navDetalii</c>. The controls are declared in the views' own designers; here the form takes their grids and titles under
''' the names its rules already use, and shows one view at a time.
''' </summary>
Partial Public Class ParteneriForm

    Friend WithEvents gridConturi As KBotDataView
    Friend WithEvents gridCoduri As KBotDataView
    Friend WithEvents gridSolduri As KBotDataView
    Friend WithEvents gridBeneficiari As KBotDataView
    Friend lblConturi As Label
    Friend lblCoduri As Label
    Friend lblSolduri As Label
    Friend lblBeneficiari As Label

    Private Const ViewConturiKey As String = "conturi"
    Private Const ViewCoduriKey As String = "coduri"
    Private Const ViewSoldKey As String = "solduri"
    Private Const ViewBeneKey As String = "beneficiari"

    ' Called by both constructors, right after InitializeComponent.
    Private Sub BindViews()
        gridConturi = viewConturi.Grid
        lblConturi = viewConturi.Title
        gridCoduri = viewCoduri.Grid
        lblCoduri = viewCoduri.Title
        gridSolduri = viewSolduri.Grid
        lblSolduri = viewSolduri.Title
        gridBeneficiari = viewBeneficiari.Grid
        lblBeneficiari = viewBeneficiari.Title
        gridConturi.Name = "gridConturi"
        gridCoduri.Name = "gridCoduri"
        gridSolduri.Name = "gridSolduri"
        gridBeneficiari.Name = "gridBeneficiari"
    End Sub

    Private Sub NavDetalii_SelectionChanged(k_key As String) Handles navDetalii.SelectionChanged
        Try
            ShowView(k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("ParteneriForm.NavDetalii_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowView(k_key As String)
        viewConturi.Visible = String.Equals(k_key, ViewConturiKey, StringComparison.Ordinal)
        viewCoduri.Visible = String.Equals(k_key, ViewCoduriKey, StringComparison.Ordinal)
        viewSolduri.Visible = String.Equals(k_key, ViewSoldKey, StringComparison.Ordinal)
        viewBeneficiari.Visible = String.Equals(k_key, ViewBeneKey, StringComparison.Ordinal)
    End Sub

End Class
