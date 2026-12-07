Option Strict On
Imports System.ComponentModel
Imports KBot.Common

''' <summary>
''' The combo for a CLASSIFICATION (slice CC00-01): the one to use whenever a classification is chosen. A <see cref="KBotComboBox"/> whose list is the
''' tree of the "Clasificatii" window -- capitol, subcapitol, titlu, articol, then the classification -- with folding headers.
'''
''' <list type="bullet">
''' <item>On opening, the classification already in the text part is highlighted and scrolled into view, its levels unfolded
''' (<see cref="HighlightCurrentOnDropDown"/>). It is only a look: nothing is selected and no event is raised.</item>
''' <item>The list can start folded at a level (<see cref="StartCollapsedAt"/>).</item>
''' <item>Typing finds a classification by its code or by its name (<see cref="ClasificatiiComboTree.Find"/>); a code typed without dots is found too.</item>
''' <item>The text part shows the code, the code and the name, or only the name (<see cref="DisplayMode"/>).</item>
''' </list>
'''
''' <para>Fill it with <see cref="SetClasificatii"/>; read the choice from <see cref="SelectedClasificatie"/> or <see cref="SelectedIdClsf"/>. It is editable and
''' limited to the list from the start. <see cref="KBotComboBox.InputMask"/> and the grouped items of the base class do not apply to it.</para>
''' </summary>
<ToolboxItem(True)>
Public Class ClasificatiiCombo
    Inherits KBotComboBox

    ' The behaviour lives in the settings (shared with the grid's combo editor); this control owns one set.
    Private ReadOnly _settings As New ClasificatiiComboSettings()
    Private ReadOnly _face As Func(Of Object, String)

    Public Sub New()
        MyBase.New()
        _face = Function(k_item As Object) _settings.FaceOf(k_item)
        CaptionSelector = _face
        TreeSettings = _settings
        MyBase.Editable = True
        MyBase.FindAsYouType = True
        MyBase.MaxDropDownItems = 12
        MyBase.FitDropDownToWorkingArea = True
        MyBase.PlaceholderInTextBox = True
        MyBase.SelectTextOnClick = True
    End Sub

    ' ── The defaults of this control (the base class has other ones) ───────────────

    ''' <summary>Typing is allowed (the base class default is off). A classification is always found by typing.</summary>
    <Category("K-BOT Combo")>
    <Description("Allow typing in the box. On by default for classifications.")>
    <DefaultValue(True)>
    Public Shadows Property Editable As Boolean
        Get
            Return MyBase.Editable
        End Get
        Set(k_value As Boolean)
            MyBase.Editable = k_value
        End Set
    End Property

    ''' <summary>The list shows the matching classifications while typing (on by default).</summary>
    <Category("K-BOT Combo")>
    <Description("Show the matching classifications in the list while typing. Needs Editable = True.")>
    <DefaultValue(True)>
    Public Shadows Property FindAsYouType As Boolean
        Get
            Return MyBase.FindAsYouType
        End Get
        Set(k_value As Boolean)
            MyBase.FindAsYouType = k_value
        End Set
    End Property

    ''' <summary>How many rows the list shows before it scrolls (12 by default: a tree needs more room than a plain list).</summary>
    <Category("K-BOT Combo")>
    <Description("How many rows the list shows before it scrolls. Minimum 1.")>
    <DefaultValue(12)>
    Public Shadows Property MaxDropDownItems As Integer
        Get
            Return MyBase.MaxDropDownItems
        End Get
        Set(k_value As Integer)
            MyBase.MaxDropDownItems = k_value
        End Set
    End Property

    ''' <summary>The placeholder shows inside the empty text box, pale, and goes away when the box is clicked (on by default; see <see cref="NoneAsPlaceholder"/>).</summary>
    <Category("K-BOT Combo")>
    <Description("Show the placeholder inside the empty text box; it goes away when the box gets the focus.")>
    <DefaultValue(True)>
    Public Shadows Property PlaceholderInTextBox As Boolean
        Get
            Return MyBase.PlaceholderInTextBox
        End Get
        Set(k_value As Boolean)
            MyBase.PlaceholderInTextBox = k_value
        End Set
    End Property

    ''' <summary>A click into the text box, a pick from the list and Enter select the whole text, so the next key replaces it (on by default).</summary>
    <Category("K-BOT Combo")>
    <Description("A click into the text box, a pick and Enter select the whole text.")>
    <DefaultValue(True)>
    Public Shadows Property SelectTextOnClick As Boolean
        Get
            Return MyBase.SelectTextOnClick
        End Get
        Set(k_value As Boolean)
            MyBase.SelectTextOnClick = k_value
        End Set
    End Property

    ''' <summary>The list stays inside the monitor's working area (on by default).</summary>
    <Category("K-BOT Combo")>
    <Description("Keep the list within the monitor's working area, showing fewer rows if needed.")>
    <DefaultValue(True)>
    Public Shadows Property FitDropDownToWorkingArea As Boolean
        Get
            Return MyBase.FitDropDownToWorkingArea
        End Get
        Set(k_value As Boolean)
            MyBase.FitDropDownToWorkingArea = k_value
        End Set
    End Property

    ' ── What this control adds ─────────────────────────────────────────────────────

    ''' <summary>What the text part shows for the chosen classification: the code, the code and the name, or only the name.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("What the text part shows: only the code, the code and the name, or only the name.")>
    <DefaultValue(ClasificatiiDisplayMode.CodeOnly)>
    Public Property DisplayMode As ClasificatiiDisplayMode
        Get
            Return _settings.DisplayMode
        End Get
        Set(k_value As ClasificatiiDisplayMode)
            If _settings.DisplayMode = k_value Then Return
            _settings.DisplayMode = k_value
            ' Setting the selector again writes the new face text of the chosen classification.
            CaptionSelector = _face
        End Set
    End Property

    ''' <summary>The level at which the list starts folded when it opens. <see cref="ClasificatiiLevel.None"/> = everything open. The level of the classification already
    ''' in the text part is opened anyway, so it can be seen.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("The level the list starts folded at (None = all open). The classification in the text part is always opened.")>
    <DefaultValue(ClasificatiiLevel.None)>
    Public Property StartCollapsedAt As ClasificatiiLevel
        Get
            Return _settings.StartCollapsedAt
        End Get
        Set(k_value As ClasificatiiLevel)
            _settings.StartCollapsedAt = k_value
        End Set
    End Property

    ''' <summary>On opening, scrolls to the classification already in the text part and highlights it (no selection event). Off = nothing is highlighted.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("On opening, scroll to and highlight the classification already in the text part. Only a look: no selection event.")>
    <DefaultValue(True)>
    Public Property HighlightCurrentOnDropDown As Boolean
        Get
            Return _settings.HighlightCurrentOnDropDown
        End Get
        Set(k_value As Boolean)
            _settings.HighlightCurrentOnDropDown = k_value
        End Set
    End Property

    ''' <summary>On (default) the list takes its width from its widest rows, between <see cref="MinDropDownWidth"/> and <see cref="MaxDropDownWidth"/>; the box and
    ''' <see cref="KBotComboBox.DropDownWidth"/> are still the least it can be.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("The list takes its width from its widest rows, between MinDropDownWidth and MaxDropDownWidth. Off = as wide as the box.")>
    <DefaultValue(True)>
    Public Property AutoDropDownWidth As Boolean
        Get
            Return _settings.AutoDropDownWidth
        End Get
        Set(k_value As Boolean)
            _settings.AutoDropDownWidth = k_value
        End Set
    End Property

    ''' <summary>The narrowest the automatic list is, even under a narrow box; logical px (60 to 2000).</summary>
    <Category("K-BOT Clasificatii")>
    <Description("The narrowest the automatic list is, even under a narrow box, px @96dpi.")>
    <DefaultValue(ClasificatiiComboSettings.DefaultMinDropDownWidth)>
    Public Property MinDropDownWidth As Integer
        Get
            Return _settings.MinDropDownWidth
        End Get
        Set(k_value As Integer)
            _settings.MinDropDownWidth = k_value
        End Set
    End Property

    ''' <summary>The widest the automatic list is made, however long a row is; logical px (60 to 2000).</summary>
    <Category("K-BOT Clasificatii")>
    <Description("The widest the automatic list is made, px @96dpi. A longer row is cut with dots.")>
    <DefaultValue(ClasificatiiComboSettings.DefaultMaxDropDownWidth)>
    Public Property MaxDropDownWidth As Integer
        Get
            Return _settings.MaxDropDownWidth
        End Get
        Set(k_value As Integer)
            _settings.MaxDropDownWidth = k_value
        End Set
    End Property

    ''' <summary>How far each level of the tree is indented in the list, logical px (6 to 40). The fold triangle of a header takes the same width.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("Indent of each tree level in the list, px @96dpi (6 to 40).")>
    <DefaultValue(ClasificatiiComboSettings.DefaultIndentStep)>
    Public Property IndentStep As Integer
        Get
            Return _settings.IndentStep
        End Get
        Set(k_value As Integer)
            _settings.IndentStep = k_value
        End Set
    End Property

    ''' <summary>Off (default): the classifications are put in the order of the "Clasificatii" window. On: they stay in the order given to <see cref="SetClasificatii"/>
    ''' (a branch sits where its first classification is). Takes effect at the next <see cref="SetClasificatii"/>.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("Keep the order the host gave (off = the order of the Clasificatii window). Takes effect at the next SetClasificatii.")>
    <DefaultValue(False)>
    Public Property KeepItemOrder As Boolean
        Get
            Return _settings.KeepItemOrder
        End Get
        Set(k_value As Boolean)
            _settings.KeepItemOrder = k_value
        End Set
    End Property

    ''' <summary>When not empty, the list starts with a row of this text that means "no classification" (e.g. "Fara clasificatie"): a choice, not an empty box.
    ''' Its item has <see cref="ClasificatiiComboItem.IsNone"/> and <see cref="NoneTag"/> as its Tag. Takes effect at the next <see cref="SetClasificatii"/>.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("Text of a first row meaning 'no classification' (empty = no such row). Takes effect at the next SetClasificatii.")>
    <DefaultValue("")>
    Public Property NoneText As String
        Get
            Return _settings.NoneText
        End Get
        Set(k_value As String)
            _settings.NoneText = If(k_value, String.Empty)
        End Set
    End Property

    ''' <summary>On (default): while the "no classification" row is chosen the text part is empty and <see cref="NoneText"/> shows as pale text that goes away when the box
    ''' is clicked; an empty box left by the operator means "no classification". Off: the text part holds <see cref="NoneText"/> as real text.</summary>
    <Category("K-BOT Clasificatii")>
    <Description("The 'no classification' row shows as pale placeholder text that disappears when the box is clicked, instead of real text.")>
    <DefaultValue(True)>
    Public Property NoneAsPlaceholder As Boolean
        Get
            Return _settings.NoneAsPlaceholder
        End Get
        Set(k_value As Boolean)
            _settings.NoneAsPlaceholder = k_value
            If IsNoneSelected Then CaptionSelector = _face
        End Set
    End Property

    ''' <summary>What the "no classification" row carries in its Tag (the host's own "none" object). Set it before <see cref="SetClasificatii"/>.</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property NoneTag As Object
        Get
            Return _settings.NoneTag
        End Get
        Set(k_value As Object)
            _settings.NoneTag = k_value
        End Set
    End Property

    ''' <summary>The header of the group at the top that lists the items with <see cref="ClasificatiiComboItem.Preferred"/> (they stay in the tree too).</summary>
    <Category("K-BOT Clasificatii")>
    <Description("Header of the top group listing the preferred classifications (they stay in the tree too).")>
    <DefaultValue("Preferate")>
    Public Property PreferredCaption As String
        Get
            Return _settings.PreferredCaption
        End Get
        Set(k_value As String)
            _settings.PreferredCaption = If(k_value, String.Empty)
        End Set
    End Property

    ''' <summary>The names of the upper levels given to <see cref="SetClasificatii"/>.</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property Names As ClasificatiiComboNames
        Get
            Return _settings.Names
        End Get
    End Property

    ''' <summary>
    ''' Replaces the list. The classifications are put in tree order. If the classification that was chosen is still there, it stays chosen (the
    ''' selection event is raised as for any reload: once for the empty list, once for the return).
    ''' </summary>
    Public Sub SetClasificatii(k_items As IEnumerable(Of ClasificatiiComboItem), k_names As ClasificatiiComboNames)
        Try
            ArgumentNullException.ThrowIfNull(k_items)
            Dim k_keep As ClasificatiiComboItem = SelectedClasificatie
            Dim k_sorted As List(Of ClasificatiiComboItem) = _settings.Arrange(k_items)
            _settings.Names = k_names
            BeginUpdate()
            Try
                Items.Clear()
                Items.AddRange(k_sorted)
            Finally
                EndUpdate()
            End Try
            If k_keep IsNot Nothing Then
                If k_keep.IsNone Then SelectNone() Else TrySelectIdClsf(k_keep.IdClsf)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("ClasificatiiCombo.SetClasificatii", ex)
            Throw
        End Try
    End Sub

    ''' <summary>The chosen classification; Nothing = none. A classification that is not in the list THROWS.</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedClasificatie As ClasificatiiComboItem
        Get
            Return TryCast(SelectedItem, ClasificatiiComboItem)
        End Get
        Set(k_value As ClasificatiiComboItem)
            SelectedItem = k_value
        End Set
    End Property

    ''' <summary>The database id of the chosen classification; Nothing = none. Setting an id that is not in the list THROWS (use <see cref="TrySelectIdClsf"/>).</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedIdClsf As Integer?
        Get
            Dim k_item As ClasificatiiComboItem = SelectedClasificatie
            Return If(k_item Is Nothing OrElse k_item.IsNone, CType(Nothing, Integer?), k_item.IdClsf)
        End Get
        Set(k_value As Integer?)
            If Not k_value.HasValue Then
                SelectedIndex = -1
            ElseIf Not TrySelectIdClsf(k_value.Value) Then
                Throw New ArgumentException($"The classification {k_value.Value} is not in the list.", NameOf(k_value))
            End If
        End Set
    End Property

    ''' <summary>Chooses the "no classification" row (see <see cref="NoneText"/>). False (and nothing changes) when there is no such row.</summary>
    Public Function SelectNone() As Boolean
        For k_i As Integer = 0 To Items.Count - 1
            Dim k_item As ClasificatiiComboItem = TryCast(Items(k_i), ClasificatiiComboItem)
            If k_item IsNot Nothing AndAlso k_item.IsNone Then
                SelectedIndex = k_i
                Return True
            End If
        Next
        Return False
    End Function

    ''' <summary>True when the "no classification" row is the chosen one.</summary>
    <Browsable(False)> <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property IsNoneSelected As Boolean
        Get
            Dim k_item As ClasificatiiComboItem = SelectedClasificatie
            Return k_item IsNot Nothing AndAlso k_item.IsNone
        End Get
    End Property

    ''' <summary>Chooses the classification with the id <paramref name="k_idClsf"/>. False (and nothing changes) when the list has no such classification.</summary>
    Public Function TrySelectIdClsf(k_idClsf As Integer) As Boolean
        For k_i As Integer = 0 To Items.Count - 1
            Dim k_item As ClasificatiiComboItem = TryCast(Items(k_i), ClasificatiiComboItem)
            If k_item IsNot Nothing AndAlso Not k_item.IsNone AndAlso k_item.IdClsf = k_idClsf Then
                SelectedIndex = k_i
                Return True
            End If
        Next
        Return False
    End Function
End Class
