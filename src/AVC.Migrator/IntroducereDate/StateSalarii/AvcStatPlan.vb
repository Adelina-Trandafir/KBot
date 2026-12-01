' Slice AV03-10: what the step «State de salarii» would write, and what it refuses.

''' <summary>An ANG row or a VA / PC / PN line, with the target keys found for it.</summary>
Friend NotInheritable Class AvcStatPlanRow
    Public Property Row As AvcStatRow
    Public Property Template As AvcSalTemplateRef
    ''' <summary>ANG only.</summary>
    Public Property IdClsf As Integer
    Public Property IdContDebit As Integer?
    Public Property IdContCredit As Integer?
    Public Property PartDebit As AvcPartnerAnswer
    Public Property PartCredit As AvcPartnerAnswer
    ''' <summary>ANG only: its VA, PC and PN lines.</summary>
    Public ReadOnly Property Lines As New List(Of AvcStatPlanRow)()
    ''' <summary>PC only: the VA line it pays.</summary>
    Public Property PaysVa As AvcStatPlanRow
End Class

''' <summary>A payment line of the Edusal file: under its PC line, or (old Access payments) only under its pay roll.</summary>
Friend NotInheritable Class AvcStatPlanEdusal
    Public Property Row As AvcStatEdusalRow
    Public Property IdClsf As Integer
    ''' <summary>The PC line it pays; Nothing = Access has no such line in that pay roll.</summary>
    Public Property Line As AvcStatPlanRow
End Class

''' <summary>One pay roll to write.</summary>
Friend NotInheritable Class AvcStatPlanStat
    Public Property Header As AvcStatHeaderRow
    Public Property IdSubunitate As Integer?
    Public Property ClsfF As String = String.Empty
    Public Property An As Integer
    Public Property Luna As Integer
    Public ReadOnly Property Ang As New List(Of AvcStatPlanRow)()
    Public ReadOnly Property Edusal As New List(Of AvcStatPlanEdusal)()
End Class

Friend NotInheritable Class AvcStatPlan
    Public ReadOnly Property Stats As New List(Of AvcStatPlanStat)()
    ''' <summary>Pay rolls the target already holds: left as they are.</summary>
    Public ReadOnly Property Existing As New List(Of AvcStatHeaderRow)()
    ''' <summary>Why something cannot be migrated -> the rows. Anything here stops the migration.</summary>
    Public ReadOnly Property Problems As New SortedDictionary(Of String, List(Of String))(StringComparer.Ordinal)
    Public ReadOnly Property ProblemSources As New Dictionary(Of String, List(Of AvcSourceRow))(StringComparer.Ordinal)
    Public ReadOnly Property Partners As New AvcPartnerChanges()
    Public ReadOnly Property UnitsWithoutSubunit As New SortedSet(Of Integer)()
    ''' <summary>ANG rows with an empty amount in Access: they stay empty.</summary>
    Public ReadOnly Property EmptyAmounts As New List(Of (Text As String, Source As AvcSourceRow))()
    ''' <summary>ANG rows whose month or form is not the header's (the header's is saved, as Access shows it).</summary>
    Public ReadOnly Property OtherMonth As New List(Of (Text As String, Source As AvcSourceRow))()
    ''' <summary>Edusal payments with no PC line in their pay roll: brought with the key of the pay roll only.</summary>
    Public ReadOnly Property WithoutPcLine As New List(Of (Text As String, Source As AvcSourceRow))()

    Public Sub Refuse(k_reason As String, k_what As String, ParamArray k_sources As AvcSourceRow())
        Dim k_list As List(Of String) = Nothing
        If Not Problems.TryGetValue(k_reason, k_list) Then
            k_list = New List(Of String)()
            Problems(k_reason) = k_list
            ProblemSources(k_reason) = New List(Of AvcSourceRow)()
        End If
        k_list.Add(k_what)
        ProblemSources(k_reason).AddRange(k_sources)
    End Sub

    Public Function AngCount() As Integer
        Return Stats.Sum(Function(k_s) k_s.Ang.Count)
    End Function

    ''' <summary>The lines of one kind (VA, PC or PN) in the pay rolls to write.</summary>
    Public Function LineCount(k_fel As String) As Integer
        Return Stats.Sum(Function(k_s) k_s.Ang.Sum(Function(k_a) k_a.Lines.Where(Function(k_l) k_l.Row.Fel = k_fel).Count()))
    End Function

    Public Function EdusalCount() As Integer
        Return Stats.Sum(Function(k_s) k_s.Edusal.Count)
    End Function
End Class
