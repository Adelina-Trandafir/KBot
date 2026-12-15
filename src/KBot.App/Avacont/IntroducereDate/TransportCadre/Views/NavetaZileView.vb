Option Strict On
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>The working days of every month of a year, with the legal holidays that give them, only for reading (slice SC01-12).</summary>
Friend Class NavetaZileView

    Private _api As ApiClient
    Private _gate As ReauthGate
    Private _sid As Integer
    Private _year As Integer
    Private _loaded As Boolean
    Private _busy As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub Bind(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_year As Integer)
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _year = k_year
    End Sub

    ' Read again after the holidays were downloaded.
    Public Async Function ReloadAsync() As Task
        _loaded = False
        Await LoadOnceAsync()
    End Function

    ' A failed call leaves the view unloaded, so the next visit asks again. The host shows the error.
    Public Async Function LoadOnceAsync() As Task
        If _loaded OrElse _busy OrElse _api Is Nothing Then Return
        _busy = True
        UseWaitCursor = True
        Try
            Dim k_months = Await _gate.RunAsync(Function() _api.GetNavetaZileAnAsync(_sid, _year, CancellationToken.None))
            If IsDisposed Then Return
            gridZile.BeginUpdate()
            Try
                gridZile.ClearRows()
                ' A sum over nothing would read «0»: without the holidays of the year these two totals are not shown.
                Dim k_total = If(k_months.All(Function(k_item) k_item.Descarcat), KBotAggregate.Sum, KBotAggregate.None)
                gridZile.Column("sarbatori").Aggregate = k_total
                gridZile.Column("lucratoare").Aggregate = k_total
                For Each k_month In k_months.OrderBy(Function(k_item) k_item.Luna)
                    FillMonth(k_month)
                Next
            Finally
                gridZile.EndUpdate()
            End Try
            _loaded = True
            ' Nothing is guessed for a year whose holidays were never brought.
            If k_months.Any(Function(k_item) Not k_item.Descarcat) Then
                Avertizeaza(FindForm(), $"Zilele libere din {_year} nu sunt descărcate. Apăsați «Descarcă zile libere».")
            End If
        Finally
            _busy = False
            If Not IsDisposed Then UseWaitCursor = False
        End Try
    End Function

    ' One group per month, one row per holiday. The month's figures are written on its FIRST row only, so the group header and
    ' the footer (both sums) show them once; the cells themselves are blanked in GridZile_CellFormatting. A month without holidays
    ' still needs a row, or it would not appear at all. Without the holidays of the year, nothing is said about them.
    Private Sub FillMonth(k_month As NavetaCalendar)
        Dim k_holidays = k_month.Sarbatori.OrderBy(Function(k_item) k_item.Data).ToList()
        For k_index As Integer = 0 To Math.Max(1, k_holidays.Count) - 1
            Dim k_row = gridZile.AddRow()
            k_row("nr") = k_month.Luna
            If k_index = 0 Then
                k_row("calendar") = k_month.ZileCalendaristice
                k_row("weekend") = k_month.ZileWeekend
                If k_month.Descarcat Then
                    k_row("sarbatori") = k_holidays.Where(Function(k_item) Not k_item.InWeekend).Count()
                    k_row("lucratoare") = k_month.Maxim
                End If
            End If
            If k_index < k_holidays.Count Then
                Dim k_holiday = k_holidays(k_index)
                k_row("data") = k_holiday.Data.ToString("dd.MM.yyyy", Ro)
                k_row("ziua") = Ro.TextInfo.ToTitleCase(k_holiday.Data.ToString("dddd", Ro))
                k_row("denumire") = k_holiday.Denumire
            ElseIf k_month.Descarcat Then
                k_row("denumire") = "Fără zile libere"
            End If
        Next
    End Sub

    ' UI boundary. The title of a group is the name of the month.
    Private Sub GridZile_GroupFormatting(sender As Object, e As KBotGroupFormattingEventArgs) Handles gridZile.GroupFormatting
        Try
            e.Caption = Ro.TextInfo.ToTitleCase(Ro.DateTimeFormat.GetMonthName(Convert.ToInt32(e.Value, Ro)))
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaZileView.GridZile_GroupFormatting", ex)
        End Try
    End Sub

    ' UI boundary. The figures of a month belong to its group header, not to a holiday row.
    Private Sub GridZile_CellFormatting(sender As Object, e As KBotCellFormattingEventArgs) Handles gridZile.CellFormatting
        Try
            Select Case e.ColumnKey
                Case "calendar", "weekend", "sarbatori", "lucratoare" : e.Text = ""
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("NavetaZileView.GridZile_CellFormatting", ex)
        End Try
    End Sub
End Class
