Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice BRS0-02: the three grids of «Stat burse» -- filling them for the chosen class, and what is typed in them.
Partial Friend Class BurseStatForm

    Private Const Neconfirmat As String = "Neconfirmat"
    Private Const PrimesteVara As String = "Primește"
    Private Const NuPrimesteVara As String = "Nu primește"
    Private Const PrezentText As String = "Prezent"
    Private Const AbsentText As String = "Absent"
    Private Const SuspendataText As String = "Suspendată"
    Private Const RestabilitaText As String = "Restabilită"

    Private Sub FillGrids()
        _filling = True
        Try
            FillPupilGrid()
            FillAbsenceGrid()
            FillStatementGrid()
        Finally
            _filling = False
        End Try
        EnableActions()
    End Sub

    Private Function ClassOf(k_id As Integer?) As String
        If Not k_id.HasValue OrElse _context Is Nothing Then Return ""
        Return ClasaEticheta(_context.Clase.FirstOrDefault(Function(k_c) Nullable.Equals(k_c.IdClasa, k_id)))
    End Function

    ' The order of a pupil's class: level, then letter; a pupil with no class comes first.
    Private Function ClassOrder(k_pupil As StatBurseElev) As String
        If k_pupil?.IdClasa Is Nothing OrElse _context Is Nothing Then Return ""
        Dim k_class = _context.Clase.FirstOrDefault(Function(k_c) Nullable.Equals(k_c.IdClasa, k_pupil.IdClasa))
        Return If(k_class Is Nothing, "", $"{k_class.Nivel:00} {k_class.Litera}")
    End Function

    Private Function InClass() As IEnumerable(Of StatBurseElev)
        Return _pupils.Where(Function(k_p) Not _classId.HasValue OrElse Nullable.Equals(k_p.IdClasa, _classId))
    End Function

    Private Shared Function RightsText(k_pupil As StatBurseElev) As String
        Return String.Join("; ", k_pupil.Drepturi.Select(
            Function(k_d) TipEticheta(k_d.Tip) & If(k_d.Criteriu = "", "", $" ({k_d.Criteriu})") & If(k_d.Suma.HasValue, " + supliment", "")))
    End Function

    Private Shared Function VaraText(k_value As Boolean?) As String
        If Not k_value.HasValue Then Return Neconfirmat
        Return If(k_value.Value, NuPrimesteVara, PrimesteVara)
    End Function

    Private Shared Function ExamenText(k_value As Boolean?) As String
        If Not k_value.HasValue Then Return Neconfirmat
        Return If(k_value.Value, PrezentText, AbsentText)
    End Function

    Private Shared Function PlataText(k_plata As String) As String
        Return If(k_plata = "V", "Virament", If(k_plata = "N", "Numerar", ""))
    End Function

    Private Sub FillPupilGrid()
        gridElevi.BeginUpdate()
        Try
            gridElevi.ClearRows()
            For Each k_pupil In InClass()
                Dim k_row = gridElevi.AddRow()
                k_row.Tag = k_pupil
                k_row("elev") = k_pupil.Nume
                k_row("clasa") = ClassOf(k_pupil.IdClasa)
                k_row("titular") = k_pupil.NumeTitular
                k_row("iban") = k_pupil.Iban
                k_row("banca") = k_pupil.Banca
                k_row("plata") = PlataText(k_pupil.Plata)
                k_row("drepturi") = RightsText(k_pupil)
                k_row("vara") = VaraText(k_pupil.FaraSocialaVara)
                k_row("examen") = ExamenText(k_pupil.PrezentExamen)
            Next
        Finally
            gridElevi.EndUpdate()
        End Try
    End Sub

    Private Sub FillAbsenceGrid()
        gridAbsente.BeginUpdate()
        Try
            gridAbsente.ClearRows()
            If _month Is Nothing Then Return
            For Each k_pupil In InClass().Where(Function(k_p) k_p.Drepturi.Count > 0)
                Dim k_id = k_pupil.IdElev.GetValueOrDefault()
                Dim k_absence As StatBurseAbsenta = Nothing
                _absences.TryGetValue(k_id, k_absence)
                Dim k_row = gridAbsente.AddRow()
                k_row.Tag = k_id
                k_row("elev") = k_pupil.Nume
                k_row("clasa") = ClassOf(k_pupil.IdClasa)
                k_row("nr") = If(k_absence?.Nr Is Nothing, "", k_absence.Nr.Value.ToString(RoBurse))
                k_row("decizie") = DecisionText(If(k_absence?.Decizie, ""))
                k_row("act") = If(k_absence?.Act, "")
            Next
        Finally
            gridAbsente.EndUpdate()
        End Try
    End Sub

    Private Shared Function DecisionText(k_key As String) As String
        Return If(k_key = "S", SuspendataText, If(k_key = "R", RestabilitaText, ""))
    End Function

    Private Sub FillStatementGrid()
        gridStat.BeginUpdate()
        Try
            gridStat.ClearRows()
            If _statement Is Nothing Then Return
            For Each k_position In _statement.Randuri.Where(Function(k_r) Not _classId.HasValue OrElse Nullable.Equals(k_r.IdClasa, _classId))
                Dim k_row = gridStat.AddRow()
                k_row.Tag = k_position
                k_row("elev") = k_position.Elev
                k_row("clasa") = ClasaEticheta(k_position.Nivel, k_position.Litera)
                k_row("tip") = TipEticheta(k_position.Tip) & If(k_position.Supliment, " · supliment", "")
                k_row("cuantum") = k_position.Cuantum
                If k_position.Nzl.HasValue AndAlso k_position.Nzv.HasValue Then
                    k_row("zile") = $"{k_position.Nzl.Value - k_position.Nzv.Value} din {k_position.Nzl.Value}"
                End If
                If k_position.Suma.HasValue Then k_row("suma") = k_position.Suma.Value
                k_row("plata") = PlataText(k_position.Plata)
                k_row("titular") = k_position.Titular
                k_row("motiv") = If(k_position.Suma.HasValue, k_position.Motiv, "DE LĂMURIT: " & k_position.Motiv) &
                                 If(k_position.Preluat, " · preluat în Burse", "")
            Next
        Finally
            gridStat.EndUpdate()
        End Try
    End Sub

    ' UI boundary. The fixed lists of the combo cells.
    Private Sub Grid_ComboItemsRequested(sender As Object, e As KBotComboItemsEventArgs) _
        Handles gridElevi.ComboItemsRequested, gridAbsente.ComboItemsRequested
        Try
            Select Case e.ColumnKey
                Case "vara" : e.Items = New List(Of Object) From {Neconfirmat, PrimesteVara, NuPrimesteVara}
                Case "examen" : e.Items = New List(Of Object) From {Neconfirmat, PrezentText, AbsentText}
                Case "decizie" : e.Items = New List(Of Object) From {"", SuspendataText, RestabilitaText}
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.Grid_ComboItemsRequested", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): a confirmation of the school is saved as it is chosen.
    Private Async Sub GridElevi_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridElevi.CellValueChanged
        Try
            If _filling OrElse _busy OrElse (e.ColumnKey <> "vara" AndAlso e.ColumnKey <> "examen") Then Return
            Dim k_row = gridElevi.Rows(e.RowIndex)
            Dim k_pupil = DirectCast(k_row.Tag, StatBurseElev)
            Dim k_summer = TextCelula(k_row("vara"))
            Dim k_exam = TextCelula(k_row("examen"))
            Dim k_body As New StatBurseConditii With {.IdElev = k_pupil.IdElev.GetValueOrDefault()}
            If k_summer = NuPrimesteVara Then k_body.FaraSocialaVara = True
            If k_summer = PrimesteVara Then k_body.FaraSocialaVara = False
            If k_exam = PrezentText Then k_body.PrezentExamen = True
            If k_exam = AbsentText Then k_body.PrezentExamen = False
            Try
                Await _gate.RunAsync(Function() _api.SaveStatBurseConditiiAsync(_sid, _year, k_body, CancellationToken.None))
                k_pupil.FaraSocialaVara = k_body.FaraSocialaVara
                k_pupil.PrezentExamen = k_body.PrezentExamen
            Catch ex As Exception
                ArataEroareaBurse(Me, ex, "BurseStatForm.GridElevi_CellValueChanged")
                If Not IsDisposed Then BeginInvoke(New Action(AddressOf FillGrids))
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.GridElevi_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary. A changed absence is kept until «Salveaza absentele».
    Private Sub GridAbsente_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridAbsente.CellValueChanged
        Try
            If _filling Then Return
            Dim k_row = gridAbsente.Rows(e.RowIndex)
            Dim k_id = CInt(k_row.Tag)
            Dim k_typed = TextCelula(k_row("nr"))
            Dim k_count As Integer? = Nothing
            If k_typed <> "" Then
                Dim k_number As Integer
                If Not Integer.TryParse(k_typed, k_number) OrElse k_number < 0 OrElse k_number > 2000 Then
                    BeginInvoke(New Action(Sub() AvertizeazaBurse(Me, "Absențele nemotivate sunt un număr de la 0 în sus.")))
                    Dim k_old As StatBurseAbsenta = Nothing
                    _absences.TryGetValue(k_id, k_old)
                    _filling = True
                    k_row("nr") = If(k_old?.Nr Is Nothing, "", k_old.Nr.Value.ToString(RoBurse))
                    _filling = False
                    Return
                End If
                k_count = k_number
            End If
            Dim k_decision = TextCelula(k_row("decizie"))
            _absences(k_id) = New StatBurseAbsenta With {
                .IdElev = k_id, .Nr = k_count, .Act = TextCelula(k_row("act")),
                .Decizie = If(k_decision = SuspendataText, "S", If(k_decision = RestabilitaText, "R", ""))}
            _changedAbsences.Add(k_id)
            EnableActions()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatForm.GridAbsente_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary. The three lines at the end of a pupil row open the fiche.
    Private Async Sub GridElevi_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles gridElevi.ButtonClick
        Try
            If _busy Then Return
            Await OpenPupilAsync(DirectCast(gridElevi.Rows(e.RowIndex).Tag, StatBurseElev))
        Catch ex As Exception
            ArataEroareaBurse(Me, ex, "BurseStatForm.GridElevi_ButtonClick")
        End Try
    End Sub
End Class
