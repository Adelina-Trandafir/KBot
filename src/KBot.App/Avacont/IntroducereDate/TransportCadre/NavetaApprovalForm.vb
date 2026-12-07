Option Strict On

''' <summary>The board decision written when a month is closed (slices SC01-02 / SC01-06).</summary>
Friend Class NavetaApprovalForm

    Public Sub New()
        InitializeComponent()
    End Sub

    Public ReadOnly Property Approval As String
        Get
            Return txtHotarare.Text.Trim()
        End Get
    End Property

    ' UI boundary.
    Private Sub BtnConfirma_Click(sender As Object, e As EventArgs) Handles btnConfirma.Click
        Try
            If Approval.Length = 0 Then
                Avertizeaza(Me, "Completați numărul și data hotărârii consiliului de administrație.")
                Return
            End If
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaApprovalForm.Apply")
        End Try
    End Sub
End Class
