' ============================================================================
'  TooltipTableModel.vb
'  Model intern și parser pentru tooltipuri de tip <table>.
'
'  Conține:
'    - TableConfig          : configurarea globală a tabelului (cu default-uri)
'    - TtCell               : model per-celulă
'    - TtRow                : model per-rând (celule + fundal)
'    - TooltipTableModel    : modelul complet (config + header + rows + footer)
'    - TooltipTableParser   : IsTableXml() + TryParse() (XmlDocument-based)
'
'  Dimensiunile XML sunt pixeli logici la 96 dpi. Fereastra le scalează la măsurare.
'  FontSize rămâne în puncte (GraphicsUnit.Point).
'
'  CONTRACT BUILDER (Faza 2 - clsTT_Table.ToXml):
'    - emite elementul <table> FĂRĂ prolog <?xml ?> (folosește documentElement.xml,
'      nu xmlDoc.xml). IsTableXml tolerează totuși un prolog, dacă apare.
'    - emite FontSize cu PUNCT zecimal (InvariantCulture), nu cu virgulă - altfel
'      Single.TryParse(InvariantCulture) de mai jos îl ignoră și cade pe default 8.5.
' ============================================================================

Option Strict On
Imports System.Globalization
Imports System.IO
Imports System.Xml

' ----------------------------------------------------------------------------
'  CONFIGURARE GLOBALĂ TABEL
'  Default-urile de mai jos sunt UNICA sursă de adevăr pentru valorile implicite
'  (am consolidat aici constantele TBL_DEFAULT_* din planul §9, ca să nu existe
'   două surse care pot diverge).
' ----------------------------------------------------------------------------
Friend Class TableConfig
    Public FontName As String = "Segoe UI"
    Public FontSize As Single = 8.5F
    Public CellPaddingH As Integer = 6
    Public CellPaddingV As Integer = 3
    Public RowHeight As Integer = 0                              ' 0 = auto (din font)
    Public MaxWidth As Integer = 0                              ' 0 = nelimitat (clamp exterior, S2)
    Public GridVisible As Boolean = True
    Public GridColor As Color = Color.FromArgb(204, 204, 204)  ' #CCCCCC
    Public HeaderBackColor As Color = Color.FromArgb(68, 114, 196)   ' #4472C4
    Public HeaderForeColor As Color = Color.White                    ' #FFFFFF
    Public FooterItalic As Boolean = False
    Public FooterSeparator As Boolean = True
End Class

' ----------------------------------------------------------------------------
'  CELULĂ
' ----------------------------------------------------------------------------
Friend Class TtCell
    Public Text As String = ""
    Public Width As Integer = 0                        ' 0 = auto (px deja scalați DPI)
    Public Align As HorizontalAlignment = HorizontalAlignment.Left
    Public Bold As Boolean = False
    Public Italic As Boolean = False
    Public ForeColor As Color = Color.Empty              ' Empty = moștenit
    Public BackColor As Color = Color.Empty              ' Empty = transparent
End Class

' ----------------------------------------------------------------------------
'  RÂND
' ----------------------------------------------------------------------------
Friend Class TtRow
    Public Cells As New List(Of TtCell)
    Public BackColor As Color = Color.Empty                            ' Empty = fără fundal de rând
End Class

' ----------------------------------------------------------------------------
'  MODEL COMPLET
' ----------------------------------------------------------------------------
Friend Class TooltipTableModel
    Public Config As New TableConfig
    Public HeaderRow As TtRow = Nothing                                ' Nothing dacă lipsește <header>
    Public Rows As New List(Of TtRow)
    Public FooterRow As TtRow = Nothing                                ' Nothing dacă lipsește <footer>
    Public ColCount As Integer = 0                                    ' calculat la parse (max celule/rând)
End Class

