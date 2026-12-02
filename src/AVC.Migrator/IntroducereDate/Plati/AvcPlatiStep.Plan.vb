Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' Slice ME01-44 (split out of the step file): what the target holds and what the step «Plati» would write. A row that cannot go whole is
' refused, which stops the migration; nothing is left out or half written.
Partial Friend NotInheritable Class AvcPlatiStep

    ' ── what the target holds ───────────────────────────────────────────────────

    Private NotInheritable Class Lookups
        ''' <summary>IdUnitate (Access) ▸ subunit.</summary>
        Public ReadOnly Property Subunits As New Dictionary(Of Integer, Integer)()
        ''' <summary>"IdUnitate|Access operation" ▸ IdOper.</summary>
        Public ReadOnly Property Opers As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        ''' <summary>The partners, found as the steps «Operații» and «State de salarii» find them.</summary>
        Public Property Partners As AvcOperatiiLookups
        ''' <summary>"subunit|IdOPAccess" ▸ IdOP, "subunit|IdOPMEAccess" ▸ IdOPME, "IdPlata|IdAlocareAccess" present.</summary>
        Public ReadOnly Property OpuriAcces As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Public ReadOnly Property OpmeAcces As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Public ReadOnly Property AlocariAcces As New HashSet(Of String)(StringComparer.Ordinal)
        Public ReadOnly Property Setari As New HashSet(Of Integer)()
        Public Property SubunitatiToate As Integer
    End Class

    Private Shared Function K2(k_a As Integer, k_b As Integer) As String
        Return k_a.ToString(CultureInfo.InvariantCulture) & "|" & k_b.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Sub ReadPairs(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_sql As String, k_each As Action(Of MySqlDataReader))
        Using k_cmd As New MySqlCommand(k_sql, k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_each(k_reader)
                End While
            End Using
        End Using
    End Sub

    ''' <param name="k_preview">Verification only: what the ticked steps before this one will write counts as present (placeholder id 0): the subunits, the operations
    ''' of «Operații» (slice ME01-41) and the new partners. The write reads the real ones, those steps having run before it in the same transaction.</param>
    Private Function LoadLookups(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                 Optional k_preview As AvcContext = Nothing) As Lookups
        Try
            Dim k_result As New Lookups()
            k_result.Partners = AvcOperatiiLookups.Load(k_cn, k_transaction, Nothing, _accessPartners, k_context.Codes, k_preview)
            For Each k_pair In AvcSubunitStore.UnitMap(k_cn, k_transaction)
                k_result.Subunits(k_pair.Key) = k_pair.Value.IdSubunitate
            Next
            If k_preview IsNot Nothing Then
                For Each k_pair In k_preview.PlannedSubunits
                    k_result.Subunits.TryAdd(k_pair.Key, 0)
                Next
            End If
            ReadPairs(k_cn, k_transaction, "SELECT o.`IdOper`, o.`IdOperatieAccess`, s.`IdUnitateAccess` FROM `TZ_Oper` o JOIN `TZ_Documente` d ON d.`IdDocument` = o.`IdDocument` " &
                      "JOIN `TZ_NoteC` n ON n.`IdNota` = d.`IdNota` JOIN `TZ_Subunitati` s ON s.`IdSubunitate` = n.`IdSubunitate` WHERE o.`IdOperatieAccess` IS NOT NULL AND s.`IdUnitateAccess` IS NOT NULL",
                      Sub(k_r) k_result.Opers(K2(k_r.GetInt32(2), k_r.GetInt32(1))) = k_r.GetInt32(0))
            If k_preview IsNot Nothing Then
                For Each k_op In k_preview.PlannedOperations
                    k_result.Opers.TryAdd(K2(k_op.IdUnitate, k_op.IdOperatie), 0)
                Next
            End If
            ReadPairs(k_cn, k_transaction, "SELECT `IdOP`, `IdSubunitate`, `IdOPAccess` FROM `TZ_OPuri` WHERE `IdOPAccess` IS NOT NULL",
                      Sub(k_r) k_result.OpuriAcces(K2(k_r.GetInt32(1), k_r.GetInt32(2))) = k_r.GetInt32(0))
            ReadPairs(k_cn, k_transaction, "SELECT `IdOPME`, `IdSubunitate`, `IdOPMEAccess` FROM `TZ_OPME` WHERE `IdOPMEAccess` IS NOT NULL",
                      Sub(k_r) k_result.OpmeAcces(K2(k_r.GetInt32(1), k_r.GetInt32(2))) = k_r.GetInt32(0))
            ReadPairs(k_cn, k_transaction, "SELECT `IdPlata`, `IdAlocareAccess` FROM `TZ_PlatiFacturi` WHERE `IdAlocareAccess` IS NOT NULL",
                      Sub(k_r) k_result.AlocariAcces.Add(K2(k_r.GetInt32(0), k_r.GetInt32(1))))
            ReadPairs(k_cn, k_transaction, "SELECT `IdSubunitate` FROM `TZ_Settings` WHERE `SettingKey` = 'PlajaComunaOPuri' AND `IdSubunitate` IS NOT NULL",
                      Sub(k_r) k_result.Setari.Add(k_r.GetInt32(0)))
            Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM `TZ_Subunitati`", k_cn, k_transaction)
                k_result.SubunitatiToate = CInt(Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture))
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlatiStep.LoadLookups", ex)
            Throw
        End Try
    End Function

    ' ── the plan (what would be written; the same lookups give the same plan) ───

    Private NotInheritable Class PlanOp
        Public Property Row As AvcOpRow
        Public Property IdSubunitate As Integer
        ''' <summary>Nothing = the order has no accounting operation (slice ME01-46).</summary>
        Public Property IdOper As Integer?
        Public Property Partner As New AvcPartnerAnswer()
    End Class

    Private NotInheritable Class PlanAlocare
        Public Property Row As AvcAlocareRow
        Public Property IdPlata As Integer
        Public Property IdEvidentiere As Integer?
        Public Property OpAccess As Integer?   ' the Access IDOP of the order this allocation joins (found through the payment operation)
        Public Property Partner As New AvcPartnerAnswer()
    End Class

    Private NotInheritable Class Plan
        Public ReadOnly Property Opme As New List(Of AvcOpmeRow)()
        Public ReadOnly Property Opuri As New List(Of PlanOp)()
        Public ReadOnly Property Alocari As New List(Of PlanAlocare)()
        Public ReadOnly Property Plaje As New List(Of AvcPlajaRow)()
        ''' <summary>What cannot be migrated; anything here stops the migration.</summary>
        Public ReadOnly Property Refused As New AvcRefusals()
        ''' <summary>The partners allocated to another partner of the target, and those the write adds.</summary>
        Public ReadOnly Property Partners As New AvcPartnerChanges()
        Public ReadOnly Property FaraSubunitate As New SortedSet(Of Integer)()
        Public Property AlocariFaraOp As Integer
        Public Property AlocariCuOpAmbiguu As Integer
        ''' <summary>Slice ME01-46: the orders brought with no accounting operation.</summary>
        Public Property OpuriFaraOperatie As Integer
        ''' <summary>Slice ME01-46: the allocations whose evidence operation (Access <c>IdFactura</c>) is not in the unit's <c>Oper</c>; they are not written.</summary>
        Public ReadOnly Property AlocariFaraEvidentiere As New List(Of (What As String, Source As AvcSourceRow))()
        ''' <summary>Slice ME01-40: the Access rows behind the two allocation counts.</summary>
        Public ReadOnly Property AlocariOpSources As New List(Of AvcSourceRow)()
    End Class

    ' The partner of an order or of an allocation; a partner that cannot be used refuses the row.
    Private Shared Function ResolvePartner(k_look As Lookups, k_plan As Plan, k_idUnitate As Integer, k_code As String, k_number As Integer,
                                           k_source As AvcSourceRow, k_what As String) As AvcPartnerAnswer
        Dim k_pending As New AvcPartnerPending()
        Dim k_answer As AvcPartnerAnswer = AvcPartnerChanges.Find(k_look.Partners, k_idUnitate, k_code, k_source, k_pending)
        If k_answer.Refusal.Length > 0 Then
            k_plan.Refused.Add(k_answer.Refusal, $"{k_what} – {k_answer.Who}", k_source, k_answer.AccessSource)
        Else
            k_plan.Partners.Commit(k_pending, k_idUnitate, k_number, k_source)
        End If
        Return k_answer
    End Function

    Private Function BuildPlan(k_look As Lookups, k_context As AvcContext) As Plan
        Dim k_plan As New Plan()
        For Each k_bad In _set.BadRows
            k_plan.Refused.Add(k_bad.Reason, $"{k_bad.What} (unitatea {k_context.UnitLabel(k_bad.IdUnitate)})", k_bad.Source)
        Next
        Dim k_opmeOk As New HashSet(Of String)(StringComparer.Ordinal)
        For Each k_row In _set.Opme
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            k_plan.Opme.Add(k_row)
            k_opmeOk.Add(K2(k_row.IdUnitate, k_row.IdOpme))
        Next
        Dim k_orderByOper = PlanOrders(k_look, k_context, k_plan, k_opmeOk)
        PlanAllocations(k_look, k_context, k_plan, k_orderByOper)
        k_plan.Plaje.AddRange(_set.Plaje)
        Return k_plan
    End Function

    ' Orders: found through the payment operation; one operation may carry many orders (scholarships, AV20-03: TZ_OPuri.IdOper is a plain index). Returns "unit|operation" ▸ orders.
    Private Function PlanOrders(k_look As Lookups, k_context As AvcContext, k_plan As Plan, k_opmeOk As HashSet(Of String)) _
        As Dictionary(Of String, List(Of AvcOpRow))
        Dim k_orderByOper As New Dictionary(Of String, List(Of AvcOpRow))(StringComparer.Ordinal)
        ' slice ME01-46: the numbers the special rule gave must not repeat one the unit already uses
        Dim k_taken As New HashSet(Of (IdUnitate As Integer, NrOp As Integer))(
            _set.Opuri.Where(Function(k_o) k_o.NrOp.HasValue AndAlso Not k_o.NrOpFromRange).Select(Function(k_o) (k_o.IdUnitate, k_o.NrOp.Value)))
        For Each k_row In _set.Opuri
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            Dim k_what As String = $"OP {If(k_row.NrOp.HasValue, k_row.NrOp.Value.ToString(CultureInfo.InvariantCulture), "?")}{If(k_row.NrOpFromRange, " (număr din intervalul documentului)", String.Empty)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)}, {k_row.Explicatie})"
            If Not k_row.NrOp.HasValue OrElse Not k_row.Data.HasValue Then
                k_plan.Refused.Add("Ordine de plată fără număr sau dată în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            If k_row.NrOpFromRange AndAlso k_taken.Contains((k_row.IdUnitate, k_row.NrOp.Value)) Then
                k_plan.Refused.Add("Număr dat din intervalul documentului care este deja al altui ordin din unitate", k_what, k_row.SourceRow)
                Continue For
            End If
            ' slice ME01-46: an order with no operation (Access OPuri.Oper empty) is brought as it is; an order MAY have no accounting operation
            Dim k_idOper As Integer? = Nothing
            If k_row.Oper.HasValue Then
                Dim k_found As Integer
                If Not k_look.Opers.TryGetValue(K2(k_row.IdUnitate, k_row.Oper.Value), k_found) Then
                    k_plan.Refused.Add("Operația de plată a ordinului nu este în «TZ_Oper» (pasul «Operații»)", k_what, k_row.SourceRow)
                    Continue For
                End If
                k_idOper = k_found
            Else
                k_plan.OpuriFaraOperatie += 1
            End If
            Dim k_sub As Integer = k_look.Subunits(k_row.IdUnitate)
            If k_row.IdOpme.HasValue AndAlso Not k_opmeOk.Contains(K2(k_row.IdUnitate, k_row.IdOpme.Value)) Then
                k_plan.Refused.Add("Ordine care arată un OPME inexistent în Access", k_what, k_row.SourceRow)
            End If
            Dim k_order As New PlanOp() With {.Row = k_row, .IdSubunitate = k_sub, .IdOper = k_idOper}
            ' An order an earlier run wrote stays as it is: nothing else is looked for.
            If Not k_look.OpuriAcces.ContainsKey(K2(k_sub, k_row.IdOp)) Then
                k_order.Partner = ResolvePartner(k_look, k_plan, k_row.IdUnitate, k_row.CodPartener, k_row.IdOp, k_row.SourceRow, k_what)
            End If
            k_plan.Opuri.Add(k_order)
            If Not k_row.Oper.HasValue Then Continue For   ' no operation: no allocation can reach it through one
            Dim k_list As List(Of AvcOpRow) = Nothing
            If Not k_orderByOper.TryGetValue(K2(k_row.IdUnitate, k_row.Oper.Value), k_list) Then
                k_list = New List(Of AvcOpRow)()
                k_orderByOper(K2(k_row.IdUnitate, k_row.Oper.Value)) = k_list
            End If
            k_list.Add(k_row)
        Next
        Return k_orderByOper
    End Function

    Private Sub PlanAllocations(k_look As Lookups, k_context As AvcContext, k_plan As Plan, k_orderByOper As Dictionary(Of String, List(Of AvcOpRow)))
        For Each k_row In _set.Alocari
            If Not k_look.Subunits.ContainsKey(k_row.IdUnitate) Then
                k_plan.FaraSubunitate.Add(k_row.IdUnitate)
                Continue For
            End If
            Dim k_what As String = $"alocarea {k_row.Id.ToString(CultureInfo.InvariantCulture)} (unitatea {k_context.UnitLabel(k_row.IdUnitate)}, factura {k_row.NrDoc})"
            If Not k_row.IdPlata.HasValue Then
                k_plan.Refused.Add("Alocări fără operație de plată în Access", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_idPlata As Integer
            If Not k_look.Opers.TryGetValue(K2(k_row.IdUnitate, k_row.IdPlata.Value), k_idPlata) Then
                k_plan.Refused.Add("Operația de plată a alocării nu este în «TZ_Oper» (pasul «Operații»)", k_what, k_row.SourceRow)
                Continue For
            End If
            Dim k_alloc As New PlanAlocare() With {.Row = k_row, .IdPlata = k_idPlata}
            If k_row.IdFactura.HasValue Then
                Dim k_idEv As Integer
                If k_look.Opers.TryGetValue(K2(k_row.IdUnitate, k_row.IdFactura.Value), k_idEv) Then
                    k_alloc.IdEvidentiere = k_idEv
                Else
                    ' slice ME01-46: the evidence operation was deleted in Access; the allocation is left out and named, the user links it again in K-BOT
                    k_plan.AlocariFaraEvidentiere.Add((k_what, k_row.SourceRow))
                    Continue For
                End If
            End If
            ' the order: through the payment operation, only when it is unique
            Dim k_orders As List(Of AvcOpRow) = Nothing
            If k_orderByOper.TryGetValue(K2(k_row.IdUnitate, k_row.IdPlata.Value), k_orders) Then
                If k_orders.Count = 1 Then
                    k_alloc.OpAccess = k_orders(0).IdOp
                Else
                    k_plan.AlocariCuOpAmbiguu += 1
                    k_plan.AlocariOpSources.Add(k_row.SourceRow)
                    k_plan.AlocariOpSources.AddRange(k_orders.Select(Function(k_o) k_o.SourceRow))
                End If
            Else
                k_plan.AlocariFaraOp += 1
                k_plan.AlocariOpSources.Add(k_row.SourceRow)
            End If
            If Not k_look.AlocariAcces.Contains(K2(k_idPlata, k_row.Id)) Then
                k_alloc.Partner = ResolvePartner(k_look, k_plan, k_row.IdUnitate, k_row.CodPartener, k_row.Id, k_row.SourceRow, k_what)
            End If
            k_plan.Alocari.Add(k_alloc)
        Next
    End Sub

End Class
