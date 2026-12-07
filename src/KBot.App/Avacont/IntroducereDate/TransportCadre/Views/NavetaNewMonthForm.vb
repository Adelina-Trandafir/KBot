Option Strict On

''' <summary>The first month of a year, typed by the operator (slice SC01-07).</summary>
Friend Class NavetaNewMonthForm

    Public Sub New(k_year As Integer)
        InitializeComponent()
        lblLuna.Text = $"Luna din {k_year} (1–12)"
    End Sub

    ''' <summary>The typed month, 1..12; set only when the dialog answers OK.</summary>
    Public Property MonthNumber As Integer

    ' UI boundary.
    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            MonthNumber = ReadInt(txtLuna, "Luna", 1, 12)
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaNewMonthForm.Confirm")
        End Try
    End Sub
End Class
