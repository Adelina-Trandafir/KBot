Option Strict On
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Controls

' Slice RBB0-01: the default buttons of the ribbon (the groups EDITARE and Import / Export, made in the designer) and the
' windows their keyboard shortcuts answer in.
Partial Public Class AvacontMain

    ' The tooltip written in the designer, kept while a window puts its own words on a button.
    Private ReadOnly _designerTips As New Dictionary(Of KBotRibbonButton, (Header As String, Text As String))()

    ' The commands of the window on screen; Nothing when it has none. Same choice of window as the view group.
    Private Function ActionsOnScreen() As ViewRibbonActions
        Dim k_modal As KBotModalForm = TopModal
        Dim k_source As Object = Nothing
        If k_modal IsNot Nothing Then
            If k_modal.Visible Then k_source = k_modal
        ElseIf CurrentPage IsNot Nothing Then
            k_source = CurrentPage
        ElseIf _baseIsShell Then
            k_source = _kbot.ActiveViewRibbon
        End If
        Return TryCast(k_source, IRibbonActionsView)?.RibbonActions
    End Function

    ' Shows the default buttons the window on screen wants. True = something changed.
    Private Function UpdateStandardButtons() As Boolean
        Dim k_actions As ViewRibbonActions = ActionsOnScreen()
        Dim k_changed As Boolean
        For Each k_group As KBotRibbonGroup In ribbon.StandardGroups
            For Each k_button As KBotRibbonButton In k_group.Buttons
                If k_button.Action = KBotRibbonAction.None Then Continue For
                Dim k_tip As (Header As String, Text As String) = Nothing
                If Not _designerTips.TryGetValue(k_button, k_tip) Then
                    k_tip = (k_button.ToolTipHeader, k_button.ToolTipText)
                    _designerTips(k_button) = k_tip
                End If
                Dim k_state As ViewRibbonStateEventArgs = k_actions?.StateOf(k_button.Action)
                Dim k_show As Boolean = k_state IsNot Nothing AndAlso k_state.State <> ViewButtonState.Hidden
                Dim k_enabled As Boolean = k_state IsNot Nothing AndAlso k_state.State = ViewButtonState.Enabled
                k_button.ToolTipHeader = If(k_show AndAlso Not String.IsNullOrEmpty(k_state.ToolTipHeader), k_state.ToolTipHeader, k_tip.Header)
                k_button.ToolTipText = If(k_show AndAlso Not String.IsNullOrEmpty(k_state.ToolTipText), k_state.ToolTipText, k_tip.Text)
                If k_button.Visible <> k_show OrElse k_button.Enabled <> k_enabled Then
                    k_button.Visible = k_show
                    k_button.Enabled = k_enabled
                    k_changed = True
                End If
            Next
        Next
        Return k_changed
    End Function

    ' A click (or shortcut) on a default button goes to the window on screen. True = the button was one of them.
    Private Function RunStandardAction(k_button As KBotRibbonButton) As Boolean
        If k_button.Action = KBotRibbonAction.None Then Return False
        Dim k_modal As KBotModalForm = TopModal
        If k_modal IsNot Nothing AndAlso Not ModalIsFree(k_modal) Then Return True
        ActionsOnScreen()?.Press(k_button.Action, ribbon, ribbon.ButtonAnchor(k_button.Key))
        Return True
    End Function

    ' The shortcuts answer in this window, or -- with a modal window open over it -- in that one. Never under a message box or
    ' another dialog (the window below is disabled then).
    Private Function ShortcutScopeAllows(k_root As IntPtr) As Boolean
        Dim k_modal As KBotModalForm = TopModal
        If k_modal IsNot Nothing Then Return ModalIsFree(k_modal) AndAlso k_root = k_modal.Handle
        Return k_root = Handle
    End Function

End Class
