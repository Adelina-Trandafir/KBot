Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV03-06: the tree of the saved pay rolls (the tree of the Access form Salarii2019): form -> month -> pay roll -> Angajamente, Retineri,
' Plata Card, Numerar. The icon on the right says how much is booked; the states come from the server.
Partial Public Class SalariiPage

    ' What a node stands for: a pay roll (or one of its four kinds), else a form or a month.
    Private NotInheritable Class NodSalarii
        Public Property ClsfF As String = String.Empty
        Public Property IdStat As Integer?
        ' The kind (ANG, VA, PC, PN) of a node under a pay roll; empty for the others.
        Public Property Fel As String = String.Empty
    End Class

    Private Shared ReadOnly _months As String() = {"Ianuarie", "Februarie", "Martie", "Aprilie", "Mai", "Iunie", "Iulie", "August",
                                                   "Septembrie", "Octombrie", "Noiembrie", "Decembrie"}

    Private ReadOnly _noduri As New Dictionary(Of String, AdvancedTreeControl.TreeItem)(StringComparer.Ordinal)
    Private ReadOnly _noduriStat As New Dictionary(Of Integer, AdvancedTreeControl.TreeItem)()
    Private _icons As Dictionary(Of String, Image)

    ' The subchapter as Access shows it: 650402 -> «04.02».
    Friend Shared Function FormCode(k_clsff As String) As String
        If k_clsff Is Nothing OrElse k_clsff.Length <> 6 Then Return If(k_clsff, String.Empty)
        Return k_clsff.Substring(2, 2) & "." & k_clsff.Substring(4, 2)
    End Function

    Friend Shared Function FormCaption(k_clsff As String, k_denumire As String) As String
        Return If(String.IsNullOrWhiteSpace(k_denumire), FormCode(k_clsff), $"{FormCode(k_clsff)} - {k_denumire}")
    End Function

    Private Shared Function MonthCaption(k_month As Integer, k_year As Integer) As String
        Dim k_name As String = If(k_month >= 1 AndAlso k_month <= 12, _months(k_month - 1), k_month.ToString("00", CultureInfo.InvariantCulture))
        Return $"{k_name} {k_year.ToString(CultureInfo.InvariantCulture)}"
    End Function

    ' A text from the data, safe inside the mini-html of a node caption.
    Private Shared Function Plain(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    ' The resources give a new bitmap at every read: each icon is read once.
    Private Function Icon(k_name As String) As Image
        If _icons Is Nothing Then
            _icons = New Dictionary(Of String, Image)(StringComparer.Ordinal) From {
                {"folder", My.Resources.Resources.folder_open}, {"ANG", My.Resources.Resources.Ang}, {"plus", My.Resources.Resources.plus_green},
                {"VA", My.Resources.Resources.retineri}, {"PC", My.Resources.Resources.card},
                {"PN", My.Resources.Resources.numerar}, {"nimic", My.Resources.Resources.FX_BLUE_16}, {"tot", My.Resources.Resources.FX_GREEN_16},
                {"partial", My.Resources.Resources.FX_ORANGE_16}, {"diferit", My.Resources.Resources.FX_RED_16}}
        End If
        Dim k_image As Image = Nothing
        Return If(_icons.TryGetValue(k_name, k_image), k_image, Nothing)
    End Function

    ' The tree again from what the server gave. What was open stays open; with one form only, it is open (as Access).
    Private Sub BuildTree()
        Dim k_open As New HashSet(Of String)(_noduri.Where(Function(k_p) k_p.Value.Expanded).Select(Function(k_p) k_p.Key), StringComparer.Ordinal)
        treeState.Clear()
        _noduri.Clear()
        _noduriStat.Clear()
        If _context Is Nothing Then Return
        ' The order is the server's: form, then the newest month first.
        Dim k_forms As List(Of IGrouping(Of String, SalariiStatArbore)) = _context.State.GroupBy(Function(k_s) k_s.Antet.ClsfF).ToList()
        For Each k_form As IGrouping(Of String, SalariiStatArbore) In k_forms
            Dim k_formKey As String = "F|" & k_form.Key
            Dim k_formNode As AdvancedTreeControl.TreeItem = AddNode(
                k_formKey, Plain(FormCaption(k_form.Key, k_form.First().FormaDenumire)), Nothing, Icon("folder"), Nothing,
                k_forms.Count = 1 OrElse k_open.Contains(k_formKey), New NodSalarii() With {.ClsfF = k_form.Key})
            k_formNode.Bold = True
            For Each k_month In k_form.GroupBy(Function(k_s) (k_s.Antet.An, k_s.Antet.Luna))
                Dim k_monthKey As String = String.Format(CultureInfo.InvariantCulture, "T|{0}|{1}|{2}", k_form.Key, k_month.Key.An, k_month.Key.Luna)
                Dim k_monthNode As AdvancedTreeControl.TreeItem = AddNode(
                    k_monthKey, MonthCaption(k_month.Key.Luna, k_month.Key.An), k_formNode, Icon("folder"), Nothing,
                    k_open.Contains(k_monthKey), New NodSalarii() With {.ClsfF = k_form.Key})
                k_monthNode.Bold = True
                For Each k_entry As SalariiStatArbore In k_month
                    AddStat(k_entry, k_monthNode, k_open)
                Next
            Next
        Next
        SyncSelection()
        treeState.Invalidate()
    End Sub

    Private Function AddNode(k_key As String, k_caption As String, k_parent As AdvancedTreeControl.TreeItem, k_left As Image, k_right As Image,
                             k_expanded As Boolean, k_data As NodSalarii) As AdvancedTreeControl.TreeItem
        Dim k_node As AdvancedTreeControl.TreeItem = treeState.AddItem(
            k_key, k_caption, k_parent, pLeftIconClosed:=k_left, pLeftIconOpen:=k_left, pRightIcon:=k_right, pExpanded:=k_expanded)
        k_node.Tag = k_data
        _noduri(k_key) = k_node
        Return k_node
    End Function

    Private Sub AddStat(k_entry As SalariiStatArbore, k_parent As AdvancedTreeControl.TreeItem, k_open As HashSet(Of String))
        Dim k_header As SalariiAntet = k_entry.Antet
        Dim k_id As Integer = k_header.IdStat.GetValueOrDefault()
        Dim k_key As String = "S|" & k_id.ToString(CultureInfo.InvariantCulture)
        Dim k_text As String = If(k_header.Explicatie.Length > 15, k_header.Explicatie.Substring(0, 15), k_header.Explicatie).ToUpper(_romanian)
        Dim k_node As AdvancedTreeControl.TreeItem = AddNode(
            k_key, Plain(k_text) & "~~~" & Figure(k_entry.Ang, k_header.Zecimale), k_parent, Icon("folder"), Icon(k_entry.Stare),
            k_open.Contains(k_key), New NodSalarii() With {.ClsfF = k_header.ClsfF, .IdStat = k_id})
        k_node.Bold = True
        If k_entry.Diferit Then
            k_node.NodeForeColor = ThemeManager.Current.Palette.ErrorColor
            k_node.Tooltip = "Există diferențe între Angajamente și Plăți!"
        End If
        _noduriStat(k_id) = k_node
        AddKind(k_entry, k_node, "ANG", "Angajamente", k_entry.Ang)
        AddKind(k_entry, k_node, FelVa, "Rețineri", k_entry.Va)
        AddKind(k_entry, k_node, FelPc, "Plată Card", k_entry.Pc)
        If k_entry.ArePn Then AddKind(k_entry, k_node, FelPn, "Numerar", k_entry.Pn)
    End Sub

    Private Sub AddKind(k_entry As SalariiStatArbore, k_parent As AdvancedTreeControl.TreeItem, k_kind As String, k_caption As String,
                        k_amount As Decimal)
        Dim k_header As SalariiAntet = k_entry.Antet
        Dim k_state As String = Nothing
        If Not k_entry.Frunze.TryGetValue(k_kind, k_state) Then Throw New ArgumentException($"The tree has no state for the kind '{k_kind}'.")
        Dim k_node As AdvancedTreeControl.TreeItem = AddNode(
            String.Format(CultureInfo.InvariantCulture, "L|{0}|{1}", k_header.IdStat.GetValueOrDefault(), k_kind),
            k_caption & "~~~" & Figure(k_amount, k_header.Zecimale), k_parent, Icon(k_kind), Icon(k_state), False,
            New NodSalarii() With {.ClsfF = k_header.ClsfF, .IdStat = k_header.IdStat, .Fel = k_kind})
        k_node.Tooltip = Plain(k_header.Explicatie)
    End Sub

    Private Shared Function Figure(k_value As Decimal, k_decimals As Integer) As String
        Return k_value.ToString("N" & k_decimals.ToString(CultureInfo.InvariantCulture), _romanian)
    End Function

    ' The node of what is on the right: the kind whose operations are shown, else the saved pay roll; Nothing = none (nothing, or a new pay roll).
    Private Function CurrentNode() As AdvancedTreeControl.TreeItem
        Dim k_node As AdvancedTreeControl.TreeItem = Nothing
        If InOperations Then
            _noduri.TryGetValue(String.Format(CultureInfo.InvariantCulture, "L|{0}|{1}", _opStat.Value, _opKind), k_node)
        ElseIf _stat IsNot Nothing AndAlso _stat.Antet.IdStat.HasValue Then
            _noduriStat.TryGetValue(_stat.Antet.IdStat.Value, k_node)
        End If
        Return k_node
    End Function

    Private Sub SyncSelection()
        Dim k_node As AdvancedTreeControl.TreeItem = CurrentNode()
        If k_node IsNot Nothing Then
            treeState.SelectAndReveal(k_node)
        Else
            treeState.SelectedNode = Nothing
        End If
    End Sub

    ' The form a new pay roll starts on: that of the selected node, else that of the pay roll on screen.
    Private Function ChosenForm() As String
        Dim k_data As NodSalarii = TryCast(treeState.SelectedNode?.Tag, NodSalarii)
        If k_data IsNot Nothing Then Return k_data.ClsfF
        Return If(_stat Is Nothing, String.Empty, _stat.Antet.ClsfF)
    End Function

    ' UI boundary (event handler). A click on a pay roll opens it; on a form or a month it only opens or closes the folder (the tree does that);
    ' on a kind of a pay roll it opens the pay roll with that kind under the top grid.
    Private Async Sub TreeState_NodeMouseUp(k_node As AdvancedTreeControl.TreeItem, e As MouseEventArgs) Handles treeState.NodeMouseUp
        Try
            If Not _bound OrElse _busy OrElse k_node Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            ' The tree also raises this while the button is still down, for a press on the +/- sign: that only opens or closes the node.
            If (Control.MouseButtons And MouseButtons.Left) = MouseButtons.Left Then
                treeState.SelectedNode = CurrentNode()   ' no scrolling under the pressed mouse
                Return
            End If
            Dim k_data As NodSalarii = TryCast(k_node.Tag, NodSalarii)
            If k_data Is Nothing OrElse Not k_data.IdStat.HasValue Then Return
            If k_data.Fel.Length > 0 AndAlso OperationsViewEnabled Then
                Await OpenOperationsAsync(k_data.IdStat.Value, k_data.Fel).ConfigureAwait(True)
                Return
            End If
            Await OpenFromTreeAsync(k_data.IdStat.Value).ConfigureAwait(True)
            If IsDisposed OrElse k_data.Fel.Length = 0 OrElse SavedStat().GetValueOrDefault() <> k_data.IdStat.Value Then Return
            If String.Equals(k_data.Fel, KindAng, StringComparison.Ordinal) Then
                If gridAng.Enabled Then gridAng.Focus()
            Else
                gridLinii.CommitPendingEdit()
                ShowFel(k_data.Fel)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiPage.TreeState_NodeMouseUp", ex)
        End Try
    End Sub

    Private Async Function OpenFromTreeAsync(k_idStat As Integer) As Task
        If _stat IsNot Nothing AndAlso _stat.Antet.IdStat.GetValueOrDefault() = k_idStat Then Return
        FlushTyped()
        If Not Await CommitAsync().ConfigureAwait(True) Then
            SyncSelection()
            Return
        End If
        If Not IsDisposed Then Await OpenStatAsync(k_idStat).ConfigureAwait(True)
    End Function

End Class
