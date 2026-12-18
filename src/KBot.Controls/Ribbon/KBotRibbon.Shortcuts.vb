Option Strict On
Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports KBot.Common

' Slice RBB0-01: the keyboard shortcuts of the ribbon's buttons (KBotRibbonButton.ShortcutKeys). A shortcut does what a click on
' its button does, and only while the button is on show and enabled; a key held down fires once.
Partial Public NotInheritable Class KBotRibbon

    Private Const WmKeyDown As Integer = &H100
    Private Const WasDownFlag As Long = &H40000000L   ' lParam bit 30: the key was down already (auto-repeat)

    Private _shortcutFilter As ShortcutFilter

    ''' <summary>
    ''' Which windows the shortcuts answer in: given the handle of the top-level window the key was pressed in, True = fire.
    ''' Nothing (the default) = only the form the ribbon stands on. A host with windows of its own over that form sets it.
    ''' </summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ShortcutScope As Func(Of IntPtr, Boolean)

    <DllImport("user32.dll")>
    Private Shared Function IsWindowEnabled(k_hwnd As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>The shortcut as written for the operator («Ctrl+S»); empty when there is none.</summary>
    Public Shared Function ShortcutText(k_keys As Keys) As String
        If k_keys = Keys.None Then Return String.Empty
        Return New KeysConverter().ConvertToInvariantString(k_keys)
    End Function

    Private Sub RegisterShortcuts()
        If _shortcutFilter IsNot Nothing OrElse KBotDesignTime.IsDesignTime(Me) Then Return
        _shortcutFilter = New ShortcutFilter(Me)
        Application.AddMessageFilter(_shortcutFilter)
    End Sub

    Private Sub UnregisterShortcuts()
        If _shortcutFilter Is Nothing Then Return
        Application.RemoveMessageFilter(_shortcutFilter)
        _shortcutFilter = Nothing
    End Sub

    Protected Overrides Sub OnHandleDestroyed(k_e As EventArgs)
        UnregisterShortcuts()
        MyBase.OnHandleDestroyed(k_e)
    End Sub

    ' True = the key was a shortcut of this ribbon and goes no further.
    Private Function HandleShortcut(ByRef k_message As Message) As Boolean
        If k_message.Msg <> WmKeyDown OrElse Not IsHandleCreated OrElse Not Visible Then Return False
        Dim k_keys As Keys = CType(CInt(k_message.WParam.ToInt64() And &HFFFFL), Keys) Or Control.ModifierKeys
        ' A shortcut has a modifier: a plain letter is typing. Slice RBB0-02: a function key (F1..F24) needs none.
        If (k_keys And Keys.Modifiers) = Keys.None AndAlso Not IsFunctionKey(k_keys) Then Return False
        Dim k_button As KBotRibbonButton = ShortcutButton(k_keys)
        If k_button Is Nothing Then Return False
        If Not ShortcutAllowed(AdobeNativeMethods.GetAncestor(k_message.HWnd, AdobeNativeMethods.GA_ROOT)) Then Return False
        If (k_message.LParam.ToInt64() And WasDownFlag) <> 0 Then Return True
        ' Raised after the message is done with: the command may open a window of its own.
        Dim k_key As String = k_button.Key
        BeginInvoke(New Action(Sub() RunShortcut(k_key)))
        Return True
    End Function

    ' Slice RBB0-02: F1..F24 as typed (no modifier): the key is not text, so it may be a shortcut on its own.
    Private Shared Function IsFunctionKey(k_keys As Keys) As Boolean
        Dim k_code As Keys = k_keys And Keys.KeyCode
        Return k_code >= Keys.F1 AndAlso k_code <= Keys.F24
    End Function

    Private Function ShortcutAllowed(k_root As IntPtr) As Boolean
        If k_root = IntPtr.Zero OrElse Not IsWindowEnabled(k_root) Then Return False
        If ShortcutScope IsNot Nothing Then Return ShortcutScope.Invoke(k_root)
        Dim k_form As Form = FindForm()
        Return k_form IsNot Nothing AndAlso k_form.IsHandleCreated AndAlso
               AdobeNativeMethods.GetAncestor(k_form.Handle, AdobeNativeMethods.GA_ROOT) = k_root
    End Function

    ' The button on show and enabled that has these keys: pinned, then the groups of the right end, then the tabs. A folded
    ' ribbon draws none of its groups, but their buttons still answer to their keys.
    Private Function ShortcutButton(k_keys As Keys) As KBotRibbonButton
        For Each k_button As KBotRibbonButton In _pinned
            If Answers(k_button, k_keys) Then Return k_button
        Next
        For Each k_group As KBotRibbonGroup In AllGroups()
            If Not k_group.Visible OrElse GroupLocked(k_group) Then Continue For
            For Each k_button As KBotRibbonButton In k_group.Buttons
                If Answers(k_button, k_keys) Then Return k_button
            Next
        Next
        Return Nothing
    End Function

    Private Shared Function Answers(k_button As KBotRibbonButton, k_keys As Keys) As Boolean
        Return k_button.Visible AndAlso k_button.Enabled AndAlso k_button.ShortcutKeys = k_keys
    End Function

    ' UI boundary (deferred call): the state may have changed since the key was pressed, so it is asked again.
    Private Sub RunShortcut(k_key As String)
        Try
            If IsDisposed Then Return
            Dim k_button As KBotRibbonButton = FindButton(k_key)
            If k_button Is Nothing OrElse Not k_button.Visible OrElse Not k_button.Enabled Then Return
            CloseFlyout()
            _tooltip?.HideNow()
            RaiseEvent ItemClicked(Me, New KBotRibbonItemClickedEventArgs(k_button))
        Catch ex As Exception
            GlobalErrorLog.Write("KBotRibbon.RunShortcut", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Where a popup of the button with this key opens, in the ribbon's own coordinates: the button's rectangle, or -- when it is
    ''' not drawn (folded ribbon, shortcut) -- a spot under the right end of the ribbon.
    ''' </summary>
    Public Function ButtonAnchor(k_key As String) As Rectangle
        Dim k_screen As Rectangle = ButtonScreenBounds(k_key)
        If Not k_screen.IsEmpty Then Return RectangleToClient(k_screen)
        Return New Rectangle(Math.Max(0, Width - Px(260)), Height - 1, Px(1), 1)
    End Function

    Private NotInheritable Class ShortcutFilter
        Implements IMessageFilter

        Private ReadOnly _owner As KBotRibbon

        Friend Sub New(k_owner As KBotRibbon)
            _owner = k_owner
        End Sub

        Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            Try
                Return _owner.HandleShortcut(m)
            Catch ex As Exception
                ' UI boundary (message pump): log and let the key through.
                GlobalErrorLog.Write("KBotRibbon.ShortcutFilter", ex)
                Return False
            End Try
        End Function
    End Class

End Class
