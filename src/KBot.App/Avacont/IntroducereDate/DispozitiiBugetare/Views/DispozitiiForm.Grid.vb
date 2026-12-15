Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice DISP-06 -- the grid of the order: group «Forma», inside it group «Titlu», one row per classification. While the order is read only the stored lines
' are shown; while it is written, every classification of the chapter (for an order from the statements: of the titles the statement names).
Partial Public Class DispozitiiForm

    ' What a row of the grid stands for.
    Private NotInheritable Class GridLine
        Public Property IdLinie As Integer
        Public Property IdClsf As Integer
        Public Property Titlu As String = String.Empty
        Public Property Forma As String = String.Empty
        Public Property Clsf As String = String.Empty
        Public Property Explicatie As String = String.Empty
        Public Property Valoare As Decimal?
    End Class

    ' «65.01.04.02.10.01.01» with chapter «65.01» -> «04.02».
    Private Shared Function FormOf(k_clsf As String) As String
        Dim k_parts As String() = If(k_clsf, String.Empty).Split("."c)
        Return If(k_parts.Length >= 4, k_parts(2) & "." & k_parts(3), String.Empty)
    End Function

    ' The lines of the order in hand, as stored.
    Private Function StoredLines() As List(Of GridLine)
        Dim k_lines As New List(Of GridLine)()
        If _current Is Nothing Then Return k_lines
        For Each k_t As DispozitieTitlu In _current.Titluri
            For Each k_l As DispozitieLinie In k_t.Linii
                k_lines.Add(New GridLine() With {.IdLinie = k_l.IdLinie, .IdClsf = k_l.IdClsf, .Titlu = k_t.Titlu, .Forma = FormOf(k_l.Clsf),
                                                 .Clsf = k_l.Clsf, .Explicatie = k_l.Explicatie, .Valoare = k_l.Valoare})
            Next
        Next
        Return k_lines
    End Function

    ' Fills the grid for the mode in force. In a writing mode, k_keep = what is already typed (by classification), kept across a rebuild.
    Private Sub FillGrid(Optional k_keep As Dictionary(Of Integer, GridLine) = Nothing)
        Dim k_stored As List(Of GridLine) = StoredLines()
        Dim k_lines As New List(Of GridLine)()
        If _mode = PageMode.View Then
            k_lines = k_stored
        ElseIf _context IsNot Nothing Then
            Dim k_cap As String = SelectedChapter()
            Dim k_titles As HashSet(Of String) = Nothing
            If _mode = PageMode.Add AndAlso _currentFound IsNot Nothing Then
                k_titles = New HashSet(Of String)(_currentFound.Titluri.Select(Function(k_t) k_t.Titlu), StringComparer.Ordinal)
            End If
            Dim k_sameChapter As Boolean = _current IsNot Nothing AndAlso String.Equals(_current.Cap, k_cap, StringComparison.Ordinal)
            Dim k_byClsf = k_stored.ToLookup(Function(k_l) k_l.IdClsf)
            For Each k_c As DispozitieClasificatie In _context.Clasificatii
                If Not String.Equals(k_c.Capitol, k_cap, StringComparison.Ordinal) OrElse (k_titles IsNot Nothing AndAlso Not k_titles.Contains(k_c.Titlu)) Then Continue For
                If k_byClsf.Contains(k_c.IdClsf) Then Continue For   ' the stored line goes in below, once
                k_lines.Add(New GridLine() With {.IdClsf = k_c.IdClsf, .Titlu = k_c.Titlu, .Forma = FormOf(k_c.Clsf), .Clsf = k_c.Clsf, .Explicatie = k_c.Denumire})
            Next
            ' Stored lines stay even when their classification is no longer offered; on another chapter they belong to nothing and are left out.
            If k_sameChapter Then k_lines.AddRange(k_stored)
            If k_keep IsNot Nothing Then
                For Each k_line As GridLine In k_lines
                    Dim k_typed As GridLine = Nothing
                    If k_keep.TryGetValue(k_line.IdClsf, k_typed) Then
                        k_line.Valoare = k_typed.Valoare
                        k_line.Explicatie = k_typed.Explicatie
                    End If
                Next
            End If
        End If

        gridDisp.BeginUpdate()
        Try
            gridDisp.ClearRows()
            For Each k_line As GridLine In k_lines.OrderBy(Function(k_l) k_l.Forma, StringComparer.Ordinal).
                                                   ThenBy(Function(k_l) k_l.Titlu, StringComparer.Ordinal).
                                                   ThenBy(Function(k_l) k_l.Clsf, StringComparer.Ordinal)
                Dim k_row As KBotDataRow = gridDisp.AddRow()
                k_row("forma") = k_line.Forma
                k_row("titlu") = k_line.Titlu
                k_row("clsf") = k_line.Clsf
                k_row("explicatie") = k_line.Explicatie
                k_row("suma") = If(k_line.Valoare.HasValue, CObj(k_line.Valoare.Value), Nothing)
                k_row.Tag = k_line
            Next
        Finally
            gridDisp.EndUpdate()
        End Try
    End Sub

    ' The number in a cell; Nothing for an empty one.
    Private Shared Function AmountOf(k_value As Object) As Decimal?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Decimal Then Return DirectCast(k_value, Decimal)
        Dim k_text As String = Convert.ToString(k_value, CultureInfo.CurrentCulture).Trim()
        If k_text.Length = 0 Then Return Nothing
        Return Decimal.Parse(k_text, NumberStyles.Number, CultureInfo.CurrentCulture)
    End Function

    ' The rows of the grid as they stand, with what the operator typed.
    Private Function GridLines() As List(Of GridLine)
        Dim k_lines As New List(Of GridLine)()
        For Each k_row As KBotDataRow In gridDisp.Rows
            Dim k_line As GridLine = TryCast(k_row.Tag, GridLine)
            If k_line Is Nothing Then Continue For
            k_line.Valoare = AmountOf(k_row("suma"))
            k_line.Explicatie = Convert.ToString(k_row("explicatie"), CultureInfo.CurrentCulture)
            k_lines.Add(k_line)
        Next
        Return k_lines
    End Function

    ' UI boundary (grid event): an amount has at most two decimals; it is never rounded for the operator.
    Private Sub GridDisp_CellValidating(sender As Object, e As KBotCellValidatingEventArgs) Handles gridDisp.CellValidating
        Try
            If Not String.Equals(e.ColumnKey, "suma", StringComparison.Ordinal) Then Return
            Dim k_text As String = Convert.ToString(e.ProposedValue, CultureInfo.CurrentCulture).Trim()
            If k_text.Length = 0 Then
                e.ProposedValue = Nothing
                Return
            End If
            Dim k_number As Decimal
            If Not Decimal.TryParse(k_text, NumberStyles.Number, CultureInfo.CurrentCulture, k_number) OrElse k_number <> Math.Round(k_number, 2) Then
                e.Cancel = True
                e.ErrorMessage = "Scrieți o sumă cu cel mult două zecimale."
                Return
            End If
            e.ProposedValue = k_number
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.GridDisp_CellValidating", ex)
        End Try
    End Sub

    ' UI boundary (grid event): the totals of the groups follow what is typed.
    Private Sub GridDisp_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles gridDisp.CellValueChanged
        Try
            If _filling OrElse _mode = PageMode.View Then Return
            _dirty = True
            gridDisp.Invalidate()
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.GridDisp_CellValueChanged", ex)
        End Try
    End Sub

    ' UI boundary (painting of a group band): the band of a title says its explanation, and for an order from the statements the amount the statement has.
    Private Sub GridDisp_GroupFormatting(sender As Object, e As KBotGroupFormattingEventArgs) Handles gridDisp.GroupFormatting
        Try
            If e.GroupLevel Is Nothing OrElse Not String.Equals(e.GroupLevel.ColumnKey, "titlu", StringComparison.Ordinal) Then Return
            Dim k_code As String = e.DisplayValue
            Dim k_text As String = "Titlu " & k_code
            Dim k_explanation As String = TitleExplanation(k_code)
            If k_explanation.Length > 0 Then k_text &= " — " & k_explanation
            If _currentFound IsNot Nothing Then
                Dim k_expected As Decimal? = ExpectedAmount(k_code)
                If k_expected.HasValue Then k_text &= "   (din extras: " & k_expected.Value.ToString("N2", CultureInfo.CurrentCulture) & ")"
            End If
            e.Caption = k_text
        Catch ex As Exception
            GlobalErrorLog.Write("DispozitiiForm.GridDisp_GroupFormatting", ex)
        End Try
    End Sub

    ' The total of a title over every form.
    Private Function TitleTotal(k_titlu As String) As Decimal
        Dim k_total As Decimal = 0D
        For Each k_row As KBotDataRow In gridDisp.Rows
            Dim k_line As GridLine = TryCast(k_row.Tag, GridLine)
            If k_line IsNot Nothing AndAlso String.Equals(k_line.Titlu, k_titlu, StringComparison.Ordinal) Then k_total += AmountOf(k_row("suma")).GetValueOrDefault()
        Next
        Return k_total
    End Function

    ' The explanation shown for a title: what the order holds, unless it is the default one, which follows the sign of the total (as the server writes it).
    Private Function TitleExplanation(k_titlu As String) As String
        Dim k_name As String = String.Empty
        If _context IsNot Nothing Then
            Dim k_entry = _context.Titluri.FirstOrDefault(Function(k_t) String.Equals(k_t.Titlu, k_titlu, StringComparison.Ordinal))
            If k_entry IsNot Nothing Then k_name = k_entry.Denumire
        End If
        Dim k_opening As String = ("DESCHIDERE CR. " & k_name).Trim()
        Dim k_withdrawal As String = ("RETRAGERE CR. " & k_name).Trim()
        Dim k_stored As String = String.Empty
        If _current IsNot Nothing Then
            Dim k_title = _current.Titluri.FirstOrDefault(Function(k_t) String.Equals(k_t.Titlu, k_titlu, StringComparison.Ordinal))
            If k_title IsNot Nothing Then k_stored = k_title.Explicatie
        End If
        If k_stored.Length > 0 AndAlso Not String.Equals(k_stored, k_opening, StringComparison.Ordinal) AndAlso
           Not String.Equals(k_stored, k_withdrawal, StringComparison.Ordinal) Then Return k_stored
        Return If(TitleTotal(k_titlu) < 0D, k_withdrawal, k_opening)
    End Function

    ' The amount the statement has for a title of an order found there; Nothing when it names the title twice or without an amount.
    Private Function ExpectedAmount(k_titlu As String) As Decimal?
        If _currentFound Is Nothing Then Return Nothing
        Dim k_lines = _currentFound.Titluri.Where(Function(k_t) String.Equals(k_t.Titlu, k_titlu, StringComparison.Ordinal)).ToList()
        If k_lines.Count <> 1 Then Return Nothing
        Return k_lines(0).Suma
    End Function

End Class
