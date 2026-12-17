Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV25-07: the window of the «Finantare.Org» button of «Clasificatii». On the left the budget versions of finantare.org the server
''' holds for the year (and, first, every difference together); on the right their lines, quarter by quarter, next to what K-BOT holds.
''' The right end of the ribbon has «Descarca buget» (runs the robot and reads again) and, only while something differs,
''' «Actualizeaza buget KBOT», which writes the ticked rows into the budget (initial version) or the rectifications of Clasificatii.
''' Nothing is written into Clasificatii before that button.
''' </summary>
Public Class FinantareBugetForm
    Implements IViewRibbon

    ''' <summary>The keys of the ribbon buttons of this window (made in the designer of AvacontMain, right end of the ribbon).</summary>
    Public Const KeyDescarca As String = "finantare_descarca"
    Public Const KeyActualizeaza As String = "finantare_actualizeaza"

    Private Const Caption As String = "Finantare.Org"
    Private Const KeyAll As String = "toate"
    ' The rows of the filter popup of the tree header.
    Private Const KeyShowAll As String = "toate_documentele"
    Private Const KeyOnlyInfluences As String = "doar_influentele"
    ' The rows of the popup of the «Total» header of the grid.
    Private Const KeyRowsAll As String = "toate_randurile"
    Private Const KeyRowsInfluences As String = "randuri_cu_influente"
    Private Const ColTotal As String = "total"

    Private ReadOnly _api As INomenclatoareApi
    Private ReadOnly _finantareApi As IFinantareApi
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _an As Integer
    Private ReadOnly _robotReport As RobotWorkReport
    Private ReadOnly _skipUnitCheck As Boolean

    Private _versions As IReadOnlyList(Of FinantareVersiuneSalvata) = New List(Of FinantareVersiuneSalvata)()
    Private _rows As List(Of FinantareDiferenta) = New List(Of FinantareDiferenta)()
    ' What K-BOT held at the last reading, by classification.
    Private _budgets As IReadOnlyDictionary(Of Integer, BugetClasificatie) = New Dictionary(Of Integer, BugetClasificatie)()
    ' The rows the operator unticked (version + classification): kept while the tree selection changes and across readings.
    Private ReadOnly _unticked As New HashSet(Of String)(StringComparer.Ordinal)
    Private _selectedVersion As Integer?   ' Nothing = every difference together
    ' The filter of the tree: True (the start) = only the documents that change something against the version before.
    Private _onlyInfluences As Boolean = True
    ' The filter of the grid (button of the «Total» header): True = only the rows with a value that is not zero.
    Private _gridOnlyInfluences As Boolean
    Private _busy As Boolean
    ' True while the robot works: a line that reaches the UI thread after the end is dropped, so the footer never keeps a progress text.
    Private _progressOn As Boolean
    Private _footer As String = String.Empty

    ''' <summary>Designer only.</summary>
    Public Sub New()
        InitializeComponent()
        _gate = ReauthGate.Direct
    End Sub

    ''' <param name="k_skipUnitCheck">True on the demo database, which works with another unit's finantare.org account.</param>
    Public Sub New(k_api As INomenclatoareApi, k_finantareApi As IFinantareApi, k_gate As ReauthGate, k_an As Integer,
                   k_robotReport As RobotWorkReport, k_skipUnitCheck As Boolean)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_finantareApi)
        ArgumentNullException.ThrowIfNull(k_gate)
        InitializeComponent()
        _api = k_api
        _finantareApi = k_finantareApi
        _gate = k_gate
        _an = k_an
        _robotReport = k_robotReport
        _skipUnitCheck = k_skipUnitCheck
        gridValori.CellTooltipTableProvider = AddressOf CellTable
        capBar.Text = $"K-BOT — Finantare.Org, bugetul {k_an.ToString(CultureInfo.InvariantCulture)}"
        Text = capBar.Text
    End Sub

    ''' <summary>Shows the window as a modal window of the main window and returns when the operator closes it.</summary>
    Public Shared Async Function ShowAsync(k_owner As Control, k_api As INomenclatoareApi, k_finantareApi As IFinantareApi,
                                           k_gate As ReauthGate, k_an As Integer, k_robotReport As RobotWorkReport,
                                           k_skipUnitCheck As Boolean) As Task
        Try
            Using k_form As New FinantareBugetForm(k_api, k_finantareApi, k_gate, k_an, k_robotReport, k_skipUnitCheck)
                Await AvacontMain.ShowModalAsync(k_owner, k_form, MachetaRef.Create(KbotForm.MachetaClasificatii)).ConfigureAwait(True)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.ShowAsync", ex)
            Throw
        End Try
    End Function

    ' UI boundary (form event): logs and tells the operator.
    Private Async Sub FinantareBugetForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If _finantareApi Is Nothing Then Return
            SetBusy(True)
            Try
                Await ReloadAsync().ConfigureAwait(True)
            Finally
                SetBusy(False)
            End Try
        Catch ex As ApiException
            GlobalErrorLog.Write("FinantareBugetForm.FinantareBugetForm_Load", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.FinantareBugetForm_Load", ex)
            Warn("Versiunile de buget nu au putut fi citite: " & ex.Message)
        End Try
    End Sub

    ' Reads the saved versions and what K-BOT holds, compares them and draws both sides again.
    Private Async Function ReloadAsync() As Task
        Dim k_versions As IReadOnlyList(Of FinantareVersiuneSalvata) = Await _gate.RunAsync(
            Function() _finantareApi.GetFinantareLiniiAsync(_an, CancellationToken.None)).ConfigureAwait(True)
        Dim k_budgets As IReadOnlyDictionary(Of Integer, BugetClasificatie) = Await _gate.RunAsync(
            Function() _api.GetAllBudgetsAsync(_an, CancellationToken.None)).ConfigureAwait(True)
        If IsDisposed Then Return
        _versions = k_versions
        _budgets = k_budgets
        _rows = FinantareComparator.Compare(k_budgets, k_versions)
        BuildTree()
        FillGrid()
    End Function

    ' What the tree shows: every document, or only those with a line that differs from the version before.
    Private Function InTree(k_version As FinantareVersiuneSalvata) As Boolean
        Return Not _onlyInfluences OrElse _rows.Any(Function(k_r) k_r.IdFinantare = k_version.IdFinantare AndAlso k_r.AreInfluenta)
    End Function

    ' ── Tree ────────────────────────────────────────────────────────────────────

    Private Sub BuildTree()
        tree.Clear()
        Dim k_folder As Image = My.Resources.Resources.folder_open
        Dim k_differences As Integer = _rows.Where(Function(k_r) k_r.AreInfluenta).Count()
        Dim k_root As AdvancedTreeControl.TreeItem = tree.AddItem(
            KeyAll, $"Diferențe~~~toate versiunile~~~{k_differences}",
            pLeftIconClosed:=k_folder, pLeftIconOpen:=k_folder, pExpanded:=True)
        k_root.Bold = True
        Dim k_toSelect As AdvancedTreeControl.TreeItem = Nothing
        Dim k_newest As AdvancedTreeControl.TreeItem = Nothing

        Dim k_documents As List(Of FinantareVersiuneSalvata) = _versions.
            Where(AddressOf InTree).
            OrderBy(Function(k_v) k_v.Data).ThenBy(Function(k_v) k_v.IdFinantare).ToList()
        Dim k_year As String = _an.ToString(CultureInfo.InvariantCulture)
        _footer = If(k_documents.Count = _versions.Count, $"{_versions.Count} versiuni în {k_year}",
                     $"{k_documents.Count} din {_versions.Count} versiuni în {k_year}, cele cu influențe")

        For Each k_version As FinantareVersiuneSalvata In k_documents
            Dim k_id As Integer = k_version.IdFinantare
            Dim k_title As String = If(k_version.EsteInitial, "Buget inițial",
                                       If(k_version.Motiv.Length > 0, k_version.Motiv, k_version.Denumire))
            Dim k_count As Integer = _rows.Where(Function(k_r) k_r.IdFinantare = k_id AndAlso k_r.AreInfluenta).Count()
            Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(
                $"V|{k_id.ToString(CultureInfo.InvariantCulture)}",
                $"{k_version.Data.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}~~~{Escape(k_title)}~~~{If(k_count = 0, String.Empty, k_count.ToString(CultureInfo.CurrentCulture))}",
                k_root)
            k_node.Tag = k_id
            k_node.Tooltip = k_version.Denumire
            k_newest = k_node
            If _selectedVersion.HasValue AndAlso _selectedVersion.Value = k_id Then k_toSelect = k_node
        Next

        If k_toSelect Is Nothing Then
            ' Nothing chosen yet: the differences when there are some, else the newest version (so the grid shows values).
            k_toSelect = If(k_differences > 0 OrElse k_newest Is Nothing, k_root, k_newest)
        End If
        _selectedVersion = If(TypeOf k_toSelect.Tag Is Integer, CInt(k_toSelect.Tag), CType(Nothing, Integer?))
        tree.SelectAndReveal(k_toSelect)
        ' While the robot works the footer shows its step, not the count.
        If Not _progressOn Then tree.FooterCaption = _footer
        tree.Invalidate()
    End Sub

    ' The icon at the right of the tree header opens the filter. UI boundary (event handler): logs and swallows.
    Private Sub Tree_HeaderRightIconClicked(e As MouseEventArgs) Handles tree.HeaderRightIconClicked
        Try
            ' A second press on the icon CLOSES the popup (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow Then Return
            Dim k_anchor As Rectangle = tree.HeaderRightIconRect
            If k_anchor.IsEmpty Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(KeyShowAll, "Arată &TOATE documentele", My.Resources.Resources.cells) With {.Checked = Not _onlyInfluences},
                New CustomPopupItem(KeyOnlyInfluences, "Arată &DOAR influențele", My.Resources.Resources.cells) With {.Checked = _onlyInfluences}
            }
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf FilterMenu_ItemClicked
            k_menu.ShowBelow(tree, k_anchor)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.Tree_HeaderRightIconClicked", ex)
        End Try
    End Sub

    ' UI boundary (event of the popup): sets the filter and draws both sides again.
    Private Sub FilterMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            If String.Equals(e.Item.Key, KeyShowAll, StringComparison.Ordinal) Then
                _onlyInfluences = False
            ElseIf String.Equals(e.Item.Key, KeyOnlyInfluences, StringComparison.Ordinal) Then
                _onlyInfluences = True
            Else
                Throw New ArgumentException("Rând necunoscut în meniul arborelui: «" & e.Item.Key & "».")
            End If
            BuildTree()
            FillGrid()
            RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.FilterMenu_ItemClicked", ex)
        End Try
    End Sub

    Private Shared Function Escape(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    ' UI boundary (event handler): logs and swallows.
    Private Sub Tree_NodeMouseUp(pNode As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If pNode Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            _selectedVersion = If(TypeOf pNode.Tag Is Integer, CInt(pNode.Tag), CType(Nothing, Integer?))
            FillGrid()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    ' ── Grid ────────────────────────────────────────────────────────────────────

    ' The lines of the chosen version; on «Diferente» those of the versions the tree shows. The button of the «Total» header
    ' chooses all of them, or only those with a value that is not zero (the influences).
    Private Sub FillGrid()
        Dim k_versions As HashSet(Of Integer) = If(_selectedVersion.HasValue,
            New HashSet(Of Integer) From {_selectedVersion.Value},
            _versions.Where(AddressOf InTree).Select(Function(k_v) k_v.IdFinantare).ToHashSet())
        Dim k_all As List(Of FinantareDiferenta) = _rows.Where(Function(k_r) k_versions.Contains(k_r.IdFinantare)).ToList()
        Dim k_shown As List(Of FinantareDiferenta) = If(_gridOnlyInfluences,
            k_all.Where(Function(k_r) k_r.Nou1 <> 0D OrElse k_r.Nou2 <> 0D OrElse k_r.Nou3 <> 0D OrElse k_r.Nou4 <> 0D).ToList(),
            k_all)
        gridValori.BeginUpdate()
        Try
            gridValori.ClearRows()
            For Each k_r As FinantareDiferenta In k_shown
                Dim k_row As KBotDataRow = gridValori.AddRow()
                k_row.Tag = k_r
                k_row("data") = k_r.DataVersiune.Date
                k_row("ss") = k_r.Ss
                k_row("clsf") = k_r.Clsf
                k_row("trim1") = k_r.Nou1
                k_row("trim2") = k_r.Nou2
                k_row("trim3") = k_r.Nou3
                k_row("trim4") = k_r.Nou4
                k_row("total") = k_r.Nou1 + k_r.Nou2 + k_r.Nou3 + k_r.Nou4
            Next
            ' What can be written starts ticked.
            For k_i As Integer = 0 To k_shown.Count - 1
                gridValori.SetRowChecked(k_i, k_shown(k_i).Preluabil AndAlso Not _unticked.Contains(TickKey(k_shown(k_i))))
            Next
        Finally
            gridValori.EndUpdate()
        End Try
        gridValori.FooterCaption = If(k_shown.Count = k_all.Count, $"Rânduri: {k_shown.Count}",
                                      $"Rânduri: {k_shown.Count} din {k_all.Count}, cele cu influențe")
    End Sub

    ' The button of the «Total» header opens the choice of rows. UI boundary (event handler): logs and swallows.
    Private Sub GridValori_HeaderRightIconClicked(sender As Object, e As KBotColumnEventArgs) Handles gridValori.HeaderRightIconClicked
        Try
            ' A second press on the icon CLOSES the popup (see the tree header).
            If CustomPopup.ClosedJustNow OrElse Not String.Equals(e.ColumnKey, ColTotal, StringComparison.Ordinal) Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(KeyRowsInfluences, "Arată &DOAR influențele", My.Resources.Resources.cells) With {.Checked = _gridOnlyInfluences},
                New CustomPopupItem(KeyRowsAll, "Arată &TOATE rândurile", My.Resources.Resources.cells) With {.Checked = Not _gridOnlyInfluences}
            }
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, AddressOf GridMenu_ItemClicked
            k_menu.ShowBelow(gridValori, e.IconBounds)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.GridValori_HeaderRightIconClicked", ex)
        End Try
    End Sub

    ' UI boundary (event of the popup): sets the filter of the grid and fills it again.
    Private Sub GridMenu_ItemClicked(sender As Object, e As CustomPopupItemEventArgs)
        Try
            If String.Equals(e.Item.Key, KeyRowsAll, StringComparison.Ordinal) Then
                _gridOnlyInfluences = False
            ElseIf String.Equals(e.Item.Key, KeyRowsInfluences, StringComparison.Ordinal) Then
                _gridOnlyInfluences = True
            Else
                Throw New ArgumentException("Rând necunoscut în meniul grilei: «" & e.Item.Key & "».")
            End If
            FillGrid()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.GridMenu_ItemClicked", ex)
        End Try
    End Sub

    Private Shared Function TickKey(k_row As FinantareDiferenta) As String
        Return $"{k_row.IdFinantare.ToString(CultureInfo.InvariantCulture)}|{If(k_row.IdClsf, 0).ToString(CultureInfo.InvariantCulture)}"
    End Function

    ' The value of ORG and the value of K-BOT behind a cell of the quarters or of the total; False on any other column.
    Private Shared Function CellValues(k_row As FinantareDiferenta, k_column As String, ByRef k_org As Decimal, ByRef k_kbot As Decimal) As Boolean
        Select Case k_column
            Case "trim1" : k_org = k_row.Nou1 : k_kbot = k_row.Kbot1
            Case "trim2" : k_org = k_row.Nou2 : k_kbot = k_row.Kbot2
            Case "trim3" : k_org = k_row.Nou3 : k_kbot = k_row.Kbot3
            Case "trim4" : k_org = k_row.Nou4 : k_kbot = k_row.Kbot4
            Case "total"
                k_org = k_row.Nou1 + k_row.Nou2 + k_row.Nou3 + k_row.Nou4
                k_kbot = k_row.Kbot1 + k_row.Kbot2 + k_row.Kbot3 + k_row.Kbot4
            Case Else
                Return False
        End Select
        Return True
    End Function

    ' Red when K-BOT holds less than ORG, green when it holds more; Color.Empty when they match.
    Private Shared Function DifferenceColor(k_org As Decimal, k_kbot As Decimal) As Color
        If Math.Round(k_org - k_kbot, 2) = 0D Then Return Color.Empty
        Return If(k_kbot < k_org, ThemeManager.Current.Palette.ErrorColor, ThemeManager.Current.Palette.SuccessColor)
    End Function

    ' A row with nothing to write has no tick box; a value that differs from K-BOT is coloured. UI boundary (paint): logs and swallows.
    Private Sub GridValori_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridValori.CellFormatting
        Try
            Dim k_row As FinantareDiferenta = TryCast(e.Row.Tag, FinantareDiferenta)
            If String.Equals(e.ColumnKey, KBotDataView.CheckColumnKey, StringComparison.Ordinal) Then
                If k_row IsNot Nothing AndAlso k_row.Preluabil Then Return
                e.Enabled = False
                e.HideGlyph = True
                Return
            End If
            Dim k_org As Decimal, k_kbot As Decimal
            ' A revenue line has nothing in K-BOT to be set against.
            If k_row Is Nothing OrElse Not k_row.IdClsf.HasValue OrElse Not CellValues(k_row, e.ColumnKey, k_org, k_kbot) Then Return
            Dim k_color As Color = DifferenceColor(k_org, k_kbot)
            If Not k_color.IsEmpty Then e.ForeColor = k_color
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.GridValori_CellFormatting", ex)
        End Try
    End Sub

    ' The table tooltip of a value cell (the same kind as in the receptions tree): ORG, K-BOT, difference. UI boundary: logs, no tooltip.
    Private Function CellTable(k_column As String, k_dataRow As KBotDataRow) As String
        Try
            Dim k_row As FinantareDiferenta = TryCast(k_dataRow.Tag, FinantareDiferenta)
            Dim k_org As Decimal, k_kbot As Decimal
            ' Only a value that differs from K-BOT has a tooltip (a revenue line has nothing to differ from).
            If k_row Is Nothing OrElse Not k_row.IdClsf.HasValue OrElse Not CellValues(k_row, k_column, k_org, k_kbot) OrElse
               DifferenceColor(k_org, k_kbot).IsEmpty Then Return Nothing
            Dim k_title As String = If(k_column = "total", "Total", "Trim. " & k_column.Substring(4))
            Dim k_xml As New StringBuilder()
            k_xml.Append("<table><header><cell Align=""left"" Bold=""1"">").Append(k_title).
                Append("</cell><cell Align=""right"" Bold=""1"">Valoare</cell></header>")
            AppendRow(k_xml, "Valoare ORG", Money(k_org), Color.Empty)
            AppendRow(k_xml, "Valoare K-BOT", Money(k_kbot), Color.Empty)
            AppendRow(k_xml, "Diferență", Money(k_org - k_kbot), DifferenceColor(k_org, k_kbot))
            Return k_xml.Append("</table>").ToString()
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.CellTable", ex)
            Return Nothing
        End Try
    End Function

    Private Shared Function Money(k_value As Decimal) As String
        Return k_value.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    ' The texts are fixed labels and figures: nothing to escape.
    Private Shared Sub AppendRow(k_xml As StringBuilder, k_label As String, k_value As String, k_color As Color)
        k_xml.Append("<row><cell Align=""left"">").Append(k_label).Append("</cell><cell Align=""right""")
        If Not k_color.IsEmpty Then k_xml.Append($" ForeColor=""#{k_color.R:X2}{k_color.G:X2}{k_color.B:X2}""")
        k_xml.Append(">"c).Append(k_value).Append("</cell></row>")
    End Sub

    ' UI boundary (event handler): logs and swallows.
    Private Sub GridValori_RowChecked(sender As Object, e As KBotRowCheckedEventArgs) Handles gridValori.RowChecked
        Try
            Dim k_row As FinantareDiferenta = TryCast(gridValori.Rows(e.RowIndex).Tag, FinantareDiferenta)
            If k_row Is Nothing Then Return
            If e.Checked Then _unticked.Remove(TickKey(k_row)) Else _unticked.Add(TickKey(k_row))
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.GridValori_RowChecked", ex)
        End Try
    End Sub

    ' ── Ribbon ──────────────────────────────────────────────────────────────────

    Public Event RibbonStateChanged As EventHandler Implements IViewRibbon.RibbonStateChanged

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Caption
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return {KeyDescarca, KeyActualizeaza}
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If String.Equals(k_key, KeyDescarca, StringComparison.Ordinal) Then
            Return If(_busy, ViewButtonState.Dimmed, ViewButtonState.Enabled)
        End If
        If String.Equals(k_key, KeyActualizeaza, StringComparison.Ordinal) Then
            ' Only while something can be written into Clasificatii.
            If Not _rows.Any(Function(k_r) k_r.Preluabil) Then Return ViewButtonState.Hidden
            Return If(_busy, ViewButtonState.Dimmed, ViewButtonState.Enabled)
        End If
        Return ViewButtonState.Hidden
    End Function

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            If String.Equals(k_key, KeyDescarca, StringComparison.Ordinal) Then
                Descarca()
            ElseIf String.Equals(k_key, KeyActualizeaza, StringComparison.Ordinal) Then
                Actualizeaza()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.RunRibbonButton", ex)
        End Try
    End Sub

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        If IsDisposed Then Return
        UseWaitCursor = k_busy
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ' ── «Descarca buget» ────────────────────────────────────────────────────────

    ' UI boundary (ribbon button): the flow tells the operator what it must; the buttons stay dimmed while it works.
    Private Async Sub Descarca()
        Try
            If _busy OrElse _finantareApi Is Nothing Then Return
            SetBusy(True)
            _progressOn = True
            Try
                Dim k_report As New RobotWorkReport(AddressOf ShowRobotProgress, AddressOf EndRobotProgress, _robotReport?.Logger)
                Dim k_saved As Integer = Await FinantareClasificatiiFlow.RunAsync(
                    Me, _finantareApi, _gate, k_report, _skipUnitCheck).ConfigureAwait(True)
                If IsDisposed Then Return
                If k_saved > 0 Then _selectedVersion = Nothing
                Await ReloadAsync().ConfigureAwait(True)
                If IsDisposed Then Return
                _footer &= $" · versiuni noi: {k_saved.ToString(CultureInfo.CurrentCulture)}"
                tree.FooterCaption = _footer
            Finally
                EndRobotProgress()
                SetBusy(False)
            End Try
        Catch ex As ApiException
            GlobalErrorLog.Write("FinantareBugetForm.Descarca", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.Descarca", ex)
            Warn("Bugetul de pe finantare.org nu a putut fi adus: " & ex.Message)
        End Try
    End Sub

    ' Any thread (the robot talks from its own). The text goes to the footer of the tree and to the shell's bar. Event boundary: logs and swallows.
    Private Sub ShowRobotProgress(k_text As String, k_percent As Integer)
        Try
            _robotReport?.Show.Invoke(k_text, k_percent)
            If IsDisposed OrElse Not IsHandleCreated Then Return
            Dim k_line As String = If(k_percent >= 0, $"{k_text} ({k_percent}%)", k_text)
            If InvokeRequired Then
                BeginInvoke(Sub() ShowTreeProgress(k_line))
            Else
                ShowTreeProgress(k_line)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.ShowRobotProgress", ex)
        End Try
    End Sub

    Private Sub ShowTreeProgress(k_line As String)
        If _progressOn AndAlso Not IsDisposed Then tree.FooterCaption = k_line
    End Sub

    ' The work is over, with success or with an error: the footer gets its usual text back and the shell's bar is freed. Safe to call twice.
    Private Sub EndRobotProgress()
        Try
            _progressOn = False
            _robotReport?.Finish.Invoke()
            If Not IsDisposed Then tree.FooterCaption = _footer
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.EndRobotProgress", ex)
        End Try
    End Sub

    ' ── «Actualizeaza buget KBOT» ───────────────────────────────────────────────

    ' UI boundary (ribbon button): logs and swallows; what the operator must know is told in a message.
    Private Async Sub Actualizeaza()
        Try
            If _busy Then Return
            Dim k_ticked As New List(Of FinantareDiferenta)()
            For Each k_index As Integer In gridValori.GetCheckedRows()
                Dim k_row As FinantareDiferenta = TryCast(gridValori.Rows(k_index).Tag, FinantareDiferenta)
                If k_row IsNot Nothing AndAlso k_row.Preluabil Then k_ticked.Add(k_row)
            Next
            If k_ticked.Count = 0 Then
                Warn("Nu este bifat niciun rând de scris. Alegeți din arbore o versiune cu diferențe și bifați rândurile.")
                Return
            End If

            Dim k_initials As List(Of FinantareDiferenta) = k_ticked.Where(Function(k_r) k_r.Tip = FinantareDiferenta.TipInitial).ToList()
            Dim k_initialText As String = $"{k_initials.Count} din bugetul inițial"
            Dim k_later As String = String.Empty
            If k_initials.Count > 0 Then
                ' The site dates the budget on 1 January; only the operator knows from when the approved one applies.
                Dim k_lastDays As List(Of Date) = k_initials.Select(Function(k_r) LastBudgetDay(k_r.IdClsf.Value)).
                    Where(Function(k_d) k_d.HasValue).Select(Function(k_d) k_d.Value).ToList()
                Dim k_suggested As Date = If(k_lastDays.Count > 0, k_lastDays.Max(), k_initials.Max(Function(k_r) k_r.DataVersiune))
                Dim k_day As Date
                Using k_ask As New FinantareDataBugetForm(k_suggested, _an)
                    If k_ask.ShowDialog(Me) <> DialogResult.OK Then Return
                    k_day = k_ask.DataAleasa
                End Using
                For Each k_r As FinantareDiferenta In k_initials
                    k_r.DataScriere = k_day
                Next
                k_initialText &= $" (de la {k_day.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}; versiunea de buget cu această dată se înlocuiește, altfel se adaugă)"
                Dim k_behind As Integer = k_lastDays.Where(Function(k_d) k_d.Date > k_day).Count()
                If k_behind > 0 Then
                    k_later = vbLf & vbLf & $"Atenție: la {k_behind} rânduri din bugetul inițial K-BOT are o versiune cu dată mai târzie; " &
                              "acolo diferența va rămâne."
                End If
            End If
            Dim k_text As String = $"Se scriu în Clasificații rândurile bifate de pe ecran: {k_initialText} și " &
                                   $"{k_ticked.Count - k_initials.Count} din rectificări " &
                                   "(rectificarea cu același document se înlocuiește; dacă nu există, se adaugă). " &
                                   "Valorile vor apărea cu sursa «Din Finantare.Org»." & k_later & vbLf & vbLf & "Continuați?"
            If KBotMessage.Show(Me, k_text, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

            SetBusy(True)
            Try
                Await _gate.RunAsync(Function() _api.PreiaFinantareAsync(_an, k_ticked, CancellationToken.None)).ConfigureAwait(True)
                ' The budget views read the budgets again; this window compares again with what is now in K-BOT.
                DataChangeBus.Raise(DataKinds.Buget)
                If IsDisposed Then Return
                Await ReloadAsync().ConfigureAwait(True)
            Finally
                SetBusy(False)
            End Try
        Catch ex As ApiException
            GlobalErrorLog.Write("FinantareBugetForm.Actualizeaza", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.Actualizeaza", ex)
            Warn("Bugetul din K-BOT nu a putut fi actualizat: " & ex.Message)
        End Try
    End Sub

    ' The date of the last budget version K-BOT holds for the classification; Nothing when it holds none.
    Private Function LastBudgetDay(k_idClsf As Integer) As Date?
        Dim k_data As BugetClasificatie = Nothing
        If Not _budgets.TryGetValue(k_idClsf, k_data) Then Return Nothing
        Return k_data.Budgets.Where(Function(k_b) k_b.StartDate.HasValue).Select(Function(k_b) k_b.StartDate).Max()
    End Function

    Private Sub Warn(k_text As String)
        If Not IsDisposed Then KBotMessage.Show(Me, k_text, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' The robot and a write are not left running behind a closed window.
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If _busy AndAlso e.CloseReason = CloseReason.UserClosing Then
                e.Cancel = True
                Warn("Se lucrează încă. Fereastra se poate închide după ce se termină.")
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            GlobalErrorLog.Write("FinantareBugetForm.OnFormClosing", ex)
        End Try
    End Sub

End Class
