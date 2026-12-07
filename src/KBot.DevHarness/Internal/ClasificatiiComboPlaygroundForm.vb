Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Text
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' The ClasificatiiCombo bench (slice CC00-01).
'
' WHAT IT SHOWS. The control on the right, with a readout of the three things the operator must be able to trust: the face text, the SELECTION
' (index and item) and how many times each event fired -- opening the list on a classification that is already in the text must scroll to it
' and highlight it WITHOUT raising SelectedIndexChanged, and the counters prove it. Under it a KBotDataView whose two combo columns use the same
' tree as their cell editor, each with settings of its own (code only / code and name, starting folded at another level).
'
' WHY A PROPERTY GRID. It is bound to the combo (the "K-BOT Clasificatii" and "K-BOT Combo" categories come off the control's attributes, so the
' list cannot fall behind) or, through the selector above it, to the ClasificatiiComboSettings of one of the two grid columns.
'
' The sample classifications are made up for the bench (the codes follow the real shape, the names are not the official ones). Every handler is a
' UI boundary: log and swallow. Scheme is put back on close.
Public NotInheritable Class ClasificatiiComboPlaygroundForm

    Private ReadOnly _log As Action(Of String)
    Private ReadOnly _originalScheme As ThemeScheme
    Private ReadOnly _items As New List(Of ClasificatiiComboItem)()
    Private ReadOnly _names As New ClasificatiiComboNames()
    Private ReadOnly _settingsCode As New ClasificatiiComboSettings()
    Private ReadOnly _settingsFull As New ClasificatiiComboSettings()
    Private _selectionEvents As Integer
    Private _pickedEvents As Integer
    Private _openEvents As Integer
    Private _closeEvents As Integer
    Private _gridChanges As Integer
    Private _lastGridChange As String = "(nimic inca)"

    Private Const TargetCombo As Integer = 0
    Private Const TargetColumnCode As Integer = 1
    Private Const TargetColumnFull As Integer = 2

    Public Sub New(k_log As Action(Of String))
        _log = k_log
        _originalScheme = ThemeManager.Current
        InitializeComponent()
        BuildSample()

        ' Two items are "preferred" (the group at the top) and the list starts with a "no classification" row, to see both.
        _items(2).Preferred = True
        _items(9).Preferred = True
        cbo.NoneText = "Fara clasificatie"
        cbo.PreferredCaption = "Preferate (de proba)"
        cbo.SetClasificatii(_items, _names)

        ConfigureGrid()

        cboTarget.Items.AddRange(New Object() {"Controlul de sus (ClasificatiiCombo)", "Grila: coloana «Clasificatie (cod)»", "Grila: coloana «Clasificatie (cod + denumire)»"})
        cboTarget.SelectedIndex = TargetCombo
        prop.SelectedObject = cbo
        JumpToKBotCategories()
        RefreshReadout()
    End Sub

    ' ── Sample data ───────────────────────────────────────────────────────────────

    ' Two sources; the capitol 65.02 is under both (a capitol is listed once per source, like the window's tree).
    Private Sub BuildSample()
        _names.Capitol("65") = "Invatamant"
        _names.Capitol("68") = "Asigurari si asistenta sociala"
        _names.Subcapitol("650304") = "Invatamant prescolar si primar"
        _names.Subcapitol("650402") = "Invatamant secundar"
        _names.Subcapitol("680502") = "Asistenta sociala"
        _names.Titlu("10") = "Cheltuieli de personal"
        _names.Titlu("20") = "Bunuri si servicii"
        _names.Titlu("57") = "Asistenta sociala"
        _names.Titlu("71") = "Active nefinanciare"
        _names.Articol("10.01") = "Cheltuieli salariale in bani"
        _names.Articol("10.03") = "Contributii"
        _names.Articol("20.01") = "Bunuri si servicii"
        _names.Articol("20.02") = "Reparatii curente"
        _names.Articol("57.02") = "Ajutoare sociale"
        _names.Articol("71.01") = "Active fixe"
        _names.Ss("02A") = "Buget local"
        _names.Ss("02B") = "Venituri proprii"

        For Each k_sub As String In New String() {"03.04", "04.02"}
            Add("65.02", k_sub, "10.01", "01", "02A", "Salarii de baza")
            Add("65.02", k_sub, "10.01", "02", "02A", "Salarii de merit")
            Add("65.02", k_sub, "10.01", "06", "02A", "Sporuri")
            Add("65.02", k_sub, "10.03", "01", "02A", "Contributii de asigurari sociale de stat")
            Add("65.02", k_sub, "10.03", "06", "02A", "Contributia asiguratorie pentru munca")
            Add("65.02", k_sub, "20.01", "01", "02A", "Furnituri de birou")
            Add("65.02", k_sub, "20.01", "02", "02A", "Materiale pentru curatenie")
            Add("65.02", k_sub, "20.01", "03", "02A", "Incalzit, iluminat si forta motrica")
            Add("65.02", k_sub, "20.01", "04", "02A", "Apa, canal si salubritate")
            Add("65.02", k_sub, "20.02", "00", "02A", "Reparatii curente")
            Add("65.02", k_sub, "71.01", "01", "02A", "Constructii")
            Add("65.02", k_sub, "71.01", "02", "02A", "Masini, echipamente si mijloace de transport")
        Next
        Add("68.02", "05.02", "57.02", "01", "02A", "Ajutoare sociale in numerar")
        Add("68.02", "05.02", "57.02", "02", "02A", "Ajutoare sociale in natura")
        Add("68.02", "05.02", "10.01", "01", "02A", "Salarii de baza")
        Add("65.02", "04.02", "10.01", "01", "02B", "Salarii de baza (venituri proprii)")
        Add("65.02", "04.02", "20.01", "01", "02B", "Furnituri de birou (venituri proprii)")
    End Sub

    Private Sub Add(k_capitol As String, k_sub As String, k_articol As String, k_alineat As String, k_ss As String, k_name As String)
        _items.Add(New ClasificatiiComboItem With {
            .IdClsf = _items.Count + 1,
            .Clsf = $"{k_capitol}.{k_sub}.{k_articol}.{k_alineat}",
            .Denumire = k_name,
            .Capitol = k_capitol,
            .Subcapitol = k_sub,
            .Articol = k_articol,
            .Alineat = k_alineat,
            .Ss = k_ss})
    End Sub

    ' ── The grid ──────────────────────────────────────────────────────────────────

    ' Two classification columns, each with settings of its own: the first shows the code and opens everything; the second shows code and name and
    ' opens folded at the articles. The settings objects are the ones the property grid can be pointed at.
    Private Sub ConfigureGrid()
        _settingsCode.Items = _items
        _settingsCode.Names = _names
        _settingsCode.DisplayMode = ClasificatiiDisplayMode.CodeOnly
        _settingsFull.Items = _items
        _settingsFull.Names = _names
        _settingsFull.DisplayMode = ClasificatiiDisplayMode.CodeAndName
        _settingsFull.StartCollapsedAt = ClasificatiiLevel.Articol

        Dim k_nr As KBotDataColumn = gridClsf.AddColumn("nr", "Nr", KBotColumnType.Text, 50)
        k_nr.ReadOnly = True
        gridClsf.AddColumn("op", "Operatie", KBotColumnType.Text, 200)
        Dim k_code As KBotDataColumn = gridClsf.AddColumn("c1", "Clasificatie (cod)", KBotColumnType.Combo, 220)
        k_code.ClasificatiiSettings = _settingsCode
        Dim k_full As KBotDataColumn = gridClsf.AddColumn("c2", "Clasificatie (cod + denumire)", KBotColumnType.Combo, 380)
        k_full.ClasificatiiSettings = _settingsFull
        gridClsf.FillColumnKey = "c2"

        Dim k_samples As String() = {"Salarii luna noiembrie", "Contributii", "Furnituri de birou", "Apa si canal", "Fara clasificatie", "Constructie sala sport"}
        Dim k_first As Integer() = {0, 3, 5, 8, -1, 10}
        For k_i As Integer = 0 To k_samples.Length - 1
            Dim k_row As KBotDataRow = gridClsf.AddRow()
            k_row("nr") = (k_i + 1).ToString()
            k_row("op") = k_samples(k_i)
            If k_first(k_i) >= 0 Then
                k_row("c1") = _items(k_first(k_i))
                k_row("c2") = _items(k_first(k_i) + 1)
            End If
        Next
    End Sub

    Private Sub gridClsf_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridClsf.CellValueChanged
        Try
            _gridChanges += 1
            _lastGridChange = $"{e.ColumnKey} rand {e.RowIndex + 1}: «{Convert.ToString(e.OldValue)}» -> «{Convert.ToString(e.NewValue)}»"
            _log("grila: " & _lastGridChange)
            RefreshReadout()
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.gridClsf_CellValueChanged", ex)
        End Try
    End Sub

    ' ── Opening and closing ──────────────────────────────────────────────────────

    ' The theme is a persisted operator setting: the bench moves it so its effect can be seen, so the bench puts it back.
    Private Sub OnClosedRestore(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            If _originalScheme IsNot Nothing AndAlso Not ReferenceEquals(ThemeManager.Current, _originalScheme) Then
                ThemeManager.SetScheme(_originalScheme)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.OnClosedRestore", ex)
        End Try
    End Sub

    ' The property grid owns surfaces of its own that the theme's generic rules do not reach.
    Protected Overrides Sub OnThemeChanged()
        MyBase.OnThemeChanged()
        Try
            Dim k_palette As ThemePalette = ThemeManager.Current.Palette
            prop.ViewBackColor = k_palette.InputBackColor
            prop.ViewForeColor = k_palette.InputTextColor
            prop.LineColor = k_palette.BorderColor
            prop.CategoryForeColor = k_palette.TextColor
            prop.HelpBackColor = k_palette.SurfaceColor
            prop.HelpForeColor = k_palette.TextDimColor
            prop.BackColor = k_palette.SurfaceColor
            lblReadout.ForeColor = k_palette.TextColor
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.OnThemeChanged", ex)
        End Try
    End Sub

    Private Sub btnClassic_Click(sender As Object, e As EventArgs) Handles btnClassic.Click
        SwitchScheme(BuiltInSchemes.Classic())
    End Sub

    Private Sub btnDark_Click(sender As Object, e As EventArgs) Handles btnDark.Click
        SwitchScheme(BuiltInSchemes.Dark())
    End Sub

    Private Sub btnModern_Click(sender As Object, e As EventArgs) Handles btnModern.Click
        SwitchScheme(BuiltInSchemes.Modern())
    End Sub

    Private Sub SwitchScheme(k_scheme As ThemeScheme)
        Try
            ThemeManager.SetScheme(k_scheme)
            _log("tema -> " & k_scheme.Name)
            RefreshReadout()
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.SwitchScheme", ex)
        End Try
    End Sub

    ' ── The control's events (the counters are the proof) ────────────────────────

    Private Sub cbo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbo.SelectedIndexChanged
        _selectionEvents += 1
        RefreshReadout()
    End Sub

    Private Sub cbo_ItemPicked(sender As Object, e As EventArgs) Handles cbo.ItemPicked
        _pickedEvents += 1
        RefreshReadout()
    End Sub

    Private Sub cbo_DropDown(sender As Object, e As EventArgs) Handles cbo.DropDown
        _openEvents += 1
        RefreshReadout()
    End Sub

    Private Sub cbo_DropDownClosed(sender As Object, e As EventArgs) Handles cbo.DropDownClosed
        _closeEvents += 1
        RefreshReadout()
    End Sub

    Private Sub cbo_TextChanged(sender As Object, e As EventArgs) Handles cbo.TextChanged
        RefreshReadout()
    End Sub

    ' ── The switches ─────────────────────────────────────────────────────────────

    Private Sub cboTarget_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTarget.SelectedIndexChanged
        Try
            Select Case cboTarget.SelectedIndex
                Case TargetColumnCode
                    prop.SelectedObject = _settingsCode
                Case TargetColumnFull
                    prop.SelectedObject = _settingsFull
                Case Else
                    prop.SelectedObject = cbo
                    JumpToKBotCategories()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.cboTarget_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Apply(Sub() cbo.SetClasificatii(_items, _names))
    End Sub

    Private Sub btnClearSelection_Click(sender As Object, e As EventArgs) Handles btnClearSelection.Click
        Apply(Sub() cbo.SelectedIndex = -1)
    End Sub

    ' A host writing the code into the text part: the control selects the classification (this DOES raise the selection event, it is a host write);
    ' then open the list to see it scroll to and highlight that row.
    Private Sub btnPickOne_Click(sender As Object, e As EventArgs) Handles btnPickOne.Click
        Apply(Sub() cbo.Text = "65.02.04.02.20.01.03")
    End Sub

    ' A text that is not a whole classification: opening the list highlights the first one it starts.
    Private Sub btnPartialText_Click(sender As Object, e As EventArgs) Handles btnPartialText.Click
        Apply(Sub() cbo.Text = "20.01")
    End Sub

    Private Sub btnClearText_Click(sender As Object, e As EventArgs) Handles btnClearText.Click
        Apply(Sub() cbo.Text = String.Empty)
    End Sub

    Private Sub prop_PropertyValueChanged(sender As Object, e As PropertyValueChangedEventArgs) Handles prop.PropertyValueChanged
        Try
            _log("proprietate: " & e.ChangedItem.Label & " = " & Convert.ToString(e.ChangedItem.Value))
            RefreshReadout()
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.prop_PropertyValueChanged", ex)
        End Try
    End Sub

    ' ── Helpers ──────────────────────────────────────────────────────────────────

    Private Sub Apply(k_action As Action)
        Try
            k_action()
            prop.Refresh()
            RefreshReadout()
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.Apply", ex)
        End Try
    End Sub

    ' Sorted by category the grid would open on Accessibility, Appearance, Behavior: not what the bench is opened for.
    Private Sub JumpToKBotCategories()
        Try
            Dim k_root As GridItem = prop.SelectedGridItem
            If k_root Is Nothing Then Return
            While k_root.Parent IsNot Nothing
                k_root = k_root.Parent
            End While
            For Each k_item As GridItem In k_root.GridItems
                If k_item.GridItemType = GridItemType.Category AndAlso
                   k_item.Label IsNot Nothing AndAlso k_item.Label.StartsWith("K-BOT Clasificatii", StringComparison.Ordinal) Then
                    k_item.Expanded = True
                    prop.SelectedGridItem = k_item
                    Return
                End If
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.JumpToKBotCategories", ex)
        End Try
    End Sub

    ' What ACTUALLY happened: the face text, the selection and the events counted since the bench opened.
    Private Sub RefreshReadout()
        Try
            Dim k_sb As New StringBuilder()
            Dim k_selected As ClasificatiiComboItem = cbo.SelectedClasificatie
            k_sb.AppendLine($"Text: «{cbo.Text}»  (DisplayMode {cbo.DisplayMode}, StartCollapsedAt {cbo.StartCollapsedAt})")
            k_sb.AppendLine("Selectie: " & If(k_selected Is Nothing, "(niciuna)", $"index {cbo.SelectedIndex}, id {k_selected.IdClsf}, {k_selected}  [Ss {k_selected.Ss}]"))
            k_sb.AppendLine($"Evenimente: SelectedIndexChanged {_selectionEvents}  |  ItemPicked {_pickedEvents}  |  DropDown {_openEvents}  |  DropDownClosed {_closeEvents}")
            k_sb.AppendLine("  -> la deschiderea listei pe o clasificatie din text, DropDown creste, SelectedIndexChanged NU.")
            k_sb.AppendLine($"Lista: {cbo.Items.Count} clasificatii  |  HighlightCurrentOnDropDown {cbo.HighlightCurrentOnDropDown}")
            k_sb.AppendLine($"Grila: {_gridChanges} schimbari de valoare; ultima: {_lastGridChange}")
            lblReadout.Text = k_sb.ToString()
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiComboPlaygroundForm.RefreshReadout", ex)
        End Try
    End Sub
End Class
