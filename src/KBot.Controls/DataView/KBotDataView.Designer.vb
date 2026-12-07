Option Strict On
Imports System.Windows.Forms

''' <summary>
''' The designer part of <see cref="KBotDataView"/>. Per the house rule, ALL child controls are
''' declared here (never built in code on demand): the two floating editors and the two scroll
''' bars. Positions are set at runtime (layout places them), but the fields live in the Designer.
''' Only ONE editor is visible at a time, and only while a cell is being edited.
''' </summary>
Partial Class KBotDataView

    ''' <summary>The components container (standard designer contract).</summary>
    Private components As System.ComponentModel.IContainer

    ''' <summary>The floating text editor (hidden by default). Borderless and not auto-sized: slice 0085 sizes it to one line of the cell's text (see PlaceEditor).</summary>
    Friend WithEvents editText As TextBox

    ''' <summary>The floating combo editor (hidden by default): a KBotComboBox in cell editor mode (slice 0094), placed on the cell text like editText.</summary>
    Friend WithEvents editCombo As KBotComboBox

    ''' <summary>The floating combo of a group header (hidden by default), slice KE11: a KBotComboBox in cell editor mode, placed over the header cell of a column with <c>GroupHeaderCombo</c>.</summary>
    Friend WithEvents groupCombo As KBotComboBox

    ''' <summary>The floating number box of a group header (hidden by default), slice 02EF-02: placed over the aggregate of a column with <c>GroupHeaderEdit</c>.</summary>
    Friend WithEvents groupText As TextBox

    ''' <summary>The vertical scroll bar.</summary>
    Friend WithEvents vScroll As KBotScrollBar

    ''' <summary>The horizontal scroll bar.</summary>
    Friend WithEvents hScroll As KBotScrollBar

    ''' <summary>The clock of the header slide and funnel fade (slice DGV0-08); stopped except during a change.</summary>
    Friend WithEvents revealTimer As Timer

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.revealTimer = New Timer(Me.components)
        Me.editText = New TextBox()
        Me.editCombo = New KBotComboBox()
        Me.groupCombo = New KBotComboBox()
        Me.groupText = New TextBox()
        Me.vScroll = New KBotScrollBar()
        Me.hScroll = New KBotScrollBar()
        Me.SuspendLayout()
        '
        ' revealTimer -- header slide / funnel fade (slice DGV0-08)
        '
        Me.revealTimer.Interval = 15
        '
        ' editText -- floating text editor
        '
        Me.editText.AutoSize = False
        Me.editText.BorderStyle = BorderStyle.None
        Me.editText.Visible = False
        '
        ' editCombo -- floating combo editor
        '
        Me.editCombo.Visible = False
        '
        ' groupCombo -- floating combo of a group header
        '
        Me.groupCombo.Visible = False
        '
        ' groupText -- floating number box of a group header (slice 02EF-02)
        '
        Me.groupText.AutoSize = False
        Me.groupText.BorderStyle = BorderStyle.None
        Me.groupText.Visible = False
        '
        ' vScroll -- vertical bar (placed/shown by virtualization, slice 0010-02)
        '
        Me.vScroll.Orientation = Orientation.Vertical
        Me.vScroll.Visible = False
        '
        ' hScroll -- horizontal bar (placed/shown by virtualization, slice 0010-02)
        '
        Me.hScroll.Orientation = Orientation.Horizontal
        Me.hScroll.Visible = False
        '
        ' KBotDataView
        '
        Me.Controls.Add(Me.editText)
        Me.Controls.Add(Me.editCombo)
        Me.Controls.Add(Me.groupCombo)
        Me.Controls.Add(Me.groupText)
        Me.Controls.Add(Me.vScroll)
        Me.Controls.Add(Me.hScroll)
        Me.ResumeLayout(False)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                components?.Dispose()
                DisposeThemeResources()
                DisposeCellTooltip()
                DisposeButtonTips()
                DisposeGroupFonts()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

End Class