' ----------------------------------------------------------------------------
'  PARSER
' ----------------------------------------------------------------------------
Friend NotInheritable Class TooltipTableParser

    Private Sub New() ' clasă pur statică - fără instanțiere
    End Sub

    ''' <summary>
    ''' Detecție rapidă, fără parse complet. Tolerează un eventual prolog &lt;?xml ?&gt;.
    ''' </summary>
    Friend Shared Function IsTableXml(p_text As String) As Boolean
        If String.IsNullOrEmpty(p_text) Then Return False

        Dim t As String = p_text.TrimStart()

        ' Sări peste eventualul prolog XML (<?xml ... ?>)
        If t.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase) Then
            Dim idx As Integer = t.IndexOf("?>", StringComparison.Ordinal)
            If idx >= 0 Then t = t.Substring(idx + 2).TrimStart()
        End If

        Const tableTag As String = "<table"
        Return t.StartsWith(tableTag, StringComparison.OrdinalIgnoreCase) AndAlso
            (t.Length = tableTag.Length OrElse Char.IsWhiteSpace(t(tableTag.Length)) OrElse
                t(tableTag.Length) = ">"c OrElse t(tableTag.Length) = "/"c)
    End Function

    ''' <summary>
    ''' Parse complet. Returnează True + model, sau False + errorMsg dacă XML-ul e invalid.
    ''' Rândurile cu număr inegal de celule NU sunt eroare (se tolerează la Measure/Paint).
    ''' </summary>
    Friend Shared Function TryParse(p_text As String,
                                ByRef p_model As TooltipTableModel,
                                ByRef p_errorMsg As String) As Boolean
        p_model = Nothing
        p_errorMsg = Nothing
        Try
            Dim doc As New XmlDocument()
            Using reader As XmlReader = XmlReader.Create(New StringReader(p_text), New XmlReaderSettings With {
                .DtdProcessing = DtdProcessing.Prohibit,
                .XmlResolver = Nothing})
                doc.Load(reader)
            End Using

            Dim root As XmlElement = doc.DocumentElement
            If root Is Nothing OrElse root.Name <> "table" Then
                p_errorMsg = "Elementul rădăcină nu este <table>."
                Return False
            End If

            Dim m As New TooltipTableModel()
            ReadTableConfig(root, m.Config)

            Dim headerNode As XmlNode = root.SelectSingleNode("header")
            If headerNode IsNot Nothing Then m.HeaderRow = ReadRow(headerNode)

            For Each rowNode As XmlNode In root.SelectNodes("row")
                m.Rows.Add(ReadRow(rowNode))
            Next

            Dim footerNode As XmlNode = root.SelectSingleNode("footer")
            If footerNode IsNot Nothing Then m.FooterRow = ReadRow(footerNode)

            Dim colCount As Integer = 0
            If m.HeaderRow IsNot Nothing Then colCount = Math.Max(colCount, m.HeaderRow.Cells.Count)
            For Each r As TtRow In m.Rows
                colCount = Math.Max(colCount, r.Cells.Count)
            Next
            If m.FooterRow IsNot Nothing Then colCount = Math.Max(colCount, m.FooterRow.Cells.Count)
            m.ColCount = colCount

            If colCount = 0 Then
                p_errorMsg = "Tabelul nu conține nicio celulă."
                Return False
            End If

            p_model = m
            Return True
        Catch ex As Exception
            p_errorMsg = ex.Message
            Return False
        End Try
    End Function

    ' ========================================================================
    '  HELPERS PRIVATE
    ' ========================================================================

    Private Shared Sub ReadTableConfig(p_root As XmlElement, p_cfg As TableConfig)
        Dim s As String

        s = AttrStr(p_root, "FontName")
        If Not String.IsNullOrEmpty(s) Then p_cfg.FontName = s

        Dim fSize As Single
        If Single.TryParse(AttrStr(p_root, "FontSize"), NumberStyles.Float,
                           CultureInfo.InvariantCulture, fSize) AndAlso fSize > 0 Then
            p_cfg.FontSize = fSize
        End If

        Dim iv As Integer
        If Integer.TryParse(AttrStr(p_root, "CellPaddingH"), iv) AndAlso iv >= 0 Then p_cfg.CellPaddingH = iv
        If Integer.TryParse(AttrStr(p_root, "CellPaddingV"), iv) AndAlso iv >= 0 Then p_cfg.CellPaddingV = iv
        If Integer.TryParse(AttrStr(p_root, "RowHeight"), iv) AndAlso iv >= 0 Then p_cfg.RowHeight = iv
        If Integer.TryParse(AttrStr(p_root, "MaxWidth"), iv) AndAlso iv >= 0 Then p_cfg.MaxWidth = iv

        p_cfg.GridVisible = ParseBool(AttrStr(p_root, "GridVisible"), p_cfg.GridVisible)

        s = AttrStr(p_root, "GridColor")
        p_cfg.GridColor = KBotRichText.ParseColor(s, p_cfg.GridColor)

        s = AttrStr(p_root, "HeaderBackColor")
        p_cfg.HeaderBackColor = KBotRichText.ParseColor(s, p_cfg.HeaderBackColor)

        s = AttrStr(p_root, "HeaderForeColor")
        p_cfg.HeaderForeColor = KBotRichText.ParseColor(s, p_cfg.HeaderForeColor)

        p_cfg.FooterItalic = ParseBool(AttrStr(p_root, "FooterItalic"), p_cfg.FooterItalic)
        p_cfg.FooterSeparator = ParseBool(AttrStr(p_root, "FooterSeparator"), p_cfg.FooterSeparator)
    End Sub

    Private Shared Function ReadRow(p_rowNode As XmlNode) As TtRow
        Dim row As New TtRow()

        Dim bc As String = AttrStr(p_rowNode, "BackColor")
        row.BackColor = KBotRichText.ParseColor(bc, Color.Empty)

        For Each cellNode As XmlNode In p_rowNode.SelectNodes("cell")
            row.Cells.Add(ReadCell(cellNode))
        Next

        Return row
    End Function

    Private Shared Function ReadCell(p_cellNode As XmlNode) As TtCell
        Dim c As New TtCell() With {.Text = p_cellNode.InnerText}

        Dim wv As Integer
        If Integer.TryParse(AttrStr(p_cellNode, "Width"), wv) AndAlso wv > 0 Then c.Width = wv

        c.Align = ParseAlign(AttrStr(p_cellNode, "Align"))
        c.Bold = ParseBool(AttrStr(p_cellNode, "Bold"), False)
        c.Italic = ParseBool(AttrStr(p_cellNode, "Italic"), False)

        Dim fc As String = AttrStr(p_cellNode, "ForeColor")
        c.ForeColor = KBotRichText.ParseColor(fc, Color.Empty)

        Dim bc As String = AttrStr(p_cellNode, "BackColor")
        c.BackColor = KBotRichText.ParseColor(bc, Color.Empty)

        Return c
    End Function

    Private Shared Function AttrStr(p_node As XmlNode, p_attrName As String) As String
        If p_node Is Nothing OrElse p_node.Attributes Is Nothing Then Return ""
        Dim a As XmlAttribute = p_node.Attributes(p_attrName)
        If a Is Nothing Then Return ""
        Return a.Value
    End Function

    ''' <summary>Convenție boolean identică cu restul applier-elor: "1" / "-1" / "true".</summary>
    Private Shared Function ParseBool(p_value As String, p_fallback As Boolean) As Boolean
        If String.IsNullOrEmpty(p_value) Then Return p_fallback
        Dim v As String = p_value.Trim().ToLowerInvariant()
        Return (v = "1" OrElse v = "-1" OrElse v = "true")
    End Function

    Private Shared Function ParseAlign(p_value As String) As HorizontalAlignment
        If String.IsNullOrEmpty(p_value) Then Return HorizontalAlignment.Left
        Select Case p_value.Trim().ToLowerInvariant()
            Case "right" : Return HorizontalAlignment.Right
            Case "center" : Return HorizontalAlignment.Center
            Case Else : Return HorizontalAlignment.Left
        End Select
    End Function

End Class
