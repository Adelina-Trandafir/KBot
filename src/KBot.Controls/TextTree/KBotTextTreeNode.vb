Option Strict On

''' <summary>
''' What a row of a <see cref="KBotTextTree"/> is (slice TTRN-01). The kind decides the font, the colour
''' and the place in the tree: nesting comes from the ORDER of the kinds, never from indentation.
''' </summary>
Public Enum KBotTextTreeKind
    ''' <summary>A big line on its own: no expander, parents nothing.</summary>
    Header = 0
    ''' <summary>A level-0 line with an expander (a version in the release notes).</summary>
    Title = 1
    ''' <summary>A line under the last Title (a group in the release notes).</summary>
    Subtitle = 2
    ''' <summary>A bullet under the last Subtitle (or under the last Title when there is no Subtitle).</summary>
    Content = 3
    ''' <summary>A plain line on its own (a headline, a closing question): content font, no bullet, no expander, parents nothing.</summary>
    Plain = 4
End Enum

''' <summary>One row of a <see cref="KBotTextTree"/>.</summary>
Public NotInheritable Class KBotTextTreeNode

    Private ReadOnly _children As New List(Of KBotTextTreeNode)()
    Private _expanded As Boolean

    Friend Sub New(k_owner As KBotTextTree, k_kind As KBotTextTreeKind, k_text As String,
                   k_parent As KBotTextTreeNode, k_expanded As Boolean)
        Owner = k_owner
        Kind = k_kind
        Text = If(k_text, String.Empty)
        Parent = k_parent
        _expanded = k_expanded
        Depth = If(k_parent Is Nothing, 0, k_parent.Depth + 1)
    End Sub

    Friend ReadOnly Property Owner As KBotTextTree
    Public ReadOnly Property Kind As KBotTextTreeKind
    Public ReadOnly Property Text As String
    Public ReadOnly Property Parent As KBotTextTreeNode
    Public ReadOnly Property Depth As Integer
    Public Property Tag As Object

    Public ReadOnly Property Children As IReadOnlyList(Of KBotTextTreeNode)
        Get
            Return _children
        End Get
    End Property

    Public ReadOnly Property HasChildren As Boolean
        Get
            Return _children.Count > 0
        End Get
    End Property

    ''' <summary>Open (children shown). A node without children keeps the value but shows nothing.</summary>
    Public Property Expanded As Boolean
        Get
            Return _expanded
        End Get
        Set(k_value As Boolean)
            If _expanded = k_value Then Return
            _expanded = k_value
            Owner.NodeExpandedChanged()
        End Set
    End Property

    Friend Sub AddChild(k_child As KBotTextTreeNode)
        _children.Add(k_child)
    End Sub

    ' ── Layout cache (device px, content coordinates; written by KBotTextTree.Layout) ──
    Friend RowIndex As Integer
    Friend RowTop As Integer
    Friend RowHeight As Integer
    Friend TextLeft As Integer
    Friend TextTop As Integer
    Friend LineHeight As Integer
    Friend LineStarts As Integer() = Array.Empty(Of Integer)()
    Friend LineLengths As Integer() = Array.Empty(Of Integer)()

    Public Overrides Function ToString() As String
        Return Kind.ToString() & ": " & Text
    End Function

End Class
