Imports KBot.Controls

' Slice SC01-07: the people of the nomenclature.
' All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are written at 96 dpi.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NavetaPersoaneView
    Inherits Global.KBot.Theming.KBotThemedUserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim colO1 As KBotDataColumn = New KBotDataColumn()
        Dim colO2 As KBotDataColumn = New KBotDataColumn()
        Dim colO3 As KBotDataColumn = New KBotDataColumn()
        Dim colO4 As KBotDataColumn = New KBotDataColumn()
        gridPersoane = New KBotDataView()
        CType(gridPersoane, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' gridPersoane
        '
        gridPersoane.AutoSizeColumnsMode = KBotAutoSizeMode.None
        colO1.AggregateFormatString = Nothing
        colO1.FormatString = Nothing
        colO1.HeaderText = "Nume"
        colO1.HeaderTextAlign = ContentAlignment.MiddleCenter
        colO1.Key = "nume"
        colO1.OptionGroup = Nothing
        colO1.Width = 300
        gridPersoane.Columns.Add(colO1)
        colO2.AggregateFormatString = Nothing
        colO2.FormatString = Nothing
        colO2.HeaderText = "CNP"
        colO2.HeaderTextAlign = ContentAlignment.MiddleCenter
        colO2.Key = "cnp"
        colO2.OptionGroup = Nothing
        colO2.Width = 130
        gridPersoane.Columns.Add(colO2)
        colO3.AggregateFormatString = Nothing
        colO3.FormatString = Nothing
        colO3.HeaderText = "Adresă"
        colO3.HeaderTextAlign = ContentAlignment.MiddleCenter
        colO3.Key = "adresa"
        colO3.OptionGroup = Nothing
        colO3.Width = 420
        gridPersoane.Columns.Add(colO3)
        colO4.AggregateFormatString = Nothing
        colO4.FormatString = Nothing
        colO4.HeaderText = "Oraș (din buletin)"
        colO4.HeaderTextAlign = ContentAlignment.MiddleCenter
        colO4.Key = "oras"
        colO4.OptionGroup = Nothing
        colO4.Width = 180
        gridPersoane.Columns.Add(colO4)
        gridPersoane.Dock = DockStyle.Fill
        gridPersoane.Location = New Point(0, 0)
        gridPersoane.Margin = New Padding(0)
        gridPersoane.Name = "gridPersoane"
        gridPersoane.ReadOnlyGrid = True
        gridPersoane.RowHeight = 24
        gridPersoane.Size = New Size(1000, 540)
        gridPersoane.TabIndex = 0
        '
        ' NavetaPersoaneView
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(gridPersoane)
        Margin = New Padding(0)
        Name = "NavetaPersoaneView"
        Size = New Size(1000, 540)
        CType(gridPersoane, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents gridPersoane As KBotDataView
End Class
