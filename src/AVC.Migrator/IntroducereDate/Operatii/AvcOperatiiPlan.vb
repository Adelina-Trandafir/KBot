Imports System.Globalization

' The model of the step «Operatii» (slice AV02-01, split out of the step file in slice ME01-40): what would be written.

Friend NotInheritable Class AvcPlanLinie
    Public Property IdCont As Integer?
    Public Property IdPartener As Integer?
    ''' <summary>Slice ME01-36: "IdUnitate|CodPartener" of a partner that the write adds to Parteneri first (IdPartener is then empty until the write).</summary>
    Public Property NewPartnerKey As String = String.Empty
    Public Property Suma As Decimal
End Class

Friend NotInheritable Class AvcPlanOper
    Public Property Row As AvcOperRow
    Public Property IdJurnal As Integer?
    Public Property IdClsf As Integer?
    ''' <summary>Slice AV03-10: <c>TZ_Salarii_Stat.IdSalarii</c> of an ANG operation.</summary>
    Public Property IdSalarii As Integer?
    ''' <summary>Slice AV03-10: <c>TZ_Salarii_Stat_Linii.IdSalariiLinie</c> of a VA / PC / PN operation.</summary>
    Public Property IdSalariiLinie As Integer?
    ''' <summary>Slice AV04-01: <c>TZ_SablonOperatii.IdSablon</c> of the Access template (<c>IDA</c>).</summary>
    Public Property IdSablon As Integer?
    ''' <summary>Slice AV04-01: <c>TZ_SablonOperatiiLinie.IdLinie</c>, the one line of that template with the accounts of the operation.</summary>
    Public Property IdSablonLinie As Integer?
    Public ReadOnly Property Debit As New List(Of AvcPlanLinie)()
    Public ReadOnly Property Credit As New List(Of AvcPlanLinie)()
End Class

Friend NotInheritable Class AvcPlanDoc
    Public Property Row As AvcDocumentRow
    ''' <summary>Slice AV03-10: <c>TZ_Salarii.IdSalariiH</c> of a salary document.</summary>
    Public Property IdSalariiH As Integer?
    Public ReadOnly Property Operatii As New List(Of AvcPlanOper)()
End Class

Friend NotInheritable Class AvcPlanNota
    Public Property IdUnitate As Integer
    Public Property IdSubunitate As Integer?
    Public Property NumarNC As Integer
    Public Property DataNc As Date?
    Public ReadOnly Property Documente As New List(Of AvcPlanDoc)()
End Class

''' <summary>What would be written: the notes with their documents, operations and lines, and what is left out with the reason.</summary>
Friend NotInheritable Class AvcOperatiiPlan
    Public ReadOnly Property Note As New List(Of AvcPlanNota)()
    ''' <summary>reason ▸ descriptions of the rows left out (operations or documents).</summary>
    Public ReadOnly Property Omise As New SortedDictionary(Of String, List(Of String))(StringComparer.Ordinal)
    ''' <summary>Slice ME01-40: reason ▸ the Access rows left out for it.</summary>
    Public ReadOnly Property OmiseSources As New Dictionary(Of String, List(Of AvcSourceRow))(StringComparer.Ordinal)
    ''' <summary>Slice ME01-44: the notes without any document. Nothing is in them, so they are not written; a warning, never a stop.</summary>
    Public ReadOnly Property EmptyNotes As New List(Of String)()
    ''' <summary>The Access rows of <see cref="EmptyNotes"/>.</summary>
    Public ReadOnly Property EmptyNoteSources As New List(Of AvcSourceRow)()
    Public ReadOnly Property UnitatiFaraSubunitate As New SortedSet(Of Integer)()
    ''' <summary>Slice ME01-36: the partners allocated to another partner of the target, and those the write adds.</summary>
    Public ReadOnly Property Partners As New AvcPartnerChanges()
    ''' <summary>Slice AV03-10: salary documents and operations left out because their pay roll is not available.</summary>
    Public Property SalaryOmitted As Integer
    ''' <summary>Slice AV04-01: reason ▸ the operations that ARE written but not tied to their template or template line.</summary>
    Public ReadOnly Property FaraLegatura As New SortedDictionary(Of String, List(Of (Text As String, Source As AvcSourceRow)))(StringComparer.Ordinal)

    ''' <summary>Slice AV04-01: notes an operation that is written with an empty template or template line.</summary>
    Public Sub Untied(k_reason As String, k_what As String, k_source As AvcSourceRow)
        Dim k_list As List(Of (Text As String, Source As AvcSourceRow)) = Nothing
        If Not FaraLegatura.TryGetValue(k_reason, k_list) Then
            k_list = New List(Of (Text As String, Source As AvcSourceRow))()
            FaraLegatura(k_reason) = k_list
        End If
        k_list.Add((k_what, k_source))
    End Sub

    ''' <summary>Slice AV04-01: how many planned operations got a template line, and how many a template.</summary>
    Public Function TiedCounts() As (Lines As Integer, Templates As Integer)
        Dim k_all = Note.SelectMany(Function(k_n) k_n.Documente).SelectMany(Function(k_d) k_d.Operatii).ToList()
        Return (k_all.Where(Function(k_o) k_o.IdSablonLinie.HasValue).Count(), k_all.Where(Function(k_o) k_o.IdSablon.HasValue).Count())
    End Function

    ''' <summary>IdUnitate ▸ the name the operator knows the unit by (<c>AlteDetalii</c>); the bare id when no context was given.</summary>
    Public Property UnitName As Func(Of Integer, String) = Function(k_id) k_id.ToString(CultureInfo.InvariantCulture)

    ''' <summary>The unit names of <see cref="UnitatiFaraSubunitate"/>, for the messages.</summary>
    Public Function UnitatiFaraSubunitateText() As String
        Return String.Join(", ", UnitatiFaraSubunitate.Select(Function(k_id) UnitName(k_id)).
                           OrderBy(Function(k_name) k_name, StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)))
    End Function

    Public Sub Omit(k_reason As String, k_what As String, k_sources As IEnumerable(Of AvcSourceRow))
        Dim k_list As List(Of String) = Nothing
        If Not Omise.TryGetValue(k_reason, k_list) Then
            k_list = New List(Of String)()
            Omise(k_reason) = k_list
            OmiseSources(k_reason) = New List(Of AvcSourceRow)()
        End If
        k_list.Add(k_what)
        OmiseSources(k_reason).AddRange(k_sources)
    End Sub

    ''' <summary>Slice AV03-10: <see cref="Omit"/> for a salary document or operation without its pay-roll key.</summary>
    Public Sub OmitSalary(k_reason As String, k_what As String, k_sources As IEnumerable(Of AvcSourceRow))
        SalaryOmitted += 1
        Omit(k_reason, k_what, k_sources)
    End Sub

    ''' <summary>The line that names an operation in the list of what was left out.</summary>
    Public Function Describe(k_op As AvcOperRow) As String
        Return $"operația {k_op.IdOperatie.ToString(CultureInfo.InvariantCulture)} (unitatea {UnitName(k_op.IdUnitate)}): {k_op.Explicatie}"
    End Function

    Public Function OperatiiCount() As Integer
        Return Note.Sum(Function(k_n) k_n.Documente.Sum(Function(k_d) k_d.Operatii.Count))
    End Function

    Public Function DocumenteCount() As Integer
        Return Note.Sum(Function(k_n) k_n.Documente.Count)
    End Function
End Class
