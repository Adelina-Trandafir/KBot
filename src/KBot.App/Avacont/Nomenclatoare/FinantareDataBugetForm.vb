Option Strict On
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' Slice AV25-07: asks the day the approved budget of finantare.org applies from, before «Actualizeaza buget KBOT» writes it.
''' The site dates the budget on 1 January, but it is approved later in the year and until then K-BOT holds the 1/12 budget,
''' which has to stay: only the operator knows the day. <c>OK</c> = <see cref="DataAleasa"/> is the answer.
''' </summary>
Public Class FinantareDataBugetForm

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <param name="k_suggested">The day offered: the date of the last budget version K-BOT holds.</param>
    ''' <param name="k_an">The year of the budget; no day outside it can be chosen.</param>
    Public Sub New(k_suggested As Date, k_an As Integer)
        InitializeComponent()
        Try
            capBar.IconImage = My.Resources.kbot_64
            dtpData.MinDate = New Date(k_an, 1, 1)
            dtpData.MaxDate = New Date(k_an, 12, 31, 23, 59, 59)
            dtpData.Value = k_suggested
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDataBugetForm.New", ex)
            Throw
        End Try
    End Sub

    ''' <summary>The day chosen.</summary>
    Public ReadOnly Property DataAleasa As Date
        Get
            Return dtpData.Value.Date
        End Get
    End Property

    ' UI boundary (theming): logs and swallows.
    Protected Overrides Sub OnThemeChanged()
        Try
            MyBase.OnThemeChanged()
            Dim k_scheme As ThemeScheme = ThemeManager.Current
            If k_scheme Is Nothing Then Return
            tlyCorp.BackColor = k_scheme.PanelBack()
            lblIntrebare.BackColor = Color.Transparent
            ButtonStyles.ApplySecondary(btnRenunta, k_scheme)
            ButtonStyles.ApplyPrimary(btnContinua, k_scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareDataBugetForm.OnThemeChanged", ex)
        End Try
    End Sub

End Class
