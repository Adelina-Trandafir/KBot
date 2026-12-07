Option Strict On
Imports System.Globalization
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice 01EF-02 (reworked 02.11.2026, operator) -- THE SUBUNIT of the application. K-BOT itself does not use it, but the accounting operations and the other Avacont
' operations (notes, orders of payment, the templates in use, ...) belong to a subunit, so the choice is the application's, like the year and the source: the selector
' of the title bar stands BEFORE «Sursa/Sector» and is drawn at ANY time, on any page, as soon as two or more subunits have the source in force. The pages read
' <see cref="CurrentSubunitId"/> when they work and are told by <see cref="SubunitPicked"/> when the operator picks another one.
'
' The subunits of the unit database are read once per database (and again when the database changes). Slice 0113-07 (operator, 06.12.2026): the title bar
' keeps ONLY the subunit selector -- «Sursa/Sector» is concealed (still the state holder, see KbotForm.Periods.vb) because every subunit belongs to a
' source. The list holds «Toate» (lifts the source filter: sector key «*») and every subunit that has a source in the year in force; picking a subunit
' also moves the source to ITS source. The pick moves the selector at once; a page that cannot follow (an edit it could not save) moves it back with <see cref="SetSubunitKey"/>.
' Slice 0113-08: when the accounting catalogue is empty, the bar lists the Unitati entries of the selected year instead, with «Toate»
' when there are two or more; picking an entry moves the source (and with it the program) of the session, as a subunit does.
Partial Public Class KbotForm

    Public Event SubunitPicked As Action(Of String) Implements IPlanContHost.SubunitPicked, ISubunitHost.SubunitPicked

    Private _subunitati As IReadOnlyList(Of SubunitateInfo)
    Private _unitatiCapbar As IReadOnlyList(Of UnitateCapbarInfo) = Array.Empty(Of UnitateCapbarInfo)()
    Private Const UnitatiCapbarKeyPrefix As String = "unitate:"
    Private _subunitCurent As Integer?
    Private _subunitLoad As Object

    ''' <summary>The subunit in force (the one shown in the title bar, or the only one of the source); Nothing = the unit has no subunit for this source.</summary>
    Public ReadOnly Property CurrentSubunitId As Integer? Implements IPlanContHost.CurrentSubunitId, ISubunitHost.CurrentSubunitId
        Get
            Return _subunitCurent
        End Get
    End Property

    ''' <summary>The sector+source of the subunit in force (empty when there is none): what the windows that follow the subunit show when the title bar says «Toate».</summary>
    Friend ReadOnly Property CurrentSubunitSs As String
        Get
            Dim k_sub As SubunitateInfo = If(_subunitati Is Nothing OrElse Not _subunitCurent.HasValue, Nothing,
                _subunitati.FirstOrDefault(Function(k_s) k_s.IdSubunitate = _subunitCurent.Value))
            Return If(k_sub Is Nothing, String.Empty, k_sub.SursaSector)
        End Get
    End Property

    ''' <summary>Slice 0113-05: the sector+source of a subunit; empty when the subunit is not known.</summary>
    Friend Function SubunitSourceOf(k_idSubunitate As Integer) As String
        Dim k_sub As SubunitateInfo = _subunitati?.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_idSubunitate)
        Return If(k_sub Is Nothing, String.Empty, k_sub.SursaSector)
    End Function

    ''' <summary>Slice 0113-05 / 0113-07: the subunits (key, source and name) of the year in force, as the selector lists them (without «Toate»); empty when none is known.</summary>
    Friend Function SubunitChoices() As List(Of KeyValuePair(Of String, String))
        Return SubunitsOfYear().
            OrderBy(Function(p_subunit) p_subunit.Denumire, NameComparer).
            Select(Function(k_s) New KeyValuePair(Of String, String)(k_s.IdSubunitate.ToString(CultureInfo.InvariantCulture), PopupPeriod.ChoiceText(k_s))).ToList()
    End Function

    ''' <summary>Moves the selector to a key without raising <see cref="SubunitPicked"/> (a page that could not follow a pick puts it back).</summary>
    Public Sub SetSubunitKey(k_key As String) Implements IPlanContHost.SetSubunitKey, ISubunitHost.SetSubunitKey
        Dim k_id As Integer
        _subunitCurent = If(Integer.TryParse(k_key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id), CType(k_id, Integer?), Nothing)
        capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)
    End Sub

    ' The operator picked a choice of the subunit selector in the title bar (called from CapBar_PeriodChanged). Slice 0113-07:
    '   - «Toate»: the source filter is lifted (the tree is read again); the subunit in force stays the one the pages work on,
    '     so SubunitPicked is NOT raised;
    '   - a subunit: it becomes the one in force, the source moves to its source (the pages follow the session's period event),
    '     then the pages are told, then the tree is read again when the source (or «Toate») changed.
    Private Async Function OnSubunitPickedAsync(k_key As String) As Task
        If k_key.StartsWith(UnitatiCapbarKeyPrefix, StringComparison.Ordinal) Then
            Await OnUnitatePickedAsync(k_key).ConfigureAwait(True)
            Return
        End If
        If String.Equals(k_key, SS_TOATE, StringComparison.Ordinal) Then
            capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, SS_TOATE)
            If ApplySourceKey(SS_TOATE) AndAlso _grupaActiva Is Nothing Then Await LoadTreeAsync().ConfigureAwait(True)
            Return
        End If
        Dim k_id As Integer
        If Not Integer.TryParse(k_key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then
            Throw New ArgumentException($"Subunitate necunoscută: '{k_key}'.", NameOf(k_key))
        End If
        Dim k_ss As String = SubunitSourceOf(k_id)
        SetSubunitKey(k_key)   ' before the source: the selector that follows the period event must keep this one
        Dim k_reload As Boolean = Not String.IsNullOrEmpty(k_ss) AndAlso ApplySourceKey(k_ss)
        RaiseEvent SubunitPicked(k_key)
        If k_reload AndAlso _grupaActiva Is Nothing Then Await LoadTreeAsync().ConfigureAwait(True)
    End Function

    ' Slice 0113-08: an entry of Unitati was picked. The session takes its source and the program the periods hold for it, and the
    ' tree is read again. No accounting subunit is in force here, so SubunitPicked is not raised.
    Private Async Function OnUnitatePickedAsync(k_key As String) As Task
        Dim k_unit As UnitateCapbarInfo = _unitatiCapbar.FirstOrDefault(
            Function(k_u) String.Equals(UnitatiCapbarKey(k_u), k_key, StringComparison.Ordinal))
        If k_unit Is Nothing Then Throw New ArgumentException($"Unitate necunoscută: '{k_key}'.", NameOf(k_key))

        If String.IsNullOrEmpty(k_unit.SursaSector) Then
            capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)
            Return
        End If
        Dim k_an As Integer? = AnulAles()
        Dim k_period As PeriodInfo = _state.Periods?.FirstOrDefault(
            Function(k_p) k_an.HasValue AndAlso k_p.AN = k_an.Value AndAlso
                          String.Equals(k_p.SS, k_unit.SursaSector, StringComparison.OrdinalIgnoreCase))
        If k_period Is Nothing Then
            KBotMessage.Show(Me,
                $"Sursa «{k_unit.SursaSector}» nu este între perioadele anului ales. A rămas alegerea dinainte.",
                "Sursă", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        capBar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)   ' before the source: the selector that follows the period event must keep this one
        If ApplySourceKey(k_period.SS) AndAlso _grupaActiva Is Nothing Then Await LoadTreeAsync().ConfigureAwait(True)
    End Function

    Private Shared Function UnitatiCapbarKey(k_unit As UnitateCapbarInfo) As String
        Return UnitatiCapbarKeyPrefix & k_unit.IdUnitate.ToString(CultureInfo.InvariantCulture)
    End Function

    ' The choices follow the working year and source. A failed catalogue read can be retried on a period change.
    ' UI boundary (event handler): logs and swallows.
    Private Sub SubunitSessionPeriodChanged(k_sender As Object, k_e As PeriodChangedEventArgs)
        Try
            ApplySubunitSelector()
            If _subunitati Is Nothing Then LoadSubunitsAsync()
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.SubunitSessionPeriodChanged", ex)
        End Try
    End Sub

    ' Slice 0113-07: the subunits that have a source in the year in force (a subunit whose source the year does not have could not be
    ' picked: the period of that year has no such source). Periods not read yet = every subunit. A subunit with no source stays in.
    Private Function SubunitsOfYear() As List(Of SubunitateInfo)
        Dim k_all As List(Of SubunitateInfo) = If(_subunitati, New List(Of SubunitateInfo)()).ToList()
        Dim k_an As Integer? = AnulAles()
        If _state.Periods Is Nothing OrElse Not k_an.HasValue Then Return k_all
        Dim k_sources As List(Of String) = _state.Periods.Where(Function(k_p) k_p.AN = k_an.Value).Select(Function(k_p) k_p.SS).ToList()
        Return k_all.Where(Function(k_s) String.IsNullOrEmpty(k_s.SursaSector) OrElse
            k_sources.Any(Function(k_x) String.Equals(k_x, k_s.SursaSector, StringComparison.OrdinalIgnoreCase))).ToList()
    End Function

    ' Fills the selector with «Toate» and every subunit of the year, and keeps the one in force when it is still among the ones of the source
    ' in force (every one on «Toate»), else the default one, else the first. The selector shows «Toate» while the source filter is lifted.
    Private Sub ApplySubunitSelector()
        Dim k_year As List(Of SubunitateInfo) = SubunitsOfYear()
        Dim k_pool As List(Of SubunitateInfo) = If(_session.ToateSursele OrElse String.IsNullOrEmpty(_session.SectorSursa), k_year,
            k_year.Where(Function(k_s) String.Equals(k_s.SursaSector, _session.SectorSursa, StringComparison.OrdinalIgnoreCase)).ToList())
        Dim k_keep As Integer? = _subunitCurent
        Dim k_pick As SubunitateInfo = k_pool.FirstOrDefault(Function(k_s) k_keep.HasValue AndAlso k_s.IdSubunitate = k_keep.Value)
        If k_pick Is Nothing Then k_pick = k_pool.FirstOrDefault(Function(k_s) k_s.Implicita)
        If k_pick Is Nothing Then k_pick = k_pool.FirstOrDefault()
        _subunitCurent = If(k_pick Is Nothing, Nothing, CType(k_pick.IdSubunitate, Integer?))

        If _unitatiCapbar.Count > 0 Then
            ApplyUnitatiCapbar()
            Return
        End If

        Dim k_drawn As Boolean = k_year.Count >= 2   ' with one subunit there is nothing to choose, and no source to choose either
        Dim k_items As New List(Of KeyValuePair(Of String, String))()
        If k_drawn Then k_items.Add(New KeyValuePair(Of String, String)(SS_TOATE, "Toate"))
        k_items.AddRange(SubunitChoices())
        Dim k_key As String = If(k_pick Is Nothing, Nothing, k_pick.IdSubunitate.ToString(CultureInfo.InvariantCulture))
        If k_drawn AndAlso _session.ToateSursele Then k_key = SS_TOATE
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key)
        capBar.SetSelectorShown(KBotCaptionBar.SelectorSubunit, k_drawn)
    End Sub

    Private Sub ApplyUnitatiCapbar()
        Dim k_year As Integer? = AnulAles()
        Dim k_rows = _unitatiCapbar.Where(Function(p_unit) k_year.HasValue AndAlso p_unit.An = k_year.Value).
            OrderBy(Function(p_unit) p_unit.Denumire, NameComparer).ThenBy(Function(p_unit) p_unit.SursaSector, NameComparer).ToList()
        Dim k_items As New List(Of KeyValuePair(Of String, String))()
        If k_rows.Count >= 2 Then k_items.Add(New KeyValuePair(Of String, String)(SS_TOATE, "Toate"))
        Dim k_current As String = capBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit)
        Dim k_keepKey As String = Nothing
        Dim k_sourceKey As String = Nothing
        For Each k_unit In k_rows
            Dim k_key As String = UnitatiCapbarKey(k_unit)
            Dim k_label = If(String.IsNullOrEmpty(k_unit.SursaSector), k_unit.Denumire, k_unit.SursaSector & " · " & k_unit.Denumire)
            k_items.Add(New KeyValuePair(Of String, String)(k_key, k_label))
            Dim k_ofSource As Boolean = String.Equals(k_unit.SursaSector, _session.SectorSursa, StringComparison.OrdinalIgnoreCase)
            If k_sourceKey Is Nothing AndAlso k_ofSource Then k_sourceKey = k_key
            If (k_ofSource OrElse String.IsNullOrEmpty(k_unit.SursaSector)) AndAlso String.Equals(k_key, k_current, StringComparison.Ordinal) Then k_keepKey = k_key
        Next
        ' The bar never names an entry of another source than the one the robot works on: no entry of that source = nothing selected.
        Dim k_selected As String = If(k_rows.Count >= 2 AndAlso _session.ToateSursele, SS_TOATE, If(k_keepKey, k_sourceKey))
        capBar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_selected, p_showSingleChoice:=True)
        capBar.SetSelectorShown(KBotCaptionBar.SelectorSubunit, k_items.Count > 0)
    End Sub

    Private Sub ResetSubunitSelector()
        _subunitLoad = Nothing
        _subunitati = Nothing
        _unitatiCapbar = Array.Empty(Of UnitateCapbarInfo)()
        _subunitCurent = Nothing
        capBar.ClearSelector(KBotCaptionBar.SelectorSubunit)
    End Sub

    ' UI boundary (async Sub): logs and swallows; without the list the selector simply stays hidden.
    Private Async Sub LoadSubunitsAsync(Optional p_forceRefresh As Boolean = False)
        If _subunitLoad IsNot Nothing AndAlso Not p_forceRefresh Then Return
        Dim k_request As New Object()
        Try
            Dim k_api As IConturiApi = TryCast(_apiClient, IConturiApi)
            If k_api Is Nothing OrElse String.IsNullOrWhiteSpace(_session.DbName) OrElse String.IsNullOrWhiteSpace(_session.Token) Then Return
            _subunitLoad = k_request
            Dim k_db As String = _session.DbName
            Dim k_gate As New ReauthGate(Function(p_action) WithReauth(Of Object)(p_action))
            Dim k_catalogue = Await k_gate.RunAsync(Function() k_api.GetSubunitatiCapbarAsync(CancellationToken.None)).ConfigureAwait(True)
            If Not ReferenceEquals(_subunitLoad, k_request) OrElse Not String.Equals(k_db, _session.DbName, StringComparison.Ordinal) Then Return
            _subunitati = k_catalogue.Subunitati
            _unitatiCapbar = k_catalogue.Unitati
            ApplySubunitSelector()
        Catch ex As Exception
            GlobalErrorLog.Write("KbotForm.LoadSubunitsAsync", ex)
        Finally
            If ReferenceEquals(_subunitLoad, k_request) Then _subunitLoad = Nothing
        End Try
    End Sub

End Class
