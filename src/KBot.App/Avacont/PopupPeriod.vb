Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' Slice AV10-01: the year and the subunit ONE popup window works on. The selectors of the application's title bar are locked
''' while a modal window is open, so a window that follows the subunit carries its own selector on its title bar.
''' This holds a private <see cref="SessionContext"/> that starts as the application's and changes only with that selector; the
''' application's own session is never written. The pages of the window listen to <see cref="SessionContext.ContextChanged"/> of
''' the private session, as they do with the application's.
'''
''' <para>Slice 0133-01: the choice is a subunit or «Toate», by the rules of <see cref="SubunitChoice"/>. A window that lists the
''' subunits itself (<see cref="PlanContForm"/>, which keeps its own list) gives none here and uses only <see cref="Choose"/>,
''' <see cref="CurrentKey"/> and <see cref="Allows"/>.</para>
''' </summary>
Friend NotInheritable Class PopupPeriod

    Private ReadOnly _yearSources As List(Of String)
    Private ReadOnly _subunits As List(Of SubunitateInfo)

    ''' <summary>The session of the window: the one its pages are bound to.</summary>
    Public ReadOnly Property Session As SessionContext

    ''' <param name="k_main">The application's session at the moment the window opens.</param>
    ''' <param name="k_yearSources">The sources of the working year; empty = not read.</param>
    ''' <param name="k_subunits">The subunits of the unit; Nothing = the window lists them itself.</param>
    Public Sub New(k_main As SessionContext, k_yearSources As IEnumerable(Of String),
                   Optional k_subunits As IEnumerable(Of SubunitateInfo) = Nothing)
        ArgumentNullException.ThrowIfNull(k_main)
        _Session = New SessionContext() With {
            .OperatorName = k_main.OperatorName, .Token = k_main.Token, .CF = k_main.CF, .NumeUnitate = k_main.NumeUnitate,
            .Role = k_main.Role, .DbName = k_main.DbName, .LastSS = k_main.LastSS}
        _Session.SelectSubunit(k_main.An, k_main.Choice.Subunit)
        _yearSources = If(k_yearSources Is Nothing, New List(Of String)(), k_yearSources.ToList())
        _subunits = SubunitChoice.Offered(k_subunits, _yearSources)
    End Sub

    ''' <summary>The subunits this object lists; empty when the window lists them itself.</summary>
    Public ReadOnly Property Subunits As IReadOnlyList(Of SubunitateInfo)
        Get
            Return _subunits
        End Get
    End Property

    ''' <summary>The key of the choice in force: the subunit, or <see cref="SubunitChoice.AllKey"/>.</summary>
    Public ReadOnly Property CurrentKey As String
        Get
            Return Session.Choice.Key
        End Get
    End Property

    ''' <summary>True when a subunit of this source may be offered: the working year has it (every source when the year's are not known).</summary>
    Public Function Allows(k_ss As String) As Boolean
        Return String.IsNullOrEmpty(k_ss) OrElse _yearSources.Count = 0 OrElse
               _yearSources.Any(Function(k_x) String.Equals(k_x, k_ss, StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>Puts the subunits on the window's selector, «Toate» first when there is something to choose.</summary>
    Public Sub ShowOn(k_bar As KBotCaptionBar)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            Dim k_items As List(Of KeyValuePair(Of String, String)) = SubunitChoice.Items(_subunits, _yearSources)
            If k_items.Count < 2 Then Return
            Dim k_key As String = CurrentKey
            If Not k_items.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then k_key = Nothing
            k_bar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.ShowOn", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Puts a choice in force on the window's session (raising its period event); Nothing = «Toate».
    ''' The caller settles what it has pending BEFORE this.
    ''' </summary>
    Public Sub Choose(k_subunit As SubunitateInfo)
        Session.SelectSubunit(Session.An, k_subunit)
    End Sub

    ''' <summary>
    ''' The operator picked a choice of the window's selector (a subunit, or «Toate»): it comes in force and the selector moves
    ''' to it. The caller settles what it has pending BEFORE this.
    ''' </summary>
    Public Sub PickSubunit(k_bar As KBotCaptionBar, k_key As String)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            Dim k_subunit As SubunitateInfo = Nothing
            If Not String.Equals(k_key, SubunitChoice.AllKey, StringComparison.Ordinal) Then
                Dim k_id As Integer
                If Integer.TryParse(k_key, NumberStyles.Integer, CultureInfo.InvariantCulture, k_id) Then
                    k_subunit = _subunits.FirstOrDefault(Function(k_s) k_s.IdSubunitate = k_id)
                End If
                If k_subunit Is Nothing Then Throw New ArgumentException($"Subunitate necunoscută: '{k_key}'.", NameOf(k_key))
            End If
            Choose(k_subunit)
            k_bar.SetSelectorKey(KBotCaptionBar.SelectorSubunit, k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.PickSubunit", ex)
            Throw
        End Try
    End Sub

End Class
