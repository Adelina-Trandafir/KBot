Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

' Slice ME01-36: how the partner of an Access posting side is found in the target. Taken out of the step «Operatii» in slice AV03-10, so that the
' pay-roll step resolves its partners exactly the same way: by code; else by tax code (allocated to that target partner, and said); else added to
' Parteneri from Access; never guessed. Slice ME01-44: the payments step too; the tax code of the unit and an internal partner (Tip 2) link nothing.

''' <summary>A partner of an Access unit that the target does not have at all (neither by code nor by tax code): the write ADDS it to Parteneri.</summary>
Friend NotInheritable Class AvcPartnerToAdd
    Public Property IdUnitate As Integer
    Public Property CodAccess As String = String.Empty
    Public Property Access As AvcPartnerRow
    ''' <summary>The Access numbers of the operations (or pay rolls) that name the partner.</summary>
    Public ReadOnly Property Numbers As New SortedSet(Of Integer)()
    Public Property Linii As Integer
    ''' <summary>Slice ME01-40: the Access rows of the partner, of the operations and of the lines.</summary>
    Public ReadOnly Property Sources As New List(Of AvcSourceRow)()
End Class

''' <summary>A partner of an Access unit that the target does not have under its code and that is allocated to the target partner with the same tax code.</summary>
Friend NotInheritable Class AvcPartnerMove
    Public Property IdUnitate As Integer
    Public Property CodAccess As String = String.Empty
    Public Property Access As AvcPartnerRow
    Public Property Target As AvcTargetPartner
    ''' <summary>The Access numbers of the operations (or pay rolls) that name the partner.</summary>
    Public ReadOnly Property Numbers As New SortedSet(Of Integer)()
    Public Property Linii As Integer
    ''' <summary>Slice ME01-40: the Access rows of the partner, of the operations and of the lines.</summary>
    Public ReadOnly Property Sources As New List(Of AvcSourceRow)()
End Class

''' <summary>What one Access row would change among the partners; counted only when the row is kept (<see cref="AvcPartnerChanges.Commit"/>).</summary>
Friend NotInheritable Class AvcPartnerPending
    Public ReadOnly Property Moves As New List(Of (Access As AvcPartnerRow, Code As String, Target As AvcTargetPartner, Line As AvcSourceRow))()
    Public ReadOnly Property Adds As New List(Of (Access As AvcPartnerRow, Code As String, Line As AvcSourceRow))()
End Class

''' <summary>The partner of one posting side, or why the row cannot use it.</summary>
Friend NotInheritable Class AvcPartnerAnswer
    Public Property IdPartener As Integer?
    ''' <summary>"IdUnitate|CodPartener" of a partner that the write adds first (IdPartener is empty until then).</summary>
    Public Property NewKey As String = String.Empty
    ''' <summary>Why the row cannot be migrated; empty = it can.</summary>
    Public Property Refusal As String = String.Empty
    ''' <summary>Who the partner is, for the list of refused rows.</summary>
    Public Property Who As String = String.Empty
    ''' <summary>The Access row of the partner; Nothing when Access does not have it.</summary>
    Public Property AccessSource As AvcSourceRow
End Class

