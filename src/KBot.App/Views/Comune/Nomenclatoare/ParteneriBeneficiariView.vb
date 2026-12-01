Option Strict On
Imports KBot.Controls

''' <summary>
''' «Beneficiari» view of the «Parteneri» window (slice AV19-05): the suppliers that receive the payment of the invoices of the supplier of the
''' partner shown. It only holds the controls (declared in its designer); the rules are the form's (<c>ParteneriForm.Beneficiari.vb</c>), which
''' takes <see cref="Grid"/> and <see cref="Title"/> as its own <c>gridBeneficiari</c> / <c>lblBeneficiari</c>.
''' </summary>
Public Class ParteneriBeneficiariView

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>The grid of the beneficiaries.</summary>
    Public ReadOnly Property Grid As KBotDataView
        Get
            Return gridBeneficiari
        End Get
    End Property

    ''' <summary>The title above the grid.</summary>
    Public ReadOnly Property Title As Label
        Get
            Return lblTitlu
        End Get
    End Property

End Class
