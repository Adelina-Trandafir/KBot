Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>The published tariffs, only for reading: year and month, then the routes, then the segments of a route (slice SC01-07).</summary>
Friend Class NavetaTarifeView

    Private _api As ApiClient
    Private _gate As ReauthGate
    Private _sid As Integer
    Private _wanted As Date
    Private _month As Date
    Private _loaded As Boolean
    Private _busy As Boolean
    Private _filling As Boolean
    ' Only the answer to the last question is shown.
    Private _routesAsked As Integer
    Private _tariffsAsked As Integer

    Public Sub New()
        InitializeComponent()
        AddHandler tree.NodeMouseUp, AddressOf Tree_NodeMouseUp
    End Sub

    ''' <param name="k_month">The month of the window that opened the nomenclature: selected when it has tariffs.</param>
    Public Sub Bind(k_api As ApiClient, k_gate As ReauthGate, k_sid As Integer, k_month As Date)
        _api = k_api
        _gate = k_gate
        _sid = k_sid
        _wanted = k_month
    End Sub

    ''' <summary>
    ''' Slice SC01-09: the progress of the download in the footer of the tree (as for the Finantare.Org robot in the classifications).
    ''' Empty / Nothing = the footer is empty again. UI thread only.
    ''' </summary>
    Public Sub ShowProgress(k_text As String)
        tree.FooterCaption = If(k_text, String.Empty)
    End Sub

    ''' <summary>Slice SC01-09: asks the server again (new publications) and selects <paramref name="k_month"/> when it has tariffs.</summary>
    Public Async Function ReloadAsync(k_month As Date) As Task
        _wanted = k_month
        _loaded = False
        Await LoadOnceAsync().ConfigureAwait(True)
    End Function

    ' A failed call leaves the view unloaded, so the next visit asks again. The host shows the error.
    Public Async Function LoadOnceAsync() As Task
        If _loaded OrElse _busy Then Return
        _busy = True
        UseWaitCursor = True
        Dim k_selected As Date? = Nothing
        Try
            Dim k_published = Await _gate.RunAsync(Function() _api.GetNavetaPublicatiiAsync(_sid, CancellationToken.None))
            If IsDisposed Then Return
            k_selected = BuildTree(k_published)
            _loaded = True
        Finally
            _busy = False
            If Not IsDisposed Then UseWaitCursor = False
        End Try
        If k_selected.HasValue Then
            Await LoadRoutesAsync(k_selected.Value)
        Else
            Avertizeaza(FindForm(), "Catalogul de tarife nu are nicio publicație.")
        End If
    End Function

    ' Returns the month selected in the new tree, Nothing when nothing is published.
    Private Function BuildTree(k_published As List(Of NavetaPublicatie)) As Date?
        tree.Clear()
        Dim k_months = k_published.Select(Function(k_item) New Date(k_item.An, k_item.Luna, 1)).
            OrderByDescending(Function(k_date) k_date).ToList()
        If k_months.Count = 0 Then Return Nothing
        Dim k_target = If(k_months.Contains(_wanted), _wanted, k_months(0))
        Dim k_selected As AdvancedTreeControl.TreeItem = Nothing
        For Each k_year In k_months.GroupBy(Function(k_date) k_date.Year)
            Dim k_root = tree.AddItem(k_year.Key.ToString(Ro), k_year.Key.ToString(Ro), Nothing,
                                      My.Resources.Resources.folder_open, My.Resources.Resources.folder_open)
            k_root.Expanded = k_year.Key = k_target.Year
            For Each k_date In k_year
                Dim k_node = tree.AddItem(k_date.ToString("yyyy-MM", Ro), Ro.TextInfo.ToTitleCase(k_date.ToString("MMMM", Ro)), k_root)
                k_node.Tag = k_date
                If k_date = k_target Then k_selected = k_node
            Next
        Next
        tree.SelectAndReveal(k_selected)
        Return k_target
    End Function

    Private Async Function LoadRoutesAsync(k_target As Date) As Task
        _month = k_target
        _routesAsked += 1
        _tariffsAsked += 1
        Dim k_asked = _routesAsked
        FillRoutes(New List(Of NavetaRuta))
        gridTarife.ClearRows()
        UseWaitCursor = True
        Try
            Dim k_routes = Await _gate.RunAsync(Function() _api.GetNavetaRuteAsync(_sid, k_target, CancellationToken.None))
            If IsDisposed OrElse k_asked <> _routesAsked Then Return
            FillRoutes(k_routes)
        Finally
            If Not IsDisposed Then UseWaitCursor = False
        End Try
        Await LoadTariffsAsync(TryCast(gridRute.CurrentRow?.Tag, NavetaRuta))
    End Function

    Private Sub FillRoutes(k_routes As List(Of NavetaRuta))
        _filling = True
        gridRute.BeginUpdate()
        Try
            gridRute.ClearRows()
            For Each k_route In k_routes.OrderBy(Function(k_item) k_item.Denumire, Alfabetic).
                ThenBy(Function(k_item) k_item.Grupa).ThenBy(Function(k_item) k_item.Cod, Alfabetic)
                Dim k_row = gridRute.AddRow()
                k_row.Tag = k_route
                k_row("plecare") = TownOf(k_route.Denumire)
                k_row("denumire") = k_route.Denumire
                k_row("cod") = k_route.Cod
                k_row("grupa") = k_route.Grupa
            Next
        Finally
            gridRute.EndUpdate()
            If gridRute.Rows.Count > 0 Then gridRute.CurrentRowIndex = 0
            _filling = False
        End Try
    End Sub

    Private Async Function LoadTariffsAsync(k_route As NavetaRuta) As Task
        _tariffsAsked += 1
        Dim k_asked = _tariffsAsked
        gridTarife.ClearRows()
        If k_route Is Nothing Then Return
        UseWaitCursor = True
        Try
            Dim k_month = _month
            Dim k_tariffs = Await _gate.RunAsync(Function() _api.GetNavetaTarifeTraseuAsync(_sid, k_month, k_route, CancellationToken.None))
            If IsDisposed OrElse k_asked <> _tariffsAsked Then Return
            FillTariffs(k_tariffs)
        Finally
            If Not IsDisposed Then UseWaitCursor = False
        End Try
    End Function

    Private Sub FillTariffs(k_tariffs As NavetaTarifeTraseu)
        gridTarife.BeginUpdate()
        Try
            ' A product the route does not sell has no column.
            For Each k_column In gridTarife.Columns
                If k_column.Key = "plecare_oras" OrElse k_column.Key = "plecare_zona" OrElse
                   k_column.Key = "plecare" OrElse k_column.Key = "sosire" Then Continue For
                k_column.Visible = If(k_tariffs.Produse.Contains(k_column.Key), KBotColumnVisibility.Visible, KBotColumnVisibility.Hidden)
            Next
            For Each k_segment In k_tariffs.Segmente
                Dim k_row = gridTarife.AddRow()
                k_row("plecare_oras") = TownOf(k_segment.Plecare)
                k_row("plecare_zona") = AreaOf(k_segment.Plecare)
                k_row("plecare") = k_segment.Plecare
                k_row("sosire") = k_segment.Sosire
                For k_index As Integer = 0 To k_tariffs.Produse.Count - 1
                    ' No published price = an empty cell, never a zero.
                    Dim k_price = k_segment.Preturi(k_index)
                    If k_price.HasValue Then k_row(k_tariffs.Produse(k_index)) = CDec(k_price.Value) / 100D
                Next
            Next
        Finally
            gridTarife.EndUpdate()
        End Try
    End Sub

    ' Slice SC01-10: «Campina - Autogara» = town «Campina», area «Autogara». The first hyphen cuts, with or without spaces around it.
    Private Shared Function TownOf(k_text As String) As String
        Dim k_value = If(k_text, String.Empty)
        Dim k_cut = k_value.IndexOf("-"c)
        Return If(k_cut < 0, k_value, k_value.Substring(0, k_cut)).Trim()
    End Function

    ' Slice SC01-10: what follows the town; empty when the name has no hyphen.
    Private Shared Function AreaOf(k_text As String) As String
        Dim k_value = If(k_text, String.Empty)
        Dim k_cut = k_value.IndexOf("-"c)
        Return If(k_cut < 0, String.Empty, k_value.Substring(k_cut + 1).Trim())
    End Function

    ' UI boundary.
    Private Async Sub Tree_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs)
        Try
            If k_node Is Nothing OrElse e.Button <> MouseButtons.Left OrElse Not TypeOf k_node.Tag Is Date Then Return
            Dim k_date = DirectCast(k_node.Tag, Date)
            If k_date <> _month Then Await LoadRoutesAsync(k_date)
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(FindForm(), ex, "NavetaTarifeView.Tree_NodeMouseUp")
        End Try
    End Sub

    ' UI boundary.
    Private Async Sub GridRute_SelectionChanged(sender As Object, e As EventArgs) Handles gridRute.SelectionChanged
        Try
            If Not _filling Then Await LoadTariffsAsync(TryCast(gridRute.CurrentRow?.Tag, NavetaRuta))
        Catch ex As Exception
            If Not IsDisposed Then ArataEroarea(FindForm(), ex, "NavetaTarifeView.GridRute_SelectionChanged")
        End Try
    End Sub
End Class
