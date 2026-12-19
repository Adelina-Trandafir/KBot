Imports KBot.Controls

' The «Semnare DDF» page of the settings window (slice 0124-05): which role signs section A of a DDF created in K-BOT, per compartment.
' One line per compartment (the ones the documents of the unit use, plus the ones already in the table); the role is picked in the
' second column. All controls are declared HERE (docs/kbot-forms-ui-convention.md). Coordinates are in the 144 dpi the page was authored at.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SetariSemnareDdfView
    Inherits Global.KBot.Theming.KBotThemedUserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim KBotDataColumn1 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn2 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn3 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn4 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn5 As KBotDataColumn = New KBotDataColumn()
        Dim KBotDataColumn6 As KBotDataColumn = New KBotDataColumn()
        tips = New KBotToolTip(components)
        tlyBody = New KBotTableLayoutPanel()
        lblTitlu = New Label()
        lblHint = New Label()
        grila = New KBotDataView()
        tlyBody.SuspendLayout()
        CType(grila, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' tlyBody
        '
        tlyBody.ColumnCount = 1
        tlyBody.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlyBody.Controls.Add(lblTitlu, 0, 0)
        tlyBody.Controls.Add(lblHint, 0, 1)
        tlyBody.Controls.Add(grila, 0, 2)
        tlyBody.Dock = DockStyle.Fill
        tlyBody.Location = New Point(0, 0)
        tlyBody.Margin = New Padding(0)
        tlyBody.Name = "tlyBody"
        tlyBody.Padding = New Padding(24, 18, 24, 18)
        tlyBody.RowCount = 3
        tlyBody.RowStyles.Add(New RowStyle())
        tlyBody.RowStyles.Add(New RowStyle())
        tlyBody.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlyBody.Size = New Size(1400, 840)
        tlyBody.TabIndex = 0
        '
        ' lblTitlu
        '
        lblTitlu.AutoSize = True
        lblTitlu.Font = New Font("Segoe UI Semibold", 12F)
        lblTitlu.Location = New Point(28, 18)
        lblTitlu.Margin = New Padding(4, 0, 4, 8)
        lblTitlu.Name = "lblTitlu"
        lblTitlu.Size = New Size(330, 32)
        lblTitlu.TabIndex = 0
        lblTitlu.Text = "Cine semnează Secțiunea A, pe compartimente"
        '
        ' lblHint
        '
        lblHint.AutoSize = True
        lblHint.Dock = DockStyle.Fill
        lblHint.Location = New Point(28, 58)
        lblHint.Margin = New Padding(4, 0, 4, 12)
        lblHint.Name = "lblHint"
        lblHint.Size = New Size(1336, 52)
        lblHint.TabIndex = 1
        lblHint.Text = "Pentru un document de fundamentare nou, creat în K-BOT, Secțiunea A o semnează rolul ales aici pentru compartimentul documentului. Documentul apare în lista de semnat a acelui rol. Un compartiment fără rol oprește generarea documentului, cu un mesaj. Titularul, varianta și numărul sigiliului sunt ale semnăturii CFPP a compartimentului; butonul «Macheta semnăturii…» deschide editorul ei vizual. Nimic nu se aplică până la «Salvează»."
        '
        ' grila
        '
        grila.AutoSizeColumnsMode = KBotAutoSizeMode.None
        grila.ColumnFillMode = KBotFillMode.SpecificColumn
        KBotDataColumn1.AggregateFormatString = Nothing
        KBotDataColumn1.FormatString = Nothing
        KBotDataColumn1.HeaderText = "Compartiment"
        KBotDataColumn1.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn1.Key = "comp"
        KBotDataColumn1.MinWidth = 160
        KBotDataColumn1.OptionGroup = Nothing
        KBotDataColumn1.ReadOnly = True
        KBotDataColumn1.Width = 340
        KBotDataColumn2.AggregateFormatString = Nothing
        KBotDataColumn2.ColumnType = KBotColumnType.Combo
        KBotDataColumn2.FormatString = Nothing
        KBotDataColumn2.HeaderText = "Rolul care semnează A"
        KBotDataColumn2.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn2.Key = "rol"
        KBotDataColumn2.MinWidth = 160
        KBotDataColumn2.OptionGroup = Nothing
        KBotDataColumn2.Width = 220
        KBotDataColumn3.AggregateFormatString = Nothing
        KBotDataColumn3.FormatString = Nothing
        KBotDataColumn3.HeaderText = "Titular"
        KBotDataColumn3.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn3.Key = "titular"
        KBotDataColumn3.MinWidth = 160
        KBotDataColumn3.OptionGroup = Nothing
        KBotDataColumn3.Width = 280
        KBotDataColumn4.AggregateFormatString = Nothing
        KBotDataColumn4.ColumnType = KBotColumnType.Combo
        KBotDataColumn4.FormatString = Nothing
        KBotDataColumn4.HeaderText = "Varianta"
        KBotDataColumn4.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn4.Key = "varianta"
        KBotDataColumn4.MinWidth = 160
        KBotDataColumn4.OptionGroup = Nothing
        KBotDataColumn4.Width = 300
        KBotDataColumn5.AggregateFormatString = Nothing
        KBotDataColumn5.FormatString = Nothing
        KBotDataColumn5.HeaderText = "Număr sigiliu"
        KBotDataColumn5.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn5.Key = "numar"
        KBotDataColumn5.MinWidth = 100
        KBotDataColumn5.OptionGroup = Nothing
        KBotDataColumn5.Width = 150
        KBotDataColumn6.AggregateFormatString = Nothing
        KBotDataColumn6.ButtonImage = My.Resources.Resources.doc_semnat
        KBotDataColumn6.ButtonKind = KBotButtonKind.Sync
        KBotDataColumn6.ColumnType = KBotColumnType.Button
        KBotDataColumn6.FormatString = Nothing
        KBotDataColumn6.HeaderText = "Machetă"
        KBotDataColumn6.HeaderTextAlign = ContentAlignment.MiddleCenter
        KBotDataColumn6.Key = "macheta"
        KBotDataColumn6.MinWidth = 60
        KBotDataColumn6.OptionGroup = Nothing
        KBotDataColumn6.Width = 90
        grila.Columns.Add(KBotDataColumn1)
        grila.Columns.Add(KBotDataColumn2)
        grila.Columns.Add(KBotDataColumn3)
        grila.Columns.Add(KBotDataColumn4)
        grila.Columns.Add(KBotDataColumn5)
        grila.Columns.Add(KBotDataColumn6)
        grila.Dock = DockStyle.Fill
        grila.FillColumnKey = "comp"
        grila.Location = New Point(28, 122)
        grila.Margin = New Padding(4, 0, 4, 12)
        grila.Name = "grila"
        grila.Size = New Size(1344, 640)
        grila.TabIndex = 2
        '
        ' SetariSemnareDdfView
        '
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(tlyBody)
        Name = "SetariSemnareDdfView"
        Size = New Size(1400, 840)
        tlyBody.ResumeLayout(False)
        tlyBody.PerformLayout()
        CType(grila, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tips As KBotToolTip
    Friend WithEvents tlyBody As KBotTableLayoutPanel
    Friend WithEvents lblTitlu As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents grila As KBotDataView
End Class
