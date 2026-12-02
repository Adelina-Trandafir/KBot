Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common

''' <summary>
''' Slice AV19-04: the partner codes the Access files of the ticked units USE (plan <c>PLAN_FURNIZORI.md</c> §6.2). Only these enter
''' <c>Parteneri</c>; the others are not brought, and «Curatare parteneri» may remove them from the server. Also the codes of the
''' scholarship beneficiaries (<c>BURSE_COPII</c>), which are written with <c>Tip</c> 3 (§6.5).
''' </summary>
''' <remarks>
''' A code is used when it appears in ANY of: <c>Debit</c>, <c>Credit</c>; the templates <c>DefaNote</c>; the salary templates; the
''' balances <c>ParteneriSI</c> with <c>SID</c> or <c>SIC</c> not zero; the pay rolls; <c>OPuri</c> and <c>PlatiFacturi.CodP</c>;
''' <c>BURSE_COPII</c>, <c>BURSE_BANCI</c>. <c>ParteneriAng</c> is not a source (H25). An empty cell and «XXX» (the partner of the
''' operation) name no partner. A file without one of these tables uses nothing through it; a table without its column is an error.
''' </remarks>
Friend NotInheritable Class AvcUsedPartners

    Private Const ScholarshipTable As String = "BURSE_COPII"
    Private Const BalancesTable As String = "ParteneriSI"
    Private Const PartnerOfOperation As String = "XXX"

    Private Shared ReadOnly Sources As (Table As String, Columns As String())() = {
        ("Debit", {"CodPartener"}), ("Credit", {"CodPartener"}),
        ("DefaNote", {"PartDebit", "PartCredit"}),
        ("DefaSalarii", {"PartD", "PartC"}), ("DefaSalariiVA", {"PartD", "PartC"}),
        ("DefaSalariiPC", {"PartD", "PartC"}), ("DefaSalariiPN", {"PartD", "PartC"}),
        (BalancesTable, {"CodPartener"}),
        ("Salarii", {"PartD", "PartC"}), ("SalariiVA", {"PartD", "PartC"}),
        ("SalariiPC", {"PartD", "PartC"}), ("SalariiPN", {"PartD", "PartC"}),
        ("OPuri", {"CodPartener"}), ("PlatiFacturi", {"CodP"}),
        (ScholarshipTable, {"CodPartener"}), ("BURSE_BANCI", {"CodPartener"})}

    Private ReadOnly _used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _scholars As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _scholarKeys As New List(Of (Unit As Integer, Code As String))()

    Private Sub New()
    End Sub

    ''' <summary>"unit: table" for every source a unit file does not have.</summary>
    Public ReadOnly Property MissingTables As New List(Of (IdUnitate As Integer, Table As String))()

    ''' <summary>The scholarship beneficiaries, each once.</summary>
    Public ReadOnly Property Scholars As IReadOnlyList(Of (Unit As Integer, Code As String))
        Get
            Return _scholarKeys
        End Get
    End Property

    ''' <summary>How many scholarship beneficiaries (distinct codes) the files have.</summary>
    Public ReadOnly Property ScholarCount As Integer
        Get
            Return _scholars.Count
        End Get
    End Property

    ''' <summary>The key both sets use: "IdUnitate|CodPartener".</summary>
    Public Shared Function KeyOf(k_idUnitate As Integer, k_code As String) As String
        Return k_idUnitate.ToString(CultureInfo.InvariantCulture) & "|" & If(k_code, String.Empty).Trim()
    End Function

    Public Function IsUsed(k_idUnitate As Integer, k_code As String) As Boolean
        Return _used.Contains(KeyOf(k_idUnitate, k_code))
    End Function

    ''' <summary>True for a partner of <c>BURSE_COPII</c>.</summary>
    Public Function IsScholar(k_idUnitate As Integer, k_code As String) As Boolean
        Return _scholars.Contains(KeyOf(k_idUnitate, k_code))
    End Function

    ''' <summary>The <c>Tip</c> a partner is written with: 3 for a scholarship beneficiary, else the one of Access.</summary>
    Public Function TypeFor(k_idUnitate As Integer, k_code As String, k_accessType As String) As String
        Return If(IsScholar(k_idUnitate, k_code), AvcBurseStep.ScholarType, k_accessType)
    End Function

    Friend Sub VisitReadState(p_state As AvcReadState)
        Dim used = _used
        Dim scholars = _scholarKeys
        Dim missing = MissingTables
        p_state.Value("folosiți", used)
        p_state.Value("burse", scholars)
        p_state.Value("tabele-lipsă", missing)
        If p_state.IsLoading Then
            _used.UnionWith(used)
            _scholarKeys.AddRange(scholars)
            _scholars.UnionWith(scholars.Select(Function(p_item) KeyOf(p_item.Unit, p_item.Code)))
            MissingTables.AddRange(missing)
        End If
    End Sub

    Friend Shared Function LoadReadState(p_state As AvcReadState) As AvcUsedPartners
        Dim used As New AvcUsedPartners()
        used.VisitReadState(p_state)
        Return used
    End Function

    ''' <summary>The used codes of the ticked units, read once per reading of the files. Access I/O: logs and rethrows.</summary>
    Public Shared Function [Of](k_context As AvcContext) As AvcUsedPartners
        If k_context.Used IsNot Nothing Then Return k_context.Used
        If k_context.IsRestoredRead Then Throw New InvalidOperationException("Citirea salvată nu conține codurile partenerilor folosiți. Citiți din nou unitățile.")
        Try
            Dim k_result As New AvcUsedPartners()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    For Each k_source In Sources
                        k_result.ReadTable(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_source.Table, k_source.Columns)
                    Next
                End Using
            Next
            k_context.Used = k_result
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcUsedPartners.Of", ex)
            Throw
        End Try
    End Function

    Private Sub ReadTable(k_log As AvcReadLog, k_cn As OleDbConnection, k_unit As Integer, k_name As String, k_columns As String())
        Dim k_table As String = AccessSchema.ResolveTableName(k_cn, k_name)
        If k_table Is Nothing Then
            MissingTables.Add((k_unit, k_name))
            Return
        End If
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            Dim k_needed As IEnumerable(Of String) = If(k_name = BalancesTable, k_columns.Concat({"SID", "SIC"}), k_columns)
            Dim k_absent = k_needed.Where(Function(k_c) Not k_reader.HasColumn(k_c)).ToList()
            If k_absent.Count > 0 Then
                Throw New InvalidOperationException(
                    $"Tabelul «{k_name}» din fișierul unității {k_unit} nu are coloanele: {String.Join(", ", k_absent)}. Codurile folosite nu pot fi citite.")
            End If
            While k_reader.Read()
                ' A balance row counts only when one of its two balances is not zero (H15).
                If k_name = BalancesTable AndAlso IsZero(k_reader.ValueOrMissing("SID")) AndAlso IsZero(k_reader.ValueOrMissing("SIC")) Then Continue While
                For Each k_column In k_columns
                    Dim k_code As String = AvcSql.AsText(k_reader.ValueOrMissing(k_column))
                    If k_code.Length = 0 OrElse String.Equals(k_code, PartnerOfOperation, StringComparison.OrdinalIgnoreCase) Then Continue For
                    _used.Add(KeyOf(k_unit, k_code))
                    If k_name = ScholarshipTable AndAlso _scholars.Add(KeyOf(k_unit, k_code)) Then _scholarKeys.Add((k_unit, k_code))
                Next
            End While
        End Using
    End Sub

    ' Empty or the number zero. A cell that is not a number does not count as zero: the code is then kept.
    Private Shared Function IsZero(k_value As Object) As Boolean
        Dim k_text As String = AvcSql.AsText(k_value)
        If k_text.Length = 0 Then Return True
        Dim k_number As Decimal
        Return Decimal.TryParse(k_text, NumberStyles.Any, CultureInfo.InvariantCulture, k_number) AndAlso k_number = 0D
    End Function

End Class
