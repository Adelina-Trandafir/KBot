Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV02-16: the subunit choice of a modal window that was opened while the application's title bar is on «Toate» (Nota manuala, Transport cadre).
''' The window shows the choices of the application's bar (without «Toate») in its own bar, warns the operator once it is on screen and drops the list
''' down; it shows no values until a subunit is picked. A pick goes to the application's bar as one of its own, then the window is told through
''' <see cref="Picked"/>. After the pick the list holds only that subunit: the window keeps working on it.
''' It is the same behaviour as «Operatii contabile» (OperatiiSabloaneForm.Subunitate.vb), for windows that have no pages to re-read.
''' </summary>
Friend NotInheritable Class PopupSubunitPicker

    Private ReadOnly _form As Form
    Private ReadOnly _bar As KBotCaptionBar
    Private ReadOnly _mainBar As KBotCaptionBar
    Private ReadOnly _session As SessionContext
    Private ReadOnly _text As String
    Private ReadOnly _caption As String
    Private _switching As Boolean

    ''' <summary>The operator picked a subunit and the application's bar took it: the window reads its data for it now.</summary>
    Public Event Picked As EventHandler(Of PopupSubunitPickedEventArgs)

    ''' <param name="k_form">The window.</param>
    ''' <param name="k_bar">The window's own caption bar: it carries the selector.</param>
    ''' <param name="k_mainBar">The application's caption bar: its subunit choices are the ones offered, and a pick goes to it.</param>
    ''' <param name="k_session">The application's session (the subunit in force after a pick).</param>
    ''' <param name="k_caption">The window's title in the warning box.</param>
    ''' <param name="k_text">What the warning tells the operator.</param>
    Public Sub New(k_form As Form, k_bar As KBotCaptionBar, k_mainBar As KBotCaptionBar, k_session As SessionContext, k_caption As String, k_text As String)
        ArgumentNullException.ThrowIfNull(k_form)
        ArgumentNullException.ThrowIfNull(k_bar)
        ArgumentNullException.ThrowIfNull(k_mainBar)
        ArgumentNullException.ThrowIfNull(k_session)
        _form = k_form
        _bar = k_bar
        _mainBar = k_mainBar
        _session = k_session
        _caption = k_caption
        _text = k_text
    End Sub

    ''' <summary>Draws the selector with the choices of the application's bar, none picked. False = there is nothing to pick from.</summary>
    Public Function Prepare() As Boolean
        Dim k_items As List(Of KeyValuePair(Of String, String)) = _mainBar.GetSelectorItems(KBotCaptionBar.SelectorSubunit).
            Where(Function(k_p) Not String.Equals(k_p.Key, SubunitChoice.AllKey, StringComparison.Ordinal)).ToList()
        If k_items.Count = 0 Then Return False
        _bar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_items, Nothing, p_showSingleChoice:=True)
        AddHandler _bar.SelectorChanged, AddressOf Bar_SelectorChanged
        Return True
    End Function

    ''' <summary>Tells the operator to pick and drops the list down. Call it once the window is shown. UI boundary: logs and swallows.</summary>
    Public Sub WarnAndDrop()
        Try
            KBotMessage.Show(_form, _text, _caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            If Not _form.IsDisposed Then _form.BeginInvoke(New Action(AddressOf DropList))
        Catch ex As Exception
            GlobalErrorLog.Write("PopupSubunitPicker.WarnAndDrop", ex)
        End Try
    End Sub

    ' On the window's own bar, or on the application's when the window is maximised and its own bar is hidden (the pick comes back through it).
    Private Sub DropList()
        Try
            If _form.IsDisposed Then Return
            Dim k_bar As KBotCaptionBar = If(_bar.Visible, _bar, _mainBar)
            k_bar.OpenSelector(KBotCaptionBar.SelectorSubunit)
        Catch ex As Exception
            GlobalErrorLog.Write("PopupSubunitPicker.DropList", ex)
        End Try
    End Sub

    ' UI boundary (event handler).
    Private Sub Bar_SelectorChanged(sender As Object, e As CaptionSelectorChangedEventArgs)
        Try
            If _switching OrElse _form.IsDisposed OrElse
               Not String.Equals(e.Selector, KBotCaptionBar.SelectorSubunit, StringComparison.Ordinal) Then Return
            _switching = True
            Try
                ' The application's bar takes the pick as one of its own. When it refuses (it says why), the window stays as it was.
                _mainBar.PickSelector(KBotCaptionBar.SelectorSubunit, e.Key)
                If _form.IsDisposed OrElse Not String.Equals(_mainBar.GetSelectorKey(KBotCaptionBar.SelectorSubunit), e.Key, StringComparison.Ordinal) Then Return
                Dim k_sid As Integer? = _session.IdSubunitate
                If Not k_sid.HasValue Then Return
                Dim k_chosen As List(Of KeyValuePair(Of String, String)) = _bar.GetSelectorItems(KBotCaptionBar.SelectorSubunit).
                    Where(Function(k_p) String.Equals(k_p.Key, e.Key, StringComparison.Ordinal)).ToList()
                ' The window works on this subunit from now on: its list holds only it.
                _bar.SetSelectorItems(KBotCaptionBar.SelectorSubunit, k_chosen, e.Key, p_showSingleChoice:=True)
                RaiseEvent Picked(Me, New PopupSubunitPickedEventArgs(k_sid.Value))
            Finally
                _switching = False
            End Try
        Catch ex As Exception
            GlobalErrorLog.Write("PopupSubunitPicker.Bar_SelectorChanged", ex)
        End Try
    End Sub

End Class

''' <summary>The subunit the operator picked in a <see cref="PopupSubunitPicker"/>.</summary>
Friend NotInheritable Class PopupSubunitPickedEventArgs
    Inherits EventArgs

    Public Sub New(k_idSubunitate As Integer)
        IdSubunitate = k_idSubunitate
    End Sub

    Public ReadOnly Property IdSubunitate As Integer
End Class
