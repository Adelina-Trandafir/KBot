Imports System.Globalization
Imports KBot.Migrator

''' <summary>
''' Slice AV19-03: what «Pregatire furnizori» tells the operator, as the same findings the verification uses (panel and HTML report):
''' before writing, what will happen; at the end, the codes that did not pass the check, those ANAF did not give, and the partner names
''' that differ from their supplier's (plan §6.1, point 7).
''' </summary>
Friend NotInheritable Class AvcSupplierReport

    Private Const Table As String = "Furnizori"

    Private Sub New()
    End Sub

    ''' <summary>The findings of the plan: what will be done and what is left out.</summary>
    Public Shared Function OfPlan(k_context As AvcContext, k_plan As AvcSupplierPlan) As List(Of Finding)
        Dim k_result As New List(Of Finding)()
        k_result.Add(Info($"Coduri fiscale de furnizor în baza «{k_context.TargetDatabase}» și în fișierele Access bifate; " &
                          $"{k_plan.ExistingCount} sunt deja în «{Table}» (rămân neschimbate), {k_plan.FromSync.Count} intră cu datele " &
                          $"sincronizate de pe server, {k_plan.ToAsk.Count} se întreabă la ANAF", k_plan.Codes.Count))
        If k_plan.FromSync.Count > 0 Then
            k_result.Add(Info("Furnizori luați din sincronizările ANAF de pe server", k_plan.FromSync.Count).
                WithDetail(String.Join(vbLf, k_plan.FromSync.Select(Function(k_s) $"{k_s.Code} «{k_s.Name}» — din «{k_s.Database}», " &
                    k_s.SyncedAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)))))
        End If
        k_result.Add(Info($"Baze în care s-au căutat sincronizările ANAF: {String.Join(", ", k_plan.SyncDatabases)}", k_plan.SyncDatabases.Count))
        If k_plan.OtherTypeRows > 0 Then
            k_result.Add(Info("Rânduri de parteneri lăsate deoparte: «Tip» diferit de 1 (interni, burse, necompletat)", k_plan.OtherTypeRows))
        End If
        If k_plan.UnitCodeRows > 0 Then
            k_result.Add(Info("Rânduri de parteneri lăsate deoparte: au codul fiscal al unității", k_plan.UnitCodeRows))
        End If
        If k_plan.UnitsWithoutPartners.Count > 0 Then
            k_result.Add(Warn("Unități al căror fișier Access nu are niciun partener: " & String.Join(", ", k_plan.UnitsWithoutPartners),
                              k_plan.UnitsWithoutPartners.Count))
        End If
        Dim k_failed = k_plan.Rows.Where(Function(k_r) k_r.Code.Length = 0).ToList()
        If k_failed.Count > 0 Then
            k_result.Add(Warn("Rânduri de parteneri cu un cod fiscal care nu trece verificarea (nu intră în «Furnizori»)", k_failed.Count).
                WithDetail(Lines(k_context, k_failed, Function(k_r) $"«{k_r.RawCode}»")))
        End If
        Return k_result
    End Function

    ''' <summary>The findings of a run: those of the plan, then how it ended.</summary>
    Public Shared Function OfRun(k_context As AvcContext, k_plan As AvcSupplierPlan, k_outcome As AvcSupplierOutcome) As List(Of Finding)
        Dim k_result As New List(Of Finding)()
        If Not k_outcome.Finished Then
            k_result.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Blocant, Table, String.Empty,
                                     "Pasul s-a oprit: " & k_outcome.StopReason & " Ce s-a primit până acum rămâne; rulați pasul din nou."))
        End If
        AddCodes(k_result, k_context, k_plan, k_outcome.NotFound, "Coduri negăsite la ANAF (nu s-au salvat în «Furnizori»)")
        AddCodes(k_result, k_context, k_plan, k_outcome.Incomplete, "Coduri la care ANAF nu dă denumirea (nu s-au salvat în «Furnizori»)")
        AddCodes(k_result, k_context, k_plan, k_outcome.TooLong,
                 "Coduri la care denumirea sau adresa de la ANAF depășește 255 de caractere (nu s-au salvat; nimic nu se scurtează)")
        If k_outcome.NotFoundPages > 0 Then
            k_result.Add(Warn("Grupuri de coduri la care ANAF a răspuns cu «404»; codurile lor sunt trecute ca negăsite", k_outcome.NotFoundPages))
        End If
        If k_outcome.AccountsMoved.Count > 0 Then
            k_result.Add(Warn("Conturi trecute de pe un cod de partener la furnizorul lui", k_outcome.AccountsMoved.Count).
                WithDetail(String.Join(vbLf, k_outcome.AccountsMoved)))
        End If
        AddNameDifferences(k_result, k_context, k_plan, k_outcome)
        k_result.AddRange(OfPlan(k_context, k_plan))
        Return k_result
    End Function

    ' Each code with the partners that carry it.
    Private Shared Sub AddCodes(k_result As List(Of Finding), k_context As AvcContext, k_plan As AvcSupplierPlan,
                                k_codes As IReadOnlyList(Of String), k_text As String)
        If k_codes.Count = 0 Then Return
        Dim k_wanted As New HashSet(Of String)(k_codes, StringComparer.Ordinal)
        Dim k_rows = k_plan.Rows.Where(Function(k_r) k_wanted.Contains(k_r.Code)).OrderBy(Function(k_r) k_r.Code, StringComparer.Ordinal)
        k_result.Add(Warn(k_text, k_codes.Count).WithDetail(Lines(k_context, k_rows, Function(k_r) k_r.Code)))
    End Sub

    ' Partners whose name is not the supplier's (upper / lower case does not count): here two firms under one tax code show up.
    Private Shared Sub AddNameDifferences(k_result As List(Of Finding), k_context As AvcContext, k_plan As AvcSupplierPlan,
                                          k_outcome As AvcSupplierOutcome)
        Dim k_lines As New List(Of String)()
        Dim k_codes As Integer = 0
        For Each k_group In k_plan.Rows.Where(Function(k_r) k_r.Code.Length > 0).GroupBy(Function(k_r) k_r.Code, StringComparer.Ordinal).
            OrderBy(Function(k_g) k_g.Key, StringComparer.Ordinal)
            Dim k_supplier As AvcSupplier = Nothing
            If Not k_outcome.Suppliers.TryGetValue(k_group.Key, k_supplier) Then Continue For
            Dim k_differ = k_group.Where(Function(k_r) Not String.Equals(k_r.Name.Trim(), k_supplier.Name.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList()
            If k_differ.Count = 0 Then Continue For
            k_codes += 1
            k_lines.Add($"{k_group.Key} — furnizor «{k_supplier.Name}»:")
            k_lines.AddRange(k_differ.Select(Function(k_r) "    " & Who(k_context, k_r)))
        Next
        If k_codes = 0 Then Return
        k_result.Add(Warn("Coduri fiscale cu parteneri a căror denumire diferă de cea a furnizorului; firmele diferite cu același cod " &
                          "se corectează în Access, apoi pasul se rulează din nou", k_codes).WithDetail(String.Join(vbLf, k_lines)))
    End Sub

    Private Shared Function Lines(k_context As AvcContext, k_rows As IEnumerable(Of AvcSupplierRow),
                                  k_lead As Func(Of AvcSupplierRow, String)) As String
        Return String.Join(vbLf, k_rows.Select(Function(k_r) k_lead(k_r) & " — " & Who(k_context, k_r)))
    End Function

    Private Shared Function Who(k_context As AvcContext, k_row As AvcSupplierRow) As String
        Return $"unitatea {k_context.UnitLabel(k_row.IdUnitate)}, cod {k_row.CodPartener} «{k_row.Name}» " &
               If(k_row.FromAccess, "(Access)", "(server)")
    End Function

    Private Shared Function Info(k_text As String, k_count As Integer) As Finding
        Return New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty, $"{k_text}: {k_count}.", k_count)
    End Function

    Private Shared Function Warn(k_text As String, k_count As Integer) As Finding
        Return New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, Table, String.Empty, $"{k_text}: {k_count}.", k_count)
    End Function

End Class
