Imports KBot.Migrator

''' <summary>Slice AV19-04: the lists of «Curatare parteneri», as the findings the panel and the HTML report show.</summary>
Friend NotInheritable Class AvcCleanupReport

    Private Sub New()
    End Sub

    Public Shared Function Describe(k_context As AvcContext, k_partner As AvcCleanupPartner) As String
        Return $"unitatea {k_context.UnitLabel(k_partner.IdUnitate)}, cod {k_partner.Code} «{k_partner.Name}», cod fiscal «{k_partner.TaxCode}»" &
               If(k_partner.Extras.Count > 0, "; se șterg odată cu el: " & String.Join(", ", k_partner.Extras), String.Empty)
    End Function

    Public Shared Function Describe(k_link As AvcCleanupLink) As String
        Return $"angajament {k_link.CodAng}, cod fiscal «{k_link.TaxCode}»" &
               If(k_link.Names.Length > 0, $" ({k_link.Names})", " (niciun partener cu acest cod)") &
               If(k_link.Indicators.Count > 0, "; indicatori: " & String.Join(", ", k_link.Indicators), "; fără indicatori")
    End Function

    Public Shared Function OfPlan(k_context As AvcContext, k_plan As AvcCleanupPlan) As List(Of Finding)
        Dim k_result As New List(Of Finding)()
        k_result.Add(Make(FindingClass.Atentie, "Parteneri",
                          $"Coduri nefolosite în Access la care nu trimite nimic din MariaDB (SE ȘTERG): {k_plan.ToDelete.Count}.",
                          k_plan.ToDelete.Select(Function(k_p) Describe(k_context, k_p))))
        k_result.Add(Make(FindingClass.Atentie, "Parteneri_Angajamente",
                          $"Legături de angajament fără furnizor (SE ȘTERG, cu conturile de pe indicatori; angajamentul, DDF-ul și " &
                          $"indicatorii lui rămân): {k_plan.Links.Count} legături, {k_plan.Links.Sum(Function(k_l) k_l.Accounts)} conturi pe indicatori.",
                          k_plan.Links.Select(Function(k_l) Describe(k_l))))
        If k_plan.Kept.Count > 0 Then
            k_result.Add(Make(FindingClass.Informativ, "Parteneri",
                              $"Coduri nefolosite în Access care RĂMÂN, fiindcă au rânduri în MariaDB: {k_plan.Kept.Count}.",
                              k_plan.Kept.Select(Function(k_p) $"{Describe(k_context, k_p)} — în: {String.Join(", ", k_p.KeptBy)}")))
        End If
        Dim k_missing = AvcUsedPartners.Of(k_context).MissingTables
        If k_missing.Count > 0 Then
            k_result.Add(Make(FindingClass.Informativ, "Parteneri",
                              "Tabele din care se iau codurile folosite și care lipsesc din fișiere (nu aduc niciun cod).",
                              k_missing.GroupBy(Function(k_m) k_m.IdUnitate).
                                  Select(Function(k_g) $"unitatea {k_context.UnitLabel(k_g.Key)}: {String.Join(", ", k_g.Select(Function(k_m) k_m.Table))}")))
        End If
        Return k_result
    End Function

    Private Shared Function Make(k_class As FindingClass, k_table As String, k_text As String, k_lines As IEnumerable(Of String)) As Finding
        Return New Finding(AvcKinds.REZUMAT, k_class, k_table, String.Empty, k_text).WithDetail(String.Join(vbLf, k_lines))
    End Function

End Class
