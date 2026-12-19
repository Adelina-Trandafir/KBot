Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

''' <summary>
''' «Semnare DDF» (slice 0124-05, operator 30.10.2026): which role signs section A of a DDF created in K-BOT, per compartment. The
''' table lives on the unit's database (<c>FX_DDF_COMP_ROL</c>); the server sets <c>DeSemnat</c> of a new revision from it. The lines are the
''' compartments the unit's documents use (so a name is picked, never typed and misspelt) plus the ones already in the table. Read and
''' written together by «Salvează»; nothing changes before that.
''' </summary>
Public Class SetariSemnareDdfView
    Implements ISetariView, IThemedContainer

    Private Const COL_COMP As String = "comp"
    Private Const COL_ROL As String = "rol"
    Private Const COL_TITULAR As String = "titular"
    Private Const COL_VARIANTA As String = "varianta"
    Private Const COL_NUMAR As String = "numar"
    Private Const COL_MACHETA As String = "macheta"
    Friend Const KeyReincarca As String = "setari_semnare_reincarca"

    ' Slice PDF01-03: the two graphics of the CFPP signature (the number is what the server stores); NeSetata = none chosen.
    Private Const NeSetata As String = "(nesetat)"
    Private Const Varianta1 As String = "1 — Grafică integrală"
    Private Const Varianta2 As String = "2 — Grafică și semnătură Adobe"

    ' The combo's entry for «no role»: the compartment stays out of the table and a document of it cannot be generated.
    Private Const FaraRol As String = "(niciun rol)"

    Private ReadOnly _api As IApiClient
    Private ReadOnly _gate As ReauthGate   ' slice 0097-16
    Private ReadOnly _session As SessionContext   ' slice PDF01-03: the unit name of the signature window; Nothing in the designer
    Private _dirty As Boolean
    Private _filling As Boolean
    Private _loading As Boolean
    Private _saving As Boolean
    Private _warnedOldServer As Boolean

    Public Event StatusChanged(text As String) Implements ISetariView.StatusChanged
    Public Event BusyChanged(busy As Boolean) Implements ISetariView.BusyChanged
    ''' <summary>The state of the ribbon buttons «Salvare» and «Reincarca» changed (the page has them in the ribbon, not on itself).</summary>
    Public Event RibbonStateChanged As EventHandler

    Public Sub New(api As IApiClient, Optional k_gate As ReauthGate = Nothing, Optional k_session As SessionContext = Nothing)
        ArgumentNullException.ThrowIfNull(api)
        InitializeComponent()
        _api = api
        _session = k_session
        _gate = If(k_gate, ReauthGate.Direct)
    End Sub

    Public ReadOnly Property ViewKey As String Implements ISetariView.ViewKey
        Get
            Return "semnareddf"
        End Get
    End Property

    Public Function CanClose() As Boolean Implements ISetariView.CanClose
        Try
            If Not _dirty Then Return True
            Return KBotMessage.Show(FindForm(),
                "Rolurile compartimentelor au modificări nesalvate. Închizi fără să le salvezi?",
                "Semnare DDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.CanClose", ex)
            Return True
        End Try
    End Function

    Public Sub Activated() Implements ISetariView.Activated
        Try
            If _dirty Then Return   ' mid-edit: do not reload under the operator
            IncarcaAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.Activated", ex)
        End Try
    End Sub

    ' UI boundary (async Sub): logs and tells the status band; never throws.
    Private Async Sub IncarcaAsync(Optional k_status As String = Nothing)
        If _loading Then Return
        _loading = True
        Try
            RaiseEvent BusyChanged(True)
            Dim k_send As IDdfSendApi = TryCast(_api, IDdfSendApi)
            If k_send Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDdfSendApi.")
            Dim k_data As DdfCompRol = Await _gate.RunAsync(Function() k_send.GetCompRolAsync(CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return

            Dim k_items As New List(Of Object) From {FaraRol}
            For Each k_rol As String In k_data.Roluri
                k_items.Add(k_rol)
            Next
            grila.Column(COL_ROL).ComboItems = k_items
            grila.Column(COL_VARIANTA).ComboItems = New List(Of Object) From {NeSetata, Varianta1, Varianta2}

            Dim k_lines As Dictionary(Of String, DdfCompRolRand) = k_data.Mapare.ToDictionary(
                Function(k_r) k_r.Comp, Function(k_r) k_r, StringComparer.OrdinalIgnoreCase)
            Dim k_names As List(Of String) = k_data.Compartimente.Concat(k_data.Mapare.Select(Function(k_r) k_r.Comp)).
                Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Function(k_n) k_n, StringComparer.CurrentCultureIgnoreCase).ToList()

            _filling = True
            grila.BeginUpdate()
            Try
                grila.ClearRows()
                For Each k_name As String In k_names
                    Dim k_row As KBotDataRow = grila.AddRow()
                    k_row(COL_COMP) = k_name
                    Dim k_current As DdfCompRolRand = Nothing
                    Dim k_has As Boolean = k_lines.TryGetValue(k_name, k_current)
                    k_row(COL_ROL) = If(k_has, k_current.Rol, FaraRol)
                    k_row(COL_TITULAR) = If(k_has, k_current.Titular, String.Empty)
                    k_row(COL_VARIANTA) = VariantText(If(k_has, k_current.Varianta, 0))
                    k_row(COL_NUMAR) = If(k_has, k_current.NumarSigiliu, String.Empty)
                Next
            Finally
                grila.EndUpdate()
                _filling = False
            End Try
            _dirty = False
            UpdateButtons()
            RaiseEvent StatusChanged(If(k_status, If(k_names.Count = 0, "Unitatea nu are încă documente cu compartiment.",
                                                      $"{k_names.Count} compartimente.")))
            ' An older server drops titular / varianta / numar silently: say so, once, instead of letting the operator believe it was saved.
            If Not k_data.CuColoaneSemnatura AndAlso Not _warnedOldServer Then
                _warnedOldServer = True
                KBotMessage.Show(FindForm(), "Serverul nu păstrează încă titularul, varianta și numărul sigiliului: ce completezi în aceste coloane nu rămâne după salvare." & vbLf &
                                 "Scriptul PDF01-03 pe baza unității și ruta nouă de pe server trebuie puse mai întâi.",
                                 "Semnare DDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariSemnareDdfView.IncarcaAsync", ex)
            RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.IncarcaAsync", ex)
            RaiseEvent StatusChanged("Tabela nu a putut fi citită. Detalii în jurnalul de erori.")
        Finally
            _loading = False
            _filling = False
            If Not IsDisposed Then
                RaiseEvent BusyChanged(False)
                UpdateButtons()
            End If
        End Try
    End Sub

    Private Sub Grila_CellValueChanged(sender As Object, e As KBotCellValueEventArgs) Handles grila.CellValueChanged
        Try
            If _filling OrElse e Is Nothing Then Return
            If e.ColumnKey <> COL_ROL AndAlso e.ColumnKey <> COL_TITULAR AndAlso e.ColumnKey <> COL_VARIANTA AndAlso e.ColumnKey <> COL_NUMAR Then Return
            _dirty = True
            UpdateButtons()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.Grila_CellValueChanged", ex)
        End Try
    End Sub

    Private Shared Function VariantText(k_number As Integer) As String
        Select Case k_number
            Case 1 : Return Varianta1
            Case 2 : Return Varianta2
            Case Else : Return NeSetata
        End Select
    End Function

    Private Shared Function VariantNumber(k_text As String) As Integer
        If String.Equals(k_text, Varianta1, StringComparison.Ordinal) Then Return 1
        If String.Equals(k_text, Varianta2, StringComparison.Ordinal) Then Return 2
        Return 0
    End Function

    ' UI boundary (async Sub): opens the visual editor of the signature of the line, as it stands in the grid (saved or not:
    ' the layout is kept per unit / role / holder / variant, not per line). A line with something missing says what.
    Private Async Sub Grila_ButtonClick(sender As Object, e As KBotButtonClickEventArgs) Handles grila.ButtonClick
        Try
            If e Is Nothing OrElse e.ColumnKey <> COL_MACHETA Then Return
            Dim k_row As KBotDataRow = grila.Rows(e.RowIndex)
            Dim k_comp As String = Convert.ToString(k_row(COL_COMP))
            Dim k_rol As String = Convert.ToString(k_row(COL_ROL))
            Dim k_holder As String = Convert.ToString(k_row(COL_TITULAR)).Trim()
            Dim k_variant As Integer = VariantNumber(Convert.ToString(k_row(COL_VARIANTA)))
            Dim k_seal As String = Convert.ToString(k_row(COL_NUMAR)).Trim()
            Dim k_missing As String = String.Empty
            If String.IsNullOrWhiteSpace(k_rol) OrElse String.Equals(k_rol, FaraRol, StringComparison.Ordinal) Then
                k_missing = "alege rolul"
            ElseIf k_holder.Length = 0 Then
                k_missing = "completează titularul"
            ElseIf k_variant = 0 Then
                k_missing = "alege varianta"
            ElseIf k_seal.Length = 0 Then
                k_missing = "completează numărul sigiliului"
            End If
            If k_missing.Length <> 0 Then
                KBotMessage.Show(FindForm(), $"Pentru compartimentul «{k_comp}» {k_missing}, apoi deschide macheta semnăturii.",
                                 "Semnare DDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Using k_form As New CfpSignatureForm(If(_session?.NumeUnitate, String.Empty), k_rol, k_holder, k_variant, k_seal)
                Await AvacontMain.ShowModalAsync(Me, k_form, MachetaRef.Create("cfp_semnatura", "rol", k_rol, "titular", k_holder, "varianta", k_variant.ToString(Globalization.CultureInfo.InvariantCulture)))
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.Grila_ButtonClick", ex)
            If Not IsDisposed Then
                KBotMessage.Show(FindForm(), "Macheta semnăturii nu a putut fi deschisă. Detalii în jurnalul de erori.", "Semnare DDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Try
    End Sub

    Private Sub UpdateButtons()
        RaiseEvent RibbonStateChanged(Me, EventArgs.Empty)
    End Sub

    ''' <summary>The ribbon's «Salvare» is usable: something changed and nothing is being read or written.</summary>
    Friend ReadOnly Property CanSave As Boolean
        Get
            Return _dirty AndAlso Not _loading AndAlso Not _saving
        End Get
    End Property

    ''' <summary>The ribbon's «Reincarca» is usable.</summary>
    Friend ReadOnly Property CanReload As Boolean
        Get
            Return Not _loading AndAlso Not _saving
        End Get
    End Property

    ''' <summary>Reads the table again from the server; the choices not saved are lost.</summary>
    Friend Sub Reload()
        Try
            If Not CanReload Then Return
            _dirty = False
            IncarcaAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.Reload", ex)
        End Try
    End Sub

    ' UI boundary (called from the ribbon): logs and tells the status band; never throws. After the server took the table it is read
    ' back, so what is on screen is what the server kept.
    Friend Async Function SaveAsync() As Task
        If Not CanSave Then Return
        Dim k_saved As Boolean
        Try
            Dim k_send As IDdfSendApi = TryCast(_api, IDdfSendApi)
            If k_send Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDdfSendApi.")
            Dim k_rows As New List(Of DdfCompRolRand)()
            For k_index As Integer = 0 To grila.RowCount - 1
                Dim k_row As KBotDataRow = grila.Rows(k_index)
                Dim k_comp As String = Convert.ToString(k_row(COL_COMP))
                Dim k_rol As String = Convert.ToString(k_row(COL_ROL))
                Dim k_holder As String = Convert.ToString(k_row(COL_TITULAR)).Trim()
                Dim k_variant As Integer = VariantNumber(Convert.ToString(k_row(COL_VARIANTA)))
                Dim k_seal As String = Convert.ToString(k_row(COL_NUMAR)).Trim()
                If String.IsNullOrWhiteSpace(k_comp) Then Continue For
                If String.IsNullOrWhiteSpace(k_rol) OrElse String.Equals(k_rol, FaraRol, StringComparison.Ordinal) Then
                    ' A line without a role is not stored; what was typed on it is never dropped without a word.
                    If k_holder.Length <> 0 OrElse k_variant <> 0 OrElse k_seal.Length <> 0 Then
                        KBotMessage.Show(FindForm(), $"Compartimentul «{k_comp}» are titular, variantă sau număr de sigiliu, dar nu are rol. Alege rolul sau șterge ce ai scris pe rând.",
                                         "Semnare DDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    Continue For
                End If
                k_rows.Add(New DdfCompRolRand() With {.Comp = k_comp, .Rol = k_rol, .Titular = k_holder, .Varianta = k_variant, .NumarSigiliu = k_seal})
            Next
            _saving = True
            UpdateButtons()
            RaiseEvent BusyChanged(True)
            Await _gate.RunAsync(Function() k_send.SalveazaCompRolAsync(k_rows, CancellationToken.None)).ConfigureAwait(True)
            If IsDisposed Then Return
            _dirty = False
            k_saved = True
            RaiseEvent StatusChanged($"Salvat: {k_rows.Count} compartimente cu rol. Se aplică documentelor noi.")
        Catch ex As ApiException
            GlobalErrorLog.Write("SetariSemnareDdfView.SaveAsync", ex)
            RaiseEvent StatusChanged(SetariStatus.Err(ex.Message))
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.SaveAsync", ex)
            RaiseEvent StatusChanged("Tabela nu a putut fi salvată: " & ex.Message)
        Finally
            _saving = False
            If Not IsDisposed Then
                RaiseEvent BusyChanged(False)
                UpdateButtons()
            End If
        End Try
        If k_saved AndAlso Not IsDisposed Then IncarcaAsync("Salvat. Tabela de pe server a fost citită din nou.")
    End Function

    Public Sub ApplyTheme(scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            If scheme Is Nothing Then Return
            Dim p As ThemePalette = scheme.Palette
            BackColor = scheme.PanelBack()
            tlyBody.BackColor = scheme.PanelBack()
            lblTitlu.ForeColor = p.TextColor
            lblTitlu.BackColor = Color.Transparent
            lblHint.ForeColor = p.TextDimColor
            lblHint.BackColor = Color.Transparent
            grila.ApplyTheme(scheme)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariSemnareDdfView.ApplyTheme", ex)
        End Try
    End Sub

End Class
