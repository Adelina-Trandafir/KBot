Option Strict On
Imports System.Globalization
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice 0133-01 -- THE SUBUNIT of the application. The operator chooses a subunit (or «Toate») in the title bar; the sector+source and the program come
' from it (SubunitChoice, held by the session). There is no source selector. <see cref="ApplySubunitChoice"/> is the only place of the main window
' that puts a choice in force: it fills the selector, writes the session and tells the page «Sumar Angajamente».
'
' The list holds every ACTIVE subunit (project ones too) whose source the year has; «Toate» stands first when there is something to choose. The pages
' that work on one subunit read <see cref="CurrentSubunitId"/> (Nothing on «Toate») and are told by <see cref="SubunitPicked"/> when the operator picks.
Partial Public Class KbotForm

    Public Event SubunitPicked As Action(Of String) Implements IPlanContHost.SubunitPicked, ISubunitHost.SubunitPicked

    Private _subunitati As IReadOnlyList(Of SubunitateInfo)
    ' False until the first choice of the open database is put in force.
    Private _subunitChosen As Boolean
    Private _subunitLoad As Object

    ''' <summary>The subunit in force; Nothing = «Toate» (or the unit has none).</summary>
    Public ReadOnly Property CurrentSubunitId As Integer? Implements IPlanContHost.CurrentSubunitId, ISubunitHost.CurrentSubunitId
        Get
            Return _session.IdSubunitate
        End Get
    End Property

    ' The sources of the year chosen in the title bar (empty = the periods are not read yet).
    Private Function YearSources() As List(Of String)
        Dim k_an As Integer? = AnulAles()
        If _state.Periods Is Nothing OrElse Not k_an.HasValue Then Return New List(Of String)()
        Return _state.Periods.Where(Function(k_p) k_p.AN = k_an.Value).Select(Function(k_p) k_p.SS).Distinct().ToList()
    End Function

    ''' <summary>The subunits (key, source and name) the selector lists, without «Toate»; empty when none is known.</summary>
    Friend Function SubunitChoices() As List(Of KeyValuePair(Of String, String))
        Return SubunitChoice.Offered(_subunitati, YearSources()).
            Select(Function(k_s) New KeyValuePair(Of String, String)(SubunitChoice.KeyOf(k_s), SubunitChoice.Label(k_s))).ToList()
    End Function

    ' The wish that keeps what is in force: 0 = «Toate», else the subunit.
    Private Function CurrentWish() As Integer?
        Return If(_session.ToateSursele, 0, _session.IdSubunitate)
    End Function

    ' The wish of the first choice of a database: every source when the tree is sorted by date (that sort always showed them all),
    ' else what this PC remembers (Nothing = nothing remembered: SubunitChoice.Pick starts from the last source of the login).
    Private Function FirstWish() As Integer?
        Return If(AppSettings.Current.TreeSortIsDate, 0, LastSubunitStore.Load(_session.DbName))
    End Function

    ''' <summary>
    ''' Puts a choice in force: the selector, the session, the page «Sumar Angajamente».
    ''' <paramref name="k_wish"/>: 0 = «Toate», a number = that subunit, Nothing = no wish. A director is always on «Toate».
    ''' True = the source the lists are narrowed to changed, so the caller reads the tree again.
    ''' </summary>
    Private Function ApplySubunitChoice(k_wish As Integer?) As Boolean
        Try
            Dim k_an As Integer? = AnulAles()
            If Not k_an.HasValue Then Return False
            Dim k_sources As List(Of String) = YearSources()
            Dim k_offered As List(Of SubunitateInfo) = SubunitChoice.Offered(_subunitati, k_sources)
            Dim k_pick As SubunitateInfo = If(ModDirector, Nothing, SubunitChoice.Pick(k_offered, k_sources, k_wish, _session.LastSS))
            Dim k_before As String = _session.SourceFilter

            ' The selector first: whoever hears the session's event reads the bar as it now is.
            ShowSubunitSelector(k_offered, k_sources, k_pick)
            _session.SelectSubunit(k_an.Value, k_pick)
            _subunitChosen = True
            AnuntaSursaSumarAngajamente(_session.SourceFilter)
            Return Not String.Equals(k_before, _session.SourceFilter, StringComparison.OrdinalIgnoreCase)
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.ApplySubunitChoice", ex)
            Throw
        End Try
    End Function

    Private Sub ShowSubunitSelector(k_offered As List(Of SubunitateInfo), k_sources As List(Of String), k_pick As SubunitateInfo)
        ' DIR1-05: a director is always on «Toate», so there is no choice to draw.
        If ModDirector Then
            capBar.ClearSelector(KBotCaptionBar.SelectorSubunit)
            Return
        End If
        Dim k_items As List(Of KeyValuePair(Of String, String)) = SubunitChoice.Items(k_offered, k_sources)
        Dim k_key As String = Nothing
        If k_pick IsNot Nothing Then
            k_key = SubunitChoice.KeyOf(k_pick)
        ElseIf k_items.Count > 0 Then
            k_key = SubunitChoice.AllKey
        End If
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key)
        capBar.SetSelectorShown(KBotCaptionBar.SelectorSubunit, k_items.Count >= 2)
    End Sub

    ''' <summary>Moves the choice to a key without raising <see cref="SubunitPicked"/> (a page that could not follow a pick puts it back).</summary>
    Public Sub SetSubunitKey(k_key As String) Implements IPlanContHost.SetSubunitKey, ISubunitHost.SetSubunitKey
        ApplySubunitChoice(WishOf(k_key))
    End Sub

    ' An unknown key is a programming error.
    Private Shared Function WishOf(k_key As String) As Integer
        If String.Equals(k_key, SubunitChoice.AllKey, StringComparison.Ordinal) Then Return 0
        Dim k_id As Integer
        If Not Integer.TryParse(k_key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then
            Throw New ArgumentException($"Subunitate necunoscută: '{k_key}'.", NameOf(k_key))
        End If
        Return k_id
    End Function

    ' The operator picked a choice of the subunit selector (called from CapBar_PeriodChanged). The choice is put in force and remembered,
    ' the pages are told, then the tree is read again when the source (or «Toate») changed.
    Private Async Function OnSubunitPickedAsync(k_key As String) As Task
        Dim k_reload As Boolean = ApplySubunitChoice(WishOf(k_key))
        RememberSubunit()
        RaiseEvent SubunitPicked(k_key)
        If k_reload AndAlso _grupaActiva Is Nothing Then Await LoadTreeAsync().ConfigureAwait(True)
    End Function

    ' On this PC: the choice itself. On the server: the source, as before. A write that fails does not undo the pick.
    Private Sub RememberSubunit()
        Try
            LastSubunitStore.Save(_session.DbName, If(_session.IdSubunitate, 0))
        Catch ex As Exception
            ' Already logged by Save; a convenience file is not a reason to bother the operator.
        End Try
        If _session.SectorSursa.Length > 0 Then
            _session.LastSS = _session.SectorSursa
            PersistLastSs(_session.SectorSursa)
        End If
    End Sub

    Private Sub ResetSubunitSelector()
        _subunitLoad = Nothing
        _subunitati = Nothing
        _subunitChosen = False
        capBar.ClearSelector(KBotCaptionBar.SelectorSubunit)
    End Sub

    ' Reads the subunits of the open database. False = they were not read (logged); the caller decides what to say.
    Private Async Function ReadSubunitsAsync() As Task(Of Boolean)
        Dim k_request As New Object()
        Try
            Dim k_api As IConturiApi = TryCast(_apiClient, IConturiApi)
            If k_api Is Nothing OrElse String.IsNullOrWhiteSpace(_session.DbName) OrElse String.IsNullOrWhiteSpace(_session.Token) Then Return False
            _subunitLoad = k_request
            Dim k_db As String = _session.DbName
            Dim k_gate As New ReauthGate(Function(p_action) WithReauth(Of Object)(p_action))
            Dim k_list = Await k_gate.RunAsync(Function() k_api.GetSubunitatiAsync(CancellationToken.None)).ConfigureAwait(True)
            If Not ReferenceEquals(_subunitLoad, k_request) OrElse Not String.Equals(k_db, _session.DbName, StringComparison.Ordinal) Then Return False
            _subunitati = k_list.OrderBy(Function(k_s) k_s.Denumire, NameComparer).ThenBy(Function(k_s) k_s.SursaSector, NameComparer).ToList()
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.ReadSubunitsAsync", ex)
            Return False
        Finally
            If ReferenceEquals(_subunitLoad, k_request) Then _subunitLoad = Nothing
        End Try
    End Function

    ' Reads the list again (a subunit may have been added or changed) and puts the choice in force again.
    ' UI boundary (async Sub): logs and swallows.
    Private Async Sub LoadSubunitsAsync()
        Try
            If _subunitLoad IsNot Nothing OrElse Not Await ReadSubunitsAsync().ConfigureAwait(True) Then Return
            If ApplySubunitChoice(If(_subunitChosen, CurrentWish(), FirstWish())) AndAlso _grupaActiva Is Nothing Then
                Await LoadTreeAsync().ConfigureAwait(True)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.LoadSubunitsAsync", ex)
        End Try
    End Sub

End Class
