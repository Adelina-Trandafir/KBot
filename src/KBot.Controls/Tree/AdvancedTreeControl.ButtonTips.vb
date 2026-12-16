Option Strict On
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Windows.Forms

''' <summary>
''' ETICHETELE BUTOANELOR arborelui (felia 0035): fiecare zonă apăsabilă din antet și din subsol
''' își poate spune, la survolare, la ce folosește.
'''
''' <para><b>De ce nu un <c>ToolTip</c> din WinForms.</b> Butoanele astea nu sunt controale — sunt
''' zone pictate în interiorul arborelui. <c>ToolTip</c> extinde CONTROALE, deci n-ar avea ce
''' extinde aici, iar dacă i s-ar da tot arborele, ar arăta același text peste toată suprafața
''' lui. Eticheta K-BOT (<see cref="KBotToolTip"/>) are, tocmai pentru asta,
''' <see cref="KBotToolTip.ShowAt"/>: se cheamă cu un conținut și o poziție, exact atunci când
''' survolarea intră într-o zonă anume.</para>
'''
''' <para><b>Textele sunt pe MAI MULTE RÂNDURI</b> (editor multilinie în grila de proprietăți) și
''' acceptă marcajele de text îmbogățit — primul rând poate fi un titlu îngroșat, restul o
''' explicație. Un buton fără text nu arată nimic: tăcerea e implicitul.</para>
'''
''' <para><b>Eticheta arborelui e a LUI</b> (<see cref="ButtonTooltip"/>), nu una împrumutată de
''' la formular: așa butoanele de arbore pot arăta altfel decât cele de formular, ceea ce e chiar
''' cerința — mai multe înfățișări pe același ecran. Cine vrea una singură peste tot îi poate
''' copia stilul.</para>
''' </summary>
Partial Public Class AdvancedTreeControl
    Implements IKBotToolTipZones

    ' Componenta care arată etichetele butoanelor. Se creează leneș, la prima nevoie, și
    ' NICIODATĂ în designer: ar însemna o fereastră deschisă în Visual Studio.
    Private _butonTooltip As KBotToolTip

    ' Ce buton e „în etichetă" acum. Fără el, fiecare pixel de mișcare peste același buton ar
    ' reprograma apariția, iar eticheta n-ar apărea niciodată.
    Private _tipButonCurent As String = Nothing
    Private ReadOnly _tipContinut As New KBotToolTipContent()

    ''' <summary>
    ''' Eticheta plutitoare cu care arborele își explică butoanele. Se poate îmbrăca din grila de
    ''' proprietăți (<c>ButtonTooltip.Style.…</c>) — culori, antet, subsol, linie despărțitoare.
    ''' </summary>
    <Category("K-BOT: Buttons")>
    <Description("Eticheta plutitoare care explică butoanele din antet și din subsol.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property ButtonTooltip As KBotToolTip
        Get
            If _butonTooltip Is Nothing Then _butonTooltip = New KBotToolTip()
            Return _butonTooltip
        End Get
    End Property

    ' ══════════════════════════════════════════════════════════════════════════
    ' TEXTELE — unul pentru fiecare buton desenat
    ' ══════════════════════════════════════════════════════════════════════════

    Private _tipHeaderSearchIcon As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta iconiței de căutare din antet (mai multe rânduri; acceptă <b>, <color=#…>).")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property HeaderSearchIconTooltip As String
        Get
            Return _tipHeaderSearchIcon
        End Get
        Set(value As String)
            _tipHeaderSearchIcon = If(value, String.Empty)
        End Set
    End Property

    Private _tipHeaderRightIcon As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta iconiței din dreapta antetului (mai multe rânduri).")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property HeaderRightIconTooltip As String
        Get
            Return _tipHeaderRightIcon
        End Get
        Set(value As String)
            _tipHeaderRightIcon = If(value, String.Empty)
        End Set
    End Property

    Private _tipFooterLeftIcon As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta iconiței din stânga subsolului (mai multe rânduri).")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property FooterLeftIconTooltip As String
        Get
            Return _tipFooterLeftIcon
        End Get
        Set(value As String)
            _tipFooterLeftIcon = If(value, String.Empty)
        End Set
    End Property

    Private _tipFooterRightIcon As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta iconiței din dreapta subsolului (mai multe rânduri).")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property FooterRightIconTooltip As String
        Get
            Return _tipFooterRightIcon
        End Get
        Set(value As String)
            _tipFooterRightIcon = If(value, String.Empty)
        End Set
    End Property

    ''' <summary>
    ''' Eticheta butonului de strângere. Are DOUĂ texte, fiindcă butonul are două înțelesuri:
    ''' „strânge" cât e desfăcut și „desfă" cât e strâns. Un singur text ar minți jumătate din timp.
    ''' </summary>
    Private _tipCollapseButton As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta butonului de strângere, cât arborele e DESFĂCUT (mai multe rânduri).")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property CollapseButtonTooltip As String
        Get
            Return _tipCollapseButton
        End Get
        Set(value As String)
            _tipCollapseButton = If(value, String.Empty)
        End Set
    End Property

    Private _tipExpandButton As String = String.Empty
    <Category("K-BOT: Buttons")>
    <Description("Eticheta butonului de strângere, cât arborele e STRÂNS. Gol = același text ca la desfăcut.")>
    <Editor(GetType(MultilineStringEditor), GetType(UITypeEditor))>
    <DefaultValue("")>
    Public Property ExpandButtonTooltip As String
        Get
            Return _tipExpandButton
        End Get
        Set(value As String)
            _tipExpandButton = If(value, String.Empty)
        End Set
    End Property

    ' ══════════════════════════════════════════════════════════════════════════
    ' AFIȘAREA
    ' ══════════════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Cere eticheta butonului identificat prin <paramref name="cheie"/> (o etichetă internă
    ''' stabilă, nu textul). Aceeași cheie de două ori la rând nu face nimic — eticheta rămâne
    ''' unde e. O cheie nouă sau <c>Nothing</c> stinge ce era.
    ''' </summary>
    Private Sub ShowButtonTip(cheie As String, text As String)
        Try
            If KBotDesignTime.IsDesignTime(Me) Then Return
            If String.Equals(cheie, _tipButonCurent, StringComparison.Ordinal) Then Return
            _tipButonCurent = cheie

            If String.IsNullOrEmpty(cheie) OrElse String.IsNullOrEmpty(text) Then
                _butonTooltip?.HideNow()
                Return
            End If

            _tipContinut.Text = text
            ButtonTooltip.ShowAt(Me, _tipContinut, Cursor.Position)
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.ShowButtonTip", ex)
        End Try
    End Sub

    ''' <summary>Stinge eticheta de buton (cursorul a plecat de pe orice buton).</summary>
    Friend Sub HideButtonTip()
        ShowButtonTip(Nothing, Nothing)
    End Sub

    ' Slice 0035-03: the thing under the point a tree label would describe -- a header or footer button, or a
    ' node. With «only on the icon» set, the node counts only on that icon. Covered by the Try of the click filter.
    Private Function ToolTipObjectAt(k_point As Point) As Object Implements IKBotToolTipZones.ToolTipObjectAt
        If Not ClientRectangle.Contains(k_point) Then Return Nothing

        If _headerVisible Then
            If _headerSearchIcon IsNot Nothing AndAlso HeaderSearchButtonRect.Contains(k_point) Then Return "hdr.search"
            If _headerRightIcon IsNot Nothing AndAlso HeaderRightButtonRect.Contains(k_point) Then Return "hdr.right"
        End If

        If _footerVisible AndAlso k_point.Y >= Me.Height - _footerHeight Then
            If FooterCollapseButtonRect.Contains(k_point) Then Return "ftr.button"
            If FooterRightButtonRect.Contains(k_point) Then Return "ftr.right"
            If FooterLeftButtonRect.Contains(k_point) Then Return "ftr.left"
            Return Nothing
        End If

        Dim k_item As TreeItem = HitTestItem(k_point)
        If k_item Is Nothing Then Return Nothing
        If k_point.X < (k_item.Level * m_Indent) + Me.AutoScrollPosition.X + PaddingTreeStartPx Then Return Nothing

        If _tooltipShowOnlyOnLeftIcon AndAlso Not IsOnTooltipIcon(GetLeftIconRect(k_item), k_point.X) Then Return Nothing
        If _tooltipShowOnlyOnRightIcon AndAlso Not IsOnTooltipIcon(GetRightIconRect(k_item), k_point.X) Then Return Nothing
        ' By key, so a host that reloads the tree on the click does not bring the label back.
        If String.IsNullOrEmpty(k_item.Key) Then Return k_item
        Return "node:" & k_item.Key
    End Function

    ' The same strip around an icon as ResetTooltip uses; a node without that icon counts whole.
    Private Function IsOnTooltipIcon(k_icon As Rectangle, k_x As Integer) As Boolean
        If k_icon = Rectangle.Empty Then Return True
        Return k_x >= k_icon.Left - PaddingTooltipIconHitPx AndAlso k_x <= k_icon.Right + PaddingTooltipIconHitPx
    End Function

    ''' <summary>
    ''' Decide, din stările de survolare deja calculate, ce etichetă se cuvine. Un singur loc: cele
    ''' patru iconițe și butonul de strângere nu pot fi survolate în același timp, deci nici nu
    ''' pot cere două etichete deodată.
    ''' </summary>
    Friend Sub RefreshButtonTip()
        Try
            If _headerSearchIconHover Then
                ShowButtonTip("hdr.search", _tipHeaderSearchIcon)
            ElseIf _headerRightIconHover Then
                ShowButtonTip("hdr.right", _tipHeaderRightIcon)
            ElseIf _footerLeftIconHover Then
                ShowButtonTip("ftr.left", _tipFooterLeftIcon)
            ElseIf _footerRightIconHover Then
                ShowButtonTip("ftr.right", _tipFooterRightIcon)
            ElseIf _footerButtonHover Then
                Dim t As String = If(_collapsed AndAlso Not String.IsNullOrEmpty(_tipExpandButton),
                                     _tipExpandButton, _tipCollapseButton)
                ShowButtonTip(If(_collapsed, "ftr.expand", "ftr.collapse"), t)
            Else
                HideButtonTip()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AdvancedTreeControl.RefreshButtonTip", ex)
        End Try
    End Sub

End Class
