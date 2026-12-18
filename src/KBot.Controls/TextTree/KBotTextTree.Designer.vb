Option Strict On
Imports System.ComponentModel

''' <summary>
''' The DESIGNER half of <see cref="KBotTextTree"/> (slice TTRN-01): the one child control the surface
''' owns. Everything else the operator sees (expanders, bullets, text, selection) is PAINTED. The
''' context menu is a window of its own (<c>CustomPopup</c>), built when it is opened, like every
''' other popup of the program; it is not a child, so it is not declared here.
''' </summary>
Partial Public NotInheritable Class KBotTextTree

    Private components As IContainer

    ''' <summary>The vertical bar. Placed by the layout, hidden until the rows are taller than the surface.</summary>
    Friend WithEvents vScroll As KBotScrollBar

    Private Sub InitializeComponent()
        components = New Container()
        vScroll = New KBotScrollBar()
        SuspendLayout()
        '
        ' vScroll -- laid out by LayoutScrollBar; only the state belongs here
        '
        vScroll.Orientation = Orientation.Vertical
        vScroll.TabStop = False
        vScroll.Visible = False
        '
        ' KBotTextTree
        '
        Controls.Add(vScroll)
        ResumeLayout(False)
    End Sub

End Class
