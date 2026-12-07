Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slices SC01-06 / SC01-07: the rows of the two grids -- filling, their menu, opening the fiche, deleting, and what an attendance change does.
Partial Friend Class NavetaCadreForm

    Private Sub RefreshGrids()
        gridPrezenta.BeginUpdate()
        gridDeconturi.BeginUpdate()
        Try
            gridPrezenta.ClearRows()
            gridDeconturi.ClearRows()
            If _data Is Nothing Then Return
            For Each k_person In _data.Prezenta.OrderBy(Function(k_item) k_item.Nume, Alfabetic)
                FillPresenceRow(k_person)
            Next
            Dim k_people = _data.Prezenta.ToDictionary(Function(k_item) k_item.IdOm)
            For Each k_expense In _data.Deconturi.Where(Function(k_item) _group = "" OrElse RowGroup(k_item.[Mod]) = _group).
                OrderBy(Function(k_item) k_people(k_item.IdOm).Nume, Alfabetic).ThenBy(Function(k_item) k_item.Ruta, Alfabetic)
                FillExpenseRow(k_expense, k_people(k_expense.IdOm))
            Next
            If Not _data.Inchisa Then
                gridPrezenta.AddRow().IsDraft = True
                gridDeconturi.AddRow().IsDraft = True
            End If
        Finally
            gridPrezenta.EndUpdate()
            gridDeconturi.EndUpdate()
        End Try
        EnableActions()
    End Sub

    Private Sub FillPresenceRow(k_person As NavetaPrezenta)
        Dim k_row = gridPrezenta.AddRow()
        k_row.Tag = k_person
        k_row("nume") = k_person.Nume
        k_row("cnp") = k_person.Cnp
        k_row("program") = k_person.ZileProgram
        k_row("prezente") = k_person.ZilePrezente
        k_row("concediu") = k_person.ZileConcediu
        k_row("suspendate") = k_person.ZileSuspendate
        k_row("absente") = k_person.ZileProgram - k_person.ZilePrezente - k_person.ZileConcediu - k_person.ZileSuspendate
    End Sub

    Private Sub FillExpenseRow(k_expense As NavetaDecont, k_person As NavetaPrezenta)
        Dim k_row = gridDeconturi.AddRow()
        k_row.Tag = k_expense
        k_row("nume") = k_person.Nume
        k_row("cnp") = k_person.Cnp
        k_row("mod") = ModeLabel(k_expense.[Mod])
        k_row("perioada") = PeriodLabel(k_expense.Perioada)
        k_row("ruta") = k_expense.Ruta
        k_row("document") = k_expense.Document
        k_row("valoare") = CDec(k_expense.DocumentBani) / 100D
        k_row("zile") = k_expense.Zile
        If k_expense.ZileBaza > 0 Then k_row("zilebaza") = k_expense.ZileBaza
        ' The reference of the own car comes from the catalogue tariff when there is one.
        If k_expense.[Mod] = "auto" OrElse k_expense.[Mod] = "tren-alternativ" Then
            Dim k_reference = If(k_expense.[Mod] = "auto", k_expense.BazaBani, k_expense.ReferintaBani)
            k_row("referinta") = CDec(k_reference) / 100D
        End If
        k_row("docreferinta") = k_expense.DocumentReferinta
        k_row("exceptie") = ReasonLabel(k_expense.MotivBilet)
        k_row("suma") = CDec(k_expense.SumaBani) / 100D
        If k_expense.Tarif IsNot Nothing Then k_row("sursa") = $"{k_expense.Tarif.Pdf} · pag. {k_expense.Tarif.Pagina}"
    End Sub

    ' UI boundary. The three lines at the end of a row: its menu (slice SC01-07).
    Private Sub Grid_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) _
        Handles gridPrezenta.ButtonClick, gridDeconturi.ButtonClick
        Try
            If _busy OrElse _data Is Nothing OrElse CustomPopup.ClosedJustNow Then Return
            Dim k_grid = DirectCast(sender, KBotDataView)
            Dim k_item = k_grid.Rows(e.RowIndex).Tag
            Dim k_presence = k_grid Is gridPrezenta
            Dim k_entries As New List(Of CustomPopupItem) From {
                New CustomPopupItem("open", "Fișă", My.Resources.Resources.Papirus_Team_Papirus_Apps_Accessories_text_editor_512_resized)}
            ' The spare row has nothing to delete; a closed month is only read.
            If k_item IsNot Nothing AndAlso Not _data.Inchisa Then
                k_entries.Add(New CustomPopupItem("delete", "Șterge", My.Resources.Resources.minus_red))
            End If
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_entries)
            AddHandler k_menu.ItemClicked, Sub(k_sender, k_args) RowMenu_ItemClicked(k_presence, k_item, k_args.Item.Key)
            k_menu.ShowAtCursor(k_grid)
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.Grid_ButtonClick")
        End Try
    End Sub

    ' UI boundary (event of the menu).
    Private Async Sub RowMenu_ItemClicked(k_presence As Boolean, k_item As Object, k_key As String)
        Try
            Select Case k_key
                Case "open" : Await OpenRowAsync(k_presence, k_item)
                Case "delete" : DeleteRow(k_item)
                Case Else : Throw New ArgumentException($"Unknown row menu key: {k_key}.", NameOf(k_key))
            End Select
        Catch ex As Exception
            ArataEroarea(Me, ex, "NavetaCadreForm.RowMenu_ItemClicked")
        End Try
    End Sub

    ' Asked before a fiche that can change something: a month saved elsewhere would refuse the work at the end.
    Private Async Function ConfirmCurrentAsync() As Task(Of Boolean)
        If Not Editable() Then Return False
        StartWork()
        Try
            Dim k_state = Await _gate.RunAsync(Function() _api.GetNavetaStareAsync(_sid, _month, CancellationToken.None))
            If IsDisposed Then Return False
            If k_state.Inchisa OrElse k_state.Versiune <> _data.Versiune Then
                Avertizeaza(Me, "Luna a fost modificată sau închisă între timp. Reîncărcați datele.")
                Return False
            End If
            Return True
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(Me, ex, "NavetaCadreForm.ConfirmCurrentAsync")
            Return False
        Finally
            FinishWork()
        End Try
    End Function

    Private Async Function OpenRowAsync(k_presence As Boolean, k_item As Object) As Task
        If _busy OrElse _data Is Nothing Then Return
        Dim k_readOnly = _data.Inchisa
        If k_readOnly Then
            If k_item Is Nothing Then Return
        ElseIf Not Await ConfirmCurrentAsync() Then
            Return
        End If
        If k_presence Then
            OpenPresence(TryCast(k_item, NavetaPrezenta), k_readOnly)
        Else
            OpenExpense(TryCast(k_item, NavetaDecont), k_readOnly)
        End If
    End Function

    Private Sub OpenPresence(k_before As NavetaPrezenta, k_readOnly As Boolean)
        If Not k_readOnly AndAlso k_before IsNot Nothing AndAlso
           _data.Deconturi.Any(Function(k_expense) k_expense.IdOm = k_before.IdOm AndAlso k_expense.Blocat) Then
            Avertizeaza(Me, $"{k_before.Nume}: pontajul nu mai poate fi modificat, există operații contabile sau ordin de plată.")
            k_readOnly = True
        End If
        Using k_box As New NavetaPresenceForm(_api, _gate, _sid, _month, _data.Prezenta, k_before, k_readOnly)
            If k_box.ShowDialog(Me) <> DialogResult.OK OrElse k_readOnly Then Return
            If k_before Is Nothing Then
                _data.Prezenta.Add(k_box.Result)
            ElseIf Not ApplyPresenceChange(k_before, k_box.Result) Then
                Return
            End If
        End Using
        MarkChanged()
    End Sub

    ' False = nothing was changed (refused, or the operator said no).
    Private Function ApplyPresenceChange(k_before As NavetaPrezenta, k_after As NavetaPrezenta) As Boolean
        Dim k_own = _data.Deconturi.Where(Function(k_expense) k_expense.IdOm = k_before.IdOm).ToList()
        Dim k_recalculated As New List(Of NavetaDecont)
        If k_own.Count > 0 AndAlso k_after.ZileDiferite(k_before) Then
            If k_after.ZilePrezente < 1 Then
                Avertizeaza(Me, $"{k_before.Nume} are deconturi, deci nu poate rămâne fără zile de prezență. Ștergeți întâi deconturile.")
                Return False
            End If
            k_recalculated = k_own.Select(Function(k_expense) k_expense.DupaPontaj(k_before, k_after)).ToList()
            Dim k_text As New StringBuilder
            For k_index As Integer = 0 To k_own.Count - 1
                Dim k_old = k_own(k_index)
                Dim k_new = k_recalculated(k_index)
                If k_new.[Mod] = "auto" AndAlso k_new.SumaBani > k_new.DocumentBani Then
                    Avertizeaza(Me, $"{k_before.Nume}, documentul {k_new.Document}: bonurile de carburant nu mai acoperă decontul recalculat. Pontajul nu a fost schimbat.")
                    Return False
                End If
                If k_old.Zile = k_new.Zile AndAlso k_old.ZileBaza = k_new.ZileBaza AndAlso k_old.SumaBani = k_new.SumaBani Then Continue For
                k_text.AppendLine($"{k_old.Document} · {k_old.Ruta}: {k_old.Zile} → {k_new.Zile} zile, {Money(k_old.SumaBani)} → {Money(k_new.SumaBani)} lei")
            Next
            If k_text.Length > 0 AndAlso KBotMessage.Show(Me,
                    $"Pontajul schimbă deconturile persoanei {k_before.Nume}:{vbLf}{vbLf}{k_text}{vbLf}Recalculați?",
                    Titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return False
        End If
        For k_index As Integer = 0 To k_recalculated.Count - 1
            _data.Deconturi(_data.Deconturi.IndexOf(k_own(k_index))) = k_recalculated(k_index)
        Next
        _data.Prezenta(_data.Prezenta.IndexOf(k_before)) = k_after
        Return True
    End Function

    Private Sub OpenExpense(k_before As NavetaDecont, k_readOnly As Boolean)
        If _data.Prezenta.Count = 0 Then
            Avertizeaza(Me, "Completați întâi pontajul beneficiarului.")
            Return
        End If
        If Not k_readOnly AndAlso k_before IsNot Nothing AndAlso k_before.Blocat Then
            Avertizeaza(Me, MesajBlocat)
            k_readOnly = True
        End If
        Using k_box As New NavetaExpenseForm(_api, _gate, _sid, _month, _data.Prezenta, _data.Deconturi, k_before, _group, k_readOnly)
            If k_box.ShowDialog(Me) <> DialogResult.OK OrElse k_readOnly Then Return
            If k_before Is Nothing Then
                _data.Deconturi.Add(k_box.Result)
            Else
                _data.Deconturi(_data.Deconturi.IndexOf(k_before)) = k_box.Result
            End If
            If _group <> "" AndAlso RowGroup(k_box.Result.[Mod]) <> _group Then
                _group = ""
                RestoreTreeSelection()
            End If
        End Using
        MarkChanged()
    End Sub

    Private Sub DeleteRow(k_item As Object)
        If k_item Is Nothing OrElse Not Editable() Then Return
        Dim k_person = TryCast(k_item, NavetaPrezenta)
        Dim k_question As String
        If k_person IsNot Nothing Then
            If _data.Deconturi.Any(Function(k_expense) k_expense.IdOm = k_person.IdOm) Then
                Avertizeaza(Me, "Ștergeți întâi deconturile persoanei.")
                Return
            End If
            k_question = $"Ștergeți pontajul persoanei {k_person.Nume}?"
        Else
            Dim k_expense = DirectCast(k_item, NavetaDecont)
            If k_expense.Blocat Then
                Avertizeaza(Me, MesajBlocat)
                Return
            End If
            k_question = $"Ștergeți decontul cu documentul {k_expense.Document}?"
        End If
        If KBotMessage.Show(Me, k_question, Titlu, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        If k_person IsNot Nothing Then
            _data.Prezenta.Remove(k_person)
        Else
            _data.Deconturi.Remove(DirectCast(k_item, NavetaDecont))
        End If
        MarkChanged()
    End Sub

    Private Sub MarkChanged()
        _dirty = True
        RefreshGrids()
    End Sub
End Class
