Option Strict On
Imports System.Globalization

''' <summary>
''' The «Unități proiect» page (slice ME22-01). On top the units of the database chosen in the tree, with the «Proiect» tick
''' (<c>Unitati.Proiect</c>, slice AV24-01); below, what the check and the update say. «Verifică» and «Actualizează» work on the chosen
''' database or on all of them. The work is done on the server by <c>routes/admin_cli/unitati_proiect.py</c>.
''' </summary>
Public Class ProjectUnitsView
    Implements IAdminView

    Private Const Caption As String = "Unități proiect"
    Private Const ListName As String = "unitati_proiect_lista"
    Private Const TickName As String = "unitati_proiect_bifa"
    Private Const CheckName As String = "unitati_proiect"
    Private Const RepairName As String = "unitati_proiect_repara"
    Private Const SummaryTitle As String = "Unitati proiect - sumar"
    Private Const RepairableColumn As String = "reparabile"

    ' One unit as it was read: what the grid is compared with at «Salvează bifele».
    Private NotInheritable Class UnitRow
        Public IdUnitate As String = String.Empty
        Public Detalii As String = String.Empty
        Public Proiect As Boolean
    End Class

    Private _context As AdminContext
    Private _running As Boolean
    Private _loadedDb As String = String.Empty
    Private _checkedTarget As String = String.Empty

    Public Sub New()
        InitializeComponent()
        SetButtons()
    End Sub

    Public Sub Attach(k_context As AdminContext) Implements IAdminView.Attach
        _context = k_context
    End Sub

    Public Async Function ActivatedAsync() As Task Implements IAdminView.ActivatedAsync
        Await ShowTargetAsync()
    End Function

    Public Async Sub SelectionChanged() Implements IAdminView.SelectionChanged
        Try
            Await ShowTargetAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("ProjectUnitsView.SelectionChanged", ex)
        End Try
    End Sub

    ' A result and a grid belong to the database they were read from.
    Private Async Function ShowTargetAsync() As Task
        _checkedTarget = String.Empty
        txtOutput.Text = String.Empty
        grid.ClearRows()
        _loadedDb = String.Empty
        SetButtons()
        If _context.IsAll Then
            _context.Say("Pentru lista unităților alegeți o bază; «Verifică» și «Actualizează» merg și pe toate.")
            Return
        End If
        Await LoadUnitsAsync(_context.SelectedDb)
    End Function

    Private Async Function LoadUnitsAsync(k_db As String) As Task
        Await UiRun.Guard("ProjectUnitsView.LoadUnitsAsync", _context,
            Async Function()
                _context.Say("Se citesc unitățile din " & k_db & "...")
                Dim k_result As CommandResult = Await _context.Client.CallAsync(Of CommandResult)("command", "--name", ListName, "--db", k_db, "--param", String.Empty)
                If _context.IsAll OrElse _context.SelectedDb <> k_db Then Return
                ' A database that cannot answer (the column is missing) comes back as one «eroare» block.
                Dim k_block As CommandBlock = k_result.Blocks.FirstOrDefault(Function(k_b) k_b.Columns.Contains("idunitate"))
                If k_block Is Nothing Then
                    txtOutput.Text = CommandsView.RenderResult(k_result)
                    Return
                End If
                grid.BeginUpdate()
                Try
                    grid.ClearRows()
                    For Each k_cells As List(Of String) In k_block.Rows
                        Dim k_unit As New UnitRow With {.IdUnitate = Cell(k_block, k_cells, "idunitate"), .Detalii = Cell(k_block, k_cells, "detalii"),
                                                        .Proiect = Cell(k_block, k_cells, "proiect") = "1"}
                        Dim k_row As KBotDataRow = grid.AddRow()
                        k_row.Tag = k_unit
                        k_row("proiect") = k_unit.Proiect
                        k_row("idunitate") = k_unit.IdUnitate
                        k_row("detalii") = k_unit.Detalii
                        k_row("ss") = Cell(k_block, k_cells, "ss")
                        k_row("an") = Cell(k_block, k_cells, "an")
                        k_row("codprogram") = Cell(k_block, k_cells, "codprogram")
                        k_row("ascuns") = If(Cell(k_block, k_cells, "ascuns") = "1", "da", String.Empty)
                        k_row("clasificatii") = Cell(k_block, k_cells, "clasificatii")
                    Next
                Finally
                    grid.EndUpdate()
                End Try
                _loadedDb = k_db
                _context.Say(k_block.Rows.Count.ToString(CultureInfo.InvariantCulture) & " unități în " & k_db & ".")
            End Function)
        SetButtons()
    End Function

    Private Shared Function Cell(k_block As CommandBlock, k_cells As List(Of String), k_column As String) As String
        Dim k_index As Integer = k_block.Columns.IndexOf(k_column)
        Return If(k_index >= 0 AndAlso k_index < k_cells.Count, k_cells(k_index), String.Empty)
    End Function

    Private Async Sub BtnLoad_Click(k_sender As Object, e As EventArgs) Handles btnLoad.Click
        Try
            If _running Then Return
            Dim k_db As String = _context.RequireSingleDb("Lista unităților")
            If k_db = String.Empty Then Return
            Await LoadUnitsAsync(k_db)
        Catch ex As Exception
            GlobalErrorLog.Write("ProjectUnitsView.BtnLoad_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnSave_Click(k_sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If _running Then Return
            Dim k_db As String = _context.RequireSingleDb("Salvarea bifelor")
            If k_db = String.Empty OrElse _loadedDb <> k_db Then Return
            Dim k_changes As New List(Of Tuple(Of UnitRow, Boolean))()
            For k_i As Integer = 0 To grid.Rows.Count - 1
                Dim k_unit As UnitRow = TryCast(grid.Rows(k_i).Tag, UnitRow)
                If k_unit Is Nothing Then Continue For
                Dim k_ticked As Boolean = Convert.ToBoolean(grid("proiect", k_i), CultureInfo.InvariantCulture)
                If k_ticked <> k_unit.Proiect Then k_changes.Add(Tuple.Create(k_unit, k_ticked))
            Next
            If k_changes.Count = 0 Then
                KBotMessage.Show("Nu ați schimbat nicio bifă.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim k_list As String = String.Join(vbLf, k_changes.Select(Function(k_c) k_c.Item1.IdUnitate & " " & k_c.Item1.Detalii & ": " &
                                                                                   If(k_c.Item2, "devine PROIECT", "nu mai e proiect")))
            If Not UiRun.Confirm("În baza " & k_db & ":" & vbLf & k_list & vbLf & vbLf &
                                 "Clasificațiile unei unități proiect nu mai apar și nu mai sunt folosite în K-BOT." & vbLf & "Continuați?", Caption) Then Return
            Await RunGuardedAsync("ProjectUnitsView.BtnSave_Click",
                Async Function()
                    For Each k_change As Tuple(Of UnitRow, Boolean) In k_changes
                        Dim k_param As String = k_change.Item1.IdUnitate & ";" & If(k_change.Item2, "1", "0")
                        Dim k_result As CommandResult = Await _context.Client.CallAsync(Of CommandResult)("command", "--name", TickName, "--db", k_db, "--param", k_param)
                        txtOutput.Text &= CommandsView.RenderResult(k_result)
                    Next
                End Function)
            _checkedTarget = String.Empty
            Await LoadUnitsAsync(k_db)
        Catch ex As Exception
            GlobalErrorLog.Write("ProjectUnitsView.BtnSave_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnCheck_Click(k_sender As Object, e As EventArgs) Handles btnCheck.Click
        Try
            If _running Then Return
            Dim k_target As String = _context.DbArgument
            _checkedTarget = String.Empty
            Await RunGuardedAsync("ProjectUnitsView.BtnCheck_Click",
                Async Function()
                    _context.Say("Se verifică unitățile proiect (" & k_target & ")...")
                    Dim k_result As CommandResult = Await _context.Client.CallAsync(Of CommandResult)("command", "--name", CheckName, "--db", k_target, "--param", String.Empty)
                    If _context.DbArgument <> k_target Then Return
                    txtOutput.Text = If(k_result.Blocks.Count = 0, "Nicio unitate bifată ca proiect: nu e nimic de actualizat.", CommandsView.RenderResult(k_result))
                    If CommandsView.HasRepairableRows(k_result, SummaryTitle, RepairableColumn) Then _checkedTarget = k_target
                    _context.Say("Gata.")
                End Function)
        Catch ex As Exception
            GlobalErrorLog.Write("ProjectUnitsView.BtnCheck_Click", ex)
        End Try
    End Sub

    Private Async Sub BtnRepair_Click(k_sender As Object, e As EventArgs) Handles btnRepair.Click
        Try
            If _running Then Return
            Dim k_target As String = _context.DbArgument
            If _checkedTarget <> k_target Then Return
            Dim k_where As String = If(_context.IsAll, "TOATE bazele", "baza " & _context.SelectedDb)
            If Not UiRun.Confirm("În " & k_where & ", tot ce arată spre o clasificație a unei unități proiect trece pe aceeași clasificație a unității " &
                                 "care nu e proiect (dacă lipsește acolo, se adaugă). Bugetele și rectificările proiectului rămân unde sunt." & vbLf &
                                 "Se scrie în baza de date, câte o tranzacție pe bază, și rămâne în Jurnal. Continuați?", Caption) Then Return
            _checkedTarget = String.Empty
            Await RunGuardedAsync("ProjectUnitsView.BtnRepair_Click",
                Async Function()
                    _context.Say("Se actualizează clasificațiile (" & k_where & ")...")
                    Dim k_result As CommandResult = Await _context.Client.CallAsync(Of CommandResult)("command", "--name", RepairName, "--db", k_target, "--param", String.Empty)
                    txtOutput.Text = If(k_result.Blocks.Count = 0, "Nu a fost nimic de actualizat.", CommandsView.RenderResult(k_result))
                    _context.Say("Gata. «Verifică» arată ce a mai rămas.")
                End Function)
            If Not _context.IsAll AndAlso _context.SelectedDb = k_target Then
                Dim k_report As String = txtOutput.Text
                Await LoadUnitsAsync(k_target)          ' the classification counts of the units have changed
                txtOutput.Text = k_report
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ProjectUnitsView.BtnRepair_Click", ex)
        End Try
    End Sub

    Private Async Function RunGuardedAsync(k_source As String, k_work As Func(Of Task)) As Task
        _running = True
        SetButtons()
        Try
            Await UiRun.Guard(k_source, _context, k_work)
        Finally
            _running = False
            SetButtons()
        End Try
    End Function

    Private Sub SetButtons()
        Dim k_single As Boolean = _context IsNot Nothing AndAlso Not _context.IsAll
        btnLoad.Enabled = Not _running AndAlso k_single
        btnSave.Enabled = Not _running AndAlso k_single AndAlso _loadedDb <> String.Empty
        btnCheck.Enabled = Not _running
        btnRepair.Enabled = Not _running AndAlso _checkedTarget <> String.Empty
    End Sub

End Class
