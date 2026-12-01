Option Strict On
Imports KBot.Controls

''' <summary>
''' «Solduri» view of the «Parteneri» window (slice AV19-05): the title and the grid of the opening balances of the partner. It only holds the
''' controls (declared in its designer); the rules are the form's (<c>ParteneriForm.Solduri.vb</c>), which takes <see cref="Grid"/> and
''' <see cref="Title"/> as its own <c>gridSolduri</c> / <c>lblSolduri</c>.
''' </summary>
Public Class ParteneriSolduriView

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>The grid of the balances.</summary>
    Public ReadOnly Property Grid As KBotDataView
        Get
            Return gridSolduri
        End Get
    End Property

    ''' <summary>The title above the grid.</summary>
    Public ReadOnly Property Title As Label
        Get
            Return lblTitlu
        End Get
    End Property

End Class
