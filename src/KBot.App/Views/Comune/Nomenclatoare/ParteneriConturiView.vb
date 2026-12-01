Option Strict On
Imports KBot.Controls

''' <summary>
''' «Conturi» view of the «Parteneri» window (slice AV19-05): the title and the grid of the bank accounts of the partner. It only holds
''' the controls (declared in its designer); the rules are the form's (<c>ParteneriForm.Conturi.vb</c>), which takes <see cref="Grid"/> and
''' <see cref="Title"/> as its own <c>gridConturi</c> / <c>lblConturi</c>.
''' </summary>
Public Class ParteneriConturiView

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>The grid of the accounts.</summary>
    Public ReadOnly Property Grid As KBotDataView
        Get
            Return gridConturi
        End Get
    End Property

    ''' <summary>The title above the grid.</summary>
    Public ReadOnly Property Title As Label
        Get
            Return lblTitlu
        End Get
    End Property

End Class
