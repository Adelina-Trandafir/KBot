Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

' Slice DISP-06 -- writing an order: «Adauga» / «Modifica», «Renunta», «Salveaza», and the questions about the statement lines that follow a save.
Partial Public Class DispozitiiForm

    ' The chapter the grid was filled for: what a refused change of chapter goes back to.
    Private _filledChapter As String = String.Empty

    Private Sub SetEditable(k_editing As Boolean)
        txtNumar.ReadOnly = Not k_editing
        dtpData.Enabled = k_editing
        cboCap.Enabled = k_editing AndAlso cboCap.Items.Count > 1
        gridDisp.ReadOnlyGrid = Not k_editing
        treeDisp.Enabled = Not k_editing
    End Sub

    Private Sub StartEditing(k_mode As PageMode)
        _mode = k_mode
        _dirty = False
        SetEditable(True)
        _filledChapter = SelectedChapter()
        FillGrid()
        RaiseRibbon()
    End Sub

    Private Sub EndEditing()
        _mode = PageMode.View
        _dirty = False
        SetEditable(False)
        RaiseRibbon()
    End Sub

    Private Sub StartAdd()
        If _context Is Nothing Then Return
        If _listKind = ListKind.Found Then
            If _currentFound Is Nothing Then Return
        Else
            BlankOrder()
        End If
        StartEditing(PageMode.Add)
        ' By hand the number is typed first; with several chapters one is chosen, and the grid fills then.
        If txtNumar.Text.Length = 0 Then
            txtNumar.Focus()
        ElseIf SelectedChapter().Length = 0 Then
            cboCap.Focus()
        End If
    End Sub

    ' Slice DISP-07: an empty order written by hand (it is linked to the statement when the statement comes, by number, year, source, title and amount).
    Private Sub BlankOrder()
        ClearOrder()
        _filling = True
        Try
            txtCcb.Text = _context.Ccb
            If _context.Capitole.Count = 1 Then SelectChapter(_context.Capitole(0))
        Finally
            _filling = False
        End Try
    End Sub

    Private Sub StartModify()
        If _current Is Nothing OrElse _context Is Nothing Then Return
        StartEditing(PageMode.Edit)
    End Sub

    ' «Renunta»: the order on screen is shown again as it is.
    Private Async Function DiscardAsync() As Task
        gridDisp.CommitPendingEdit()
        If Not MayLeave() Then Return
        Dim k_existing As Dispozitie = _current
        Dim k_found As DispozitieNoua = _currentFound
        EndEditing()
        If k_found IsNot Nothing Then
            ShowFound(k_found)
        ElseIf k_existing IsNot Nothing Then
            Await ShowExistingAsync(k_existing.IdDisp).ConfigureAwait(True)
        ElseIf treeDisp.SelectedNode IsNot Nothing AndAlso treeDisp.SelectedNode.Tag IsNot Nothing Then
            ' An order given up while being added by hand: back to the one chosen in the tree.
            Await ShowNodeAsync(treeDisp.SelectedNode).ConfigureAwait(True)
        Else
            ClearOrder()
            gridDisp.ClearRows()
        End If
        RaiseRibbon()
    End Function

    ' UI boundary: a change of a field marks the order as touched.
    Private Sub Antet_Changed(sender As Object, e As EventArgs) Handles txtNumar.TextChanged, dtpData.ValueChanged
        Try
            If Not _filling AndAlso _mode <> PageMode.View Then _dirty = True
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.Antet_Changed", ex)
        End Try
    End Sub

    ' UI boundary: another chapter has other classifications; amounts already typed are not dropped without asking.
    Private Sub CboCap_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCap.SelectedIndexChanged
        Try
            If _filling OrElse _mode = PageMode.View Then Return
            Dim k_cap As String = SelectedChapter()
            If String.Equals(k_cap, _filledChapter, StringComparison.Ordinal) Then Return
            gridDisp.CommitPendingEdit()
            If _dirty AndAlso GridLines().Any(Function(k_l) k_l.Valoare.GetValueOrDefault() <> 0D) AndAlso
               KBotMessage.Show(Me, "Schimbarea capitolului golește sumele scrise. Continuați?", Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                _filling = True
                Try
                    SelectChapter(_filledChapter)
                Finally
                    _filling = False
                End Try
                Return
            End If
            _filledChapter = k_cap
            _dirty = True
            FillGrid()
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.CboCap_SelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub Warn(k_text As String)
        KBotMessage.Show(Me, k_text, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' The order as the window holds it, or Nothing after telling the operator what is missing.
    Private Function BuildOrder() As Dispozitie
        If txtNumar.Text.Trim().Length = 0 Then
            Warn("Completați numărul dispoziției.")
            Return Nothing
        End If
        If SelectedChapter().Length = 0 Then
            Warn("Alegeți capitolul.")
            Return Nothing
        End If
        Dim k_lines As List(Of GridLine) = GridLines().Where(Function(k_l) k_l.Valoare.GetValueOrDefault() <> 0D).ToList()
        If k_lines.Count = 0 Then
            Warn("Scrieți cel puțin o sumă pe o clasificație.")
            Return Nothing
        End If
        ' An order taken from the statements must have, on each title, the amount of the statement (plan section 5).
        If _mode = PageMode.Add AndAlso _currentFound IsNot Nothing Then
            For Each k_title In _currentFound.Titluri
                Dim k_expected As Decimal? = ExpectedAmount(k_title.Titlu)
                Dim k_total As Decimal = TitleTotal(k_title.Titlu)
                If k_expected.HasValue AndAlso k_expected.Value <> k_total Then
                    Warn($"Titlul {k_title.Titlu}: în extras {k_expected.Value.ToString("N2", CultureInfo.CurrentCulture)}, pe clasificații {k_total.ToString("N2", CultureInfo.CurrentCulture)}.")
                    Return Nothing
                End If
            Next
        End If

        Dim k_order As New Dispozitie() With {
            .IdDisp = If(_mode = PageMode.Edit AndAlso _current IsNot Nothing, _current.IdDisp, 0), .IdSubunitate = _idSubunitate.Value,
            .Numar = txtNumar.Text.Trim(), .Data = dtpData.Value.Date, .Cap = SelectedChapter()}
        For Each k_group In k_lines.GroupBy(Function(k_l) k_l.Titlu, StringComparer.Ordinal)
            Dim k_stored As DispozitieTitlu = Nothing
            If _mode = PageMode.Edit AndAlso _current IsNot Nothing Then
                k_stored = _current.Titluri.FirstOrDefault(Function(k_t) String.Equals(k_t.Titlu, k_group.Key, StringComparison.Ordinal))
            End If
            k_order.Titluri.Add(New DispozitieTitlu() With {
                .IdTitlu = If(k_stored Is Nothing, 0, k_stored.IdTitlu), .Titlu = k_group.Key,
                .Explicatie = If(k_stored Is Nothing, String.Empty, k_stored.Explicatie),
                .Linii = k_group.Select(Function(k_l) New DispozitieLinie() With {
                    .IdLinie = k_l.IdLinie, .IdClsf = k_l.IdClsf, .Valoare = k_l.Valoare.Value, .Explicatie = k_l.Explicatie}).ToList()})
        Next
        Return k_order
    End Function

    Private Async Function SaveAsync() As Task
        If Not gridDisp.CommitPendingEdit() Then Return
        Dim k_order As Dispozitie = BuildOrder()
        If k_order Is Nothing Then Return
        Dim k_saved As DispozitieSalvata = Nothing
        If Not Await GuardAsync(
            Async Function() As Task
                k_saved = Await _gate.RunAsync(Function() _api.SaveDispozitieAsync(k_order, CancellationToken.None)).ConfigureAwait(True)
            End Function, "Dispoziția nu a fost salvată.").ConfigureAwait(True) Then Return
        If IsDisposed Then Return
        EndEditing()
        Await AskAboutLinesAsync(k_saved).ConfigureAwait(True)
        If IsDisposed Then Return
        Await ReloadAsync(k_saved.IdDisp).ConfigureAwait(True)
    End Function

    ' The lines of the statement that are of the saved order but were not linked: another date is asked about, the rest is told.
    Private Async Function AskAboutLinesAsync(k_saved As DispozitieSalvata) As Task
        For Each k_line As DispozitieLinieExtras In k_saved.Legare.DeConfirmat.Where(Function(k_l) k_l.IdDisp = k_saved.IdDisp).ToList()
            Dim k_amount As String = If(k_line.Suma.HasValue, k_line.Suma.Value.ToString("N2", CultureInfo.CurrentCulture), "?")
            If KBotMessage.Show(Me, k_line.Mesaj & vbLf & vbLf & $"Legați linia {k_line.NrDoc} (titlul {k_line.Titlu}, {k_amount}) de dispoziție?",
                                Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Continue For
            Await GuardAsync(
                Function() _gate.RunAsync(Function() _api.LeagaDispozitieExtrasAsync(k_line.IdTitlu, k_line.IdFxe, CancellationToken.None)),
                "Linia de extras nu a fost legată.").ConfigureAwait(True)
            If IsDisposed Then Return
        Next
        Dim k_others As List(Of String) = k_saved.Legare.Nepotrivite.Where(Function(k_l) k_l.IdDisp = k_saved.IdDisp).Select(Function(k_l) k_l.Mesaj).ToList()
        If k_others.Count > 0 Then Warn("Dispoziția este salvată, dar aceste linii de extras nu au fost legate:" & vbLf & vbLf & String.Join(vbLf, k_others))
    End Function

End Class
