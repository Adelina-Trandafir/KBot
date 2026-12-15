Option Strict On
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls

' Slice RBB0-01: the default commands of the ribbon (EDITARE, Import / Export), as a window sees them. The buttons are the
' ribbon's own (designer of AvacontMain); a window says which of them it wants and listens to the events raised for them.

''' <summary>The question «how does the button of this command look now». Left alone, the button is not shown.</summary>
Public NotInheritable Class ViewRibbonStateEventArgs
    Inherits EventArgs

    Public Sub New(k_action As KBotRibbonAction)
        Action = k_action
    End Sub

    Public ReadOnly Property Action As KBotRibbonAction
    Public Property State As ViewButtonState = ViewButtonState.Hidden
    ''' <summary>Tooltip title and body for this window; empty = the ones written in the designer stay.</summary>
    Public Property ToolTipHeader As String = String.Empty
    Public Property ToolTipText As String = String.Empty

    ''' <summary>Shown, and usable or dimmed.</summary>
    Public Sub Show(k_can As Boolean, k_header As String, k_text As String)
        State = If(k_can, ViewButtonState.Enabled, ViewButtonState.Dimmed)
        ToolTipHeader = k_header
        ToolTipText = k_text
    End Sub

End Class

''' <summary>A default command was pressed (button or shortcut): where a popup of it opens.</summary>
Public NotInheritable Class ViewRibbonActionEventArgs
    Inherits EventArgs

    Public Sub New(k_anchor As Control, k_anchorRect As Rectangle)
        Anchor = k_anchor
        AnchorRect = k_anchorRect
    End Sub

    ''' <summary>The ribbon.</summary>
    Public ReadOnly Property Anchor As Control
    ''' <summary>The button, in the client coordinates of <see cref="Anchor"/>.</summary>
    Public ReadOnly Property AnchorRect As Rectangle

End Class

''' <summary>One window's side of the default commands. The window tells the main window that something changed the way it
''' always did (<see cref="IViewRibbon.RibbonStateChanged"/>); the main window then asks again.</summary>
Public NotInheritable Class ViewRibbonActions

    Public Event QueryState As EventHandler(Of ViewRibbonStateEventArgs)
    Public Event AddClicked As EventHandler(Of ViewRibbonActionEventArgs)
    Public Event ModifyClicked As EventHandler(Of ViewRibbonActionEventArgs)
    Public Event SaveClicked As EventHandler(Of ViewRibbonActionEventArgs)
    Public Event DiscardClicked As EventHandler(Of ViewRibbonActionEventArgs)
    Public Event ImportClicked As EventHandler(Of ViewRibbonActionEventArgs)
    Public Event ExportClicked As EventHandler(Of ViewRibbonActionEventArgs)

    Public Function StateOf(k_action As KBotRibbonAction) As ViewRibbonStateEventArgs
        Dim k_state As New ViewRibbonStateEventArgs(k_action)
        RaiseEvent QueryState(Me, k_state)
        Return k_state
    End Function

    ''' <summary>Raises the event of the command, when the window has it usable now. UI boundary: logs and swallows.</summary>
    Public Sub Press(k_action As KBotRibbonAction, k_anchor As Control, k_anchorRect As Rectangle)
        Try
            If StateOf(k_action).State <> ViewButtonState.Enabled Then Return
            Dim k_args As New ViewRibbonActionEventArgs(k_anchor, k_anchorRect)
            Select Case k_action
                Case KBotRibbonAction.Add : RaiseEvent AddClicked(Me, k_args)
                Case KBotRibbonAction.Modify : RaiseEvent ModifyClicked(Me, k_args)
                Case KBotRibbonAction.Save : RaiseEvent SaveClicked(Me, k_args)
                Case KBotRibbonAction.Discard : RaiseEvent DiscardClicked(Me, k_args)
                Case KBotRibbonAction.Import : RaiseEvent ImportClicked(Me, k_args)
                Case KBotRibbonAction.Export : RaiseEvent ExportClicked(Me, k_args)
                Case Else : Throw New ArgumentException($"Unknown ribbon action '{k_action}'.", NameOf(k_action))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("ViewRibbonActions.Press", ex)
        End Try
    End Sub

End Class

''' <summary>A window, page or view that takes default commands of the ribbon. Nothing = none on screen now.</summary>
Public Interface IRibbonActionsView
    ReadOnly Property RibbonActions As ViewRibbonActions
End Interface
