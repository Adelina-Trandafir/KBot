Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls

''' <summary>
''' Slice AV10-01: the year and the source ONE popup window works on. The selectors of the application's title bar are locked
''' while a modal window is open, so a window that follows the source carries its own «Sursa/Sector» selector on its title bar.
''' This holds a private <see cref="SessionContext"/> that starts as the application's and changes only with that selector; the
''' application's own session is never written. The pages of the window listen to <see cref="SessionContext.PeriodChanged"/> of
''' the private session, as they do with the application's.
''' </summary>
Friend NotInheritable Class PopupPeriod

    Private ReadOnly _choices As List(Of KeyValuePair(Of String, String))

    ''' <summary>The session of the window: the one its pages are bound to.</summary>
    Public ReadOnly Property Session As SessionContext

    ''' <param name="k_main">The application's session at the moment the window opens.</param>
    ''' <param name="k_choices">The choices of the application's source selector (key, text), «Toate» included; empty = not read.</param>
    Public Sub New(k_main As SessionContext, k_choices As IEnumerable(Of KeyValuePair(Of String, String)))
        ArgumentNullException.ThrowIfNull(k_main)
        _Session = New SessionContext() With {
            .OperatorName = k_main.OperatorName, .Token = k_main.Token, .CF = k_main.CF, .NumeUnitate = k_main.NumeUnitate,
            .Role = k_main.Role, .DbName = k_main.DbName, .LastSS = k_main.LastSS}
        _Session.SetPeriod(k_main.An, k_main.SectorSursa, k_main.CodProgram, k_main.ToateSursele)
        _choices = If(k_choices Is Nothing, New List(Of KeyValuePair(Of String, String))(), k_choices.ToList())
    End Sub

    ''' <summary>The key of the choice in force: the source, or the «every source» key on «Toate».</summary>
    Public ReadOnly Property CurrentKey As String
        Get
            Return If(Session.ToateSursele, ApiClient.TreeAllSources, Session.SectorSursa)
        End Get
    End Property

    ''' <summary>Puts the source selector on the window's title bar; nothing when no source is in force.</summary>
    Public Sub ShowOn(k_bar As KBotCaptionBar)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            Dim k_key As String = CurrentKey
            If String.IsNullOrEmpty(k_key) Then Return
            If Not _choices.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then
                _choices.Insert(0, New KeyValuePair(Of String, String)(k_key, If(Session.ToateSursele, "Toate", k_key)))
            End If
            k_bar.SetSelectorItems(KBotCaptionBar.SelectorSector, _choices, k_key)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupPeriod.ShowOn", ex)
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Moves the selector to a choice and puts it in force on the window's session (raising its period event). The caller
    ''' settles what it has pending BEFORE this.
    ''' </summary>
    Public Sub Pick(k_bar As KBotCaptionBar, k_key As String)
        Try
            ArgumentNullException.ThrowIfNull(k_bar)
            If Not _choices.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then
                Throw New ArgumentException($"Unknown source choice '{k_key}'.", NameOf(k_key))
            End If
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

End Class
