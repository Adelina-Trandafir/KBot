Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' What the posting rows of Access point at, found in the target (slice AV02-01). A file of its own since slice AV03-10: the pay-roll step reads the
' same accounts, classifications and partners as the operations step.

''' <summary>A partner of the target (<c>Parteneri</c>), as the search by tax code needs it.</summary>
Friend NotInheritable Class AvcTargetPartner
    Public Property IdPartener As Integer
    Public Property CodPartener As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property CodFiscal As String = String.Empty
End Class

''' <summary>References in the target. During verification, planned entries are also present, with no target ID yet.</summary>
Friend NotInheritable Class AvcOperatiiLookups
    ''' <summary>IdUnitate (Access) ▸ subunit ID and sector/source.</summary>
    Public ReadOnly Property Subunits As New Dictionary(Of Integer, (IdSubunitate As Integer?, SursaSector As String))()
    ''' <summary><c>SimbolCont</c> ▸ IdCont. Slice AV04-01: the symbol is the only key of an account.</summary>
    Public ReadOnly Property Conturi As New Dictionary(Of String, Integer?)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>"IdUnitate|Access key" ▸ composed symbol (what the step «Plan de conturi» wrote).</summary>
    Public ReadOnly Property SimbolComp As New Dictionary(Of String, String)(StringComparer.Ordinal)
    ''' <summary>Journal code ▸ IdJurnal. Slice AV04-01: a journal is keyed by its code alone.</summary>
    Public ReadOnly Property Jurnale As New Dictionary(Of String, Integer?)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>"IdUnitate|IdClsfAcc" ▸ IDClsf.</summary>
    Public ReadOnly Property Clasificatii As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
    ''' <summary>Slice ME01-44: IdUnitate (Access) ▸ IdUnitate of the parent whose classifications it reads.</summary>
    Public ReadOnly Property UnitateParinte As New Dictionary(Of Integer, Integer)()
    ''' <summary>Slices ME01-44 / 45: the unit's own tax codes (source and target); a partner is never linked by either.</summary>
    Public Property Codes As AvcUnitCodes
    ''' <summary>"IdUnitate|CodPartener" ▸ IdPartener.</summary>
    Public ReadOnly Property Parteneri As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>Slice ME01-36: "IdUnitate|normalized CodFiscal" ▸ every partner of the target with that tax code.</summary>
    Public ReadOnly Property ParteneriDupaCui As New Dictionary(Of String, List(Of AvcTargetPartner))(StringComparer.OrdinalIgnoreCase)
    ''' <summary>Slice ME01-36: the partners of the Access unit files ("IdUnitate|CodPartener"), to say who a missing partner was.</summary>
    Public Property AccessParteneri As Dictionary(Of String, AvcPartnerRow) = New Dictionary(Of String, AvcPartnerRow)()

    Private Shared Function Key2(k_a As Integer, k_b As String) As String
        Return k_a.ToString(CultureInfo.InvariantCulture) & "|" & k_b
    End Function

    ''' <summary>
    ''' The target account of an Access account symbol of one unit, found by <c>SimbolCont</c> alone: the symbol the step «Plan de conturi» wrote
    ''' for that unit's row, else the Access symbol itself (a row of another unit's file brought it). False when the target has no such symbol.
    ''' </summary>
    Public Function TryAccount(k_idUnitate As Integer, k_symbol As String, ByRef k_idCont As Integer?) As Boolean
        Dim k_composed As String = Nothing
        If Not SimbolComp.TryGetValue(Key2(k_idUnitate, k_symbol), k_composed) Then k_composed = k_symbol
        Return Conturi.TryGetValue(k_composed, k_idCont)
    End Function

    ''' <summary>
    ''' The target classification of an Access <c>IdClsf</c>: the one of the unit; else the one of its parent unit (slice ME01-44: no other unit is
    ''' looked in).
    ''' </summary>
    Public Function TryClassification(k_idUnitate As Integer, k_idAccess As Integer, ByRef k_idClsf As Integer) As Boolean
        Dim k_number As String = k_idAccess.ToString(CultureInfo.InvariantCulture)
        If Clasificatii.TryGetValue(Key2(k_idUnitate, k_number), k_idClsf) Then Return True
        Dim k_parent As Integer
        Return UnitateParinte.TryGetValue(k_idUnitate, k_parent) AndAlso Clasificatii.TryGetValue(Key2(k_parent, k_number), k_idClsf)
    End Function

    ''' <summary>
    ''' Reads the references from the target. <paramref name="k_preview"/> (verification only) adds what the earlier steps of the run will write.
    ''' Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Load(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_planContRows As AvcPlanContSet,
                                k_accessPartners As Dictionary(Of String, AvcPartnerRow), k_codes As AvcUnitCodes,
                                Optional k_preview As AvcContext = Nothing) As AvcOperatiiLookups
        Try
            Dim k_result As New AvcOperatiiLookups() With {.Codes = k_codes}
            ReadPairs(k_cn, k_transaction, "SELECT c.`IdUnitateAccess`, p.`IdUnitateAccess` FROM `TZ_Subunitati` c JOIN `TZ_Subunitati` p " &
                      "ON p.`IdSubunitate` = c.`IdSubunitateParinte` WHERE c.`IdUnitateAccess` IS NOT NULL AND p.`IdUnitateAccess` IS NOT NULL",
                      Sub(k_r) k_result.UnitateParinte(k_r.GetInt32(0)) = k_r.GetInt32(1))
            For Each k_pair In AvcSubunitStore.UnitMap(k_cn, k_transaction)
                k_result.Subunits(k_pair.Key) = (k_pair.Value.IdSubunitate, k_pair.Value.SursaSector)
            Next
            ReadPairs(k_cn, k_transaction, "SELECT `SimbolCont`, `IdCont` FROM `TZ_PlanCont`",
                      Sub(k_r) k_result.Conturi(k_r.GetString(0)) = k_r.GetInt32(1))
            ReadPairs(k_cn, k_transaction, "SELECT `Cod`, `IdJurnal` FROM `TZ_Jurnale`",
                      Sub(k_r) k_result.Jurnale(k_r.GetString(0)) = k_r.GetInt32(1))
            ReadPairs(k_cn, k_transaction, "SELECT `IDClsf`, `IdClsfAcc`, `IdUnitate` FROM `Clasificatii`",
                      Sub(k_r)
                          Dim k_unit As Integer = If(k_r.IsDBNull(2), 0, k_r.GetInt32(2))
                          k_result.Clasificatii(Key2(k_unit, k_r.GetInt32(1).ToString(CultureInfo.InvariantCulture))) = k_r.GetInt32(0)
                      End Sub)
            ReadPairs(k_cn, k_transaction, "SELECT `IdPartener`, `IdUnitate`, `CodPartener`, `DenumirePartener`, `CodFiscal`, `Tip` FROM `Parteneri`",
                      Sub(k_r)
                          Dim k_unit As Integer = k_r.GetInt32(1)
                          k_result.Parteneri(Key2(k_unit, k_r.GetString(2))) = k_r.GetInt32(0)
                          Dim k_cui As String = EfCui.Normalize(If(k_r.IsDBNull(4), String.Empty, k_r.GetString(4)))
                          ' an internal partner (Tip 2) carries the code of the unit, not one of its own: it is never linked by it
                          If k_cui.Length = 0 OrElse (Not k_r.IsDBNull(5) AndAlso Convert.ToString(k_r.GetValue(5), CultureInfo.InvariantCulture).Trim() = "2") Then Return
                          Dim k_list As List(Of AvcTargetPartner) = Nothing
                          If Not k_result.ParteneriDupaCui.TryGetValue(Key2(k_unit, k_cui), k_list) Then
                              k_list = New List(Of AvcTargetPartner)()
                              k_result.ParteneriDupaCui(Key2(k_unit, k_cui)) = k_list
                          End If
                          k_list.Add(New AvcTargetPartner() With {.IdPartener = k_r.GetInt32(0), .CodPartener = k_r.GetString(2),
                                                                  .Denumire = If(k_r.IsDBNull(3), String.Empty, k_r.GetString(3)), .CodFiscal = If(k_r.IsDBNull(4), String.Empty, k_r.GetString(4))})
                      End Sub)
            k_result.AccessParteneri = k_accessPartners
            If k_planContRows IsNot Nothing Then
                For Each k_row In k_planContRows.Rows
                    k_result.SimbolComp(Key2(k_row.IdUnitate, k_row.SimbolAccess)) = k_row.ComposedSymbol()
                Next
            End If
            If k_preview IsNot Nothing Then
                For Each k_pair In k_preview.PlannedSubunits
                    k_result.Subunits.TryAdd(k_pair.Key, (CType(Nothing, Integer?), k_pair.Value.SursaSector))
                    If k_pair.Value.ParinteUnitateAccess > 0 Then k_result.UnitateParinte.TryAdd(k_pair.Key, k_pair.Value.ParinteUnitateAccess)
                Next
                ' slice ME01-51: parents the subunits step will give to subunits that already exist
                For Each k_pair In k_preview.PlannedParentLinks
                    k_result.UnitateParinte.TryAdd(k_pair.Key, k_pair.Value)
                Next
                ' slice ME01-46: a classification the step «Unități și clasificații» adds is found by its number (placeholder id 0 here)
                For Each k_pair In k_preview.PlannedClassifications
                    k_result.Clasificatii.TryAdd(Key2(k_pair.Key.IdUnitate, k_pair.Key.IdClsfAcc.ToString(CultureInfo.InvariantCulture)), 0)
                Next
                For Each k_account In k_preview.PlannedAccounts
                    k_result.Conturi.TryAdd(k_account.Simbol, Nothing)
                Next
                For Each k_journal In k_preview.PlannedJournals
                    k_result.Jurnale.TryAdd(k_journal, Nothing)
                Next
                ' slice ME01-41: a partner an earlier step creates is found by its code at the write (placeholder id 0 here)
                For Each k_partnerKey In k_preview.PlannedPartners
                    k_result.Parteneri.TryAdd(k_partnerKey, 0)
                Next
            End If
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcOperatiiLookups.Load", ex)
            Throw
        End Try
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

End Class
