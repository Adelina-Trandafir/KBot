Option Strict On

''' <summary>The first month of a year, chosen by the operator from December down to January (slices SC01-07, SC01-11). Slice SC01-13: it has its
''' own «Salvează» and «Renunță» buttons (with the icons of the ribbon), not the ribbon's.</summary>
Friend Class NavetaNewMonthForm

    Public Sub New(k_year As Integer)
        InitializeComponent()
        lblLuna.Text = $"Luna {k_year}"
        ' Newest first; nothing is chosen for the operator.
        For k_month As Integer = 12 To 1 Step -1
            cmbLuna.Items.Add(Ro.TextInfo.ToTitleCase(Ro.DateTimeFormat.GetMonthName(k_month)))
        Next
    End Sub

    ''' <summary>The chosen month, 1..12; set only when the dialog answers OK.</summary>
    Public Property MonthNumber As Integer

    ' UI boundary.
    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            If cmbLuna.SelectedIndex < 0 Then Throw New ArgumentException("Alege luna.")
            MonthNumber = 12 - cmbLuna.SelectedIndex
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaNewMonthForm.Confirm")
        End Try
    End Sub
End Class
