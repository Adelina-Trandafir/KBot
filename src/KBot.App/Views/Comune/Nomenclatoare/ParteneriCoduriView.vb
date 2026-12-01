Option Strict On
Imports KBot.Controls

''' <summary>
''' «Coduri» view of the «Parteneri» window (slice AV19-05): the title and the grid of the angajament codes of the partner's supplier. It only
''' holds the controls (declared in its designer); the rules are the form's (<c>ParteneriForm.Coduri.vb</c>), which takes <see cref="Grid"/> and
''' <see cref="Title"/> as its own <c>gridCoduri</c> / <c>lblCoduri</c>.
''' </summary>
Public Class ParteneriCoduriView

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>The grid of the codes.</summary>
    Public ReadOnly Property Grid As KBotDataView
        Get
            Return gridCoduri
        End Get
    End Property

    ''' <summary>The title above the grid.</summary>
    Public ReadOnly Property Title As Label
        Get
            Return lblTitlu
        End Get
    End Property

End Class
