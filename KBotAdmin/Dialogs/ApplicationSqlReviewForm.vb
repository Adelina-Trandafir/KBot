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

    ''' <summary>SLICE-SQ01-09: `k_legend` (from <see cref="LegendOf"/>) is shown on the left, so the operator knows which Python
    ''' expression stands behind each label of the template; empty = the left side stays closed.</summary>
    Friend Shared Function TrialSql(p_owner As IWin32Window, p_text As String, p_explanation As String, k_legend As String) As String
        Using p_form As New ApplicationSqlReviewForm()
            p_form.Text = "SQL de probă"
            p_form.p_info.Text = p_explanation
            If k_legend.Length = 0 Then
                p_form.p_split.Panel1Collapsed = True
            Else
                p_form.p_beforeTitle.Text = "Etichete și expresia din Python"
                p_form.p_beforeBox.WordWrap = True   ' a long expression stays readable in the narrow side
                p_form.p_beforeBox.Text = k_legend
                AddHandler p_form.Shown, Sub(p_sender As Object, p_event As EventArgs) p_form.p_split.SplitterDistance = p_form.p_split.Width \ 3
            End If
            p_form.p_afterTitle.Visible = False
            p_form.p_afterBox.ReadOnly = False
            p_form.p_afterBox.Text = p_text
            p_form.p_accept.Text = "Continuă"
            AddHandler p_form.Shown, Sub(p_sender As Object, p_event As EventArgs) p_form.p_afterBox.Focus()
            If p_form.ShowDialog(p_owner) <> DialogResult.OK Then Return Nothing
            Return p_form.p_afterBox.Text
        End Using
    End Function

    ''' <summary>One line «{{LABEL}} = expression» for every labelled part of the template, each label once.</summary>
    Friend Shared Function LegendOf(k_entry As ApplicationSqlEntry) As String
        If k_entry.p_sql.p_parts Is Nothing Then Return String.Empty
        Return String.Join(Environment.NewLine, k_entry.p_sql.p_parts.
            Where(Function(k_part) k_part.p_kind <> "literal" AndAlso Not String.IsNullOrEmpty(k_part.p_placeholder) AndAlso
                Not String.IsNullOrEmpty(k_part.p_expression)).
            Select(Function(k_part) k_part.p_marker & " = " & ApplicationSqlSourcePatch.Normalize(k_part.p_expression).Replace(vbLf, " ")).
            Distinct(StringComparer.Ordinal))
    End Function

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
