Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Security
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice SC01-12: the attendance grid is typed in directly -- the two person lists (name, CNP), the day counts with their
' maximum (the working days of the month, shown in a tooltip) and the spare row at the bottom.
Partial Friend Class NavetaCadreForm

    ''' <summary>One row of the two person lists: what the list shows, and who it stands for.</summary>
    Private NotInheritable Class PersonChoice
        Public ReadOnly Person As NavetaPersoana
        Private ReadOnly _caption As String

        Public Sub New(k_person As NavetaPersoana, k_caption As String)
            Person = k_person
            _caption = k_caption
        End Sub

        Public Overrides Function ToString() As String
            Return _caption
        End Function
    End Class

    Private Const NameKey As String = "nume"
    Private Const CnpKey As String = "cnp"
    Private Const ProgramKey As String = "program"
    Private Shared ReadOnly DayColumns As String() = {ProgramKey, "prezente", "concediu", "suspendate"}

    Private _people As List(Of NavetaPersoana)   ' Persoane of the unit; Nothing = not read yet
    Private _chosen As NavetaPersoana            ' from CellValidating to CellValueChanged of a person cell

    ' ── Filling ─────────────────────────────────────────────────────────────────

    Private Sub FillPresenceGrid()
        gridPrezenta.BeginUpdate()
        Try
            gridPrezenta.ClearRows()
            gridPrezenta.ReadOnlyGrid = _data Is Nothing OrElse _data.Inchisa
            gridPrezenta.CellTooltipTableProvider = AddressOf PresenceTooltip
            If _data Is Nothing Then Return
            For Each k_person In _data.Prezenta.OrderBy(Function(k_item) k_item.Nume, Alfabetic)
                Dim k_row = gridPrezenta.AddRow()
                k_row.Tag = k_person
                k_row(NameKey) = k_person.Nume
                k_row(CnpKey) = k_person.Cnp
                ShowDays(k_row, k_person)
            Next
            If Not _data.Inchisa Then AddPresenceDraft()
        Finally
            gridPrezenta.EndUpdate()
        End Try
    End Sub

    ' The spare row: no person yet, every value column at zero.
    Private Sub AddPresenceDraft()
        Dim k_row = gridPrezenta.AddRow()
        k_row.IsDraft = True
        k_row(NameKey) = ""
        k_row(CnpKey) = ""
        ShowDays(k_row, New NavetaPrezenta())
    End Sub

    Private Shared Sub ShowDays(k_row As KBotDataRow, k_presence As NavetaPrezenta)
        k_row(ProgramKey) = k_presence.ZileProgram
        k_row("prezente") = k_presence.ZilePrezente
        k_row("concediu") = k_presence.ZileConcediu
        k_row("suspendate") = k_presence.ZileSuspendate
        k_row("absente") = k_presence.ZileProgram - k_presence.ZilePrezente - k_presence.ZileConcediu - k_presence.ZileSuspendate
    End Sub

    ' ── The persons of the unit ─────────────────────────────────────────────────

    ' Read once per subunit (and again on «Reincarca»). A failure leaves the list empty-handed; the cells say so when used.
    Private Async Function LoadPeopleAsync() As Task
        Try
            Dim k_found = Await _gate.RunAsync(Function() _api.GetNavetaNomenclatorPersoaneAsync(_sid, CancellationToken.None))
            If IsDisposed Then Return
            _people = k_found.Cast(Of NavetaPersoana)().ToList()
        Catch ex As Exception
            _people = Nothing
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaCadreForm.LoadPeopleAsync")
        End Try
    End Function

    Private Sub PersonAdded(k_person As NavetaPersoana)
        If k_person IsNot Nothing Then _people?.Add(k_person)
    End Sub

    ' UI boundary. The lists offer the persons that have no attendance row in this month yet.
    Private Sub GridPrezenta_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) Handles gridPrezenta.ComboItemsRequested
        Try
            If _data Is Nothing OrElse _people Is Nothing Then
                e.Items = New List(Of Object)
                Return
            End If
            Dim k_used As New HashSet(Of Integer)(_data.Prezenta.Select(Function(k_item) k_item.IdOm))
            Dim k_free = _people.Where(Function(k_item) Not k_used.Contains(k_item.IdOm))
            Dim k_choices As IEnumerable(Of PersonChoice)
            If e.ColumnKey = CnpKey Then
                k_choices = k_free.OrderBy(Function(k_item) k_item.Cnp, StringComparer.Ordinal).
                    Select(Function(k_item) New PersonChoice(k_item, $"{k_item.Cnp} · {k_item.Nume}"))
            Else
                k_choices = k_free.OrderBy(Function(k_item) k_item.Nume, Alfabetic).
                    Select(Function(k_item) New PersonChoice(k_item, PersoanaCaption(k_item)))
            End If
            e.Items = k_choices.Cast(Of Object)().ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.GridPrezenta_ComboItemsRequested", ex)
        End Try
    End Sub

    ' UI boundary. The person of an existing row stays: its pontaj and settlements belong to that person.
    Private Sub GridPrezenta_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridPrezenta.CellFormatting
        Try
            If (e.ColumnKey = NameKey OrElse e.ColumnKey = CnpKey) AndAlso e.Row.Tag IsNot Nothing Then e.ReadOnlyCell = True
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.GridPrezenta_CellFormatting", ex)
        End Try
    End Sub

    ' ── Typing ──────────────────────────────────────────────────────────────────

    ' No box is ever opened inside CellValidating (the editor would lose the focus and commit again): a refused value
    ' goes back to what the cell held and the warning is posted after the commit.
    Private Sub Refuse(e As KBotCellValidatingEventArgs, k_text As String)
        e.ProposedValue = gridPrezenta.Rows(e.RowIndex)(e.ColumnKey)
        BeginInvoke(Sub()
                        Try
                            Avertizeaza(Me, k_text)
                        Catch ex As Exception
                            GlobalErrorLog.Write("NavetaCadreForm.Refuse", ex)
                        End Try
                    End Sub)
    End Sub

    ' UI boundary.
    Private Sub GridPrezenta_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridPrezenta.CellValidating
        Try
            If _data Is Nothing Then Return
            If e.ColumnKey = NameKey OrElse e.ColumnKey = CnpKey Then
                ValidatePerson(e)
            ElseIf DayColumns.Contains(e.ColumnKey) Then
                ValidateDays(e)
            End If
        Catch ex As Exception
            e.Cancel = True
            GlobalErrorLog.Write("NavetaCadreForm.GridPrezenta_CellValidating", ex)
        End Try
    End Sub

    ' A row of the list, or a text: a known name / CNP means that person, any other text is a new person.
    Private Sub ValidatePerson(e As KBotCellValidatingEventArgs)
        _chosen = Nothing
        Dim k_choice = TryCast(e.ProposedValue, PersonChoice)
        Dim k_person = k_choice?.Person
        Dim k_typed = If(k_choice Is Nothing, Convert.ToString(e.ProposedValue, CultureInfo.CurrentCulture).Trim(), "")
        If k_person Is Nothing AndAlso k_typed.Length > 0 Then
            If _people Is Nothing Then
                Refuse(e, "Lista persoanelor nu a putut fi citită. Apăsați «Reîncarcă».")
                Return
            End If
            Dim k_matches = _people.Where(Function(k_item) If(e.ColumnKey = NameKey, Alfabetic.Equals(k_item.Nume, k_typed),
                                                            String.Equals(k_item.Cnp, k_typed, StringComparison.Ordinal))).ToList()
            If k_matches.Count > 1 Then
                Refuse(e, $"Sunt mai multe persoane cu numele «{k_typed}». Alegeți persoana din listă.")
                Return
            End If
            k_person = k_matches.FirstOrDefault()
        End If
        If k_person Is Nothing Then
            e.ProposedValue = k_typed
            Return
        End If
        If _data.Prezenta.Any(Function(k_item) k_item.IdOm = k_person.IdOm) Then
            Refuse(e, $"{k_person.Nume} are deja pontaj în această lună.")
            Return
        End If
        _chosen = k_person
        e.ProposedValue = If(e.ColumnKey = NameKey, k_person.Nume, k_person.Cnp)
    End Sub

    Private Sub ValidateDays(e As KBotCellValidatingEventArgs)
        Dim k_presence = TryCast(gridPrezenta.Rows(e.RowIndex).Tag, NavetaPrezenta)
        If k_presence Is Nothing Then
            Refuse(e, "Alegeți întâi cadrul didactic.")
            Return
        End If
        If _data.Deconturi.Any(Function(k_expense) k_expense.IdOm = k_presence.IdOm AndAlso k_expense.Blocat) Then
            Refuse(e, $"{k_presence.Nume}: pontajul nu mai poate fi modificat, există operații contabile sau ordin de plată.")
            Return
        End If
        Dim k_text = Convert.ToString(e.ProposedValue, CultureInfo.CurrentCulture).Trim()
        Dim k_value As Integer = 0
        If k_text.Length > 0 AndAlso Not Integer.TryParse(k_text, NumberStyles.None, Ro, k_value) Then
            Refuse(e, $"{k_presence.Nume}: scrieți un număr întreg de zile.")
            Return
        End If

        Dim k_program = k_presence.ZileProgram
        Dim k_others = k_presence.ZilePrezente + k_presence.ZileConcediu + k_presence.ZileSuspendate
        If e.ColumnKey = ProgramKey Then
            Dim k_calendar = _data.Calendar
            If k_calendar Is Nothing OrElse Not k_calendar.Descarcat Then
                Refuse(e, MissingHolidaysText())
                Return
            End If
            If k_value > k_calendar.Maxim Then
                Refuse(e, $"{k_presence.Nume}: zilele din program pot fi cel mult {k_calendar.Maxim} în această lună.")
                Return
            End If
            If k_value < k_others Then
                Refuse(e, $"{k_presence.Nume}: prezența, concediul și suspendarea fac deja {k_others} zile.")
                Return
            End If
        Else
            Dim k_old = Convert.ToInt32(gridPrezenta.Rows(e.RowIndex)(e.ColumnKey), CultureInfo.InvariantCulture)
            If k_others - k_old + k_value > k_program Then
                Refuse(e, $"{k_presence.Nume}: prezența, concediul și suspendarea nu pot depăși zilele din program ({k_program}).")
                Return
            End If
        End If
        e.ProposedValue = k_value
    End Sub

    Private Function MissingHolidaysText() As String
        Return $"Zilele libere din {_year} nu sunt descărcate. Apăsați «Descarcă zile libere» în Nomenclatoare."
    End Function

    ' UI boundary.
    Private Sub GridPrezenta_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridPrezenta.CellValueChanged
        Try
            If _data Is Nothing Then Return
            Dim k_row = gridPrezenta.Rows(e.RowIndex)
            If e.ColumnKey = NameKey OrElse e.ColumnKey = CnpKey Then
                PersonCommitted(k_row, e.ColumnKey = NameKey, Convert.ToString(e.NewValue, CultureInfo.CurrentCulture))
            ElseIf DayColumns.Contains(e.ColumnKey) Then
                DaysCommitted(k_row)
            End If
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.GridPrezenta_CellValueChanged")
        End Try
    End Sub

    ' Typing in a day cell lights up «Salveaza» before the cell is left.
    Private Sub GridPrezenta_EditorTextChanged(sender As Object, e As KBotEditorTextEventArgs) Handles gridPrezenta.EditorTextChanged
        Try
            If _dirty OrElse Not Editable() Then Return
            _dirty = True
            EnableActions()
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.GridPrezenta_EditorTextChanged", ex)
        End Try
    End Sub

    ' ── What a committed cell does ──────────────────────────────────────────────

    Private Sub PersonCommitted(k_row As KBotDataRow, k_byName As Boolean, k_text As String)
        Dim k_person = _chosen
        _chosen = Nothing
        If k_row.Tag IsNot Nothing OrElse String.IsNullOrEmpty(k_text) Then Return
        If k_person IsNot Nothing Then
            AssignPerson(k_row, k_person)
            Return
        End If
        ' A name / CNP that is not in the nomenclature: «Persoana noua», once the commit is over.
        BeginInvoke(Sub() AddPersonFromRow(k_row, k_byName, k_text))
    End Sub

    ' UI boundary (posted).
    Private Async Sub AddPersonFromRow(k_row As KBotDataRow, k_byName As Boolean, k_text As String)
        Try
            If IsDisposed OrElse Not Editable() Then Return
            ' Enter / Tab may have opened the next cell already; a window opened over it does not close it.
            gridPrezenta.CommitPendingEdit()
            Using k_box As New NavetaPersonForm(_api, _gate, _sid, If(k_byName, "", k_text), If(k_byName, k_text, ""))
                Await AvacontMain.ShowModalAsync(Me, k_box, MachetaRef.Create(KbotForm.MachetaTransportCadre))
                If IsDisposed Then Return
                Dim k_saved = k_box.DialogResult = DialogResult.OK
                If Not gridPrezenta.Rows.Contains(k_row) OrElse k_row.Tag IsNot Nothing Then
                    If k_saved Then PersonAdded(k_box.Result)
                    Return
                End If
                If k_saved Then
                    PersonAdded(k_box.Result)
                    AssignPerson(k_row, k_box.Result)
                Else
                    k_row(NameKey) = ""
                    k_row(CnpKey) = ""
                    gridPrezenta.Invalidate()
                End If
            End Using
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.AddPersonFromRow")
        End Try
    End Sub

    ' The spare row becomes the attendance row of a person, and a new spare row follows it.
    Private Sub AssignPerson(k_row As KBotDataRow, k_person As NavetaPersoana)
        Dim k_presence As New NavetaPrezenta With {.IdOm = k_person.IdOm, .Nume = k_person.Nume, .Cnp = k_person.Cnp, .Oras = k_person.Oras}
        _data.Prezenta.Add(k_presence)
        k_row.Tag = k_presence
        k_row(NameKey) = k_person.Nume
        k_row(CnpKey) = k_person.Cnp
        ShowDays(k_row, k_presence)
        k_row.IsDraft = False
        AddPresenceDraft()
        _dirty = True
        EnableActions()
        gridPrezenta.Invalidate()
    End Sub

    Private Sub DaysCommitted(k_row As KBotDataRow)
        Dim k_before = TryCast(k_row.Tag, NavetaPrezenta)
        If k_before Is Nothing Then Return
        Dim k_after As New NavetaPrezenta With {
            .IdPontaj = k_before.IdPontaj, .IdOm = k_before.IdOm, .Nume = k_before.Nume, .Cnp = k_before.Cnp, .Oras = k_before.Oras,
            .ZileProgram = CellDays(k_row, ProgramKey), .ZilePrezente = CellDays(k_row, "prezente"),
            .ZileConcediu = CellDays(k_row, "concediu"), .ZileSuspendate = CellDays(k_row, "suspendate")}
        ' With settlements the change may ask for a recalculation: after the commit, not inside it.
        If _data.Deconturi.Any(Function(k_expense) k_expense.IdOm = k_before.IdOm) Then
            BeginInvoke(Sub() ApplyDays(k_row, k_before, k_after))
        Else
            ApplyDays(k_row, k_before, k_after)
        End If
    End Sub

    Private Shared Function CellDays(k_row As KBotDataRow, k_key As String) As Integer
        Return Convert.ToInt32(k_row(k_key), CultureInfo.InvariantCulture)
    End Function

    ' UI boundary (may be posted).
    Private Sub ApplyDays(k_row As KBotDataRow, k_before As NavetaPrezenta, k_after As NavetaPrezenta)
        Try
            If IsDisposed OrElse _data Is Nothing OrElse Not _data.Prezenta.Contains(k_before) Then Return
            gridPrezenta.CommitPendingEdit()   ' posted call: the next cell may be open
            If Not k_after.ZileDiferite(k_before) Then
                ShowDays(k_row, k_before)
            ElseIf Not ApplyPresenceChange(k_before, k_after) Then
                ShowDays(k_row, k_before)
            Else
                k_row.Tag = k_after
                ShowDays(k_row, k_after)
                FillExpenseGrid()
                _dirty = True
                EnableActions()
            End If
            gridPrezenta.Invalidate()
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.ApplyDays")
        End Try
    End Sub

    ' ── The working days of the month ───────────────────────────────────────────

    ' Read again after «Nomenclatoare»: the holidays may have just been downloaded. The rows on screen are not touched.
    Private Async Function RefreshCalendarAsync() As Task
        If _data Is Nothing Then Return
        Dim k_data = _data
        Dim k_month = _month
        Dim k_calendar = Await _gate.RunAsync(Function() _api.GetNavetaCalendarAsync(_sid, k_month, CancellationToken.None))
        If IsDisposed OrElse _data IsNot k_data Then Return
        _data.Calendar = k_calendar
    End Function

    ' The tooltip of «Zile program»: the whole calculation, as a table (same shape as in the receptions tree).
    Private Function PresenceTooltip(k_key As String, k_row As KBotDataRow) As String
        Try
            If k_key <> ProgramKey OrElse _data?.Calendar Is Nothing Then Return Nothing
            Dim k_calendar = _data.Calendar
            If Not k_calendar.Descarcat Then Return MissingHolidaysText()
            Dim k_xml As New StringBuilder("<table><header>")
            k_xml.Append("<cell Align=""left"" Bold=""1"">").Append(SecurityElement.Escape($"Zile lucrătoare, {MonthLabel(_month)}")).Append("</cell>")
            k_xml.Append("<cell Align=""right"" Bold=""1"">Zile</cell></header>")
            AppendTooltipRow(k_xml, "Zile calendaristice", k_calendar.ZileCalendaristice.ToString(Ro))
            AppendTooltipRow(k_xml, "Sâmbete și duminici", (-k_calendar.ZileWeekend).ToString(Ro))
            For Each k_holiday In k_calendar.Sarbatori
                Dim k_label = $"{k_holiday.Data.ToString("dddd dd.MM", Ro)} · {k_holiday.Denumire}"
                If k_holiday.InWeekend Then k_label &= " (în weekend)"
                AppendTooltipRow(k_xml, k_label, If(k_holiday.InWeekend, "0", "-1"))
            Next
            k_xml.Append("<footer><cell Align=""left"" Bold=""1"">Maxim zile program</cell><cell Align=""right"" Bold=""1"">").
                Append(k_calendar.Maxim.ToString(Ro)).Append("</cell></footer></table>")
            Return k_xml.ToString()
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaCadreForm.PresenceTooltip", ex)
            Return Nothing
        End Try
    End Function

    Private Shared Sub AppendTooltipRow(k_xml As StringBuilder, k_label As String, k_value As String)
        k_xml.Append("<row><cell Align=""left"">").Append(SecurityElement.Escape(k_label)).
            Append("</cell><cell Align=""right"">").Append(k_value).Append("</cell></row>")
    End Sub
End Class
