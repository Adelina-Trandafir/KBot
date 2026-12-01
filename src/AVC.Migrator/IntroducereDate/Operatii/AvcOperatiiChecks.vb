Imports System.Globalization

' Slice ME01-44: the rows of the Access operations that nothing would reach. The plan walks notes ▸ documents ▸ operations ▸ lines, so a row
' without its parent, or a note without documents, would be left behind without a word. Access has the keys that should forbid most of
' these; whatever is found anyway stops the migration, except a note without documents, which is only reported as a warning.
Friend NotInheritable Class AvcOperatiiChecks

    Private Sub New()
    End Sub

    Public Shared Sub Run(k_set As AvcOperatiiSet, k_plan As AvcOperatiiPlan)
        For Each k_bad In k_set.BadRows
            k_plan.Omit(k_bad.Reason, $"{k_bad.What} (unitatea {k_plan.UnitName(k_bad.IdUnitate)})",
                        If(k_bad.Source Is Nothing, Array.Empty(Of AvcSourceRow)(), New AvcSourceRow() {k_bad.Source}))
        Next

        Dim k_documents As New HashSet(Of (IdUnitate As Integer, Id As Integer))(k_set.Documente.Select(Function(k_d) (k_d.IdUnitate, k_d.IdDocument)))
        For Each k_op In k_set.Operatii.Where(Function(k_o) k_o.IdDocument.HasValue AndAlso Not k_documents.Contains((k_o.IdUnitate, k_o.IdDocument.Value)))
            k_plan.Omit("Operații al căror document nu există în «Documente»",
                        $"{k_plan.Describe(k_op)} – IdDocument {k_op.IdDocument.Value.ToString(CultureInfo.InvariantCulture)}", {k_op.SourceRow})
        Next

        Dim k_operations As New HashSet(Of (IdUnitate As Integer, Id As Integer))(k_set.Operatii.Select(Function(k_o) (k_o.IdUnitate, k_o.IdOperatie)))
        For Each k_pair In {(Name:="Debit", Lines:=k_set.Debit), (Name:="Credit", Lines:=k_set.Credit)}
            For Each k_line In k_pair.Lines.Where(Function(k_l) Not k_operations.Contains((k_l.IdUnitate, k_l.IdOperatie)))
                k_plan.Omit("Linii de debit sau de credit fără operație în «Oper»",
                            $"{k_pair.Name}: IdOperatie {k_line.IdOperatie.ToString(CultureInfo.InvariantCulture)}, contul «{k_line.SimbolCont}», suma {k_line.Suma.ToString(CultureInfo.InvariantCulture)} " &
                            $"(unitatea {k_plan.UnitName(k_line.IdUnitate)})", {k_line.SourceRow})
            Next
        Next

        Dim k_used As New HashSet(Of (IdUnitate As Integer, Nota As Integer))(
            k_set.Documente.Where(Function(k_d) k_d.NumarNC.HasValue).Select(Function(k_d) (k_d.IdUnitate, k_d.NumarNC.Value)))
        For Each k_group In k_set.Note.GroupBy(Function(k_n) (k_n.IdUnitate, k_n.NumarNC))
            Dim k_what As String = $"nota {k_group.Key.NumarNC.ToString(CultureInfo.InvariantCulture)} (unitatea {k_plan.UnitName(k_group.Key.IdUnitate)})"
            Dim k_sources = k_group.Select(Function(k_n) k_n.SourceRow).ToList()
            If k_group.Count() > 1 Then k_plan.Omit("Același număr de notă apare de mai multe ori în «NoteC»", k_what, k_sources)
            If Not k_used.Contains((k_group.Key.IdUnitate, k_group.Key.NumarNC)) Then
                ' only a warning (operator): the note holds nothing
                k_plan.EmptyNotes.Add(k_what)
                k_plan.EmptyNoteSources.AddRange(k_sources)
            End If
        Next
    End Sub

End Class
