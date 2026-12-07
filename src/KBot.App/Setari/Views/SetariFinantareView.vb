Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' «Finantare.Org» (slices ORG0-01 / ORG0-02, operator 04.12.2026): the account of the unit on finantare.org (e-mail + password; the
''' table lives on the unit's database, the password is kept encrypted by the server and is never shown again), and the history of the
''' budget versions. «Descarcă bugetele» first saves what earlier runs left on disk, then runs the robot, which brings every dated
''' version neither saved nor on disk (the first time: all of them). Only the unit's own budget is taken;
''' each one is saved whole, its lines linked to the nomenclator by key, and the history is shown as a tree
''' (version &gt; budget block &gt; expenses or revenues &gt; line). The source chosen in the title bar plays no part.
''' </summary>
Public Class SetariFinantareView
    Implements ISetariView, IThemedContainer

    Private ReadOnly _api As IApiClient
    ' Slice 0097-16: every server call goes through it, so an expired session is renewed and the call repeated.
    Private ReadOnly _gate As ReauthGate
    Private _dirty As Boolean
    Private _filling As Boolean
    Private _loading As Boolean
    Private _running As Boolean
    Private _hasPassword As Boolean
    Private _saved As Boolean

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged

    Public Sub New(k_api As IApiClient, Optional k_gate As ReauthGate = Nothing)
        ArgumentNullException.ThrowIfNull(k_api)
        InitializeComponent()
        _api = k_api
        _gate = If(k_gate, ReauthGate.Direct)
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "finantare"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Try
            If _running Then
                KBotMessage.Show(FindForm(), "Robotul Finantare.Org lucrează încă. Așteaptă să se termine, apoi închide fereastra.",
                                 "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return False
            End If
            If Not _dirty Then Return True
            Return KBotMessage.Show(FindForm(), "Contul Finantare.Org are modificări nesalvate. Închizi fără să le salvezi?",
                                    "Finantare.Org", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.CanClose", ex)
            Return True
        End Try
    End Function

    Public Sub Activated() Implements ISetariView.Activated
        Try
            If _dirty OrElse _running Then Return   ' mid-edit or mid-run: do not reload under the operator
            LoadPageAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.Activated", ex)
        End Try
    End Sub

    ' ---- the account and the saved history -----------------------------------------------------------

    ' UI boundary (async Sub): logs and tells the status band; never throws.
    Private Async Sub LoadPageAsync()
        If _loading Then Return
        _loading = True
        Try
            RaiseEvent BusyChanged(True)
            UpdateButtons()
            Dim k_fin As IFinantareApi = RequireApi()
            Dim k_cont As FinantareCont = Await _gate.RunAsync(Function() k_fin.GetFinantareContAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _filling = True
            Try
                txtEmail.Text = k_cont.Email
                txtParola.Text = String.Empty
            Finally
                _filling = False
            End Try
            _hasPassword = k_cont.AreParola
            _saved = k_cont.Configurat
            _dirty = False
            Dim k_account As String = If(k_cont.Configurat,
                                         If(k_cont.AreParola, "Contul este salvat (parola nu se afișează).", "Contul are e-mail, dar nu și parolă."),
                                         "Contul nu este salvat încă.")
            RaiseEvent StatusChanged(k_account)
            Dim k_history As FinantareIstoric = Await _gate.RunAsync(Function() k_fin.GetFinantareBugeteAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            FillTree(k_history.Bugete)
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariFinantareView.LoadPageAsync", ex)
            RaiseEvent StatusChanged(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.LoadPageAsync", ex)
            RaiseEvent StatusChanged("Pagina Finantare.Org nu a putut fi citită. Detalii în jurnalul de erori.")
        Finally
            _loading = False
            _filling = False
            If Not IsDisposed Then
                UpdateButtons()
                RaiseEvent BusyChanged(False)
            End If
        End Try
    End Sub

    Private Sub Field_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged, txtParola.TextChanged
        Try
            If _filling Then Return
            _dirty = True
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.Field_TextChanged", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): logs and tells the status band; never throws.
    Private Async Sub BtnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            Dim k_email As String = txtEmail.Text.Trim()
            If k_email.Length = 0 Then
                KBotMessage.Show(FindForm(), "Scrie e-mailul contului.", "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEmail.Focus()
                Return
            End If
            If txtParola.Text.Length = 0 AndAlso Not _hasPassword Then
                KBotMessage.Show(FindForm(), "Scrie parola contului: încă nu este salvată nici una.", "Finantare.Org",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtParola.Focus()
                Return
            End If
            RaiseEvent BusyChanged(True)
            Await _gate.RunAsync(Function() RequireApi().SalveazaFinantareContAsync(k_email, txtParola.Text, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _filling = True
            Try
                If txtParola.Text.Length > 0 Then _hasPassword = True
                txtParola.Text = String.Empty
            Finally
                _filling = False
            End Try
            _saved = True
            _dirty = False
            UpdateButtons()
            RaiseEvent StatusChanged("Contul Finantare.Org a fost salvat.")
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariFinantareView.BtnSalveaza_Click", ex)
            RaiseEvent StatusChanged(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.BtnSalveaza_Click", ex)
            RaiseEvent StatusChanged("Contul nu a putut fi salvat: " & ex.Message)
        Finally
            If Not IsDisposed Then RaiseEvent BusyChanged(False)
        End Try
    End Sub

    ' ---- the robot -----------------------------------------------------------------------------------

    ' UI boundary (async Sub): logs and tells the operator; never throws.
    Private Async Sub BtnDescarca_Click(sender As Object, e As EventArgs) Handles btnDescarca.Click
        If _running Then Return
        Try
            If _dirty OrElse Not _saved OrElse Not _hasPassword Then
                KBotMessage.Show(FindForm(), "Salvează întâi contul (e-mail și parolă): robotul îl citește de pe server.",
                                 "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            _running = True
            UpdateButtons()
            RaiseEvent BusyChanged(True)
            Dim k_fin As IFinantareApi = RequireApi()
            ' Read first: it says what is saved and whose budgets this unit takes, and it fails before anything when the tables are missing.
            Dim k_before As FinantareIstoric = Await _gate.RunAsync(Function() k_fin.GetFinantareBugeteAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            If k_before.CuiUnitate.Length = 0 Then
                ShowFailure("Unitatea nu are cod fiscal în datele ei, deci nu se poate verifica al cui este bugetul.")
                Return
            End If
            Dim k_known As New HashSet(Of Integer)(k_before.Bugete.Select(Function(k_b) k_b.IdFinantare))

            ' Message -> the versions refused with it: the same missing classification usually stops several of them.
            Dim k_refused As New Dictionary(Of String, List(Of String))(StringComparer.Ordinal)
            Dim k_local As List(Of FinantareVersiune) = FinantareBugetRobot.LocalVersions(k_before.CuiUnitate, k_known)
            Dim k_new As Integer = Await SaveVersionsAsync(k_fin, k_local, k_refused).ConfigureAwait(True)
            If IsDisposed Then Return
            ' What is on disk is not asked from the site again, saved or refused.
            k_known.UnionWith(k_local.Select(Function(k_x) k_x.IdFinantare))

            RaiseEvent StatusChanged(If(k_known.Count = 0,
                                        "Robotul lucrează pe finantare.org: aduce toate versiunile de buget...",
                                        "Robotul lucrează pe finantare.org: aduce versiunile noi..."))
            Dim k_status As Action(Of String) = Sub(k_text As String)
                                                    If IsDisposed OrElse Not IsHandleCreated Then Return
                                                    BeginInvoke(Sub() RaiseEvent StatusChanged(k_text))
                                                End Sub
            Dim k_problems As New List(Of String)()
            Dim k_run As FinantareDescarcare = Nothing
            ' A robot that fails must not hide what was just saved from disk.
            Try
                k_run = Await FinantareBugetRobot.DownloadAsync(k_fin, k_known, k_before.CuiUnitate, k_status,
                                                                CancellationToken.None).ConfigureAwait(True)
            Catch ex As Exception
                GlobalErrorLog.Write("SetariFinantareView.BtnDescarca_Click.Robot", ex)
                k_problems.Add(ex.Message)
            End Try
            If IsDisposed Then Return
            Dim k_downloaded As Integer = 0
            If k_run IsNot Nothing Then
                k_downloaded = k_run.Versiuni.Count
                If k_run.Eroare.Length > 0 Then k_problems.Add(k_run.Eroare)
                k_new += Await SaveVersionsAsync(k_fin, k_run.Versiuni, k_refused).ConfigureAwait(True)
                If IsDisposed Then Return
            End If

            Dim k_after As FinantareIstoric = Await _gate.RunAsync(Function() k_fin.GetFinantareBugeteAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            FillTree(k_after.Bugete)

            Dim k_summary As String = If(k_local.Count + k_downloaded = 0,
                                         If(k_run Is Nothing, "Nu s-a salvat nicio versiune de buget.", "Nu sunt versiuni noi de buget."),
                                         $"Versiuni salvate acum: {k_new}. Descărcate acum: {k_downloaded}; luate din fișierele de pe acest calculator: {k_local.Count}.")
            For Each k_pair In k_refused
                k_problems.Add(String.Join(", ", k_pair.Value) & vbLf & k_pair.Key)
            Next
            RaiseEvent StatusChanged(k_summary)
            If k_problems.Count > 0 Then
                KBotMessage.Show(FindForm(), k_summary & vbLf & vbLf & String.Join(vbLf & vbLf, k_problems), "Finantare.Org",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariFinantareView.BtnDescarca_Click", ex)
            ShowFailure(ex.Message)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.BtnDescarca_Click", ex)
            ShowFailure("Bugetele nu au putut fi descărcate: " & ex.Message)
        Finally
            _running = False
            If Not IsDisposed Then
                UpdateButtons()
                RaiseEvent BusyChanged(False)
            End If
        End Try
    End Sub

    ' Saves the downloaded versions one by one; one that cannot be saved does not stop the others. Returns how many were written.
    Private Async Function SaveVersionsAsync(k_fin As IFinantareApi, k_versions As IReadOnlyList(Of FinantareVersiune),
                                             k_refused As Dictionary(Of String, List(Of String))) As Task(Of Integer)
        Dim k_new As Integer = 0
        For k_i As Integer = 0 To k_versions.Count - 1
            Dim k_version As FinantareVersiune = k_versions(k_i)
            If IsDisposed Then Return k_new
            RaiseEvent StatusChanged($"Salvez versiunea {k_i + 1} din {k_versions.Count}: {k_version.Denumire}...")
            Dim k_why As String = Nothing
            Try
                Dim k_doc As F1103Document = F1103Reader.ReadFile(k_version.Fisier)
                If Await _gate.RunAsync(Function() k_fin.SalveazaFinantareBugetAsync(k_version, k_doc, CancellationToken.None)).ConfigureAwait(True) Then k_new += 1
            Catch ex As ApiException
                GlobalErrorLog.Write("SetariFinantareView.SaveVersionsAsync", ex)
                k_why = ex.Message
            Catch ex As Exception
                GlobalErrorLog.Write("SetariFinantareView.SaveVersionsAsync", ex)
                k_why = "Versiunea nu a putut fi citită sau salvată: " & ex.Message
            End Try
            If k_why Is Nothing Then Continue For
            Dim k_names As List(Of String) = Nothing
            If Not k_refused.TryGetValue(k_why, k_names) Then
                k_names = New List(Of String)()
                k_refused(k_why) = k_names
            End If
            k_names.Add($"«{k_version.Denumire}» ({k_version.DataText})")
        Next
        Return k_new
    End Function

    Private Sub ShowFailure(k_text As String)
        If IsDisposed Then Return
        RaiseEvent StatusChanged(k_text)
        KBotMessage.Show(FindForm(), k_text, "Finantare.Org", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ' ---- the tree ------------------------------------------------------------------------------------

    ' Version > budget block (sector+source, program) > expenses or revenues > functional code > line. The figure at the right is
    ' the first-year credit (an 0), summed upwards only inside expenses or inside revenues: the two are never added together.
    ' Caption = «code ~~~ text ~~~ figure».
    Private Sub FillTree(k_history As IReadOnlyList(Of FinantareBugetSalvat))
        tree.Clear()
        lblIstoric.Text = If(k_history.Count = 0, "Nicio versiune de buget păstrată încă.", $"Versiuni de buget păstrate: {k_history.Count}")
        Dim k_v As Integer = 0
        For Each k_b As FinantareBugetSalvat In k_history
            k_v += 1
            Dim k_text As String = $"{Esc(k_b.Denumire)} — buget {TipText(k_b.TipBug)} {k_b.An}, luna {Esc(k_b.LunaR)}"
            Dim k_root As AdvancedTreeControl.TreeItem = tree.AddItem($"V{k_v}", $"{Esc(k_b.DataText)}~~~{k_text}~~~ ", pExpanded:=(k_v = 1))
            k_root.Bold = True
            Dim k_n As Integer = 0
            For Each k_block In k_b.Linii.GroupBy(Function(k_l) (k_l.SursaSector, k_l.CodProgBug, k_l.Sect)).
                                          OrderBy(Function(k_g) k_g.Key.SursaSector, StringComparer.Ordinal)
                k_n += 1
                Dim k_blockText As String = $"program {Esc(k_block.Key.CodProgBug)}" &
                                            If(k_block.Key.Sect.Length > 0, $", sect {Esc(k_block.Key.Sect)}", String.Empty)
                Dim k_blockKey As String = $"V{k_v}|B{k_n}"
                Dim k_blockNode As AdvancedTreeControl.TreeItem = tree.AddItem(k_blockKey, $"{Esc(k_block.Key.SursaSector)}~~~{k_blockText}~~~ ",
                                                                               k_root, pExpanded:=True)
                k_blockNode.Bold = True
                AddExpenses(k_blockNode, k_blockKey, k_block.Where(Function(k_l) Not k_l.Venit).ToList())
                AddRevenues(k_blockNode, k_blockKey, k_block.Where(Function(k_l) k_l.Venit).ToList())
            Next
        Next
        tree.Invalidate()
    End Sub

    Private Sub AddExpenses(k_parent As AdvancedTreeControl.TreeItem, k_parentKey As String, k_lines As List(Of FinantareBugetLinie))
        If k_lines.Count = 0 Then Return
        Dim k_key As String = k_parentKey & "|C"
        Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(k_key, $"~~~Cheltuieli~~~{Money(SumAn0(k_lines))}", k_parent, pExpanded:=True)
        Dim k_g As Integer = 0
        For Each k_group In k_lines.GroupBy(Function(k_l) k_l.CodFunctional).OrderBy(Function(k_x) k_x.Key, StringComparer.Ordinal)
            k_g += 1
            Dim k_groupKey As String = $"{k_key}|{k_g}"
            Dim k_groupNode As AdvancedTreeControl.TreeItem = tree.AddItem(k_groupKey,
                $"{Esc(k_group.Key)}~~~clasificația funcțională~~~{Money(SumAn0(k_group))}", k_node)
            Dim k_n As Integer = 0
            For Each k_line As FinantareBugetLinie In k_group.OrderBy(Function(k_x) k_x.CodEconomic, StringComparer.Ordinal)
                k_n += 1
                AddLine(k_groupNode, $"{k_groupKey}|{k_n}", k_line.CodEconomic, k_line)
            Next
        Next
    End Sub

    Private Sub AddRevenues(k_parent As AdvancedTreeControl.TreeItem, k_parentKey As String, k_lines As List(Of FinantareBugetLinie))
        If k_lines.Count = 0 Then Return
        Dim k_key As String = k_parentKey & "|V"
        Dim k_node As AdvancedTreeControl.TreeItem = tree.AddItem(k_key, $"~~~Venituri~~~{Money(SumAn0(k_lines))}", k_parent, pExpanded:=True)
        Dim k_n As Integer = 0
        For Each k_line As FinantareBugetLinie In k_lines.OrderBy(Function(k_x) k_x.CodFunctional, StringComparer.Ordinal)
            k_n += 1
            AddLine(k_node, $"{k_key}|{k_n}", k_line.CodFunctional, k_line)
        Next
    End Sub

    Private Sub AddLine(k_parent As AdvancedTreeControl.TreeItem, k_key As String, k_code As String, k_line As FinantareBugetLinie)
        Dim k_text As String = $"{Esc(k_line.Denumire)} — an 1: {Money(k_line.CbAn1)}, an 2: {Money(k_line.CbAn2)}, an 3: {Money(k_line.CbAn3)}; angajamente an 0: {Money(k_line.CaAn0)}"
        Dim k_leaf As AdvancedTreeControl.TreeItem = tree.AddItem(k_key, $"{Esc(k_code)}~~~{k_text}~~~{Money(k_line.CbAn0)}", k_parent)
        k_leaf.Tooltip = $"{k_line.SursaSector} {k_line.CodFunctional} {k_line.CodEconomic}".TrimEnd() & vbLf &
                         k_line.Denumire & vbLf &
                         $"Credite bugetare: an 0 {Money(k_line.CbAn0)}, an 1 {Money(k_line.CbAn1)}, an 2 {Money(k_line.CbAn2)}, an 3 {Money(k_line.CbAn3)}, ulterior {Money(k_line.CbAnUlt)}" & vbLf &
                         $"Angajamente an 0: {Money(k_line.CaAn0)} (limită {Money(k_line.LimitaCaAn0)})"
    End Sub

    Private Shared Function SumAn0(k_lines As IEnumerable(Of FinantareBugetLinie)) As Decimal?
        Dim k_has As Boolean = False
        Dim k_sum As Decimal = 0D
        For Each k_l As FinantareBugetLinie In k_lines
            If k_l.CbAn0.HasValue Then
                k_has = True
                k_sum += k_l.CbAn0.Value
            End If
        Next
        Return If(k_has, k_sum, CType(Nothing, Decimal?))
    End Function

    ' A missing amount is shown as «-», never as 0 (the file did not say 0).
    Private Shared Function Money(k_value As Decimal?) As String
        Return If(k_value.HasValue, k_value.Value.ToString("N2", CultureInfo.CurrentCulture), "-")
    End Function

    Private Shared Function TipText(k_tip As String) As String
        Select Case k_tip
            Case "P" : Return "inițial (P)"
            Case "M" : Return "(M)"
            Case "I" : Return "inițial (I)"
            Case "R" : Return "rectificat (R)"
            Case Else : Return k_tip
        End Select
    End Function

    Private Shared Function Esc(k_text As String) As String
        Return If(k_text, String.Empty).Replace("<", "‹").Replace(">", "›").Replace("~~~", "~ ~ ~")
    End Function

    ' ---- state of the controls -------------------------------------------------------------------------

    Private Sub UpdateButtons()
        btnSalveaza.Enabled = _dirty AndAlso Not _loading AndAlso Not _running
        btnDescarca.Enabled = Not _running AndAlso Not _loading
        txtEmail.Enabled = Not _running
        txtParola.Enabled = Not _running
    End Sub

    Private Function RequireApi() As IFinantareApi
        Dim k_fin As IFinantareApi = TryCast(_api, IFinantareApi)
        If k_fin Is Nothing Then Throw New InvalidOperationException("The API client does not implement IFinantareApi.")
        Return k_fin
    End Function

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            splitPagina.BackColor = scheme.PanelBack()
            tlyTop.BackColor = scheme.PanelBack()
            tlyCont.BackColor = scheme.PanelBack()
            tlyButoane.BackColor = scheme.PanelBack()
            lblTitlu.ForeColor = p.TextColor
            lblTitlu.BackColor = Color.Transparent
            lblHint.ForeColor = p.TextDimColor
            lblHint.BackColor = Color.Transparent
            lblEmail.ForeColor = p.TextColor
            lblEmail.BackColor = Color.Transparent
            lblParola.ForeColor = p.TextColor
            lblParola.BackColor = Color.Transparent
            lblIstoric.ForeColor = p.TextDimColor
            lblIstoric.BackColor = Color.Transparent
            ButtonStyles.ApplySecondary(btnDescarca, scheme)
            ButtonStyles.ApplyPrimary(btnSalveaza, scheme)
            txtEmail.ApplyTheme(scheme)
            txtParola.ApplyTheme(scheme)
            tree.ApplyTheme(scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariFinantareView.ApplyTheme", ex)
        End Try
    End Sub

End Class
