Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice AV10-01: the year and the source ONE popup window works on. The selectors of the application's title bar are locked
''' while a modal window is open, so a window that follows the source carries its own selector on its title bar.
''' This holds a private <see cref="SessionContext"/> that starts as the application's and changes only with that selector; the
''' application's own session is never written. The pages of the window listen to <see cref="SessionContext.PeriodChanged"/> of
''' the private session, as they do with the application's.
'''
''' <para>Slice 0113-07 (operator, 06.12.2026): like the application's bar, the window's bar shows SUBUNITS, not sources. The source
''' selector stays on the bar as a concealed state holder; the choice of a subunit moves the source to ITS source («Toate» lifts it).
''' A window that lists the subunits itself (<see cref="PlanContForm"/>, which keeps its own list) gives none here and uses only
''' <see cref="ShowOn"/>, <see cref="Pick"/> and <see cref="Allows"/>.</para>
''' </summary>
Friend NotInheritable Class PopupPeriod

    Private ReadOnly _choices As List(Of KeyValuePair(Of String, String))
    Private ReadOnly _subunits As List(Of SubunitateInfo)
    Private _subunit As Integer?

    ''' <summary>The session of the window: the one its pages are bound to.</summary>
    Public ReadOnly Property Session As SessionContext

    ''' <param name="k_main">The application's session at the moment the window opens.</param>
    ''' <param name="k_choices">The choices of the application's source selector (key, text), «Toate» included; empty = not read.</param>
    ''' <param name="k_subunits">The subunits the window lists (only the active ones that have an offered source are kept); Nothing = the window lists them itself.</param>
    ''' <param name="k_startSubunit">The subunit in force in the application when the window opens; used when it belongs to the source in force.</param>
    Public Sub New(k_main As SessionContext, k_choices As IEnumerable(Of KeyValuePair(Of String, String)),
                   Optional k_subunits As IEnumerable(Of SubunitateInfo) = Nothing, Optional k_startSubunit As Integer? = Nothing)
        ArgumentNullException.ThrowIfNull(k_main)
        _Session = New SessionContext() With {
            .OperatorName = k_main.OperatorName, .Token = k_main.Token, .CF = k_main.CF, .NumeUnitate = k_main.NumeUnitate,
            .Role = k_main.Role, .DbName = k_main.DbName, .LastSS = k_main.LastSS}
        _Session.SetPeriod(k_main.An, k_main.SectorSursa, k_main.CodProgram, k_main.ToateSursele)
        _choices = If(k_choices Is Nothing, New List(Of KeyValuePair(Of String, String))(), k_choices.ToList())
        _subunits = If(k_subunits, Enumerable.Empty(Of SubunitateInfo)()).Where(Function(k_s) k_s.Activ AndAlso Allows(k_s.SursaSector)).ToList()
        _subunit = StartSubunit(k_startSubunit)
    End Sub

    ''' <summary>
    ''' Slice 0113-07: what every subunit selector writes for a subunit: its sector+source, then its name (just the name when it has no source).
    ''' The source stands first so that a selector cut with «…» on a narrow bar still shows it.
    ''' </summary>
    Friend Shared Function ChoiceText(k_sub As SubunitateInfo) As String
        ArgumentNullException.ThrowIfNull(k_sub)
        Return If(String.IsNullOrEmpty(k_sub.SursaSector), k_sub.Denumire, k_sub.SursaSector & " · " & k_sub.Denumire)
    End Function

    ''' <summary>The subunits this object lists (active ones that have an offered source); empty when the window lists them itself.</summary>
    Public ReadOnly Property Subunits As IReadOnlyList(Of SubunitateInfo)
        Get
            Return _subunits
        End Get
    End Property

    ''' <summary>The key of the choice in force: the source, or the «every source» key on «Toate».</summary>
    Public ReadOnly Property CurrentKey As String
        Get
            Return If(Session.ToateSursele, ApiClient.TreeAllSources, Session.SectorSursa)
        End Get
    End Property

    ''' <summary>The key the subunit selector shows: the «every source» key on «Toate», else the subunit in force (Nothing = none).</summary>
    Public ReadOnly Property SubunitKey As String
        Get
            If Session.ToateSursele Then Return ApiClient.TreeAllSources
            Return If(_subunit.HasValue, _subunit.Value.ToString(CultureInfo.InvariantCulture), Nothing)
        End Get
    End Property

    ''' <summary>True when a subunit of this source may be offered: the source is one of the choices (every source when the choices hold none). A subunit with no source stays in.</summary>
    Public Function Allows(k_ss As String) As Boolean
        If String.IsNullOrEmpty(k_ss) Then Return True
        Dim k_sources As List(Of String) = _choices.Where(Function(k_p) Not String.Equals(k_p.Key, ApiClient.TreeAllSources, StringComparison.Ordinal)).
            Select(Function(k_p) k_p.Key).ToList()
        Return k_sources.Count = 0 OrElse k_sources.Any(Function(k_x) String.Equals(k_x, k_ss, StringComparison.OrdinalIgnoreCase))
    End Function

    ' The subunit shown at the start: the application's when it belongs to the source in force, else the default one of that source, else the first
    ' (on «Toate» the same, over every subunit). Nothing = none to show.
    Private Function StartSubunit(k_start As Integer?) As Integer?
        Dim k_pool As List(Of SubunitateInfo) = If(Session.ToateSursele OrElse String.IsNullOrEmpty(Session.SectorSursa), _subunits,
            _subunits.Where(Function(k_s) String.Equals(k_s.SursaSector, Session.SectorSursa, StringComparison.OrdinalIgnoreCase)).ToList())
        Dim k_pick As SubunitateInfo = k_pool.FirstOrDefault(Function(k_s) k_start.HasValue AndAlso k_s.IdSubunitate = k_start.Value)
        If k_pick Is Nothing Then k_pick = k_pool.FirstOrDefault(Function(k_s) k_s.Implicita)
        If k_pick Is Nothing Then k_pick = k_pool.FirstOrDefault()
        Return If(k_pick Is Nothing, Nothing, CType(k_pick.IdSubunitate, Integer?))
    End Function

    ''' <summary>
    ''' Slice 0113-07: conceals the source selector of the window's bar (it stays the state holder) and, when this object lists the subunits,
    ''' puts them on the subunit selector with «Toate» first. Nothing more when no source is in force.
    ''' </summary>
    Public Sub ShowOn(k_bar As KBotCaptionBar)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            k_bar.SetSelectorConcealed(KBotCaptionBar.SelectorSector, True)
            Dim k_key As String = CurrentKey
            If String.IsNullOrEmpty(k_key) Then Return
            EnsureChoice(k_key)
            k_bar.SetSelectorKey(KBotCaptionBar.SelectorSector, k_key)
            If _subunits.Count < 2 Then Return
            Dim k_items As New List(Of KeyValuePair(Of String, String)) From {
                New KeyValuePair(Of String, String)(ApiClient.TreeAllSources, "Toate")}
            k_items.AddRange(_subunits.Select(Function(k_s) New KeyValuePair(Of String, String)(k_s.IdSubunitate.ToString(CultureInfo.InvariantCulture), ChoiceText(k_s))))
            k_bar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, SubunitKey)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.ShowOn", ex)
            Throw
        End Try
    End Sub

    ' A source (or «Toate») that is not among the choices yet is added: the application's list may not hold the one in force.
    Private Sub EnsureChoice(k_key As String)
        If _choices.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then Return
        _choices.Insert(0, New KeyValuePair(Of String, String)(k_key, If(String.Equals(k_key, ApiClient.TreeAllSources, StringComparison.Ordinal), "Toate", k_key)))
    End Sub

    ''' <summary>
    ''' Moves the source to a choice and puts it in force on the window's session (raising its period event). The caller
    ''' settles what it has pending BEFORE this.
    ''' </summary>
    Public Sub Pick(k_bar As KBotCaptionBar, k_key As String)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            EnsureChoice(k_key)
            k_bar.SetSelectorKey(KBotCaptionBar.SelectorSector, k_key)
            If String.Equals(k_key, ApiClient.TreeAllSources, StringComparison.Ordinal) Then
                ' «Toate»: the last concrete source stays on the session, as on the application's.
                Session.SetPeriod(Session.An, Session.SectorSursa, Session.CodProgram, k_toateSursele:=True)
            Else
                ' No page of these windows reads the program, so none is carried over from another source.
                Session.SetPeriod(Session.An, k_key, String.Empty)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.Pick", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Slice 0113-07: the operator picked a choice of the subunit selector (a subunit, or «Toate»): the source moves to the subunit's
    ''' source when it differs (or when «Toate» was on), and the selector moves to the choice. The caller settles what it has pending BEFORE this.
    ''' </summary>
    Public Sub PickSubunit(k_bar As KBotCaptionBar, k_key As String)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            If String.Equals(k_key, ApiClient.TreeAllSources, StringComparison.Ordinal) Then
                Pick(k_bar, k_key)
                k_bar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)
                Return
            End If
            Dim k_id As Integer
            If Not Integer.TryParse(k_key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then
                Throw New ArgumentException($"Subunitate necunoscută: '{k_key}'.", NameOf(k_key))
            End If
            Dim k_sub As SubunitateInfo = _subunits.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_id)
            If k_sub Is Nothing Then Throw New ArgumentException($"Subunitate necunoscută: '{k_key}'.", NameOf(k_key))
            _subunit = k_id
            If Not String.IsNullOrEmpty(k_sub.SursaSector) AndAlso
               (Session.ToateSursele OrElse Not String.Equals(Session.SectorSursa, k_sub.SursaSector, StringComparison.OrdinalIgnoreCase)) Then
                Pick(k_bar, k_sub.SursaSector)
            End If
            k_bar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.PickSubunit", ex)
            Throw
        End Try
    End Sub

End Class
