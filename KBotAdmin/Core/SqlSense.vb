Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports KBot.Controls

''' <summary>
''' SLICE-ME23-04: the language side of the suggestions of «Interogări pe baze» (the list itself is <see cref="KBotSense"/>). Given the text and the caret it works out what is being typed and offers
''' <list type="bullet">
''' <item>the columns of a table after <c>tabel.</c> or <c>alias.</c> (the alias is read from the <c>FROM</c> / <c>JOIN</c> of the same statement, also when it stands after the caret);</item>
''' <item>the tables of SURSA after <c>FROM</c>, <c>JOIN</c> or a comma of the <c>FROM</c> list;</item>
''' <item>with Ctrl+Space anywhere else: the columns of the tables of the statement (written qualified) and the common words of SQL.</item>
''' </list>
''' Nothing is offered inside a comment or a string. The names come from the dump of SURSA (<see cref="SchemaTable"/>); a name that is not plain is written in backticks.
''' </summary>
Friend NotInheritable Class SqlSense

    Private Enum TokenKind
        Word
        Quoted
        Symbol
        Literal
        Comment
    End Enum

    Private NotInheritable Class SqlToken
        Public Kind As TokenKind
        ''' <summary>Index of the first character.</summary>
        Public Start As Integer
        ''' <summary>Index just after the last character.</summary>
        Public Finish As Integer
        ''' <summary>The word, the decoded name between backticks, or the symbol.</summary>
        Public Value As String = String.Empty
        ''' <summary>Depth of parentheses (a parenthesis itself has the depth outside it).</summary>
        Public Depth As Integer
        ''' <summary>False for a quote, backtick or block comment that never closes.</summary>
        Public Closed As Boolean = True

        Public ReadOnly Property IsName As Boolean
            Get
                Return Kind = TokenKind.Word OrElse Kind = TokenKind.Quoted
            End Get
        End Property

        Public Function IsKeyword(k_word As String) As Boolean
            Return Kind = TokenKind.Word AndAlso String.Equals(Value, k_word, StringComparison.OrdinalIgnoreCase)
        End Function

        Public Function IsSymbol(k_symbol As String) As Boolean
            Return Kind = TokenKind.Symbol AndAlso String.Equals(Value, k_symbol, StringComparison.Ordinal)
        End Function
    End Class

    Private Shared ReadOnly PlainName As New Regex("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled Or RegexOptions.CultureInvariant)

    ''' <summary>A word after a table that starts the next part of the statement: it is not the alias of the table.</summary>
    Private Shared ReadOnly ClosesTableSource As New HashSet(Of String)(
        {"AS", "WHERE", "JOIN", "LEFT", "RIGHT", "INNER", "OUTER", "CROSS", "NATURAL", "STRAIGHT_JOIN", "ON", "USING", "GROUP", "HAVING", "ORDER", "LIMIT", "OFFSET",
         "UNION", "INTERSECT", "EXCEPT", "WINDOW", "FOR", "LOCK", "USE", "IGNORE", "FORCE", "PARTITION", "INTO", "PROCEDURE", "SELECT", "FROM"}, StringComparer.OrdinalIgnoreCase)

    ''' <summary>The words that open a part of a statement; walking back from a comma, the first of them says where the comma is.</summary>
    Private Shared ReadOnly ClauseWords As New HashSet(Of String)(
        {"SELECT", "FROM", "JOIN", "WHERE", "ON", "USING", "GROUP", "HAVING", "ORDER", "LIMIT", "SET", "VALUES", "UNION"}, StringComparer.OrdinalIgnoreCase)

    Private Shared ReadOnly Keywords As String() = {
        "SELECT", "DISTINCT", "FROM", "WHERE", "JOIN", "INNER JOIN", "LEFT JOIN", "RIGHT JOIN", "ON", "AND", "OR", "NOT", "IN", "EXISTS", "LIKE", "BETWEEN", "IS NULL", "IS NOT NULL",
        "GROUP BY", "ORDER BY", "HAVING", "LIMIT", "AS", "UNION", "UNION ALL", "WITH", "CASE", "WHEN", "THEN", "ELSE", "END", "ASC", "DESC"}

    Private Const MaxRows As Integer = 400

    Private _tables As IReadOnlyList(Of SchemaTable) = New List(Of SchemaTable)()
    Private _byName As New Dictionary(Of String, SchemaTable)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>The tables the suggestions come from (the tables of SURSA, as read from the dump). Empty = no names, only the words of SQL with Ctrl+Space.</summary>
    Public Sub SetTables(k_tables As IEnumerable(Of SchemaTable))
        Dim k_list As New List(Of SchemaTable)(If(k_tables, Enumerable.Empty(Of SchemaTable)()))
        Dim k_map As New Dictionary(Of String, SchemaTable)(StringComparer.OrdinalIgnoreCase)
        For Each k_table As SchemaTable In k_list
            k_map(k_table.Name) = k_table
        Next
        _tables = k_list
        _byName = k_map
    End Sub

    ''' <summary>Fills <paramref name="k_args"/> with the rows for the caret and the part of the text they replace; leaves it empty when there is nothing to offer.</summary>
    Public Sub Suggest(k_args As KBotSenseRequestEventArgs)
        ArgumentNullException.ThrowIfNull(k_args)
        Dim k_text As String = k_args.Text
        Dim k_caret As Integer = Math.Max(0, Math.Min(k_args.Caret, k_text.Length))
        Dim k_all As List(Of SqlToken) = Tokenize(k_text)

        ' Nothing in a comment or a string.
        For Each k_token As SqlToken In k_all
            If k_token.Kind = TokenKind.Comment Then
                If k_caret > k_token.Start AndAlso (k_caret < k_token.Finish OrElse (k_caret = k_token.Finish AndAlso Not IsBlockClosed(k_text, k_token))) Then Return
            ElseIf k_token.Kind = TokenKind.Literal Then
                If k_caret > k_token.Start AndAlso (k_caret < k_token.Finish OrElse (k_caret = k_token.Finish AndAlso Not k_token.Closed)) Then Return
            End If
        Next

        Dim k_sig As List(Of SqlToken) = k_all.Where(Function(k_t) k_t.Kind <> TokenKind.Comment).ToList()

        ' The word being typed: the name that holds the caret (inside it or at its end).
        Dim k_identIndex As Integer = -1
        For k_i As Integer = 0 To k_sig.Count - 1
            Dim k_t As SqlToken = k_sig(k_i)
            If k_t.Kind = TokenKind.Word AndAlso k_caret > k_t.Start AndAlso k_caret <= k_t.Finish Then
                k_identIndex = k_i
            ElseIf k_t.Kind = TokenKind.Quoted AndAlso k_caret > k_t.Start AndAlso (k_caret < k_t.Finish OrElse (k_caret = k_t.Finish AndAlso Not k_t.Closed)) Then
                k_identIndex = k_i
            End If
            If k_identIndex >= 0 Then Exit For
        Next

        Dim k_replaceStart As Integer = k_caret
        Dim k_replaceLength As Integer = 0
        Dim k_prefix As String = String.Empty
        Dim k_anchor As Integer
        If k_identIndex >= 0 Then
            Dim k_ident As SqlToken = k_sig(k_identIndex)
            k_replaceStart = k_ident.Start
            k_replaceLength = k_ident.Finish - k_ident.Start
            If k_ident.Kind = TokenKind.Quoted Then
                k_prefix = k_text.Substring(k_ident.Start + 1, k_caret - k_ident.Start - 1).Replace("``", "`")
            Else
                k_prefix = k_text.Substring(k_ident.Start, k_caret - k_ident.Start)
            End If
            If k_prefix.Length > 0 AndAlso Char.IsDigit(k_prefix(0)) Then Return   ' a number, not a name
            k_anchor = k_identIndex
        Else
            k_anchor = k_sig.FindIndex(Function(k_t) k_t.Start >= k_caret)
            If k_anchor < 0 Then k_anchor = k_sig.Count
        End If

        ' The statement around the caret: between the semicolons.
        Dim k_low As Integer = 0
        For k_i As Integer = k_anchor - 1 To 0 Step -1
            If k_sig(k_i).IsSymbol(";") Then
                k_low = k_i + 1
                Exit For
            End If
        Next
        Dim k_high As Integer = k_sig.Count
        For k_i As Integer = Math.Max(k_anchor, k_low) To k_sig.Count - 1
            If k_sig(k_i).IsSymbol(";") AndAlso k_i <> k_identIndex Then
                k_high = k_i
                Exit For
            End If
        Next
        Dim k_stmt As List(Of SqlToken) = k_sig.GetRange(k_low, Math.Max(0, k_high - k_low))
        Dim k_stmtAnchor As Integer = k_anchor - k_low   ' index in k_stmt of the word being typed (or of the first token after the caret)
        Dim k_editing As SqlToken = If(k_identIndex >= 0, k_sig(k_identIndex), Nothing)
        Dim k_prev As SqlToken = If(k_stmtAnchor - 1 >= 0 AndAlso k_stmtAnchor - 1 < k_stmt.Count, k_stmt(k_stmtAnchor - 1), Nothing)

        Dim k_items As List(Of KBotSenseItem) = Nothing
        If k_prev IsNot Nothing AndAlso k_prev.IsSymbol(".") AndAlso k_stmtAnchor - 2 >= 0 AndAlso k_stmt(k_stmtAnchor - 2).IsName Then
            ' tabel.| or alias.|
            Dim k_qualifier As SqlToken = k_stmt(k_stmtAnchor - 2)
            Dim k_bound As Dictionary(Of String, SchemaTable) = ResolveSources(k_stmt, k_editing)
            Dim k_table As SchemaTable = Nothing
            If k_bound.ContainsKey(k_qualifier.Value) Then
                k_table = k_bound(k_qualifier.Value)
            Else
                _byName.TryGetValue(k_qualifier.Value, k_table)
            End If
            If k_table Is Nothing Then Return
            k_items = ColumnItems(k_table, k_prefix, String.Empty)
        ElseIf k_prev IsNot Nothing AndAlso IsTableContext(k_stmt, k_stmtAnchor - 1) Then
            k_items = TableItems(k_prefix)
        ElseIf k_args.Forced Then
            k_items = AnywhereItems(k_stmt, k_editing, k_prefix)
        End If
        If k_items Is Nothing OrElse k_items.Count = 0 Then Return
        k_args.Items.AddRange(k_items.Take(MaxRows))
        k_args.ReplaceStart = k_replaceStart
        k_args.ReplaceLength = k_replaceLength
    End Sub

    ' ── Contexts ───────────────────────────────────────────────────────────────

    ''' <summary>True when the token at <paramref name="k_index"/> is FROM or JOIN, or a comma in the list of tables of a FROM: a table name goes next.</summary>
    Private Shared Function IsTableContext(k_stmt As List(Of SqlToken), k_index As Integer) As Boolean
        If k_index < 0 OrElse k_index >= k_stmt.Count Then Return False
        Dim k_token As SqlToken = k_stmt(k_index)
        If k_token.IsKeyword("FROM") OrElse k_token.IsKeyword("JOIN") Then Return True
        If k_token.IsSymbol(",") Then Return String.Equals(ClauseOf(k_stmt, k_index), "FROM", StringComparison.OrdinalIgnoreCase)
        Return False
    End Function

    ''' <summary>The word that opens the part of the statement that holds the token at <paramref name="k_index"/>, looking back on the same depth of parentheses; empty when there is none.</summary>
    Private Shared Function ClauseOf(k_stmt As List(Of SqlToken), k_index As Integer) As String
        Dim k_depth As Integer = k_stmt(k_index).Depth
        For k_j As Integer = k_index - 1 To 0 Step -1
            Dim k_t As SqlToken = k_stmt(k_j)
            If k_t.Depth < k_depth Then Return String.Empty
            If k_t.Depth = k_depth AndAlso k_t.Kind = TokenKind.Word AndAlso ClauseWords.Contains(k_t.Value) Then Return k_t.Value.ToUpperInvariant()
        Next
        Return String.Empty
    End Function

    ''' <summary>
    ''' The tables the statement reads, by the name they are known under in it: the alias, or the table's own name. A name used twice, a table that is not in SURSA, a name hidden by a CTE
    ''' and a subquery all map to Nothing (no columns are offered for them). The word being typed is never taken as a table or an alias.
    ''' </summary>
    Private Function ResolveSources(k_stmt As List(Of SqlToken), k_editing As SqlToken) As Dictionary(Of String, SchemaTable)
        Dim k_cte As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For k_i As Integer = 2 To k_stmt.Count - 2
            If k_stmt(k_i).IsKeyword("AS") AndAlso k_stmt(k_i + 1).IsSymbol("(") AndAlso k_stmt(k_i - 1).IsName Then
                Dim k_before As SqlToken = k_stmt(k_i - 2)
                If k_before.IsKeyword("WITH") OrElse k_before.IsKeyword("RECURSIVE") OrElse k_before.IsSymbol(",") Then k_cte.Add(k_stmt(k_i - 1).Value)
            End If
        Next

        Dim k_bound As New Dictionary(Of String, SchemaTable)(StringComparer.OrdinalIgnoreCase)
        For k_i As Integer = 0 To k_stmt.Count - 2
            If Not IsTableContext(k_stmt, k_i) Then Continue For
            Dim k_source As SqlToken = k_stmt(k_i + 1)
            If Not k_source.IsName OrElse ReferenceEquals(k_source, k_editing) Then Continue For
            Dim k_next As Integer = k_i + 2
            If k_next < k_stmt.Count AndAlso k_stmt(k_next).IsSymbol(".") Then Continue For   ' schema.table: not read here

            Dim k_qualifier As String = k_source.Value
            If k_next < k_stmt.Count AndAlso k_stmt(k_next).IsKeyword("AS") Then k_next += 1
            If k_next < k_stmt.Count Then
                Dim k_candidate As SqlToken = k_stmt(k_next)
                If k_candidate.IsName AndAlso k_candidate.Depth = k_source.Depth AndAlso Not ReferenceEquals(k_candidate, k_editing) AndAlso
                   (k_candidate.Kind = TokenKind.Quoted OrElse Not ClosesTableSource.Contains(k_candidate.Value)) Then
                    k_qualifier = k_candidate.Value
                End If
            End If

            Dim k_table As SchemaTable = Nothing
            If Not k_cte.Contains(k_source.Value) Then _byName.TryGetValue(k_source.Value, k_table)
            If Not k_bound.TryAdd(k_qualifier, k_table) Then k_bound(k_qualifier) = Nothing   ' the same name for two sources: unknown
        Next
        Return k_bound
    End Function

    ' ── Rows ───────────────────────────────────────────────────────────────────

    ''' <summary>0 = the name starts with the prefix, 1 = it holds it, -1 = no match.</summary>
    Private Shared Function Rank(k_name As String, k_prefix As String) As Integer
        If k_prefix.Length = 0 Then Return 0
        If k_name.StartsWith(k_prefix, StringComparison.OrdinalIgnoreCase) Then Return 0
        Return If(k_name.Contains(k_prefix, StringComparison.OrdinalIgnoreCase), 1, -1)
    End Function

    Private Shared Function Ordered(Of T)(k_rows As IEnumerable(Of (Rank As Integer, Name As String, Row As T))) As List(Of T)
        Return k_rows.Where(Function(k_r) k_r.Rank >= 0).OrderBy(Function(k_r) k_r.Rank).ThenBy(Function(k_r) k_r.Name, StringComparer.OrdinalIgnoreCase).Select(Function(k_r) k_r.Row).ToList()
    End Function

    Private Shared Function ColumnItems(k_table As SchemaTable, k_prefix As String, k_qualifier As String) As List(Of KBotSenseItem)
        Return Ordered(k_table.Columns.Select(Function(k_c)
                                                  Dim k_detail As String = If(k_qualifier.Length > 0, k_qualifier & "  ", String.Empty) & k_c.TypeText & If(k_c.IsPrimary, "  PK", String.Empty)
                                                  Dim k_insert As String = If(k_qualifier.Length > 0, Quoted(k_qualifier) & "." & Quoted(k_c.Name), Quoted(k_c.Name))
                                                  Return (Rank(k_c.Name, k_prefix), k_c.Name, New KBotSenseItem(k_c.Name, KBotSenseKind.Column, k_detail, k_insert))
                                              End Function))
    End Function

    Private Function TableItems(k_prefix As String) As List(Of KBotSenseItem)
        Return Ordered(_tables.Select(Function(k_t) (Rank(k_t.Name, k_prefix), k_t.Name,
                                                     New KBotSenseItem(k_t.Name, KBotSenseKind.Table, k_t.Columns.Count.ToString(CultureInfo.InvariantCulture) & " col.", Quoted(k_t.Name)))))
    End Function

    ''' <summary>With Ctrl+Space in the middle of a statement: the columns of its tables, written as <c>alias.coloana</c>, and (once a letter is typed) the words of SQL.</summary>
    Private Function AnywhereItems(k_stmt As List(Of SqlToken), k_editing As SqlToken, k_prefix As String) As List(Of KBotSenseItem)
        Dim k_rows As New List(Of (Rank As Integer, Name As String, Row As KBotSenseItem))()
        For Each k_pair As KeyValuePair(Of String, SchemaTable) In ResolveSources(k_stmt, k_editing)
            If k_pair.Value Is Nothing Then Continue For
            For Each k_c As SchemaColumn In k_pair.Value.Columns
                Dim k_rank As Integer = Rank(k_c.Name, k_prefix)
                If k_rank < 0 Then Continue For
                k_rows.Add((k_rank, k_c.Name & " " & k_pair.Key, New KBotSenseItem(k_c.Name, KBotSenseKind.Column, k_pair.Key & "  " & k_c.TypeText & If(k_c.IsPrimary, "  PK", String.Empty),
                                                                                  Quoted(k_pair.Key) & "." & Quoted(k_c.Name))))
            Next
        Next
        If k_prefix.Length > 0 Then
            For Each k_word As String In Keywords
                Dim k_rank As Integer = Rank(k_word, k_prefix)
                If k_rank = 0 Then k_rows.Add((k_rank + 2, k_word, New KBotSenseItem(k_word, KBotSenseKind.Keyword, "cuvânt SQL")))
            Next
            ' SLICE-ME23-09: the same functions the editor colours.
            For Each k_function As String In KBotSqlBox.SqlFunctions
                If Rank(k_function, k_prefix) = 0 Then k_rows.Add((2, k_function, New KBotSenseItem(k_function, KBotSenseKind.Keyword, "funcție SQL")))
            Next
        End If
        Return Ordered(k_rows)
    End Function

    Private Shared Function Quoted(k_name As String) As String
        Return If(PlainName.IsMatch(k_name), k_name, "`" & k_name.Replace("`", "``") & "`")
    End Function

    ' ── Reading the text ───────────────────────────────────────────────────────

    Private Shared Function IsBlockClosed(k_text As String, k_comment As SqlToken) As Boolean
        Return k_comment.Closed
    End Function

    ''' <summary>The words, names in backticks, strings, symbols and comments of the text, with their places. A quote that never closes runs to the end of the text.</summary>
    Private Shared Function Tokenize(k_text As String) As List(Of SqlToken)
        Dim k_list As New List(Of SqlToken)()
        Dim k_n As Integer = k_text.Length
        Dim k_depth As Integer = 0
        Dim k_i As Integer = 0
        Do While k_i < k_n
            Dim k_c As Char = k_text(k_i)
            If Char.IsWhiteSpace(k_c) Then
                k_i += 1
                Continue Do
            End If
            Dim k_token As New SqlToken() With {.Start = k_i, .Depth = k_depth}
            If k_c = "/"c AndAlso k_i + 1 < k_n AndAlso k_text(k_i + 1) = "*"c Then
                Dim k_close As Integer = k_text.IndexOf("*/", k_i + 2, StringComparison.Ordinal)
                k_token.Kind = TokenKind.Comment
                k_token.Closed = k_close >= 0
                k_token.Finish = If(k_close < 0, k_n, k_close + 2)
            ElseIf k_c = "#"c OrElse (k_c = "-"c AndAlso k_i + 1 < k_n AndAlso k_text(k_i + 1) = "-"c AndAlso (k_i + 2 >= k_n OrElse Char.IsWhiteSpace(k_text(k_i + 2)))) Then
                Dim k_eol As Integer = k_text.IndexOf(vbLf, k_i, StringComparison.Ordinal)
                k_token.Kind = TokenKind.Comment
                k_token.Closed = False   ' a line comment ends at the end of the line: the caret at its end is still inside it
                k_token.Finish = If(k_eol < 0, k_n, k_eol)
            ElseIf k_c = "'"c OrElse k_c = """"c Then
                Dim k_closed As Boolean = False
                k_token.Kind = TokenKind.Literal
                k_token.Finish = LiteralEnd(k_text, k_i, k_closed)
                k_token.Closed = k_closed
            ElseIf k_c = "`"c Then
                Dim k_name As New StringBuilder()
                Dim k_j As Integer = k_i + 1
                Dim k_closed As Boolean = False
                Do While k_j < k_n
                    If k_text(k_j) = "`"c Then
                        If k_j + 1 < k_n AndAlso k_text(k_j + 1) = "`"c Then
                            k_name.Append("`"c)
                            k_j += 2
                            Continue Do
                        End If
                        k_closed = True
                        k_j += 1
                        Exit Do
                    End If
                    k_name.Append(k_text(k_j))
                    k_j += 1
                Loop
                k_token.Kind = TokenKind.Quoted
                k_token.Value = k_name.ToString()
                k_token.Closed = k_closed
                k_token.Finish = k_j
            ElseIf Char.IsLetterOrDigit(k_c) OrElse k_c = "_"c OrElse k_c = "$"c Then
                Dim k_j As Integer = k_i + 1
                Do While k_j < k_n AndAlso (Char.IsLetterOrDigit(k_text(k_j)) OrElse k_text(k_j) = "_"c OrElse k_text(k_j) = "$"c)
                    k_j += 1
                Loop
                k_token.Kind = TokenKind.Word
                k_token.Value = k_text.Substring(k_i, k_j - k_i)
                k_token.Finish = k_j
            Else
                k_token.Kind = TokenKind.Symbol
                k_token.Value = k_c.ToString()
                k_token.Finish = k_i + 1
                If k_c = "("c Then
                    k_depth += 1
                ElseIf k_c = ")"c Then
                    k_depth = Math.Max(0, k_depth - 1)
                    k_token.Depth = k_depth
                End If
            End If
            k_list.Add(k_token)
            k_i = Math.Max(k_token.Finish, k_i + 1)
        Loop
        Return k_list
    End Function

    ''' <summary>The index just after the quote that closes the one opened at <paramref name="k_start"/> (a backslash escapes the next character, as the server reads it); the end of the text when it never closes.</summary>
    Private Shared Function LiteralEnd(k_text As String, k_start As Integer, ByRef k_closed As Boolean) As Integer
        Dim k_quote As Char = k_text(k_start)
        Dim k_j As Integer = k_start + 1
        Do While k_j < k_text.Length
            If k_text(k_j) = "\"c Then
                k_j += 2
                Continue Do
            End If
            If k_text(k_j) = k_quote Then
                If k_j + 1 < k_text.Length AndAlso k_text(k_j + 1) = k_quote Then
                    k_j += 2
                    Continue Do
                End If
                k_closed = True
                Return k_j + 1
            End If
            k_j += 1
        Loop
        k_closed = False
        Return k_text.Length
    End Function

End Class
