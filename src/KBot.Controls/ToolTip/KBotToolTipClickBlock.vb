Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' A control that draws its own items (rows, cells, buttons): it says which one a floating label would
''' describe at a point, so a click can silence that one item and not the whole control.
''' </summary>
Friend Interface IKBotToolTipZones
    ''' <summary>The thing under the client point, compared with <c>Equals</c>; Nothing = nothing there.</summary>
    Function ToolTipObjectAt(k_point As Point) As Object
End Interface

''' <summary>
''' Slice 0035-03: what a click does to every <see cref="KBotToolTip"/>. A mouse button going down puts out
''' the label that is on screen and drops the one waiting to appear; no label comes back for the clicked
''' object until the pointer has left it (or the wheel has moved something else under it).
'''
''' <para>One message filter per UI thread, so the rule holds for every label without each host wiring it.
''' For a control that is not <see cref="IKBotToolTipZones"/> the object is the control itself.</para>
''' </summary>
Friend NotInheritable Class KBotToolTipClickBlock
    Implements IMessageFilter

    Private Const WM_NCMOUSEMOVE As Integer = &HA0
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const WM_NCRBUTTONDOWN As Integer = &HA4
    Private Const WM_NCMBUTTONDOWN As Integer = &HA7
    Private Const WM_MOUSEMOVE As Integer = &H200
    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_LBUTTONDBLCLK As Integer = &H203
    Private Const WM_RBUTTONDOWN As Integer = &H204
    Private Const WM_RBUTTONDBLCLK As Integer = &H206
    Private Const WM_MBUTTONDOWN As Integer = &H207
    Private Const WM_MBUTTONDBLCLK As Integer = &H209
    Private Const WM_MOUSEWHEEL As Integer = &H20A
    Private Const WM_XBUTTONDOWN As Integer = &H20B
    Private Const WM_XBUTTONDBLCLK As Integer = &H20D
    Private Const WM_MOUSEHWHEEL As Integer = &H20E
    Private Const WM_NCMOUSELEAVE As Integer = &H2A2
    Private Const WM_MOUSELEAVE As Integer = &H2A3

    <ThreadStatic> Private Shared s_current As KBotToolTipClickBlock

    ' The labels with something on screen or waiting.
    Private ReadOnly _live As New HashSet(Of KBotToolTip)()
    ' The clicked object that stays silent; Nothing = none.
    Private _control As Control
    Private _object As Object

    Private Sub New()
    End Sub

    ''' <summary>Adds the filter of this thread, once. Does nothing in the designer.</summary>
    Friend Shared Sub Install()
        If s_current IsNot Nothing Then Return
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return
        s_current = New KBotToolTipClickBlock()
        Application.AddMessageFilter(s_current)
    End Sub

    Friend Shared Sub Track(k_tip As KBotToolTip)
        Install()
        s_current?._live.Add(k_tip)
    End Sub

    Friend Shared Sub Untrack(k_tip As KBotToolTip)
        s_current?._live.Remove(k_tip)
    End Sub

    ''' <summary>True while the pointer is still on the clicked object of <paramref name="k_owner"/>.</summary>
    Friend Shared Function IsBlocked(k_owner As Control) As Boolean
        If k_owner Is Nothing OrElse s_current Is Nothing OrElse s_current._control IsNot k_owner Then Return False
        s_current.ReleaseIfLeft()
        Return s_current._control IsNot Nothing
    End Function

    ''' <summary>Forgets the clicked object (a drag starts: its labels are answers, not hover hints).</summary>
    Friend Shared Sub Release()
        If s_current Is Nothing Then Return
        s_current._control = Nothing
        s_current._object = Nothing
    End Sub

    ' UI boundary (message loop): log and swallow. Never consumes the message.
    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        Try
            Select Case m.Msg
                Case WM_LBUTTONDOWN, WM_RBUTTONDOWN, WM_MBUTTONDOWN, WM_XBUTTONDOWN,
                     WM_LBUTTONDBLCLK, WM_RBUTTONDBLCLK, WM_MBUTTONDBLCLK, WM_XBUTTONDBLCLK
                    Press(m.HWnd)
                Case WM_NCLBUTTONDOWN, WM_NCRBUTTONDOWN, WM_NCMBUTTONDOWN
                    HideAll()
                    Release()
                Case WM_MOUSEMOVE, WM_NCMOUSEMOVE, WM_MOUSELEAVE, WM_NCMOUSELEAVE
                    If _control IsNot Nothing Then ReleaseIfLeft()
                Case WM_MOUSEWHEEL, WM_MOUSEHWHEEL
                    Release()
            End Select
        Catch ex As Exception
            Release()
            GlobalErrorLog.Write("KBotToolTipClickBlock.PreFilterMessage", ex)
        End Try
        Return False
    End Function

    ' The filter runs before the control handles the press, so the object is the one the operator saw.
    Private Sub Press(k_handle As IntPtr)
        HideAll()
        Release()
        Dim k_control As Control = Control.FromChildHandle(k_handle)
        If k_control Is Nothing Then Return

        ' A child of a drawn control (the editor over a grid cell) stands for the item under it.
        Dim k_parent As Control = k_control.Parent
        If Not TypeOf k_control Is IKBotToolTipZones AndAlso TypeOf k_parent Is IKBotToolTipZones Then
            Dim k_item As Object = ObjectUnderPointer(k_parent)
            If k_item IsNot Nothing Then
                _control = k_parent
                _object = k_item
                Return
            End If
        End If

        _object = ObjectUnderPointer(k_control)
        If _object IsNot Nothing Then _control = k_control
    End Sub

    ' Geometry, not window events: a dialog opened by the click covers the object without the pointer leaving it.
    Private Sub ReleaseIfLeft()
        If _control Is Nothing Then Return
        If Not _control.IsDisposed AndAlso _control.IsHandleCreated AndAlso _control.Visible AndAlso
           Object.Equals(ObjectUnderPointer(_control), _object) Then Return
        Release()
    End Sub

    Private Shared Function ObjectUnderPointer(k_control As Control) As Object
        Dim k_point As Point = k_control.PointToClient(Cursor.Position)
        Dim k_zones As IKBotToolTipZones = TryCast(k_control, IKBotToolTipZones)
        If k_zones IsNot Nothing Then Return k_zones.ToolTipObjectAt(k_point)
        Return If(k_control.ClientRectangle.Contains(k_point), k_control, Nothing)
    End Function

    ' HideNow takes each label out of the set, hence the copy.
    Private Sub HideAll()
        If _live.Count = 0 Then Return
        Dim k_tips(_live.Count - 1) As KBotToolTip
        _live.CopyTo(k_tips)
        For Each k_tip As KBotToolTip In k_tips
            k_tip.HideNow()
        Next
        _live.Clear()
    End Sub

End Class
