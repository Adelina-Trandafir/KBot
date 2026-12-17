Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' An editable text surface for SQL (slice ME01-05): keywords in the accent colour, strings in the success colour,
''' numbers in the warning colour, comments dim, quoted names (backticks) in the text colour but bold, and the placeholders
''' of the VERCON queries (<c>{{TABLE:...}}</c>, <c>%(name)s</c>) in the error colour so they stand out. Monospace, no word
''' wrap to start with, a tab is kept as a tab. Colours come from the active scheme until the operator pins one (C4).
''' SLICE-ME23-09: a right click on empty space (not on a character) opens a menu; its first row turns word wrap on / off.
'''
''' <para>The colouring is applied through the selection, a moment (<see cref="HighlightDelayMs"/>) after the last
''' keystroke, with painting and the caret kept as they were; it never changes the text. A paste is always taken as
''' plain text, so what the SQL was copied from does not bring its own fonts and colours along.</para>
''' </summary>
<ToolboxItem(True)>
Public Class KBotSqlBox
    Inherits KBotRichScrollBox
    Implements IThemedControl

    ''' <summary>Past this length the colouring is skipped: it would make typing lag, and no query is this long.</summary>
    Private Const MaxHighlightLength As Integer = 200000

    ''' <summary>The wait after the last keystroke before the text is coloured, in ms.</summary>
    Public Const HighlightDelayMs As Integer = 180

    Private Const WM_SETREDRAW As Integer = &HB
    Private Const EM_GETSCROLLPOS As Integer = &H4DD
    Private Const EM_SETSCROLLPOS As Integer = &H4DE

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(k_handle As IntPtr, k_msg As Integer, k_wParam As Integer, ByRef k_lParam As Point) As Integer
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(k_handle As IntPtr, k_msg As Integer, k_wParam As Integer, k_lParam As Integer) As Integer
    End Function

    Private Shared ReadOnly Keywords As String = "SELECT|FROM|WHERE|AND|OR|NOT|IN|IS|NULL|LIKE|BETWEEN|EXISTS|JOIN|INNER|LEFT|RIGHT|OUTER|CROSS|ON|USING|AS|" &
        "GROUP|BY|ORDER|HAVING|LIMIT|OFFSET|UNION|ALL|DISTINCT|CASE|WHEN|THEN|ELSE|END|ASC|DESC|WITH|" &
        "INSERT|INTO|VALUES|UPDATE|SET|DELETE|CREATE|ALTER|DROP|TABLE|VIEW|INDEX|TRUNCATE|" &
        "COUNT|SUM|AVG|MIN|MAX|COALESCE|IFNULL|NULLIF|IF|CAST|CONCAT|SUBSTRING|ROUND|DATE|YEAR|MONTH|TRUE|FALSE|CURRENT_DATE|CURRENT_TIMESTAMP"

    ' SLICE-ME23-09: the MariaDB functions. Coloured only when "(" follows, so a column named Day, Time or Position stays plain.
    Private Shared ReadOnly FunctionNames As String =
        "ABS|ADDDATE|ADDTIME|ASCII|AVG|BIT_AND|BIT_OR|BIT_XOR|CAST|CEIL|CEILING|CHAR|CHAR_LENGTH|CHARACTER_LENGTH|COALESCE|CONCAT|CONCAT_WS|CONV|CONVERT|COUNT|CRC32|CURDATE|CURTIME|" &
        "DATABASE|DATE|DATEDIFF|DATE_ADD|DATE_FORMAT|DATE_SUB|DAY|DAYNAME|DAYOFMONTH|DAYOFWEEK|DAYOFYEAR|DENSE_RANK|EXTRACT|FIELD|FIND_IN_SET|FIRST_VALUE|FLOOR|FORMAT|FOUND_ROWS|" &
        "FROM_UNIXTIME|GREATEST|GROUP_CONCAT|HEX|HOUR|IF|IFNULL|INSTR|ISNULL|JSON_ARRAY|JSON_ARRAYAGG|JSON_EXTRACT|JSON_OBJECT|JSON_OBJECTAGG|JSON_UNQUOTE|JSON_VALUE|LAG|" &
        "LAST_DAY|LAST_INSERT_ID|LAST_VALUE|LCASE|LEAD|LEAST|LEFT|LENGTH|LOCATE|LOWER|LPAD|LTRIM|MAKEDATE|MAX|MD5|MID|MIN|MINUTE|MOD|MONTH|MONTHNAME|NOW|NTILE|NULLIF|NVL|" &
        "OCTET_LENGTH|POSITION|POW|POWER|QUARTER|QUOTE|RAND|RANK|REGEXP_INSTR|REGEXP_REPLACE|REGEXP_SUBSTR|REPEAT|REPLACE|REVERSE|RIGHT|ROUND|ROW_COUNT|ROW_NUMBER|RPAD|RTRIM|" &
        "SECOND|SHA1|SHA2|SIGN|SPACE|SQRT|STD|STDDEV|STRCMP|STR_TO_DATE|SUBDATE|SUBSTR|SUBSTRING|SUBSTRING_INDEX|SUM|SYSDATE|TIME|TIMEDIFF|TIMESTAMP|TIMESTAMPADD|TIMESTAMPDIFF|" &
        "TIME_FORMAT|TRIM|TRUNCATE|UCASE|UNHEX|UNIX_TIMESTAMP|UPPER|USER|UTC_TIMESTAMP|UUID|VARIANCE|VERSION|WEEK|WEEKDAY|YEAR|YEARWEEK|" &
        "ACOS|ADD_MONTHS|AES_DECRYPT|AES_ENCRYPT|ASIN|ATAN|ATAN2|BENCHMARK|BIN|BINARY|BIT_COUNT|BIT_LENGTH|CHARSET|CHR|COERCIBILITY|COLLATION|COMPRESS|CONNECTION_ID|CONVERT_TZ|COS|COT|CUME_DIST|" &
        "DECIMAL|DECODE_ORACLE|DEGREES|ELT|EXP|EXPORT_SET|FROM_BASE64|FROM_DAYS|GET_FORMAT|GET_LOCK|INET6_ATON|INET6_NTOA|INET_ATON|INET_NTOA|INSERT|INTERVAL|IS_IPV4|IS_IPV6|" &
        "JSON_ARRAY_APPEND|JSON_ARRAY_INSERT|JSON_COMPACT|JSON_CONTAINS|JSON_CONTAINS_PATH|JSON_DEPTH|JSON_DETAILED|JSON_EQUALS|JSON_EXISTS|JSON_INSERT|JSON_KEYS|JSON_LENGTH|JSON_LOOSE|" &
        "JSON_MERGE|JSON_MERGE_PATCH|JSON_MERGE_PRESERVE|JSON_NORMALIZE|JSON_OVERLAPS|JSON_PRETTY|JSON_QUERY|JSON_QUOTE|JSON_REMOVE|JSON_REPLACE|JSON_SEARCH|JSON_SET|JSON_TYPE|JSON_VALID|" &
        "LN|LOAD_FILE|LOCALTIME|LOCALTIMESTAMP|LOG|LOG10|LOG2|MAKETIME|MAKE_SET|MEDIAN|MICROSECOND|NATURAL_SORT_KEY|NTH_VALUE|NVL2|OCT|ORD|PERCENTILE_CONT|PERCENTILE_DISC|PERCENT_RANK|" &
        "PERIOD_ADD|PERIOD_DIFF|PI|RADIANS|RELEASE_LOCK|SEC_TO_TIME|SFORMAT|SHA|SIN|SLEEP|SOUNDEX|STDDEV_POP|STDDEV_SAMP|TAN|TIME_TO_SEC|TO_BASE64|TO_CHAR|TO_DAYS|TO_SECONDS|" &
        "UNCOMPRESS|UTC_DATE|UTC_TIME|UUID_SHORT|VAR_POP|VAR_SAMP|WEEKOFYEAR"

    ''' <summary>SLICE-ME23-09: the names of the SQL functions the box colours; a host offers the same ones as suggestions.</summary>
    Public Shared ReadOnly Property SqlFunctions As IReadOnlyList(Of String)
        Get
            Return FunctionNames.Split("|"c)
        End Get
    End Property

    ''' <summary>
    ''' SLICE-ME23-11: the parameters of K-BOT, which are not SQL: {{...}} (COMMON_DB, TABLE:x, any Python expression of the application catalogue), {name}, %(name)s, %s, %d and :name.
    ''' One list for the colouring and for <c>KBotSqlFormatter</c>.
    ''' </summary>
    Friend Const ParameterPattern As String =
        "\{\{(?:[^{}\r\n]|\{[^{}\r\n]*\})*\}\}|\{[A-Za-z_](?:[^{}\r\n]|\{[^{}\r\n]*\})*\}|%\([A-Za-z_]\w*\)s|%[sd](?!\w)|(?<![:\w]):[A-Za-z_]\w*"

    ' One pass over the text; the first group that matches names the colour. Comments and strings come first so a keyword
    ' inside them is not coloured as a keyword.
    Private Shared ReadOnly Tokens As New Regex(
        "(?<c>--[^\n]*|/\*.*?(\*/|\z))|(?<s>'(?:[^'\\\n]|\\.|'')*'?|""(?:[^""\\\n]|\\.)*""?)|(?<q>`[^`\n]*`?)|" &
        "(?<p>" & ParameterPattern & ")|(?<n>\b\d+(?:\.\d+)?\b)|(?<k>\b(?:" & Keywords & ")\b|\b(?:" & FunctionNames & ")\b(?=\s*\())",
        RegexOptions.IgnoreCase Or RegexOptions.Singleline Or RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    Private Const WordWrapKey As String = "wordwrap"
    Private Const FormatKey As String = "format"
    Private Const MinifyKey As String = "minify"
    Private _menu As KBotDropDownMenu

    Private WithEvents _timer As Timer
    Private _backPinned As Boolean
    Private _forePinned As Boolean
    Private _fontPinned As Boolean
    Private _applying As Boolean
    Private _highlighting As Boolean
    Private _preserveTextUndo As Boolean = True
    Private Shared _suspendFailureLogged As Boolean

    ' SLICE-ME23-02: Ctrl+Z / Ctrl+Y for the text, not for the colours (see PreserveTextUndo).
    Private Const EM_REPLACESEL As Integer = &HC2
    Private Const EM_STOPGROUPTYPING As Integer = &H458
    Private Const EM_GETOLEINTERFACE As Integer = &H43C
    ''' <summary>tomSuspend / tomResume of <c>ITextDocument.Undo</c>: while suspended, RichEdit records nothing in its undo list.</summary>
    Private Const TomSuspend As Integer = -9999995
    Private Const TomResume As Integer = -9999994
    ''' <summary>Place of <c>Undo</c> in the vtable of <c>ITextDocument</c>: 3 slots of IUnknown, 4 of IDispatch, then the 15 methods that come before it in tom.h (GetName ... EndEditCollection).</summary>
    Private Const TextDocumentUndoSlot As Integer = 22
    Private Shared ReadOnly TextDocumentId As New Guid("8CC497C0-A1DF-11CE-8098-00AA0047BE5D")

    <UnmanagedFunctionPointer(CallingConvention.StdCall)>
    Private Delegate Function TextDocumentUndo(k_document As IntPtr, k_count As Integer, ByRef k_actual As Integer) As Integer

    <DllImport("user32.dll", EntryPoint:="SendMessageW", CharSet:=CharSet.Unicode)>
    Private Shared Function SendEditText(k_handle As IntPtr, k_message As Integer, k_canUndo As IntPtr, k_text As String) As IntPtr
    End Function

    <DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function GetOleInterface(k_handle As IntPtr, k_message As Integer, k_wParam As IntPtr, ByRef k_result As IntPtr) As IntPtr
    End Function

    ''' <summary>
    ''' SLICE-ME23-02: when True, colouring is NOT recorded in the undo list of the box and a paste (or <see cref="ReplaceSelectionAsEdit"/>) is recorded as one step, so Ctrl+Z / Ctrl+Y
    ''' undo and redo the text only. On by default since SLICE-ME23-10 (a formatted text must be one Ctrl+Z away). If the native switch is not available the box colours anyway, so the colouring then lands in the undo list.
    ''' </summary>
    <Category("K-BOT")>
    <Description("Ctrl+Z / Ctrl+Y anulează și refac textul, nu culorile. Pornit implicit.")>
    <DefaultValue(True)>
    Public Property PreserveTextUndo As Boolean
        Get
            Return _preserveTextUndo
        End Get
        Set(k_value As Boolean)
            _preserveTextUndo = k_value
        End Set
    End Property

    Public Sub New()
        MyBase.New()
        MyBase.DetectUrls = False
        MyBase.WordWrap = False
        MyBase.BorderStyle = BorderStyle.None
        MyBase.HideSelection = False
        MyBase.AcceptsTab = True
        MyBase.ScrollBars = RichTextBoxScrollBars.ForcedBoth
        MyBase.Font = New Font("Consolas", 9.75F)
        _timer = New Timer() With {.Interval = HighlightDelayMs}
        If Not KBotDesignTime.IsDesignTime(Me) Then ApplyColors()
    End Sub

    Protected Overrides Sub Dispose(k_disposing As Boolean)
        If k_disposing AndAlso _timer IsNot Nothing Then
            _timer.Dispose()
            _timer = Nothing
        End If
        If k_disposing AndAlso _menu IsNot Nothing Then
            _menu.Dispose()
            _menu = Nothing
        End If
        MyBase.Dispose(k_disposing)
    End Sub

    ' ------------------------------------------------------------------
    ' SLICE-ME23-09: the right-click menu on empty space
    ' ------------------------------------------------------------------

    Protected Overrides Sub OnMouseUp(k_e As MouseEventArgs)
        MyBase.OnMouseUp(k_e)
        Try
            If k_e.Button <> MouseButtons.Right OrElse KBotDesignTime.IsDesignTime(Me) Then Return
            If IsEmptySpace(k_e.Location) Then ShowEditorMenu(k_e.Location)
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.OnMouseUp", ex)
        End Try
    End Sub

    ''' <summary>True when no visible character is under the point: white space, after the end of a line, under the last line, or an empty box.</summary>
    Private Function IsEmptySpace(k_point As Point) As Boolean
        Dim k_text As String = Text
        If k_text.Length = 0 Then Return True
        Dim k_index As Integer = GetCharIndexFromPosition(k_point)   ' the NEAREST character, also for a point far from any
        If k_index < 0 OrElse k_index >= k_text.Length OrElse Char.IsWhiteSpace(k_text(k_index)) Then Return True
        Dim k_at As Point = GetPositionFromCharIndex(k_index)
        Dim k_charWidth As Integer = TextRenderer.MeasureText("0000000000", Font, Size.Empty, TextFormatFlags.NoPadding).Width \ 10
        Return k_point.Y < k_at.Y OrElse k_point.Y >= k_at.Y + Font.Height OrElse k_point.X < k_at.X OrElse k_point.X >= k_at.X + k_charWidth
    End Function

    Private Sub ShowEditorMenu(k_location As Point)
        If _menu Is Nothing Then
            _menu = New KBotDropDownMenu()
            _menu.Items.Add(New KBotMenuItem(WordWrapKey, String.Empty))
            _menu.Items.Add(New KBotMenuItem(FormatKey, "Formatează SQL"))
            _menu.Items.Add(New KBotMenuItem(MinifyKey, "Comprimă SQL"))
            AddHandler _menu.ItemClicked, AddressOf OnEditorMenuItemClicked
        End If
        _menu.Items.Find(WordWrapKey).Text = If(WordWrap, "Dezactivează word-wrap", "Activează word-wrap")
        _menu.Items.Find(FormatKey).Enabled = Not MyBase.ReadOnly AndAlso TextLength > 0
        _menu.Items.Find(MinifyKey).Enabled = Not MyBase.ReadOnly AndAlso TextLength > 0
        _menu.ShowAt(Me, PointToScreen(k_location))
    End Sub

    ''' <summary>
    ''' SLICE-ME23-10: lays the whole text out on lines (see <c>KBotSqlFormatter</c>), as ONE step of Ctrl+Z. A text that cannot be formatted safely is left as it is and the operator
    ''' is told why. Does nothing in a read-only or empty box.
    ''' </summary>
    Public Sub FormatSql()
        Rewrite(k_minify:=False)
    End Sub

    ''' <summary>SLICE-ME23-11: the whole text on one line, without comments; same rules as <see cref="FormatSql"/>.</summary>
    Public Sub MinifySql()
        Rewrite(k_minify:=True)
    End Sub

    Private Sub Rewrite(k_minify As Boolean)
        If MyBase.ReadOnly OrElse TextLength = 0 Then Return
        Dim k_before As String = Text
        Dim k_after As String = Nothing
        Dim k_reason As String = Nothing
        Dim k_done As Boolean = If(k_minify, KBotSqlFormatter.TryMinify(k_before, k_after, k_reason), KBotSqlFormatter.TryFormat(k_before, k_after, k_reason))
        ' A box with a length limit would cut the end of a longer text without a word.
        If k_done AndAlso MaxLength > 0 AndAlso k_after.Length > MaxLength Then
            k_done = False
            k_reason = "Textul nou ar depăși lungimea permisă în această casetă."
        End If
        If Not k_done Then
            KBotMessage.Show(FindForm(), k_reason, If(k_minify, "Comprimare SQL", "Formatare SQL"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If String.Equals(k_after, k_before, StringComparison.Ordinal) Then Return
        Me.Select(0, TextLength)
        ReplaceSelectionAsEdit(k_after.Replace(vbLf, vbCrLf))
        Me.Select(0, 0)
    End Sub

    Private Sub OnEditorMenuItemClicked(k_sender As Object, k_e As KBotMenuItemClickedEventArgs)
        Try
            Select Case k_e.Key
                Case WordWrapKey
                    ' Windows rebuilds the native box for this: the text and its colours stay, the Ctrl+Z list starts over.
                    WordWrap = Not WordWrap
                    Focus()
                Case FormatKey
                    FormatSql()
                    Focus()
                Case MinifyKey
                    MinifySql()
                    Focus()
                Case Else
                    Throw New ArgumentException("Unknown menu key: " & k_e.Key)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.OnEditorMenuItemClicked", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' Typing and pasting
    ' ------------------------------------------------------------------

    Protected Overrides Sub OnTextChanged(k_e As EventArgs)
        MyBase.OnTextChanged(k_e)
        If _highlighting OrElse KBotDesignTime.IsDesignTime(Me) OrElse _timer Is Nothing Then Return
        _timer.Stop()
        _timer.Start()
    End Sub

    Protected Overrides Sub OnKeyDown(k_e As KeyEventArgs)
        Try
            If k_e.Control AndAlso Not k_e.Alt AndAlso k_e.KeyCode = Keys.V AndAlso Not MyBase.ReadOnly Then
                ' Always plain text: pasting rich text would bring the fonts and colours of its source.
                If Clipboard.ContainsText() Then
                    If _preserveTextUndo Then
                        ReplaceSelectionAsEdit(Clipboard.GetText())
                    Else
                        SelectedText = Clipboard.GetText()
                    End If
                End If
                k_e.SuppressKeyPress = True
                k_e.Handled = True
                Return
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.OnKeyDown", ex)
        End Try
        MyBase.OnKeyDown(k_e)
    End Sub

    Private Sub Timer_Tick(k_sender As Object, k_e As EventArgs) Handles _timer.Tick
        Try
            _timer.Stop()
            Highlight()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.Timer_Tick", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' Colouring
    ' ------------------------------------------------------------------

    ''' <summary>
    ''' SLICE-ME23-06: the text as the markup of <c>KBotRichText</c> (the floating label: <c>&lt;color=#RRGGBB&gt;</c>, <c>&lt;b&gt;</c>), coloured by the SAME tokens and colours as the box,
    ''' so a query in a label looks like the query in the editor. The line breaks and the spaces stay as they are. A text that contains the markup words themselves
    ''' (<c>&lt;b&gt;</c>, <c>&lt;i&gt;</c>, <c>&lt;u&gt;</c>, <c>&lt;color=..&gt;</c>) would be read as markup: no SQL does.
    ''' </summary>
    Public Shared Function ToRichMarkup(k_sql As String, k_palette As ThemePalette) As String
        Dim k_text As String = If(k_sql, String.Empty).Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim k_out As New System.Text.StringBuilder(k_text.Length * 2)
        Dim k_last As Integer = 0
        For Each k_match As Match In Tokens.Matches(k_text)
            If k_match.Index > k_last Then k_out.Append(k_text, k_last, k_match.Index - k_last)
            k_last = k_match.Index + k_match.Length
            If k_match.Groups("q").Success Then
                k_out.Append("<b>").Append(k_match.Value).Append("</b>")
            ElseIf k_match.Groups("k").Success Then
                k_out.Append("<b><color=").Append(HexOf(k_palette.AccentColor)).Append(">").Append(k_match.Value).Append("</color></b>")
            Else
                Dim k_color As Color
                If k_match.Groups("c").Success Then
                    k_color = k_palette.TextDimColor
                ElseIf k_match.Groups("s").Success Then
                    k_color = k_palette.SuccessColor
                ElseIf k_match.Groups("p").Success Then
                    k_color = k_palette.ErrorColor
                Else
                    k_color = k_palette.WarningColor
                End If
                k_out.Append("<color=").Append(HexOf(k_color)).Append(">").Append(k_match.Value).Append("</color>")
            End If
        Next
        If k_last < k_text.Length Then k_out.Append(k_text, k_last, k_text.Length - k_last)
        Return k_out.ToString()
    End Function

    Private Shared Function HexOf(k_color As Color) As String
        Return "#" & k_color.R.ToString("X2", Globalization.CultureInfo.InvariantCulture) & k_color.G.ToString("X2", Globalization.CultureInfo.InvariantCulture) &
               k_color.B.ToString("X2", Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Colours the whole text now (it also happens by itself a moment after every change).</summary>
    Public Sub Highlight()
        If _highlighting OrElse Not IsHandleCreated OrElse KBotDesignTime.IsDesignTime(Me) Then Return
        If TextLength = 0 OrElse TextLength > MaxHighlightLength Then Return
        If Not _preserveTextUndo Then
            ApplyHighlighting()
            Return
        End If
        Dim k_document As IntPtr = IntPtr.Zero
        Dim k_undo As TextDocumentUndo = Nothing
        Dim k_suspended As Boolean = False
        Try
            Try
                k_suspended = SuspendUndo(Handle, k_document, k_undo)
            Catch ex As Exception
                ' The native switch threw (e.g. the pointer could not become a delegate): colour anyway, and say so once, not at every pass.
                k_suspended = False
                If Not _suspendFailureLogged Then
                    _suspendFailureLogged = True
                    GlobalErrorLog.Write("KBotSqlBox.Highlight.SuspendUndo", ex)
                End If
            End Try
            ' No native switch: colour anyway (the colouring then lands in the undo list, as in a box without PreserveTextUndo). Colours must never be lost.
            ApplyHighlighting()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.Highlight", ex)
            Throw
        Finally
            Try
                If k_suspended Then
                    Dim k_actual As Integer
                    k_undo(k_document, TomResume, k_actual)
                End If
            Finally
                If k_document <> IntPtr.Zero Then Marshal.Release(k_document)
            End Try
        End Try
    End Sub

    Private Sub ApplyHighlighting()
        _highlighting = True
        Dim k_modified As Boolean = Modified
        Dim k_selStart As Integer = SelectionStart
        Dim k_selLength As Integer = SelectionLength
        Dim k_scroll As Point
        SendMessage(Handle, EM_GETSCROLLPOS, 0, k_scroll)
        SendMessage(Handle, WM_SETREDRAW, 0, 0)
        Try
            Dim k_pal As ThemePalette = ThemeManager.Current.Palette
            Dim k_plain As Color = EffectiveFore()
            Dim k_regular As Font = Font
            Using k_bold As New Font(k_regular, FontStyle.Bold)
                Me.Select(0, TextLength)
                SelectionColor = k_plain
                SelectionFont = k_regular
                For Each k_match As Match In Tokens.Matches(Text)
                    Me.Select(k_match.Index, k_match.Length)
                    If k_match.Groups("c").Success Then
                        SelectionColor = k_pal.TextDimColor
                    ElseIf k_match.Groups("s").Success Then
                        SelectionColor = k_pal.SuccessColor
                    ElseIf k_match.Groups("q").Success Then
                        SelectionFont = k_bold
                    ElseIf k_match.Groups("p").Success Then
                        SelectionColor = k_pal.ErrorColor
                    ElseIf k_match.Groups("n").Success Then
                        SelectionColor = k_pal.WarningColor
                    Else
                        SelectionColor = k_pal.AccentColor
                        SelectionFont = k_bold
                    End If
                Next
                Me.Select(k_selStart, k_selLength)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.Highlight", ex)
            Throw
        Finally
            SendMessage(Handle, EM_SETSCROLLPOS, 0, k_scroll)
            SendMessage(Handle, WM_SETREDRAW, 1, 0)
            Invalidate()
            Modified = k_modified
            _highlighting = False
        End Try
    End Sub

    ''' <summary>
    ''' Gets the COM interface <c>ITextDocument</c> of the box and suspends its undo recording. True = suspended (the caller must resume with <c>k_undo(k_document, TomResume, 0)</c> and release
    ''' <paramref name="k_document"/>). The slot of <c>Undo</c> comes from the SDK header, not from a type library: see <see cref="TextDocumentUndoSlot"/>.
    ''' </summary>
    Private Shared Function SuspendUndo(k_handle As IntPtr, ByRef k_document As IntPtr, ByRef k_undo As TextDocumentUndo) As Boolean
        Dim k_ole As IntPtr = IntPtr.Zero
        Try
            If GetOleInterface(k_handle, EM_GETOLEINTERFACE, IntPtr.Zero, k_ole) = IntPtr.Zero OrElse k_ole = IntPtr.Zero Then Return False
            Dim k_id As Guid = TextDocumentId
            If Marshal.QueryInterface(k_ole, k_id, k_document) < 0 OrElse k_document = IntPtr.Zero Then Return False
            Dim k_methods As IntPtr = Marshal.ReadIntPtr(k_document)
            Dim k_method As IntPtr = Marshal.ReadIntPtr(k_methods, TextDocumentUndoSlot * IntPtr.Size)
            k_undo = Marshal.GetDelegateForFunctionPointer(Of TextDocumentUndo)(k_method)
            Dim k_actual As Integer
            ' Any non-negative HRESULT is success (S_FALSE = 1 is not a failure); a valid pCount is passed although the documentation allows NULL.
            Return k_undo(k_document, TomSuspend, k_actual) >= 0
        Finally
            If k_ole <> IntPtr.Zero Then Marshal.Release(k_ole)
        End Try
    End Function

    ''' <summary>
    ''' Replaces the selection with <paramref name="k_text"/> as ONE step of the undo list (a paste, a name dropped from a tree, a suggestion accepted): the typing before it and after it are
    ''' separate steps. Does nothing in a read-only box. Setting <c>SelectedText</c> would not be undoable.
    ''' </summary>
    Public Sub ReplaceSelectionAsEdit(k_text As String)
        If MyBase.ReadOnly OrElse Not IsHandleCreated Then Return
        SendMessage(Handle, EM_STOPGROUPTYPING, 0, 0)
        Try
            SendEditText(Handle, EM_REPLACESEL, New IntPtr(1), If(k_text, String.Empty))
        Finally
            SendMessage(Handle, EM_STOPGROUPTYPING, 0, 0)
        End Try
    End Sub

    ' ------------------------------------------------------------------
    ' Theme and designer serialization (C1, C4, C5)
    ' ------------------------------------------------------------------

    Private Function EffectiveFore() As Color
        Return If(_forePinned, MyBase.ForeColor, ThemeManager.Current.Palette.TextColor)
    End Function

    Private Sub ApplyColors()
        _applying = True
        Try
            Dim k_pal As ThemePalette = ThemeManager.Current.Palette
            If Not _backPinned Then MyBase.BackColor = k_pal.InputBackColor
            If Not _forePinned Then MyBase.ForeColor = k_pal.TextColor
        Finally
            _applying = False
        End Try
    End Sub

    Public Sub ApplyTheme(k_scheme As ThemeScheme) Implements IThemedControl.ApplyTheme
        Try
            ApplyColors()
            ApplyBarTheme(k_scheme)
            Highlight()
        Catch ex As Exception
            GlobalErrorLog.Write("KBotSqlBox.ApplyTheme", ex)
        End Try
    End Sub

    Public Overrides Property BackColor As Color
        Get
            Return MyBase.BackColor
        End Get
        Set(k_value As Color)
            If Not _applying Then _backPinned = (k_value <> Color.Empty)
            MyBase.BackColor = k_value
        End Set
    End Property

    Public Function ShouldSerializeBackColor() As Boolean
        Return _backPinned
    End Function

    Public Overrides Sub ResetBackColor()
        _backPinned = False
        ApplyColors()
    End Sub

    Public Overrides Property ForeColor As Color
        Get
            Return MyBase.ForeColor
        End Get
        Set(k_value As Color)
            If Not _applying Then _forePinned = (k_value <> Color.Empty)
            MyBase.ForeColor = k_value
        End Set
    End Property

    Public Function ShouldSerializeForeColor() As Boolean
        Return _forePinned
    End Function

    Public Overrides Sub ResetForeColor()
        _forePinned = False
        ApplyColors()
    End Sub

    Public Overrides Property Font As Font
        Get
            Return MyBase.Font
        End Get
        Set(k_value As Font)
            _fontPinned = (k_value IsNot Nothing)
            MyBase.Font = If(k_value, New Font("Consolas", 9.75F))
        End Set
    End Property

    Public Function ShouldSerializeFont() As Boolean
        Return _fontPinned
    End Function

    Public Overrides Sub ResetFont()
        _fontPinned = False
        MyBase.Font = New Font("Consolas", 9.75F)
    End Sub

End Class
