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
''' Slice AV20-08 / AV20-12 -- the «Burse» page of «Operatii contabile» (plan <c>PLAN_AV_BURSE.md</c> §8). On the left the tree (all the scholarships > month > bank, with a table in the tooltip of
''' every node and, on a bank, a hover button with «Partener asociat»); on the right the beneficiaries of what is chosen in the tree. «Importa Excel» of the ribbon opens the import window
''' (<see cref="BurseImportForm"/>). Slice AV20-09: the page SAVES the operations of the ticked beneficiaries of a bank (partial <c>Salvare</c>); slice AV20-10: «Elimina debifatii» takes the
''' unticked, already operated ones out of their operations (partial <c>Elimina</c>). No status bar: a warning or an error goes through the messages, the rest to the log.
''' </summary>
Public Class BursePage
    Implements IThemedControl, ISablonRibbonPage

    Private Const Titlu As String = "Burse"
    Private Const KeyRoot As String = "R"

    Private _api As IBurseApi
    Private _gate As ReauthGate
    Private _session As SessionContext
    Private _idSubunitate As Integer
    Private _bound As Boolean
    Private _loaded As Boolean
    Private _busy As Boolean
    Private _filling As Boolean
    Private _luni As New List(Of BurseLuna)()
    ' What the tree has chosen: the whole year (both Nothing), a month (_selLuna) or a bank of a month (_selLuna and _selBanca).
    Private _selLuna As BurseLuna
    Private _selBanca As BurseBanca
    Private _selKey As String = String.Empty
    ' The key of the node whose beneficiaries the grid shows now.
    Private _shownKey As String = String.Empty
    Private ReadOnly _nodeItem As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
    Private ReadOnly _nodeLuna As New Dictionary(Of String, BurseLuna)(StringComparer.Ordinal)
    Private ReadOnly _nodeBanca As New Dictionary(Of String, KeyValuePair(Of BurseLuna, BurseBanca))(StringComparer.Ordinal)
    Private _forme As IReadOnlyDictionary(Of String, String) = New Dictionary(Of String, String)()
    ' Bumped by every read of the beneficiaries: an answer that comes back after a newer click is dropped.
    Private _stamp As Integer

    Public Sub New()
        InitializeComponent()
        InitializeSave()
    End Sub

    ''' <summary>Hands the page what it needs and reads the tree. UI boundary: a failure is shown through the messages.</summary>
    ''' <param name="k_idSubunitate">The subunit in force; Nothing = none (the page stays locked and says so).</param>
    Public Async Sub Bind(k_api As IBurseApi, k_gate As ReauthGate, k_session As SessionContext, k_idSubunitate As Integer?)
        Try
            ArgumentNullException.ThrowIfNull(k_api)
            ArgumentNullException.ThrowIfNull(k_gate)
            ArgumentNullException.ThrowIfNull(k_session)
            _api = k_api
            _gate = k_gate
            _session = k_session
            ResetAll()
            If Not k_idSubunitate.HasValue Then
                Warn("Sursa/Sectorul ales nu are nicio subunitate: bursele aparțin unei subunități. Creați-o în «Plan de conturi».")
                Return
            End If
            _idSubunitate = k_idSubunitate.Value
            _bound = True
            Await LoadAsync(Nothing, Nothing).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Bind", ex)
        End Try
    End Sub

    ' Bind is also called when the sector+source of the window changes: what the page held for the previous one goes away first.
    Private Sub ResetAll()
        _bound = False
        _loaded = False
        _luni = New List(Of BurseLuna)()
        _selLuna = Nothing
        _selBanca = Nothing
        _selKey = String.Empty
        _shownKey = String.Empty
        _nodeItem.Clear()
        _nodeLuna.Clear()
        _nodeBanca.Clear()
        _stamp += 1
        _filling = True
        Try
            tree.Clear()
            gridBeneficiari.ClearRows()
        Finally
            _filling = False
        End Try
        tree.Enabled = False
        gridBeneficiari.Enabled = False
        ResetSave()
    End Sub

    ' ── Messages: a warning or an error is told, the rest goes to the log ───────

    Private Sub Warn(k_text As String)
        If IsDisposed OrElse String.IsNullOrWhiteSpace(k_text) Then Return
        KBotMessage.Show(Me, k_text, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Shared Sub LogInfo(k_text As String)
        OperatorLog.Write("BursePage", Titlu, k_text)
    End Sub

    ''' <summary>Reads the tree again and opens the month (and the bank) asked for; else the last month with its first bank. Used by the page, after a save and after an import.</summary>
    Public Async Function LoadAsync(k_openMonth As Integer?, k_openBank As Integer?) As Task(Of Boolean)
        Try
            If Not _bound OrElse _api Is Nothing Then Return False
            SetBusy(True)
            If _forme.Count = 0 Then _forme = Await _gate.RunAsync(Function() _api.GetBurseFormeAsync(CancellationToken.None)).ConfigureAwait(True)
            Dim k_months As IReadOnlyList(Of BurseLuna) = Await _gate.RunAsync(
                Function() _api.GetBurseArboreAsync(_idSubunitate, _session.An, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return False
            ' newest month first (AV20-12)
            _luni = k_months.OrderByDescending(Function(k_l) k_l.Luna).ThenByDescending(Function(k_l) k_l.IdLuna).ToList()
            _loaded = True
            Await LoadSaveContextAsync().ConfigureAwait(True)
            If IsDisposed Then Return False
            Dim k_pick As String = BuildTree(k_openMonth, k_openBank)
            SetBusy(False)
            Await SelectKeyAsync(k_pick, True).ConfigureAwait(True)
            LogInfo(If(_luni.Count = 0, "Nu există burse în anul " & _session.An.ToString(CultureInfo.InvariantCulture) & ".",
                       $"{_luni.Count.ToString(CultureInfo.InvariantCulture)} luni cu burse în anul {_session.An.ToString(CultureInfo.InvariantCulture)}."))
            Return True
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadAsync", ex)
            Warn(ex.Message)
            Return False
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadAsync", ex)
            Warn("Datele nu au putut fi citite. Detalii în jurnalul de erori.")
            Return False
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── The tree ────────────────────────────────────────────────────────────────

    Private Shared Function MonthText(k_l As BurseLuna) As String
        Return k_l.Luna.ToString("00", CultureInfo.InvariantCulture) & "/" & k_l.An.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function Money(k_value As Decimal) As String
        Return k_value.ToString("N2", New CultureInfo("ro-RO"))
    End Function

    Private Shared Function XmlEscape(k_text As String) As String
        If String.IsNullOrEmpty(k_text) Then Return String.Empty
        Return k_text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("""", "&quot;")
    End Function

    ' The tooltip table of a node: a title row and one row per fact (label left, value right).
    Private Shared Function TipTable(k_title As String, k_rows As IEnumerable(Of KeyValuePair(Of String, String))) As String
        Dim k_sb As New StringBuilder()
        k_sb.Append("<table><header><cell Align=""left"" Bold=""1"">").Append(XmlEscape(k_title)).Append("</cell><cell Align=""right"" Bold=""1"">Valoare</cell></header>")
        For Each k_row As KeyValuePair(Of String, String) In k_rows
            k_sb.Append("<row><cell Align=""left"">").Append(XmlEscape(k_row.Key)).Append("</cell><cell Align=""right"">").Append(XmlEscape(k_row.Value)).Append("</cell></row>")
        Next
        Return k_sb.Append("</table>").ToString()
    End Function

    Private Shared Function Num(k_value As Integer) As String
        Return k_value.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function Fact(k_label As String, k_value As String) As KeyValuePair(Of String, String)
        Return New KeyValuePair(Of String, String)(k_label, k_value)
    End Function

    ' Builds the tree from _luni; returns the key of the node to open. The nodes of a month are open only when that month is the one opened.
    Private Function BuildTree(k_openMonth As Integer?, k_openBank As Integer?) As String
        _filling = True
        Try
            tree.Clear()
            _nodeItem.Clear()
            _nodeLuna.Clear()
            _nodeBanca.Clear()
            Dim k_folder As Image = My.Resources.Resources.folder_open
            Dim k_bankIcon As Image = My.Resources.Resources.cells
            Dim k_open As BurseLuna = If(k_openMonth.HasValue, _luni.FirstOrDefault(Function(k_l) k_l.IdLuna = k_openMonth.Value), Nothing)
            If k_open Is Nothing AndAlso _luni.Count > 0 Then k_open = _luni(0)   ' the newest month, the first one
            Dim k_root As AdvancedTreeControl.TreeItem = tree.AddItem(KeyRoot, "Toate bursele", Nothing, k_folder, k_folder, Nothing, Nothing, True)
            _nodeItem(KeyRoot) = k_root
            k_root.Tooltip = TipTable($"Toate bursele {_session.An.ToString(CultureInfo.InvariantCulture)}", {
                Fact("Luni", Num(_luni.Count)),
                Fact("Burse", Num(_luni.Sum(Function(k_l) k_l.Copii))),
                Fact("Operate", Num(_luni.Sum(Function(k_l) k_l.Operati))),
                Fact("Total", Money(_luni.Sum(Function(k_l) k_l.Total)))})
            Dim k_pick As String = KeyRoot
            For Each k_month As BurseLuna In _luni
                Dim k_monthKey As String = "L|" & Num(k_month.IdLuna)
                Dim k_isOpen As Boolean = k_open IsNot Nothing AndAlso k_month.IdLuna = k_open.IdLuna
                Dim k_monthNode As AdvancedTreeControl.TreeItem = tree.AddItem(k_monthKey, MonthText(k_month), k_root, k_folder, k_folder, Nothing, Nothing, k_isOpen)
                _nodeItem(k_monthKey) = k_monthNode
                k_monthNode.Tooltip = TipTable(MonthText(k_month), {
                    Fact("Bănci", Num(k_month.Banci.Count)),
                    Fact("Burse", Num(k_month.Copii)),
                    Fact("Operate", Num(k_month.Operati)),
                    Fact("De operat", Num(k_month.Copii - k_month.Operati)),
                    Fact("Total", Money(k_month.Total))})
                _nodeLuna(k_monthKey) = k_month
                If k_isOpen Then k_pick = k_monthKey
                For Each k_bank As BurseBanca In k_month.Banci
                    Dim k_bankKey As String = "B|" & Num(k_month.IdLuna) & "|" & Num(k_bank.IdBanca)
                    Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(k_bankKey, k_bank.Banca, k_monthNode, k_bankIcon, k_bankIcon)
                    _nodeItem(k_bankKey) = k_node
                    k_node.RightIcon = My.Resources.Resources.menu
                    k_node.ShowRightIconOnHover = True
                    k_node.Tooltip = TipTable(k_bank.Banca, {
                        Fact("Luna", MonthText(k_month)),
                        Fact("Partener asociat", If(k_bank.Partener.Length > 0, k_bank.Partener, "—")),
                        Fact("Burse", Num(k_bank.Copii)),
                        Fact("Operate", Num(k_bank.Operati)),
                        Fact("De operat", Num(k_bank.Neoperati)),
                        Fact("Suma de operat", Money(k_bank.TotalNeoperat)),
                        Fact("Total", Money(k_bank.Total))})
                    _nodeBanca(k_bankKey) = New KeyValuePair(Of BurseLuna, BurseBanca)(k_month, k_bank)
                    If k_isOpen AndAlso k_openBank.HasValue AndAlso k_bank.IdBanca = k_openBank.Value Then k_pick = k_bankKey
                Next
                ' No bank asked for: the first bank of the opened month (the one that is worked on).
                If k_isOpen AndAlso Not k_openBank.HasValue AndAlso k_month.Banci.Count > 0 Then k_pick = "B|" & Num(k_month.IdLuna) & "|" & Num(k_month.Banci(0).IdBanca)
            Next
            Return k_pick
        Finally
            _filling = False
            tree.Invalidate()
        End Try
    End Function

    ' UI boundary (event handlers): a click or a key on a node chooses what the grid shows.
    Private Async Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.NodeMouseUp
        Try
            If k_node Is Nothing OrElse _filling OrElse _busy OrElse Not _loaded Then Return
            Await SelectKeyAsync(k_node.Key, False).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Tree_NodeMouseUp", ex)
        End Try
    End Sub

    Private Async Sub Tree_KeyUp(sender As Object, e As KeyEventArgs) Handles tree.KeyUp
        Try
            If _filling OrElse _busy OrElse Not _loaded OrElse tree.SelectedNode Is Nothing Then Return
            Await SelectKeyAsync(tree.SelectedNode.Key, False).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Tree_KeyUp", ex)
        End Try
    End Sub

    ' Chooses the node with this key; the same one again changes nothing unless `k_force` (a re-read after a save or a change of partner).
    Private Async Function SelectKeyAsync(k_key As String, k_force As Boolean) As Task
        If Not k_force AndAlso String.Equals(k_key, _shownKey, StringComparison.Ordinal) Then Return
        _selKey = k_key
        _selLuna = Nothing
        _selBanca = Nothing
        Dim k_month As BurseLuna = Nothing
        Dim k_pair As KeyValuePair(Of BurseLuna, BurseBanca) = Nothing
        If _nodeBanca.TryGetValue(k_key, k_pair) Then
            _selLuna = k_pair.Key
            _selBanca = k_pair.Value
        ElseIf _nodeLuna.TryGetValue(k_key, k_month) Then
            _selLuna = k_month
        End If
        Dim k_node As AdvancedTreeControl.TreeItem = Nothing
        If _nodeItem.TryGetValue(k_key, k_node) AndAlso Not ReferenceEquals(tree.SelectedNode, k_node) Then
            _filling = True
            Try
                tree.SelectAndReveal(k_node)
            Finally
                _filling = False
            End Try
        End If
        Await LoadBeneficiariesAsync().ConfigureAwait(True)
    End Function

    ' ── The beneficiaries of what is chosen ─────────────────────────────────────

    Private Function FooterText() As String
        If _selLuna Is Nothing Then Return "Total burse " & _session.An.ToString(CultureInfo.InvariantCulture)
        Return If(_selBanca Is Nothing, "Total burse " & MonthText(_selLuna), "Total burse " & MonthText(_selLuna) & " / " & _selBanca.Banca)
    End Function

    Private Async Function LoadBeneficiariesAsync() As Task
        Dim k_mine As Integer = Interlocked.Increment(_stamp)
        Try
            SetBusy(True)
            Dim k_luna As Integer? = If(_selLuna Is Nothing, CType(Nothing, Integer?), _selLuna.IdLuna)
            Dim k_banca As Integer? = If(_selBanca Is Nothing, CType(Nothing, Integer?), _selBanca.IdBanca)
            Dim k_result As BurseBeneficiari = Await _gate.RunAsync(
                Function() _api.GetBurseBeneficiariAsync(_idSubunitate, _session.An, k_luna, k_banca, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed OrElse k_mine <> _stamp Then Return
            _filling = True
            Try
                gridBeneficiari.ClearRows()
                ' the ticks and the operations exist only on a bank; the bank column only while no bank is chosen; the month column only on the whole year
                gridBeneficiari.CheckBoxes = If(_selBanca Is Nothing, KBotCheckBoxMode.None, KBotCheckBoxMode.RowsOnly)
                gridBeneficiari.Columns.First(Function(k_c) String.Equals(k_c.Key, "banca", StringComparison.Ordinal)).Visible = If(_selBanca Is Nothing, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
                gridBeneficiari.Columns.First(Function(k_c) String.Equals(k_c.Key, "luna", StringComparison.Ordinal)).Visible = If(_selLuna Is Nothing, KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
                For Each k_r As BurseBeneficiar In k_result.Randuri
                    Dim k_row As KBotDataRow = gridBeneficiari.AddRow()
                    k_row("luna") = k_r.Luna.ToString("00", CultureInfo.InvariantCulture) & "/" & k_r.An.ToString(CultureInfo.InvariantCulture)
                    k_row("banca") = k_r.Banca
                    k_row("titular") = k_r.Titular
                    k_row("copil") = k_r.Copil
                    k_row("cnp") = k_r.Cnp
                    k_row("iban") = k_r.Iban
                    k_row("explicatie") = k_r.Explicatie
                    k_row("suma") = k_r.Suma
                    k_row("nrop") = If(k_r.NrOp.HasValue, k_r.NrOp.Value.ToString(CultureInfo.InvariantCulture), String.Empty)
                    k_row.Tag = k_r
                    If _selBanca IsNot Nothing Then gridBeneficiari.SetRowChecked(gridBeneficiari.Rows.Count - 1, True)
                Next
                gridBeneficiari.FooterCaption = FooterText()
            Finally
                _filling = False
            End Try
            gridBeneficiari.Invalidate()
            _shownKey = _selKey
            Await OnBeneficiariesLoadedAsync(k_result).ConfigureAwait(True)
        Catch ex As ApiException
            GlobalErrorLog.Write("BursePage.LoadBeneficiariesAsync", ex)
            Warn(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.LoadBeneficiariesAsync", ex)
            Warn("Beneficiarii nu au putut fi citiți. Detalii în jurnalul de erori.")
        Finally
            If Not IsDisposed Then SetBusy(False)
        End Try
    End Function

    ' ── The partner of a bank ───────────────────────────────────────────────────

    ' The hover button of a bank in the tree: a menu whose first choice is «Partener asociat».
    Private Sub Tree_RightIconClicked(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles tree.RightIconClicked
        Try
            If k_node Is Nothing OrElse _busy OrElse Not _loaded OrElse CustomPopup.ClosedJustNow Then Return
            Dim k_pair As KeyValuePair(Of BurseLuna, BurseBanca) = Nothing
            If Not _nodeBanca.TryGetValue(k_node.Key, k_pair) Then Return
            Dim k_rows As New List(Of CustomPopupItem) From {New CustomPopupItem("partener", "&Partener asociat", My.Resources.Resources.binvoice)}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) BankMenu_ItemClicked(k_pair.Key, k_pair.Value, k_args.Item.Key)
            k_menu.ShowAtCursor(tree)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Tree_RightIconClicked", ex)
        End Try
    End Sub

    ' UI boundary (event of the menu).
    Private Async Sub BankMenu_ItemClicked(k_month As BurseLuna, k_bank As BurseBanca, k_key As String)
        Try
            If _busy OrElse Not _loaded OrElse _saveCtx Is Nothing OrElse Not String.Equals(k_key, "partener", StringComparison.Ordinal) Then Return
            Dim k_done As Boolean
            Using k_box As New BurseBancaPartenerForm()
                k_box.Prepare(_api, _gate, _idSubunitate, YearOfWork(), k_bank, _saveCtx.Parteneri)
                k_done = k_box.ShowDialog(FindForm()) = DialogResult.OK
            End Using
            If Not k_done OrElse IsDisposed Then Return
            Await LoadAsync(k_month.IdLuna, k_bank.IdBanca).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.BankMenu_ItemClicked", ex)
        End Try
    End Sub

    ' ── The import ──────────────────────────────────────────────────────────────

    ' UI boundary: started without await (ribbon). The window imports; the page reads again and opens the month that was imported.
    Private Async Sub ImportFromRibbon()
        Try
            If Not _loaded OrElse _busy Then Return
            Dim k_month As Integer?
            Using k_box As New BurseImportForm()
                k_box.Prepare(_api, _gate, _session, _idSubunitate)
                If k_box.ShowDialog(FindForm()) <> DialogResult.OK OrElse k_box.Rezultat Is Nothing Then Return
                k_month = k_box.Rezultat.IdLuna
            End Using
            If IsDisposed Then Return
            Await LoadAsync(k_month, Nothing).ConfigureAwait(True)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ImportFromRibbon", ex)
        End Try
    End Sub

    ' ── State ───────────────────────────────────────────────────────────────────

    Private Sub SetBusy(k_busy As Boolean)
        _busy = k_busy
        tree.Enabled = _loaded AndAlso Not k_busy
        gridBeneficiari.Enabled = _loaded AndAlso Not k_busy
        RefreshSaveState()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If k_scheme Is Nothing Then Return
            BackColor = k_scheme.PanelBack()
            For Each k_c As Control In New Control() {splitPagina, splitBeneficiari, splitSectiuni, splitEvidenta, splitPlata,
                                                       tlyFiltre, tlyClsf, tlyOptiuni}
                k_c.BackColor = k_scheme.PanelBack()
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ApplyTheme", ex)
        End Try
    End Sub

End Class
