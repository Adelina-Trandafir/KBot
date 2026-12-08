Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Domain

''' <summary>
''' Slice 0133-01: the one place that says what is being worked on. The operator chooses a SUBUNIT (or «Toate»); its
''' sector+source and its program come from it and from nowhere else. <see cref="SessionContext"/> holds the choice in
''' force; the shared methods are the rules every subunit selector follows (what it lists, what it starts on).
''' </summary>
Public NotInheritable Class SubunitChoice

    ''' <summary>The key of «Toate» in a selector; also the «every source» value the tree request sends.</summary>
    Public Const AllKey As String = "*"

    ''' <summary>What the operator reads for <see cref="AllKey"/>.</summary>
    Public Const AllText As String = "Toate"

    ''' <summary>«Toate»: no subunit, so no source and no program.</summary>
    Public Shared ReadOnly Property All As SubunitChoice = New SubunitChoice(Nothing)

    ''' <param name="k_subunit">Nothing = «Toate».</param>
    Public Sub New(k_subunit As SubunitateInfo)
        _Subunit = k_subunit
    End Sub

    ''' <summary>The subunit chosen; Nothing = «Toate».</summary>
    Public ReadOnly Property Subunit As SubunitateInfo

    Public ReadOnly Property IsAll As Boolean
        Get
            Return Subunit Is Nothing
        End Get
    End Property

    Public ReadOnly Property IdSubunitate As Integer?
        Get
            Return If(Subunit Is Nothing, Nothing, CType(Subunit.IdSubunitate, Integer?))
        End Get
    End Property

    ''' <summary>Sector + source as 01A; empty on «Toate».</summary>
    Public ReadOnly Property SectorSursa As String
        Get
            Return If(Subunit?.SursaSector, String.Empty)
        End Get
    End Property

    ''' <summary>Empty on «Toate».</summary>
    Public ReadOnly Property CodProgram As String
        Get
            Return If(Subunit?.CodProgram, String.Empty)
        End Get
    End Property

    ''' <summary>The key a selector shows for this choice.</summary>
    Public ReadOnly Property Key As String
        Get
            Return If(Subunit Is Nothing, AllKey, KeyOf(Subunit))
        End Get
    End Property

    ''' <summary>What narrows a list: the sector+source, or <see cref="AllKey"/> on «Toate».</summary>
    Public ReadOnly Property SourceFilter As String
        Get
            Return If(Subunit Is Nothing, AllKey, SectorSursa)
        End Get
    End Property

    ' ── The rules of every subunit selector ─────────────────────────────────────

    Public Shared Function KeyOf(k_subunit As SubunitateInfo) As String
        ArgumentNullException.ThrowIfNull(k_subunit)
        Return k_subunit.IdSubunitate.ToString(CultureInfo.InvariantCulture)
    End Function

    ''' <summary>The source stands first, so that a selector cut with «…» on a narrow bar still shows it.</summary>
    Public Shared Function Label(k_subunit As SubunitateInfo) As String
        ArgumentNullException.ThrowIfNull(k_subunit)
        Return If(String.IsNullOrEmpty(k_subunit.SursaSector), k_subunit.Denumire, k_subunit.SursaSector & " · " & k_subunit.Denumire)
    End Function

    ''' <summary>
    ''' The subunits a selector lists, in the order given: the active ones whose source the year has
    ''' (<paramref name="k_yearSources"/> empty = the periods are not known, every source passes).
    ''' </summary>
    Public Shared Function Offered(k_subunits As IEnumerable(Of SubunitateInfo), k_yearSources As IReadOnlyCollection(Of String)) As List(Of SubunitateInfo)
        If k_subunits Is Nothing Then Return New List(Of SubunitateInfo)()
        Return k_subunits.Where(Function(k_s) k_s.Activ AndAlso HasSource(k_yearSources, k_s.SursaSector)).ToList()
    End Function

    Private Shared Function HasSource(k_yearSources As IReadOnlyCollection(Of String), k_ss As String) As Boolean
        Return k_yearSources Is Nothing OrElse k_yearSources.Count = 0 OrElse String.IsNullOrEmpty(k_ss) OrElse
               k_yearSources.Any(Function(k_x) String.Equals(k_x, k_ss, StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>True = «Toate» is a choice: two or more subunits, or one only while the year has a source it does not cover.</summary>
    Public Shared Function OffersAll(k_offered As IReadOnlyList(Of SubunitateInfo), k_yearSources As IReadOnlyCollection(Of String)) As Boolean
        ArgumentNullException.ThrowIfNull(k_offered)
        If k_offered.Count >= 2 Then Return True
        Return k_offered.Count = 1 AndAlso k_yearSources IsNot Nothing AndAlso
               k_yearSources.Any(Function(k_x) Not String.Equals(k_x, k_offered(0).SursaSector, StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>The choices of a selector (key, text), «Toate» first when it is one.</summary>
    Public Shared Function Items(k_offered As IReadOnlyList(Of SubunitateInfo),
                                 k_yearSources As IReadOnlyCollection(Of String)) As List(Of KeyValuePair(Of String, String))
        Dim k_items As New List(Of KeyValuePair(Of String, String))()
        If OffersAll(k_offered, k_yearSources) Then k_items.Add(New KeyValuePair(Of String, String)(AllKey, AllText))
        k_items.AddRange(k_offered.Select(Function(k_s) New KeyValuePair(Of String, String)(KeyOf(k_s), Label(k_s))))
        Return k_items
    End Function

    ''' <summary>
    ''' The subunit to put in force; Nothing = «Toate». <paramref name="k_wantedId"/>: 0 = «Toate», a number = that subunit,
    ''' Nothing = no wish. A wish the list cannot honour falls back to the default subunit of <paramref name="k_wantedSs"/>,
    ''' then the default one, then the first. Where «Toate» is not a choice, the only subunit is it.
    ''' </summary>
    Public Shared Function Pick(k_offered As IReadOnlyList(Of SubunitateInfo), k_yearSources As IReadOnlyCollection(Of String),
                                k_wantedId As Integer?, k_wantedSs As String) As SubunitateInfo
        ArgumentNullException.ThrowIfNull(k_offered)
        If k_offered.Count = 0 Then Return Nothing
        If Not OffersAll(k_offered, k_yearSources) Then Return k_offered(0)
        If k_wantedId.HasValue Then
            If k_wantedId.Value = 0 Then Return Nothing
            Dim k_wanted As SubunitateInfo = k_offered.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_wantedId.Value)
            If k_wanted IsNot Nothing Then Return k_wanted
        End If
        Dim k_ofSource As List(Of SubunitateInfo) = k_offered.Where(
            Function(k_s) String.Equals(k_s.SursaSector, k_wantedSs, StringComparison.OrdinalIgnoreCase)).ToList()
        Dim k_pool As IReadOnlyList(Of SubunitateInfo) = If(k_ofSource.Count > 0, k_ofSource, k_offered)
        Return If(k_pool.FirstOrDefault(Function(k_s) k_s.Implicita), k_pool(0))
    End Function

End Class
