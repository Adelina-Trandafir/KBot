Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' THE base of every modal window of the application (the DDF / ORD editors, the reception links, the CAB notes, the
''' reservations chart, the groups, the message catalog): a borderless, resizable window with its own caption bar that
''' <c>AvacontMain.ShowModalAsync</c> opens inside the area of the pages. One type, so one behaviour: the same opening
''' size, the same opening place (centred under the ribbon, slice 0113-03), the same resize band, and the same place when
''' maximised (under the ribbon, beside the side panel).
''' A window the operator must answer before going on inherits this, never <see cref="KBotShellForm"/> or
''' <see cref="KBotThemedForm"/> directly; <c>ShowModalAsync</c> accepts nothing else.
''' </summary>
Public Class KBotModalForm
    Inherits KBotShellForm

    Private _freeArea As Rectangle   ' screen: the owner under its ribbon; Empty = WinForms places the window

    ''' <summary>
    ''' Says, before the window is shown, where it opens: centred in <paramref name="k_freeArea"/> (screen coordinates),
    ''' the space of the owner window under its ribbon.
    ''' </summary>
    Public Sub SetOpeningPlace(k_freeArea As Rectangle)
        _freeArea = k_freeArea
        StartPosition = FormStartPosition.Manual
    End Sub

    ''' <summary>
    ''' Slice 0113-05: puts the shown window back in the middle of <paramref name="k_freeArea"/> (screen coordinates): the
    ''' owner moved or changed size while the window was maximised.
    ''' </summary>
    Public Sub CentreIn(k_freeArea As Rectangle)
        Try
            If k_freeArea.IsEmpty OrElse WindowState <> FormWindowState.Normal Then Return
            Location = OpeningLocation(Size, k_freeArea, Screen.FromRectangle(k_freeArea).WorkingArea)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotModalForm.CentreIn", ex)
            Throw
        End Try
    End Sub

    ' Placed here, not before ShowDialog: only now is the size final (autoscale, text size, theme fit).
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Try
            If _freeArea.IsEmpty OrElse WindowState <> FormWindowState.Normal Then Return
            Location = OpeningLocation(Size, _freeArea, Screen.FromRectangle(_freeArea).WorkingArea)
        Catch ex As Exception
            ' UI boundary (Load): log and swallow; the window opens where it is.
            GlobalErrorLog.Write("KBotModalForm.OnLoad", ex)
        End Try
    End Sub

    ' Centred in the part of the free area that is on the screen; bigger than it on an axis, it starts at its edge (so a
    ' window too tall starts right under the ribbon).
    Private Shared Function OpeningLocation(k_size As Size, k_free As Rectangle, k_screen As Rectangle) As Point
        Dim k_room As Rectangle = Rectangle.Intersect(k_free, k_screen)
        If k_room.IsEmpty Then k_room = k_free
        Return New Point(Math.Max(k_room.Left, k_room.X + (k_room.Width - k_size.Width) \ 2),
                         Math.Max(k_room.Top, k_room.Y + (k_room.Height - k_size.Height) \ 2))
    End Function
End Class