''' <summary>The partners a step allocates to another partner of the target, and those it adds.</summary>
Friend NotInheritable Class AvcPartnerChanges

    ''' <summary>"IdUnitate|CodPartener" -> the partner of Access allocated to a target partner by tax code.</summary>
    Public ReadOnly Property Moves As New SortedDictionary(Of String, AvcPartnerMove)(StringComparer.Ordinal)

    ''' <summary>"IdUnitate|CodPartener" -> the Access partner that the write adds to Parteneri.</summary>
    Public ReadOnly Property ToAdd As New SortedDictionary(Of String, AvcPartnerToAdd)(StringComparer.Ordinal)

    Private Const NoUnitCode As String = "Codul fiscal al unității lipsește: unii parteneri ar fi mutați după codul fiscal, iar codul unității nu are voie să lege. " &
                                         "Completați «Cod fiscal»."

    Private Shared Function KeyOf(k_idUnitate As Integer, k_code As String) As String
        Return k_idUnitate.ToString(CultureInfo.InvariantCulture) & "|" & k_code
    End Function

    ''' <summary>Finds the partner of an Access code of one unit. An empty code is «no partner». Changes only <paramref name="k_pending"/>.</summary>
    Public Shared Function Find(k_look As AvcOperatiiLookups, k_idUnitate As Integer, k_code As String, k_line As AvcSourceRow,
                                k_pending As AvcPartnerPending) As AvcPartnerAnswer
        Dim k_answer As New AvcPartnerAnswer()
        If k_code.Length = 0 Then Return k_answer
        Dim k_id As Integer
        If k_look.Parteneri.TryGetValue(KeyOf(k_idUnitate, k_code), k_id) Then
            k_answer.IdPartener = k_id
            Return k_answer
        End If
        ' the code is not in Parteneri of the target; Access says who it is, and the tax code finds the same partner in the target
        Dim k_access As AvcPartnerRow = Nothing
        k_look.AccessParteneri.TryGetValue(KeyOf(k_idUnitate, k_code), k_access)
        k_answer.Who = $"partenerul {k_code}" & If(k_access Is Nothing, " (nu e în tabelul Parteneri din Access)",
                                                   $" «{k_access.Denumire}», cod fiscal «{k_access.CodFiscal}»")
        If k_access Is Nothing Then
            k_answer.Refusal = "Partener negăsit în Parteneri (MariaDB) și nici în tabelul Parteneri din Access"
            Return k_answer
        End If
        k_answer.AccessSource = k_access.SourceRow
        Dim k_cui As String = EfCui.Normalize(k_access.CodFiscal)
        If k_access.Tip.Trim() = "2" OrElse k_look.Codes.IsUnitCode(k_cui) Then k_cui = String.Empty
        Dim k_found As List(Of AvcTargetPartner) = Nothing
        If k_cui.Length > 0 AndAlso k_look.ParteneriDupaCui.TryGetValue(KeyOf(k_idUnitate, k_cui), k_found) Then
            If k_found.Count > 1 Then
                k_answer.Refusal = "Mai mulți parteneri în MariaDB cu același cod fiscal, la unitatea rândului: nu se alege unul singur"
                k_answer.Who &= ". În MariaDB: " & String.Join("; ", k_found.Select(Function(k_t) $"cod {k_t.CodPartener} «{k_t.Denumire}»"))
                Return k_answer
            End If
            k_answer.IdPartener = k_found(0).IdPartener
            k_pending.Moves.Add((k_access, k_code, k_found(0), k_line))
        Else
            ' the partner is not in the target at all (neither by code nor by tax code): the write ADDS it to Parteneri, from Access
            k_answer.NewKey = KeyOf(k_idUnitate, k_code)
            k_pending.Adds.Add((k_access, k_code, k_line))
        End If
        Return k_answer
    End Function

    ''' <summary>Counts the changes of a row that is kept. <paramref name="k_number"/> = its Access operation (or pay-roll) number.</summary>
    Public Sub Commit(k_pending As AvcPartnerPending, k_idUnitate As Integer, k_number As Integer, k_rowSource As AvcSourceRow)
        For Each k_move In k_pending.Moves
            Dim k_moveKey As String = KeyOf(k_idUnitate, k_move.Code)
            Dim k_recorded As AvcPartnerMove = Nothing
            If Not Moves.TryGetValue(k_moveKey, k_recorded) Then
                k_recorded = New AvcPartnerMove() With {.IdUnitate = k_idUnitate, .CodAccess = k_move.Code, .Access = k_move.Access, .Target = k_move.Target}
                Moves(k_moveKey) = k_recorded
            End If
            k_recorded.Numbers.Add(k_number)
            k_recorded.Linii += 1
            k_recorded.Sources.AddRange({k_move.Access.SourceRow, k_rowSource, k_move.Line})
        Next
        For Each k_add In k_pending.Adds
            Dim k_addKey As String = KeyOf(k_idUnitate, k_add.Code)
            Dim k_toAdd As AvcPartnerToAdd = Nothing
            If Not ToAdd.TryGetValue(k_addKey, k_toAdd) Then
                k_toAdd = New AvcPartnerToAdd() With {.IdUnitate = k_idUnitate, .CodAccess = k_add.Code, .Access = k_add.Access}
                ToAdd(k_addKey) = k_toAdd
            End If
            k_toAdd.Numbers.Add(k_number)
            k_toAdd.Linii += 1
            k_toAdd.Sources.AddRange({k_add.Access.SourceRow, k_rowSource, k_add.Line})
        Next
    End Sub

    ''' <summary>One warning per partner allocated or added. <paramref name="k_what"/> names the numbers («operațiile Access», «statele Access»).</summary>
    Public Sub AddFindings(k_findings As List(Of Finding), k_context As AvcContext, k_table As String, k_what As String)
        If Moves.Count > 0 AndAlso k_context.CodFiscal.Trim().Length = 0 Then
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, "Parteneri", "CodFiscal", NoUnitCode))
        End If
        For Each k_move In Moves.Values
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, k_table, String.Empty,
                                                                  DescribeMove(k_move, k_context, k_what)), k_move.Sources))
        Next
        AvcPartnerAccounts.AddBadFinding(k_findings, k_context, ToAdd.Values.Select(Function(k_a) k_a.Access))
        For Each k_add In ToAdd.Values
            k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, "Parteneri", String.Empty,
                                                                  DescribeAdd(k_add, k_context, k_what)), k_add.Sources))
        Next
        ' slice ME01-45: how many of the added partners are written with the target unit's code
        Dim k_codes As AvcUnitCodes = k_context.Codes
        Dim k_rewritten As Integer = ToAdd.Values.Where(Function(k_a) k_codes.IsRewritten(k_a.Access.CodFiscal)).Count()
        If k_rewritten > 0 Then
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, "Parteneri", "CodFiscal",
                                       k_codes.RewrittenText(k_rewritten, $"parteneri adăugați ({k_what})"), k_rewritten))
        End If
    End Sub

    ''' <summary>
    ''' Inside the write: says which partners are allocated and adds the missing ones to Parteneri. Returns "IdUnitate|CodPartener" -> the new
    ''' <c>IdPartener</c>. <paramref name="k_table"/> is the table the allocation is noted under in the journal. Server I/O: logs and rethrows.
    ''' </summary>
    Public Function Apply(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter,
                          k_progress As IProgress(Of String), k_cancel As CancellationToken, k_table As String, k_what As String) As Dictionary(Of String, Integer)
        Try
            If Moves.Count > 0 AndAlso k_context.CodFiscal.Trim().Length = 0 Then Throw New InvalidOperationException(NoUnitCode)
            For Each k_move In Moves.Values
                Dim k_text As String = DescribeMove(k_move, k_context, k_what)
                k_progress.Report(k_text)
                k_dump.WriteComment(k_table, k_text)
            Next
            Dim k_new As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
            ' slice AV19-04: the supplier of each added partner, and type 3 for a scholarship beneficiary
            Dim k_link As AvcSupplierLink = If(ToAdd.Count > 0, AvcSupplierLink.Load(k_context, k_cn, k_transaction), Nothing)
            For Each k_add In ToAdd
                k_cancel.ThrowIfCancellationRequested()
                Dim k_row As AvcPartnerRow = k_add.Value.Access
                Dim k_type As String = AvcUsedPartners.Of(k_context).TypeFor(k_add.Value.IdUnitate, k_add.Value.CodAccess, k_row.Tip)
                Dim k_supplier As Long? = k_link.IdFor(k_row.CodFiscal, k_type)
                Dim k_idPartener As Long = AvcSql.InsertRow(k_cn, k_transaction, k_dump, "Parteneri", New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"IdUnitate", k_add.Value.IdUnitate}, {"CodPartener", k_add.Value.CodAccess}, {"DenumirePartener", If(k_row.Denumire.Length > 0, k_row.Denumire, Nothing)},
                    {"CodFiscal", If(k_row.CodFiscal.Length > 0, k_context.Codes.ForTarget(k_row.CodFiscal), Nothing)},
                    {"Adresa", If(k_row.Adresa.Length > 0, k_row.Adresa, Nothing)}, {"Tip", If(k_type.Length > 0, k_type, Nothing)},
                    {"Ascuns", If(k_row.Ascuns.HasValue, CObj(k_row.Ascuns.Value), Nothing)}, {"Provenienta", "avacont"},
                    {"IdFurnizor", If(k_supplier.HasValue, CObj(k_supplier.Value), Nothing)}})
                k_new(k_add.Key) = CInt(k_idPartener)
                AvcPartnerAccounts.Write(k_context, k_cn, k_transaction, k_dump, k_row, k_idPartener, k_supplier)
                Dim k_text As String = DescribeAdd(k_add.Value, k_context, k_what) & $" IdPartener {k_idPartener.ToString(CultureInfo.InvariantCulture)}."
                k_progress.Report(k_text)
                k_dump.WriteComment("Parteneri", k_text)
            Next
            If ToAdd.Count > 0 Then
                AvcPartnerAccounts.MarkSingle(k_cn, k_transaction, k_dump)
                ' Slice AV20-01: an added partner with a valid CNP points at its person.
                AvcPersons.Link(k_cn, k_transaction, k_dump)
            End If
            Return k_new
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPartnerChanges.Apply", ex)
            Throw
        End Try
    End Function

    Private Shared Function NumbersText(k_numbers As SortedSet(Of Integer)) As String
        Return String.Join(", ", k_numbers.Take(20).Select(Function(k_n) k_n.ToString(CultureInfo.InvariantCulture))) &
               If(k_numbers.Count > 20, $" … și încă {k_numbers.Count - 20}", String.Empty)
    End Function

    ' A partner that exists only in Access and is added to Parteneri of the target by the write.
    Private Shared Function DescribeAdd(k_add As AvcPartnerToAdd, k_context As AvcContext, k_what As String) As String
        Return $"Partener nou, adăugat în Parteneri (unitatea {k_context.UnitLabel(k_add.IdUnitate)}): cod {k_add.CodAccess} «{k_add.Access.Denumire}», cod fiscal «{k_add.Access.CodFiscal}» " &
               $"(nu există în MariaDB după cod și nu se leagă de alt partener prin codul fiscal); {k_add.Linii} linii, {k_what}: {NumbersText(k_add.Numbers)}."
    End Function

    ' Who the partner was in Access and to which partner of MariaDB it is allocated.
    Private Shared Function DescribeMove(k_move As AvcPartnerMove, k_context As AvcContext, k_what As String) As String
        Return $"Partener realocat (unitatea {k_context.UnitLabel(k_move.IdUnitate)}): în Access {k_move.CodAccess} «{k_move.Access.Denumire}», cod fiscal «{k_move.Access.CodFiscal}» ▸ " &
               $"în MariaDB {k_move.Target.CodPartener} «{k_move.Target.Denumire}», cod fiscal «{k_move.Target.CodFiscal}» (IdPartener {k_move.Target.IdPartener.ToString(CultureInfo.InvariantCulture)}); " &
               $"{k_move.Linii} linii, {k_what}: {NumbersText(k_move.Numbers)}."
    End Function

End Class
