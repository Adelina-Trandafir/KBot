Option Strict On
Imports System.Globalization

Friend Class ApplicationSqlReviewForm
    Private Sub New()
        InitializeComponent()
        Icon = AdminIcon.Value
    End Sub

    Friend Shared Function ConfirmPatch(p_owner As IWin32Window, p_entry As ApplicationSqlEntry, p_patch As ApplicationSqlSourcePatch) As Boolean
        Using p_form As New ApplicationSqlReviewForm()
            p_form.Text = "Diferență în fișierul local"
            p_form.p_info.Text = p_entry.p_source.p_path & " · linia " & p_patch.p_line.ToString(CultureInfo.InvariantCulture) &
                Environment.NewLine & p_entry.p_uses.Count.ToString(CultureInfo.InvariantCulture) &
                " apeluri indexate. Aplicarea salvează sursa și catalogul JSON."
            Dim p_before As String = ApplicationSqlSourcePatch.Normalize(p_patch.p_before)
            Dim p_after As String = ApplicationSqlSourcePatch.Normalize(p_patch.p_after)
            p_form.p_beforeBox.Text = p_before
            p_form.p_afterBox.Text = p_after
            p_form.MarkDifference(p_before, p_after)
            Return p_form.ShowDialog(p_owner) = DialogResult.OK
        End Using
    End Function

    ''' <summary>SLICE-ME23-16: with <paramref name="k_markers"/> a table above the statement says what every {{marker}} is and what
    ''' replaces it; the statement below is rebuilt from the template when a value changes.</summary>
    Friend Shared Function TrialSql(p_owner As IWin32Window, p_text As String, p_explanation As String,
                                    k_markers As IReadOnlyList(Of SqlMarkerInfo)) As String
        Using p_form As New ApplicationSqlReviewForm()
            p_form.Text = "SQL de probă"
            p_form.p_info.Text = p_explanation
            p_form.p_afterTitle.Visible = False
            p_form.p_afterBox.ReadOnly = False
            p_form.p_accept.Text = "Continuă"
            If k_markers Is Nothing OrElse k_markers.Count = 0 Then
                p_form.p_split.Panel1Collapsed = True
                p_form.p_afterBox.Text = p_text
            Else
                p_form.ShowMarkers(p_text, k_markers)
            End If
            AddHandler p_form.Shown, Sub(p_sender As Object, p_event As EventArgs) p_form.p_afterBox.Focus()
            If p_form.ShowDialog(p_owner) <> DialogResult.OK Then Return Nothing
            Return p_form.p_afterBox.Text
        End Using
    End Function

    Private _template As String = String.Empty

    Private Sub ShowMarkers(k_template As String, k_markers As IReadOnlyList(Of SqlMarkerInfo))
        _template = k_template
        ' table on top, statement below, in a larger window
        ClientSize = New Size(CInt(1320 * AppScaling.FactorFor(Me)), CInt(800 * AppScaling.FactorFor(Me)))
        p_split.Orientation = Orientation.Horizontal
        p_beforeBox.Visible = False
        p_beforeTitle.Text = "Ce se înlocuiește în interogare"
        dgvMarkers.Visible = True
        p_afterBox.WordWrap = True   ' the filled statement holds long pieces
        dgvMarkers.Column("value").ValueFormatter = Function(k_value) SqlMarkerInfo.Shown(ReplacementOf(k_value))
        For Each k_marker As SqlMarkerInfo In k_markers
            Dim k_row As KBotDataRow = dgvMarkers.AddRow()
            k_row.Tag = k_marker
            k_row("marker") = k_marker.p_marker
            k_row("value") = k_marker.p_value
            k_row("meaning") = k_marker.p_meaning & If(k_marker.p_known, String.Empty,
                " Valoarea NU s-a putut afla din cod: cea pusă aici e doar de umplutură.")
        Next
        ApplyMarkers()
        AddHandler Shown, Sub(p_sender As Object, p_event As EventArgs)
                              p_split.SplitterDistance = Math.Min(p_split.Height * 3 \ 5,
                                  CInt((70 + dgvMarkers.RowHeight * Math.Max(2, k_markers.Count)) * AppScaling.FactorFor(Me)))
                          End Sub
    End Sub

    Private Shared Function ReplacementOf(k_value As Object) As String
        Dim k_option As SqlMarkerOption = TryCast(k_value, SqlMarkerOption)
        If k_option IsNot Nothing Then Return k_option.p_value
        Dim k_text As String = If(TryCast(k_value, String), String.Empty)
        Return If(k_text = SqlMarkerInfo.EmptyText, String.Empty, k_text)
    End Function

    Private Sub ApplyMarkers()
        ' one pass over the template: «{k}» must not be found inside «{{k}}», nor a marker inside a value just put in
        Dim k_values As Dictionary(Of String, String) = dgvMarkers.Rows.ToDictionary(
            Function(k_row) DirectCast(k_row.Tag, SqlMarkerInfo).p_marker, Function(k_row) ReplacementOf(k_row("value")), StringComparer.Ordinal)
        p_afterBox.Text = ApplicationSqlReplacements.p_markerPattern.Replace(_template,
            Function(k_match) If(k_values.ContainsKey(k_match.Value), k_values(k_match.Value), k_match.Value))
    End Sub

    Private Sub DgvMarkers_ComboItemsRequested(k_sender As Object, e As KBotComboItemsEventArgs) Handles dgvMarkers.ComboItemsRequested
        Try
            e.Items = DirectCast(dgvMarkers.Rows(e.RowIndex).Tag, SqlMarkerInfo).p_options.Cast(Of Object)().ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("ApplicationSqlReviewForm.DgvMarkers_ComboItemsRequested", ex)
        End Try
    End Sub

    Private Sub DgvMarkers_CellValueChanged(k_sender As Object, e As KBotCellValueEventArgs) Handles dgvMarkers.CellValueChanged
        Try
            ApplyMarkers()
        Catch ex As Exception
            GlobalErrorLog.Write("ApplicationSqlReviewForm.DgvMarkers_CellValueChanged", ex)
        End Try
    End Sub

    Private Sub MarkDifference(p_before As String, p_after As String)
        Dim p_shared As Integer = Math.Min(p_before.Length, p_after.Length)
        Dim p_prefix As Integer = 0
        While p_prefix < p_shared AndAlso p_before(p_prefix) = p_after(p_prefix)
            p_prefix += 1
        End While
        Dim p_suffix As Integer = 0
        While p_suffix < p_shared - p_prefix AndAlso p_before(p_before.Length - p_suffix - 1) = p_after(p_after.Length - p_suffix - 1)
            p_suffix += 1
        End While
        SelectChange(p_beforeBox, p_prefix, p_before.Length - p_prefix - p_suffix)
        SelectChange(p_afterBox, p_prefix, p_after.Length - p_prefix - p_suffix)
    End Sub

    Private Shared Sub SelectChange(p_editor As KBotSqlBox, p_start As Integer, p_length As Integer)
        p_editor.HideSelection = False
        p_editor.Select(p_start, p_length)
        p_editor.ScrollToCaret()
    End Sub
End Class
