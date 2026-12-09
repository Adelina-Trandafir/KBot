Option Strict On
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice 0113-05: what the bar does while it speaks for a MAXIMISED popup window as well as for its own form. The popup
''' gave up its own caption bar, so this one shows the popup's title (<see cref="PopupWindowTitle"/>, bold, after
''' everything else) and lets a selector show the popup's choices in place of its own (<see cref="BorrowSelector"/>).
'''
''' <para><b>Borrowing never touches the bar's own state.</b> <see cref="GetSelectorKey"/> and the Set... methods keep
''' reading and writing what the host put there; only the drawing and the list use the borrowed choices.
''' <see cref="ClearBorrowedSelectors"/> therefore brings back exactly what the host holds now.</para>
'''
''' <para>All of it is run-time state: the designer neither sees nor serializes any of it.</para>
''' </summary>
Partial Public NotInheritable Class KBotCaptionBar

    Private _popupWindowTitle As String = String.Empty
    Private _closeButtonEnabled As Boolean = True
    Private _historyButtonEnabled As Boolean = True
    Private _selectorsLocked As Boolean

    ''' <summary>A pick in a selector that shows borrowed choices. <see cref="SelectorChanged"/> is NOT raised for it.</summary>
    Public Event BorrowedSelectorChanged As EventHandler(Of CaptionSelectorChangedEventArgs)

    ''' <summary>The host changed the choices, the key or the visibility of one of the bar's own selectors.</summary>
    Public Event SelectorsStateChanged As EventHandler

    ''' <summary>The title of the popup window, written bold after the title and the selectors. Empty = none.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property PopupWindowTitle As String
        Get
            Return _popupWindowTitle
        End Get
        Set(value As String)
            Dim k_text As String = If(value, String.Empty)
            If String.Equals(k_text, _popupWindowTitle, StringComparison.Ordinal) Then Return
            _popupWindowTitle = k_text
            Invalidate()
        End Set
    End Property

    ''' <summary>False = the X is drawn dimmed and does nothing (no hover, no click).</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CloseButtonEnabled As Boolean
        Get
            Return _closeButtonEnabled
        End Get
        Set(value As Boolean)
            If value = _closeButtonEnabled Then Return
            _closeButtonEnabled = value
            If Not value Then _hoverClose = False
            Invalidate()
        End Set
    End Property

    ''' <summary>False = the history button is drawn dimmed and does nothing.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property HistoryButtonEnabled As Boolean
        Get
            Return _historyButtonEnabled
        End Get
        Set(value As Boolean)
            If value = _historyButtonEnabled Then Return
            _historyButtonEnabled = value
            If Not value Then _historyButtonHover = False
            Invalidate()
        End Set
    End Property

    ''' <summary>True = only a selector with borrowed choices that may be picked opens; the others are drawn dimmed.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectorsLocked As Boolean
        Get
            Return _selectorsLocked
        End Get
        Set(value As Boolean)
            If value = _selectorsLocked Then Return
            _selectorsLocked = value
            For Each k_selector As TitleSelector In _selectors
                k_selector.Hover = False
            Next
            Invalidate()
        End Set
    End Property

    ''' <summary>
    ''' Shows <paramref name="k_items"/> in <paramref name="k_selector"/> instead of its own choices. Fewer than the
    ''' selector's minimum = it is not drawn at all. <paramref name="k_canPick"/> False = shown only, the list does not open.
    ''' </summary>
    Public Sub BorrowSelector(k_selector As String, k_items As IEnumerable(Of KeyValuePair(Of String, String)),
                              k_key As String, k_canPick As Boolean)
        Dim k_target As TitleSelector = Sel(k_selector)
        k_target.Borrowed = New BorrowedChoices(k_items, k_key, k_canPick)
        k_target.Hover = False
        k_target.Rect = Rectangle.Empty
        k_target.TextRect = Rectangle.Empty
        Invalidate()
    End Sub

    ''' <summary>Every selector shows its own choices again.</summary>
    Public Sub ClearBorrowedSelectors()
        For Each k_selector As TitleSelector In _selectors
            If k_selector.Borrowed Is Nothing Then Continue For
            k_selector.Borrowed = Nothing
            k_selector.Hover = False
            k_selector.Rect = Rectangle.Empty
            k_selector.TextRect = Rectangle.Empty
        Next
        Invalidate()
    End Sub

    ''' <summary>True when the bar's own state draws <paramref name="k_selector"/>.</summary>
    Public Function IsSelectorOffered(k_selector As String) As Boolean
        Return Sel(k_selector).OwnChoicesVisible
    End Function

    ''' <summary>A copy of the bar's own choices of <paramref name="k_selector"/>.</summary>
    Public Function GetSelectorItems(k_selector As String) As IReadOnlyList(Of KeyValuePair(Of String, String))
        Return Sel(k_selector).Items.ToList()
    End Function

    ''' <summary>Raises <see cref="SelectorChanged"/> as a pick in this bar's own list would (the selector does not move by itself).</summary>
    Public Sub PickSelector(k_selector As String, k_key As String)
        Dim k_target As TitleSelector = Sel(k_selector)
        If Not k_target.Items.Any(Function(k_p) String.Equals(k_p.Key, k_key, StringComparison.Ordinal)) Then
            Throw New ArgumentException($"Alegere necunoscută: '{k_key}'.", NameOf(k_key))
        End If
        If String.Equals(k_key, k_target.Key, StringComparison.Ordinal) Then Return
        RaiseEvent SelectorChanged(Me, New CaptionSelectorChangedEventArgs(k_target.Name, k_key))
    End Sub

    ' A selector opens unless the bar is locked and the selector holds nothing that may be picked. A single choice is not worth opening
    ' while it is the one chosen, but it is when nothing is chosen yet (slice AV02-13: the window of operations opened on «Toate»).
    Private Function CanOpenSelector(k_selector As TitleSelector) As Boolean
        If k_selector.Borrowed IsNot Nothing Then Return k_selector.Borrowed.CanPick
        Return Not _selectorsLocked AndAlso (Not k_selector.ShowSingleChoice OrElse k_selector.Items.Count > 1 OrElse String.IsNullOrEmpty(k_selector.Key))
    End Function

    ' The popup window's title: bold, from k_x to k_limit. Called only from OnPaint (transitive coverage).
    Private Sub DrawPopupWindowTitle(g As Graphics, k_x As Integer, k_limit As Integer)
        Dim k_left As Integer = k_x + ThemeShapes.ScaleDpi(Me, 24)
        Dim k_width As Integer = k_limit - ThemeShapes.ScaleDpi(Me, 12) - k_left
        If k_width <= 0 Then Return
        Using k_bold As New Font(Font, FontStyle.Bold)
            TextRenderer.DrawText(g, _popupWindowTitle, k_bold, New Rectangle(k_left, 0, k_width, Height), _titleColor,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
                TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using
    End Sub

    ''' <summary>Choices shown in place of a selector's own. POCO.</summary>
    Private NotInheritable Class BorrowedChoices
        Public ReadOnly Items As List(Of KeyValuePair(Of String, String))
        Public ReadOnly Key As String
        Public ReadOnly CanPick As Boolean

        Public Sub New(k_items As IEnumerable(Of KeyValuePair(Of String, String)), k_key As String, k_canPick As Boolean)
            Items = If(k_items Is Nothing, New List(Of KeyValuePair(Of String, String))(), k_items.ToList())
            Key = k_key
            CanPick = k_canPick
        End Sub
    End Class

End Class
