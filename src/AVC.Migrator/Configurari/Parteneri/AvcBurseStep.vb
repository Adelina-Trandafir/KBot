Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice AV19-04: the scholarship beneficiaries get <c>Tip</c> 3 (plan <c>PLAN_FURNIZORI.md</c> §6.5, H23). Every partner of
''' <c>BURSE_COPII</c> is written with 3 also when Access has another type: the new ones by the steps that add partners, the ones already
''' in <c>Parteneri</c> by this step. The report names each partner changed, with the old type. Nothing else changes; the banks
''' (<c>BURSE_BANCI</c>) stay as they are. A database without scholarships does not have the step.
''' </summary>
Friend NotInheritable Class AvcBurseStep
    Inherits AvcStep

    Public Const ScholarType As String = "3"
    Private Const Table As String = "Parteneri"
    Private Shared ReadOnly ReadColumns As String() = {"IdPartener", "DenumirePartener", "CodFiscal", "Tip"}

    ' One beneficiary whose type is changed: IdPartener = Nothing when the migration adds the partner (with type 3).
    Private NotInheritable Class Change
        Public Property IdUnitate As Integer
        Public Property Code As String = String.Empty
        Public Property Name As String = String.Empty
        Public Property TaxCode As String = String.Empty
        Public Property OldType As String = String.Empty
        Public Property IdPartener As Long?
    End Class

    Private _used As AvcUsedPartners
    Private _access As Dictionary(Of String, AvcPartnerRow)

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Burse"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Parteneri de burse (Tip 3)"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return "BURSE_COPII"
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {Table}
        End Get
    End Property

    Public Overrides ReadOnly Property Applies As Boolean
        Get
            Return _used Is Nothing OrElse _used.ScholarCount > 0
        End Get
    End Property

    Public Overrides ReadOnly Property WritesPartners As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _used = Nothing
        _access = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.PartnerRows(NameOf(_access), _access)
        If p_state.IsLoading Then
            _used = p_context.Used
            If _used Is Nothing Then Throw New System.IO.InvalidDataException("Lipsesc codurile partenerilor folosiți.")
        End If
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _used = AvcUsedPartners.Of(k_context)
        _access = AvcOperatiiReader.ReadAllPartners(k_context)
        AccessRows = _used.ScholarCount
        RowsToWrite = 0
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _used Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«BURSE_COPII» nu a fost citit din Access."))
                Return k_findings
            End If
            Dim k_unknown As New List(Of String)()
            Dim k_changes = Changes(k_context, k_cn, Nothing, k_unknown)
            Dim k_existing As Integer = k_changes.Where(Function(k_c) k_c.IdPartener.HasValue).Count()
            RowsToWrite = k_existing
            If k_changes.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Table, "Tip",
                                           $"parteneri de burse care primesc Tip {ScholarType}: {k_existing} există deja în «{Table}», " &
                                           $"{k_changes.Count - k_existing} intră cu alt tip în Access", k_changes.Count).
                    WithDetail(String.Join(vbLf, k_changes.Select(Function(k_c) Line(k_context, k_c)))))
            End If
            If k_unknown.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Table, "CodPartener",
                                           "coduri din «BURSE_COPII» care nu sunt nici în «Parteneri» din Access, nici în MariaDB", k_unknown.Count).
                    WithDetail(String.Join(vbLf, k_unknown)))
            End If
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, "Tip",
                                       $"{_used.ScholarCount} parteneri în «BURSE_COPII»; {k_existing} rânduri existente își schimbă tipul.", k_existing))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBurseStep.Verify", ex)
            Throw
        End Try
    End Function

    ' The beneficiaries of the files whose type is not 3 yet: in the target, or in Access for the ones not there.
    Private Function Changes(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                             k_unknown As List(Of String)) As List(Of Change)
        Dim k_keys = _used.Scholars.OrderBy(Function(k_s) k_s.Unit).ThenBy(Function(k_s) k_s.Code, StringComparer.OrdinalIgnoreCase).ToList()
        Dim k_found = AvcKeyLookup.Partners(k_cn, k_transaction, k_keys, ReadColumns)
        Dim k_result As New List(Of Change)()
        For k_index As Integer = 0 To k_keys.Count - 1
            Dim k_key = k_keys(k_index)
            Dim k_target As List(Of String) = Nothing
            If k_found.TryGetValue(k_index, k_target) Then
                If k_target(3) = ScholarType Then Continue For
                k_result.Add(New Change() With {
                    .IdUnitate = k_key.Unit, .Code = k_key.Code, .Name = k_target(1), .TaxCode = k_target(2), .OldType = k_target(3),
                    .IdPartener = Long.Parse(k_target(0), CultureInfo.InvariantCulture)})
                Continue For
            End If
            Dim k_row As AvcPartnerRow = Nothing
            If Not _access.TryGetValue(AvcUsedPartners.KeyOf(k_key.Unit, k_key.Code), k_row) Then
                k_unknown?.Add($"unitatea {k_context.UnitLabel(k_key.Unit)}, cod {k_key.Code}")
            ElseIf k_row.Tip.Trim() <> ScholarType Then
                k_result.Add(New Change() With {
                    .IdUnitate = k_key.Unit, .Code = k_key.Code, .Name = k_row.Denumire, .TaxCode = k_row.CodFiscal, .OldType = k_row.Tip})
            End If
        Next
        Return k_result
    End Function

    Private Shared Function Line(k_context As AvcContext, k_change As Change) As String
        Return $"unitatea {k_context.UnitLabel(k_change.IdUnitate)}, cod {k_change.Code} «{k_change.Name}», cod fiscal «{k_change.TaxCode}»: " &
               $"tip vechi «{k_change.OldType}» " & If(k_change.IdPartener.HasValue, "(în K-BOT)", "(în Access; partener nou)")
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _used Is Nothing Then Throw New InvalidOperationException("«BURSE_COPII» nu a fost citit din Access.")
            Const k_sql As String = "UPDATE `Parteneri` SET `Tip` = @Tip WHERE `IdPartener` = @IdPartener"
            Dim k_count As Integer = 0
            ' The partners added earlier in this transaction already have type 3: only the older rows are left.
            For Each k_change In Changes(k_context, k_cn, k_transaction, Nothing).Where(Function(k_c) k_c.IdPartener.HasValue)
                k_cancel.ThrowIfCancellationRequested()
                Dim k_values As New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"Tip", ScholarType}, {"IdPartener", k_change.IdPartener.Value}}
                Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
                    For Each k_value In k_values
                        k_cmd.Parameters.AddWithValue("@" & k_value.Key, k_value.Value)
                    Next
                    Dim k_text As String = Line(k_context, k_change)
                    k_dump.WriteComment(Table, k_text)
                    k_dump.WriteStatement(Table, AvcSql.RenderStatement(k_sql, k_values))
                    k_cmd.ExecuteNonQuery()
                    k_progress.Report($"Tip {ScholarType}: {k_text}")
                End Using
                k_count += 1
            Next
            k_dump.FlushAll()
            k_progress.Report($"«{Table}»: {k_count} parteneri de burse au primit Tip {ScholarType} (confirmați la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten("Parteneri (Tip 3, burse)", k_count)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcBurseStep.Write", ex)
            Throw
        End Try
    End Function

End Class
