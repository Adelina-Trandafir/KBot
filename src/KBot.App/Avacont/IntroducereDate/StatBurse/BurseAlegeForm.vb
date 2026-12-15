Option Strict On
Imports System.Collections.Generic
Imports KBot.Common

''' <summary>Asks for one value (slice BRS0-02): a month from a list, or a reason typed by the operator.</summary>
Friend Class BurseAlegeForm

    Private ReadOnly _fromList As Boolean

    ''' <param name="k_choices">The list to choose from; Nothing = the operator types the value.</param>
    Public Sub New(k_title As String, k_label As String, k_choices As List(Of BurseAlegere))
        InitializeComponent()
        capBar.Text = k_title
        Text = "K-BOT — " & k_title
        lblEticheta.Text = k_label
        _fromList = k_choices IsNot Nothing
        cmbValoare.Visible = _fromList
        txtValoare.Visible = Not _fromList
        If _fromList Then BurseAlegere.Fill(cmbValoare, k_choices)
        AcceptButton = btnConfirma
        CancelButton = btnRenunta
    End Sub

    ''' <summary>The chosen key or the typed text; set only when the window answers OK.</summary>
    Public Property Value As String = ""

    ' UI boundary.
    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            Value = If(_fromList, BurseAlegere.Selected(cmbValoare), txtValoare.Text.Trim())
            If Value = "" Then Throw New ArgumentException($"Completați câmpul «{lblEticheta.Text}».")
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseAlegeForm.BtnConfirma_Click")
        End Try
    End Sub
End Class
