Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' «Stat burse» (slice BRS0-02): the months of the school year of the data year (September of that year to August of the next) with their classes on the left; the beneficiaries, the absences and
''' the statement of the chosen month on the right. Used from the main window (the subunit of the title bar) and from the narrowed
''' window of the secretary (the subunit is picked in the window itself).
''' </summary>
Partial Friend Class BurseStatForm

    Private Const EleviKey As String = "elevi"
    Private Const AbsenteKey As String = "absente"
    Private Const StatKey As String = "stat"

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _session As SessionContext
    Private ReadOnly _mainWindow As Boolean
    Private ReadOnly _picker As PopupSubunitPicker
    Private _sid As Integer
    Private ReadOnly _year As Integer       ' the school year starts in September of the data year
    Private _mustPick As Boolean

    Private _context As StatBurseContext
    Private _subunits As List(Of StatBurseSubunitate)   ' the names, for the window of the secretary and the documents
    Private _pupils As New List(Of StatBurseElev)()
    Private _month As StatBurseLuna          ' the chosen month; Nothing = none added
    Private _classId As Integer?             ' the class chosen in the tree; Nothing = all of them
    Private _statement As StatBurseStat
    Private _absences As New Dictionary(Of Integer, StatBurseAbsenta)()
    Private ReadOnly _changedAbsences As New HashSet(Of Integer)()
    Private _busy As Boolean
    Private _filling As Boolean

    ''' <param name="k_mainBar">The application's caption bar; Nothing = opened from the secretary's window.</param>
    Public Sub New(k_api As ApiClient, k_gate As ReauthGate, k_session As SessionContext, k_sid As Integer?, Optional k_mainBar As KBotCaptionBar = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        ArgumentNullException.ThrowIfNull(k_gate)
        ArgumentNullException.ThrowIfNull(k_session)
        InitializeComponent()
        _api = k_api
        _gate = k_gate
        _session = k_session
        _mainWindow = k_mainBar IsNot Nothing
        _sid = k_sid.GetValueOrDefault()
        If _mainWindow AndAlso Not k_sid.HasValue Then
            _picker = New PopupSubunitPicker(Me, capBar, k_mainBar, k_session, TitluStat,
                                             "Alegeți o subunitate în bara de titlu: statul de burse se lucrează pe o subunitate.")
            _mustPick = _picker.Prepare()
            AddHandler _picker.Picked, AddressOf Picker_Picked
        End If
        lblSubunitate.Visible = Not _mainWindow
        ' The main window has these three in its ribbon; the window of the secretary has no ribbon.
        btnAdauga.Visible = Not _mainWindow
        btnImport.Visible = Not _mainWindow
        btnNomenclatoare.Visible = Not _mainWindow
        cmbSubunitate.Visible = Not _mainWindow

        _year = k_session.An

        ' Classes go by level: as text, IX would stand before V.
        gridElevi.Column("clasa").SortKeySelector = Function(k_row) ClassOrder(TryCast(k_row.Tag, StatBurseElev))

        AddHandler cmbSubunitate.SelectedIndexChanged, AddressOf CmbSubunitate_SelectedIndexChanged
        AddHandler tree.NodeMouseUp, AddressOf Tree_NodeMouseUp
        AddHandler tree.FooterRightIconClicked, AddressOf Tree_FooterRightIconClicked
        AddHandler navPagini.SelectionChanged, AddressOf Nav_SelectionChanged
        ShowPage()
    End Sub

    ' UI boundary (async Sub).
    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            If _mustPick Then
                _picker.WarnAndDrop()
                Return
            End If
            If Not _mainWindow Then
                Await LoadSubunitsAsync()
                If _sid = 0 Then Return
            End If
            Await ReloadAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.OnShown")
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If e.CloseReason = CloseReason.UserClosing AndAlso (_busy OrElse Not DiscardAbsences()) Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    ' ── Subunit ─────────────────────────────────────────────────

    ' The secretary's window has no title bar selector: the subunits are read and offered here.
    Private Async Function LoadSubunitsAsync() As Task
        Dim k_list = Await _gate.RunAsync(Function() _api.GetStatBurseSubunitatiAsync(CancellationToken.None))
        If IsDisposed Then Return
        _subunits = k_list
        _filling = True
        Try
            BurseAlegere.Fill(cmbSubunitate, k_list.Select(Function(k_s) New BurseAlegere(k_s.IdSubunitate.ToString(RoBurse), k_s.Denumire)))
            If k_list.Count > 0 Then
                cmbSubunitate.SelectedIndex = 0
                _sid = k_list(0).IdSubunitate
            Else
                AvertizeazaBurse(Me, "Unitatea nu are nicio subunitate activă.")
            End If
        Finally
            _filling = False
        End Try
    End Function

    ' UI boundary.
    Private Async Sub CmbSubunitate_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            If _filling OrElse BurseAlegere.Selected(cmbSubunitate) = "" Then Return
            If Not DiscardAbsences() Then Return
            _sid = Integer.Parse(BurseAlegere.Selected(cmbSubunitate), RoBurse)
            _month = Nothing
            _classId = Nothing
            Await ReloadAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.CmbSubunitate_SelectedIndexChanged")
        End Try
    End Sub

    ' UI boundary (event of the picker).
    Private Async Sub Picker_Picked(sender As Object, e As PopupSubunitPickedEventArgs)
        Try
            _sid = e.IdSubunitate
            _mustPick = False
            Await ReloadAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.Picker_Picked")
        End Try
    End Sub

    ' ── Loading ─────────────────────────────────────────────────────────────────

    ' Everything is read again; the chosen month and class stay when they still exist.
    Private Async Function ReloadAsync() As Task
        If _busy OrElse _sid = 0 Then Return
        StartWork()
        Try
            If _subunits Is Nothing Then _subunits = Await _gate.RunAsync(Function() _api.GetStatBurseSubunitatiAsync(CancellationToken.None))
            Dim k_context = Await _gate.RunAsync(Function() _api.GetStatBurseContextAsync(_sid, _year, CancellationToken.None))
            Dim k_pupils = Await _gate.RunAsync(Function() _api.GetStatBurseEleviAsync(_sid, _year, CancellationToken.None))
            If IsDisposed Then Return
            _context = k_context
            _pupils = k_pupils.OrderBy(Function(k_p) k_p.Nume, AlfabeticBurse).ToList()
            Dim k_keep = _month
            _month = Nothing
            If k_keep IsNot Nothing Then _month = _context.Luni.FirstOrDefault(Function(k_l) k_l.An = k_keep.An AndAlso k_l.Luna = k_keep.Luna)
            If _month Is Nothing Then _month = _context.Luni.FirstOrDefault()
            If _classId.HasValue AndAlso Not _context.Clase.Any(Function(k_c) Nullable.Equals(k_c.IdClasa, _classId)) Then _classId = Nothing
            Await LoadMonthAsync()
        Finally
            FinishWork()
        End Try
    End Function

    ' The absences and the statement of the chosen month.
    Private Async Function LoadMonthAsync() As Task
        Dim k_absences As New List(Of StatBurseAbsenta)()
        Dim k_statement As StatBurseStat = Nothing
        If _month IsNot Nothing Then
            Dim k_month = _month
            k_absences = Await _gate.RunAsync(Function() _api.GetStatBurseAbsenteAsync(_sid, k_month.An, k_month.Luna, CancellationToken.None))
            k_statement = Await _gate.RunAsync(Function() _api.GetStatBurseStatAsync(_sid, k_month.IdStat, CancellationToken.None))
        End If
        If IsDisposed Then Return
        _absences = k_absences.ToDictionary(Function(k_a) k_a.IdElev)
        _changedAbsences.Clear()
        _statement = k_statement
        BuildTree()
        FillGrids()
    End Function

    ' ── The tree ────────────────────────────────────────────────────────────────

    Private Sub BuildTree()
        tree.Clear()
        If _context Is Nothing Then Return
        Dim k_selected As AdvancedTreeControl.TreeItem = Nothing
        For Each k_month In _context.Luni
            Dim k_key = k_month.IdStat.ToString(RoBurse)
            Dim k_node = tree.AddItem(k_key, $"{LunaEticheta(k_month.An, k_month.Luna)} · {StareEticheta(k_month.Stare)}", Nothing,
                                      My.Resources.Resources.folder_open, My.Resources.Resources.folder_open)
            k_node.Tag = (k_month.IdStat, New Integer?())
            Dim k_chosen = _month IsNot Nothing AndAlso k_month.IdStat = _month.IdStat
            k_node.Expanded = k_chosen
            If k_chosen AndAlso Not _classId.HasValue Then k_selected = k_node
            For Each k_class In _context.Clase
                Dim k_child = tree.AddItem(k_key & "/" & k_class.IdClasa.GetValueOrDefault().ToString(RoBurse), ClasaEticheta(k_class), k_node)
                k_child.Tag = (k_month.IdStat, k_class.IdClasa)
                If k_chosen AndAlso _classId.HasValue AndAlso Nullable.Equals(_classId, k_class.IdClasa) Then k_selected = k_child
            Next
        Next
        If k_selected IsNot Nothing Then tree.SelectAndReveal(k_selected)
    End Sub

    ' UI boundary.
    Private Async Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs)
        Try
            If _busy OrElse k_node Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            Dim k_target = DirectCast(k_node.Tag, ValueTuple(Of Integer, Integer?))
            Dim k_month = _context.Luni.FirstOrDefault(Function(k_l) k_l.IdStat = k_target.Item1)
            If k_month Is Nothing Then Return
            Dim k_sameMonth = _month IsNot Nothing AndAlso _month.IdStat = k_month.IdStat
            If Not k_sameMonth AndAlso Not DiscardAbsences() Then
                BuildTree()
                Return
            End If
            _classId = k_target.Item2
            _month = k_month
            If k_sameMonth Then
                FillGrids()
                Return
            End If
            StartWork()
            Try
                Await LoadMonthAsync()
            Finally
                FinishWork()
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.Tree_NodeMouseUp")
        End Try
    End Sub

    ' ── State of the window ─────────────────────────────────────────────────────

    ' UI boundary.
    Private Sub Nav_SelectionChanged(k_key As String)
        Try
            ShowPage()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.Nav_SelectionChanged", ex)
        End Try
    End Sub

    Private Sub ShowPage()
        Dim k_page = navPagini.SelectedKey
        gridElevi.Visible = k_page = EleviKey
        gridAbsente.Visible = k_page = AbsenteKey
        gridStat.Visible = k_page = StatKey
        EnableActions()
    End Sub

    Private Sub EnableActions()
        Dim k_page = navPagini.SelectedKey
        Dim k_ready = Not _busy AndAlso _context IsNot Nothing
        Dim k_validated = _statement IsNot Nothing AndAlso _statement.Stare = "V"

        btnSalveaza.Visible = k_page = AbsenteKey
        btnCalculeaza.Visible = k_page = StatKey
        btnValideaza.Visible = k_page = StatKey
        btnRevizie.Visible = k_page = StatKey
        btnExcel.Visible = k_page = StatKey
        ' The takeover into the accounting is the accountant's work: the secretary's window does not offer it.
        btnPreluare.Visible = k_page = StatKey AndAlso _mainWindow
        ' In the main window the list of beneficiaries has no button of its own: the row is not shown.
        tlyBare.Visible = Not _mainWindow OrElse k_page <> EleviKey

        btnAdauga.Enabled = k_ready
        btnImport.Enabled = k_ready
        btnSalveaza.Enabled = k_ready AndAlso _changedAbsences.Count > 0
        btnCalculeaza.Enabled = k_ready AndAlso _statement IsNot Nothing AndAlso Not k_validated
        btnValideaza.Enabled = k_ready AndAlso _statement IsNot Nothing AndAlso _statement.Stare = "C"
        btnRevizie.Enabled = k_ready AndAlso k_validated AndAlso _statement.Ultima
        btnExcel.Enabled = k_ready AndAlso _statement IsNot Nothing AndAlso _statement.Randuri.Count > 0
        btnPreluare.Enabled = k_ready AndAlso _context.Luni.Any(Function(k_l) k_l.Stare = "V")

        tree.Enabled = Not _busy
        cmbSubunitate.Enabled = Not _busy
        btnNomenclatoare.Enabled = k_ready
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
        gridElevi.Enabled = Not _busy
        gridAbsente.Enabled = Not _busy
        gridStat.Enabled = Not _busy
    End Sub

    Private Sub StartWork()
        _busy = True
        UseWaitCursor = True
        EnableActions()
    End Sub

    Private Sub FinishWork()
        If IsDisposed Then Return
        _busy = False
        UseWaitCursor = False
        EnableActions()
    End Sub

    Private Function DiscardAbsences() As Boolean
        If _changedAbsences.Count = 0 Then Return True
        If Not Intreaba(Me, "Renunțați la absențele nesalvate?") Then Return False
        _changedAbsences.Clear()
        Return True
    End Function

    ' ── The buttons ─────────────────────────────────────────────────────────────

    ' UI boundary. «Reincarca», at the foot of the tree.
    Private Async Sub Tree_FooterRightIconClicked(e As MouseEventArgs)
        Try
            If _busy OrElse Not DiscardAbsences() Then Return
            Await ReloadAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.Tree_FooterRightIconClicked")
        End Try
    End Sub

    ' «Adauga stat»: a month of the school year that has no statement yet.
    Private Async Function AdaugaStatAsync() As Task
        If _context Is Nothing OrElse _busy OrElse Not DiscardAbsences() Then Return
        Dim k_free = Enumerable.Range(0, 12).Select(Function(k_i) New Date(_year, 9, 1).AddMonths(k_i)).
            Where(Function(k_m) Not _context.Luni.Any(Function(k_l) k_l.An = k_m.Year AndAlso k_l.Luna = k_m.Month)).
            Select(Function(k_m) New BurseAlegere(k_m.ToString("yyyy-MM", RoBurse), LunaEticheta(k_m.Year, k_m.Month))).ToList()
        If k_free.Count = 0 Then
            AvertizeazaBurse(Me, "Toate lunile anului școlar sunt deja adăugate.")
            Return
        End If
        Dim k_key As String
        Using k_box As New BurseAlegeForm("Adaugă stat", "Luna", k_free)
            If k_box.ShowDialog(Me) <> DialogResult.OK Then Return
            k_key = k_box.Value
        End Using
        Dim k_an = Integer.Parse(k_key.Substring(0, 4), RoBurse)
        Dim k_luna = Integer.Parse(k_key.Substring(5, 2), RoBurse)
        StartWork()
        Try
            Await _gate.RunAsync(Function() _api.AddStatBurseLunaAsync(_sid, _year, k_an, k_luna, CancellationToken.None))
        Finally
            FinishWork()
        End Try
        _month = New StatBurseLuna With {.An = k_an, .Luna = k_luna}
        Await ReloadAsync()
    End Function

    Private Async Function OpenPupilAsync(k_pupil As StatBurseElev) As Task
        If _busy OrElse _context Is Nothing Then Return
        Using k_box As New BurseElevForm(_api, _gate, _sid, _year, _context, k_pupil)
            If k_box.ShowDialog(Me) <> DialogResult.OK Then Return
        End Using
        Await ReloadAsync()
    End Function

    Private Async Function ImportaListaAsync() As Task
        If _busy OrElse _context Is Nothing OrElse Not DiscardAbsences() Then Return
        Using k_box As New BurseListaImportForm(_api, _gate, _sid, _year)
            If k_box.ShowDialog(Me) <> DialogResult.OK Then Return
        End Using
        Await ReloadAsync()
    End Function

    ' UI boundary.
    Private Async Sub BtnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        Try
            Await ImportaListaAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnImport_Click")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _busy OrElse _month Is Nothing OrElse Not gridAbsente.CommitPendingEdit() OrElse _changedAbsences.Count = 0 Then Return
            Dim k_rows = _changedAbsences.Select(Function(k_id) _absences(k_id)).ToList()
            Dim k_month = _month
            StartWork()
            Try
                Await _gate.RunAsync(Function() _api.SaveStatBurseAbsenteAsync(_sid, k_month.An, k_month.Luna, k_rows, CancellationToken.None))
                _changedAbsences.Clear()
            Finally
                FinishWork()
            End Try
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnSalveaza_Click")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnCalculeaza_Click(sender As Object, e As EventArgs) Handles btnCalculeaza.Click
        Try
            Await RunStatementAsync(Function(k_id) _api.CalculeazaStatBurseAsync(_sid, k_id, CancellationToken.None))
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnCalculeaza_Click")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnValideaza_Click(sender As Object, e As EventArgs) Handles btnValideaza.Click
        Try
            If _statement Is Nothing Then Return
            Dim k_total = _statement.Randuri.Sum(Function(k_r) k_r.Suma.GetValueOrDefault())
            If Not Intreaba(Me, $"Validați statul pe {LunaEticheta(_statement.An, _statement.Luna)}?{vbLf}{vbLf}" &
                                $"{_statement.Randuri.Count} poziții, total {k_total.ToString("N2", RoBurse)} lei.") Then Return
            Await RunStatementAsync(Function(k_id) _api.ValideazaStatBurseAsync(_sid, k_id, CancellationToken.None))
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnValideaza_Click")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub BtnRevizie_Click(sender As Object, e As EventArgs) Handles btnRevizie.Click
        Try
            If _statement Is Nothing Then Return
            Dim k_reason As String
            Using k_box As New BurseAlegeForm("Revizie nouă", "Motivul", Nothing)
                If k_box.ShowDialog(Me) <> DialogResult.OK Then Return
                k_reason = k_box.Value
            End Using
            Await RunStatementAsync(Function(k_id) _api.RevizieStatBurseAsync(_sid, k_id, k_reason, CancellationToken.None))
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnRevizie_Click")
        End Try
    End Sub

    ' Calculate, validate or a new revision: the month is read again afterwards, whatever the answer was.
    Private Async Function RunStatementAsync(k_action As Func(Of Integer, Task(Of StatBurseStat))) As Task
        If _busy OrElse _month Is Nothing OrElse Not DiscardAbsences() Then Return
        Dim k_id = _month.IdStat
        StartWork()
        Try
            Await _gate.RunAsync(Function() k_action(k_id))
        Finally
            FinishWork()
        End Try
        Await ReloadAsync()
    End Function

    ' UI boundary.
    Private Async Sub BtnPreluare_Click(sender As Object, e As EventArgs) Handles btnPreluare.Click
        Try
            If _busy OrElse _context Is Nothing OrElse Not DiscardAbsences() Then Return
            Using k_box As New BursePreluareForm(_api, _gate, _sid, _context.Luni.Where(Function(k_l) k_l.Stare = "V").ToList())
                k_box.ShowDialog(Me)
            End Using
            Await ReloadAsync()
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnPreluare_Click")
        End Try
    End Sub

    ' «Nomenclatoare»: the national values with their history, the vacations and the classes.
    ' k_edition = the edition to show, Nothing = the one of the chosen month.
    Private Async Function OpenNomenclatoareAsync(k_edition As Integer?) As Task
        If _busy OrElse _context Is Nothing OrElse Not DiscardAbsences() Then Return
        ' With no month chosen: today, or the first month of the school year when today is outside it.
        Dim k_when = If(AnScolarAl(Date.Today) = _year, Date.Today, New Date(_year, 9, 1))
        If _month IsNot Nothing Then k_when = New Date(_month.An, _month.Luna, 1)
        Dim k_changed As Boolean
        Using k_box As New BurseValoriForm(_api, _gate, _sid, _year, k_when, k_edition, _context)
            Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaStatBurse))
            k_changed = k_box.Changed
        End Using
        If k_changed Then Await ReloadAsync()
    End Function

    ' UI boundary.
    Private Async Sub BtnNomenclatoare_Click(sender As Object, e As EventArgs) Handles btnNomenclatoare.Click
        Try
            Await OpenNomenclatoareAsync(Nothing)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnNomenclatoare_Click")
        End Try
    End Sub

    ' UI boundary. The button at the end of a position: the edition of the values it was calculated with.
    Private Async Sub GridStat_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridStat.ButtonClick
        Try
            Dim k_position = TryCast(gridStat.Rows(e.RowIndex).Tag, StatBursePozitie)
            If k_position Is Nothing Then Return
            If Not k_position.IdEditie.HasValue Then
                AvertizeazaBurse(Me, "Poziția nu are o ediție a valorilor: " & k_position.Motiv)
                Return
            End If
            Await OpenNomenclatoareAsync(k_position.IdEditie)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.GridStat_ButtonClick")
        End Try
    End Sub

    ' UI boundary.
    Private Sub BtnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Try
            If _statement Is Nothing Then Return
            Using k_dialog As New SaveFileDialog With {
                    .Filter = "Excel (*.xlsx)|*.xlsx",
                    .FileName = $"Stat_burse_{_statement.An}-{_statement.Luna:00}_rev{_statement.Revizie}.xlsx"}
                If k_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim k_subunit = If(_subunits?.FirstOrDefault(Function(k_s) k_s.IdSubunitate = _sid)?.Denumire, "")
                File.WriteAllBytes(k_dialog.FileName, BurseStatExcel.Build(_statement, _session.NumeUnitate, k_subunit))
            End Using
        Catch ex As IOException
            GlobalErrorLog.Write("BurseStatForm.BtnExcel_Click", ex)
            AvertizeazaBurse(Me, "Fișierul nu a putut fi scris: " & ex.Message)
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.BtnExcel_Click")
        End Try
    End Sub
End Class
