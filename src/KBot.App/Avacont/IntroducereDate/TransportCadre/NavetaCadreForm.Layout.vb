Option Strict On
Imports System.Globalization
Imports KBot.Controls

Partial Friend NotInheritable Class NavetaCadreForm
    Private Const PrezentaKey As String = "prezenta"
    Private Const DeconturiKey As String = "deconturi"
    Private Shared ReadOnly Ro As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
    Private Shared ReadOnly Alfabetic As StringComparer = StringComparer.Create(Ro, True)
    Private ReadOnly _tree As New AdvancedTreeControl With {.Dock = DockStyle.Fill}
    Private ReadOnly _nav As New KBotNavList With {.Dock = DockStyle.Fill, .Orientation = KBotNavOrientation.Horizontal, .Collapsible = False}
    Private ReadOnly _presence As New KBotDataView With {.Dock = DockStyle.Fill, .ReadOnlyGrid = True}
    Private ReadOnly _expenses As New KBotDataView With {.Dock = DockStyle.Fill, .ReadOnlyGrid = True}
    Private ReadOnly _add As New KBotButton With {.Text = "Adaugă", .Width = 91, .Height = 28}
    Private ReadOnly _save As New KBotButton With {.Text = "Salvează", .Width = 100, .Height = 28}
    Private ReadOnly _remove As New KBotButton With {.Text = "Elimină rândul", .Width = 120, .Height = 28}
    Private ReadOnly _reload As New KBotButton With {.Text = "Reîncarcă", .Width = 100, .Height = 28}
    Private ReadOnly _status As New Label With {.Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .AutoEllipsis = True}

    Private Sub BuildLayout()
        Text = "Transport cadre"
        ClientSize = New Size(1120, 670)
        MinimumSize = New Size(720, 440)
        AutoScaleDimensions = New SizeF(96, 96)
        AutoScaleMode = AutoScaleMode.Dpi

        Dim caption As New KBotCaptionBar With {.Text = Text, .Dock = DockStyle.Fill, .IconImage = My.Resources.Resources.cells,
            .ShowMinimize = False, .ShowTextScaleSlider = False}
        Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2}
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        Dim split As New SplitContainer With {.Dock = DockStyle.Fill, .Size = New Size(1110, 610),
            .SplitterDistance = 238, .Panel1MinSize = 155, .Panel2MinSize = 395}
        split.Panel1.Controls.Add(_tree)
        Dim rightSide As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
        rightSide.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        rightSide.RowStyles.Add(New RowStyle(SizeType.Absolute, 39))
        rightSide.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        rightSide.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
        Dim toolbar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False}
        toolbar.Controls.AddRange({_add, _save, _remove, _reload})
        Dim content As New Panel With {.Dock = DockStyle.Fill}
        content.Controls.AddRange({_expenses, _presence})
        rightSide.Controls.Add(_nav, 0, 0)
        rightSide.Controls.Add(toolbar, 0, 1)
        rightSide.Controls.Add(content, 0, 2)
        rightSide.Controls.Add(_status, 0, 3)
        split.Panel2.Controls.Add(rightSide)
        layout.Controls.Add(caption, 0, 0)
        layout.Controls.Add(split, 0, 1)
        Controls.Add(layout)

        _nav.AddItem(PrezentaKey, "Prezență")
        _nav.AddItem(DeconturiKey, "Deconturi")
        _nav.SelectedKey = PrezentaKey
        _expenses.Visible = False
        _presence.AddColumn("edit", "Fișă", KBotColumnType.Button, 56).ButtonText = "…"
        TextColumn(_presence, "nume", "Cadru didactic", 244)
        NumberColumn(_presence, "program", "Zile program", 100)
        NumberColumn(_presence, "prezente", "Prezență", 85)
        NumberColumn(_presence, "absente", "Alte absențe", 110)
        NumberColumn(_presence, "concediu", "Concediu", 92)
        NumberColumn(_presence, "suspendate", "Suspendare", 105)

        _expenses.AddColumn("edit", "Fișă", KBotColumnType.Button, 56).ButtonText = "…"
        TextColumn(_expenses, "nume", "Cadru didactic", 200)
        TextColumn(_expenses, "mod", "Tip de decont", 155)
        TextColumn(_expenses, "ruta", "Rută", 200)
        TextColumn(_expenses, "document", "Document", 140)
        NumberColumn(_expenses, "zile", "Zile", 55)
        NumberColumn(_expenses, "suma", "Sumă (lei)", 95).FormatString = "N2"
        TextColumn(_expenses, "sursa", "Sursa tarifului", 240)
    End Sub

    Private Shared Sub TextColumn(p_grid As KBotDataView, p_key As String, p_caption As String, p_width As Integer)
        p_grid.AddColumn(p_key, p_caption, KBotColumnType.Text, p_width)
    End Sub

    Private Shared Function NumberColumn(p_grid As KBotDataView, p_key As String, p_caption As String, p_width As Integer) As KBotDataColumn
        Dim column = p_grid.AddColumn(p_key, p_caption, KBotColumnType.Text, p_width)
        column.ValueType = KBotValueType.Number
        column.TextAlign = ContentAlignment.MiddleRight
        Return column
    End Function

    Private Shared Function MonthLabel(p_month As Date) As String
        Return Ro.TextInfo.ToTitleCase(p_month.ToString("MMMM yyyy", Ro))
    End Function
End Class
