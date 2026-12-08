Option Strict On
Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' Slice ADB0-02: says where the mouse and the keyboard would go right now, compared with the panel that holds Adobe, so
''' the bench can tell whether <see cref="AdobeSaveLock"/> really keeps the input away. Reads only; changes nothing.
''' Bench only.
''' </summary>
Public NotInheritable Class AdobeLockProbe

    Private Const VK_LBUTTON As Integer = &H1
    Private Const VK_CONTROL As Integer = &H11
    Private Const VK_S As Integer = &H53
    Private Const GA_PARENT As UInteger = 1UI
    Private Const CWP_SKIPINVISIBLE As UInteger = 1UI

    Private Sub New()
    End Sub

    ''' <summary>False = the panel is disabled (Adobe is locked).</summary>
    Public Shared Function IsInputEnabled(k_panel As IntPtr) As Boolean
        Return AdobeNativeMethods.IsWindowEnabled(k_panel)
    End Function

    Public Shared Function IsLeftButtonDown() As Boolean
        Return AdobeNativeMethods.GetAsyncKeyState(VK_LBUTTON) < 0
    End Function

    Public Shared Function IsCtrlSDown() As Boolean
        Return AdobeNativeMethods.GetAsyncKeyState(VK_CONTROL) < 0 AndAlso AdobeNativeMethods.GetAsyncKeyState(VK_S) < 0
    End Function

    ''' <summary>The mouse is inside the screen rectangle of the panel, whatever window is there.</summary>
    Public Shared Function IsMouseOverArea(k_panel As IntPtr) As Boolean
        Return AdobeNativeMethods.RectOnScreen(k_panel).Contains(Cursor.Position)
    End Function

    ''' <summary>The window Windows would give a click to now (a disabled window and all inside it are passed over).</summary>
    Public Shared Function WindowUnderMouse() As IntPtr
        Dim k_point As Point = Cursor.Position
        Return AdobeNativeMethods.WindowFromPoint(New AdobeNativeMethods.POINTSTRUCT With {.X = k_point.X, .Y = k_point.Y})
    End Function

    ''' <summary>
    ''' The deepest window of the panel lying under the mouse, DISABLED or not: the one the operator is pointing at, whether
    ''' or not it gets the click.
    ''' </summary>
    Public Shared Function PointedWindow(k_panel As IntPtr) As IntPtr
        Dim k_current As IntPtr = k_panel
        For k_depth As Integer = 1 To 32
            Dim k_point As New AdobeNativeMethods.POINTSTRUCT With {.X = Cursor.Position.X, .Y = Cursor.Position.Y}
            If Not AdobeNativeMethods.ScreenToClient(k_current, k_point) Then Exit For
            Dim k_child As IntPtr = AdobeNativeMethods.ChildWindowFromPointEx(k_current, k_point, CWP_SKIPINVISIBLE)
            If k_child = IntPtr.Zero OrElse k_child = k_current Then Exit For
            k_current = k_child
        Next
        Return k_current
    End Function

    ''' <summary>The window that would get a key now; Zero when it cannot be read.</summary>
    Public Shared Function KeyboardWindow() As IntPtr
        Dim k_info As New AdobeNativeMethods.GUITHREADINFO()
        k_info.cbSize = Runtime.InteropServices.Marshal.SizeOf(GetType(AdobeNativeMethods.GUITHREADINFO))
        If Not AdobeNativeMethods.GetGUIThreadInfo(0UI, k_info) Then Return IntPtr.Zero
        Return k_info.hwndFocus
    End Function

    ''' <summary>The window is inside the panel, or belongs to an Adobe process (a window of Adobe beside the panel).</summary>
    Public Shared Function IsAdobeWindow(k_panel As IntPtr, k_window As IntPtr) As Boolean
        If k_window = IntPtr.Zero Then Return False
        If IsInPanel(k_panel, k_window) Then Return True
        Dim k_name As String = ProcessName(AdobeNativeMethods.OwnerPid(k_window))
        Return k_name.StartsWith("Acro", StringComparison.OrdinalIgnoreCase) OrElse
               k_name.StartsWith("Adobe", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>True when neither the window nor any window it sits in is disabled.</summary>
    Public Shared Function CanReceiveInput(k_window As IntPtr) As Boolean
        Dim k_current As IntPtr = k_window
        While k_current <> IntPtr.Zero
            If Not AdobeNativeMethods.IsWindowEnabled(k_current) Then Return False
            k_current = AdobeNativeMethods.GetAncestor(k_current, GA_PARENT)
        End While
        Return k_window <> IntPtr.Zero
    End Function

    ''' <summary>Class, handle, process and place of a window, in Romanian. Never throws.</summary>
    Public Shared Function Describe(k_panel As IntPtr, k_window As IntPtr) As String
        Try
            If k_window = IntPtr.Zero Then Return "nimic"
            Dim k_pid As Integer = AdobeNativeMethods.OwnerPid(k_window)
            Return $"«{AdobeNativeMethods.GetClass(k_window)}» 0x{k_window.ToInt64():X}, {ProcessName(k_pid)} {k_pid}, " &
                   If(IsInPanel(k_panel, k_window), "în panoul Adobe", "în afara panoului")
        Catch ex As Exception
            GlobalErrorLog.Write("AdobeLockProbe.Describe", ex)
            Return "necunoscut"
        End Try
    End Function

    Private Shared Function IsInPanel(k_panel As IntPtr, k_window As IntPtr) As Boolean
        Return k_window = k_panel OrElse AdobeNativeMethods.IsChild(k_panel, k_window)
    End Function

    Private Shared Function ProcessName(k_pid As Integer) As String
        Try
            Using k_process As Process = Process.GetProcessById(k_pid)
                Return k_process.ProcessName
            End Using
        Catch ex As ArgumentException
            Return "proces închis"
        End Try
    End Function

End Class
