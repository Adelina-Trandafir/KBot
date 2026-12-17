Option Strict On
Imports System.Collections.Generic
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' SLICE-ME23-10 - lays a SQL text out on lines: one clause per line, the columns of a SELECT / SET and the rows of VALUES one under another, AND / OR under their condition,
''' subqueries indented. It only moves white space and writes reserved words and function names in capitals; strings, names and comments stay as typed. The result is read back
''' and compared, word by word, with the text it came from: at any difference the text is left alone.
''' SLICE-ME23-11: it also squeezes a text on one line (<see cref="TryMinify"/>), and knows the K-BOT parameters (see <see cref="KBotSqlBox.ParameterPattern"/>).
''' </summary>
Friend NotInheritable Class KBotSqlFormatter

    Private Const IndentWidth As Integer = 4

    Private Enum TokenKind
        Word
        Literal         ' a string, a name in backticks
        Parameter       ' {{...}}, {name}, %(name)s, %s, %d, :name - never looked into, never changed
        LineComment
        BlockComment
        Symbol
    End Enum

    Private NotInheritable Class SqlToken
        Public Kind As TokenKind
        Public Value As String = String.Empty
        ''' <summary>White space stands before it.</summary>
        Public Gap As Boolean
        ''' <summary>A line break stands before it.</summary>
        Public OwnLine As Boolean
    End Class

    ''' <summary>One statement, or one subquery inside it.</summary>
    Private NotInheritable Class Frame
        Public Indent As Integer
        ''' <summary>The indent of the closing parenthesis of a subquery.</summary>
        Public CloseIndent As Integer
        Public Statement As String = String.Empty
        Public Clause As String = String.Empty
        ''' <summary>Open parentheses that are not subqueries: inside them nothing breaks.</summary>
        Public Parens As Integer
        ''' <summary>The indent of each open CASE; -1 = written on one line.</summary>
        Public ReadOnly Cases As New Stack(Of Integer)()
        Public Between As Boolean
        ''' <summary>The clause holds a list: each item goes on its own line.</summary>
        Public ListOnLines As Boolean
        Public BreakBeforeItem As Boolean
    End Class

    Private Shared ReadOnly Reserved As New HashSet(Of String)(
        {"SELECT", "DISTINCT", "FROM", "WHERE", "AND", "OR", "NOT", "XOR", "IN", "IS", "NULL", "LIKE", "BETWEEN", "EXISTS", "JOIN", "STRAIGHT_JOIN", "INNER", "LEFT", "RIGHT", "OUTER",
         "CROSS", "NATURAL", "ON", "USING", "AS", "GROUP", "BY", "ORDER", "HAVING", "LIMIT", "OFFSET", "UNION", "INTERSECT", "EXCEPT", "ALL", "CASE", "WHEN", "THEN", "ELSE", "ASC", "DESC",
         "WITH", "INSERT", "INTO", "VALUES", "UPDATE", "SET", "DELETE", "CREATE", "ALTER", "DROP", "TABLE"}, StringComparer.Ordinal)

    ' After one of these a word followed by "(" is the name of a table, not a function (table names can be case sensitive).
    Private Shared ReadOnly NamesTable As New HashSet(Of String)({"INTO", "TABLE", "FROM", "JOIN", "UPDATE", "EXISTS", "KEY", "INDEX", "REFERENCES"}, StringComparer.Ordinal)

    Private Shared ReadOnly JoinModifiers As New HashSet(Of String)({"NATURAL", "LEFT", "RIGHT", "INNER", "OUTER", "CROSS"}, StringComparer.Ordinal)

    Private Shared ReadOnly SelectOptions As New HashSet(Of String)(
        {"DISTINCT", "ALL", "SQL_NO_CACHE", "SQL_CACHE", "SQL_CALC_FOUND_ROWS", "HIGH_PRIORITY"}, StringComparer.Ordinal)

    Private Shared ReadOnly Functions As New HashSet(Of String)(KBotSqlBox.SqlFunctions, StringComparer.Ordinal)

    Private Shared ReadOnly Comparisons As New HashSet(Of String)({"=", "<>", "!=", "<=", ">=", "<", ">", "<=>", ":="}, StringComparer.Ordinal)

    ' The parameters that start with "%" or ":" (the braced ones are read by BraceEnd).
    Private Shared ReadOnly Parameter As New Regex("\G(?:" & KBotSqlBox.ParameterPattern & ")", RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    ' Longest first, so "<=>" is not read as "<=" and ">".
    Private Shared ReadOnly Operators As String() = {"<=>", "->>", "<=", ">=", "<>", "!=", ":=", "||", "&&", "->", "<<", ">>"}

    Private Sub New()
    End Sub

    ''' <summary>Lays <paramref name="k_sql"/> out (line ends are LF). False = the text is not touched and <paramref name="k_reason"/> says why, for the operator.</summary>
    Public Shared Function TryFormat(k_sql As String, ByRef k_result As String, ByRef k_reason As String) As Boolean
        k_result = k_sql
        k_reason = String.Empty
        Dim k_tokens As New List(Of SqlToken)()
        If Not TryRead(k_sql, k_tokens, k_reason) Then Return False
        Return TryAccept(Layout(k_tokens), k_tokens, k_result, k_reason)
    End Function

    ''' <summary>
    ''' SLICE-ME23-11: the text on one line. Comments go (executable comments and hints stay), runs of white space become one space, and the spaces beside commas, parentheses,
    ''' semicolons and comparisons are dropped. Strings and parameters stay as typed, line ends inside them too. False = not touched, <paramref name="k_reason"/> says why.
    ''' </summary>
    Public Shared Function TryMinify(k_sql As String, ByRef k_result As String, ByRef k_reason As String) As Boolean
        k_result = k_sql
        k_reason = String.Empty
        Dim k_tokens As New List(Of SqlToken)()
        If Not TryRead(k_sql, k_tokens, k_reason) Then Return False

        Dim k_kept As New List(Of SqlToken)()
        Dim k_out As New StringBuilder()
        Dim k_removed As Boolean = False    ' a removed comment separates two words like a space does
        For Each k_token As SqlToken In k_tokens
            If IsDroppableComment(k_token) Then
                k_removed = True
                Continue For
            End If
            Dim k_prev As SqlToken = If(k_kept.Count > 0, k_kept(k_kept.Count - 1), Nothing)
            If k_prev IsNot Nothing AndAlso (k_token.Gap OrElse k_removed) AndAlso Not SpaceCanGo(k_prev, k_token) Then k_out.Append(" "c)
            k_out.Append(k_token.Value)
            k_kept.Add(k_token)
            k_removed = False
        Next
        Return TryAccept(k_out.ToString(), k_kept, k_result, k_reason)
    End Function

    Private Shared Function TryRead(k_sql As String, k_tokens As List(Of SqlToken), ByRef k_reason As String) As Boolean
        If Not Tokenize(k_sql, k_tokens) Then
            k_reason = "Textul are un șir, un nume, un comentariu sau un parametru neînchis, deci a rămas cum era."
            Return False
        End If
        For Each k_token As SqlToken In k_tokens
            If k_token.Kind = TokenKind.Word AndAlso k_token.OwnLine AndAlso String.Equals(k_token.Value, "DELIMITER", StringComparison.OrdinalIgnoreCase) Then
                k_reason = "Un script cu DELIMITER rămâne cum este."
                Return False
            End If
        Next
        Return True
    End Function

    ' The safety net: the new text must read back as the same words.
    Private Shared Function TryAccept(k_new As String, k_expected As List(Of SqlToken), ByRef k_result As String, ByRef k_reason As String) As Boolean
        Dim k_back As New List(Of SqlToken)()
        If Not Tokenize(k_new, k_back) OrElse Not SameWords(k_expected, k_back) Then
            k_reason = "Rezultatul ar fi schimbat conținutul interogării, deci textul a rămas cum era."
            Return False
        End If
        k_result = k_new
        Return True
    End Function

    ' /*! ... */, /*M! ... */ and /*+ ... */ are read by the server.
    Private Shared Function IsDroppableComment(k_token As SqlToken) As Boolean
        If k_token.Kind = TokenKind.LineComment Then Return True
        If k_token.Kind <> TokenKind.BlockComment Then Return False
        Return Not (StartsAt(k_token.Value, 0, "/*!") OrElse StartsAt(k_token.Value, 0, "/*M!") OrElse StartsAt(k_token.Value, 0, "/*+"))
    End Function

    ' The space BEFORE "(" stays: "COUNT (" is not "COUNT(" for the server. None around "-" or "/", which could start a comment.
    Private Shared Function SpaceCanGo(k_prev As SqlToken, k_token As SqlToken) As Boolean
        If IsSymbol(k_prev, "(") OrElse IsSymbol(k_prev, ",") OrElse IsSymbol(k_prev, ";") Then Return True
        If IsSymbol(k_token, ")") OrElse IsSymbol(k_token, ",") OrElse IsSymbol(k_token, ";") Then Return True
        Return IsComparison(k_prev) OrElse IsComparison(k_token)
    End Function

    Private Shared Function IsComparison(k_token As SqlToken) As Boolean
        Return k_token IsNot Nothing AndAlso k_token.Kind = TokenKind.Symbol AndAlso Comparisons.Contains(k_token.Value)
    End Function

    ' ── Laying out ─────────────────────────────────────────────────────────────

    Private Shared Function Layout(k_tokens As List(Of SqlToken)) As String
        Dim k_out As New StringBuilder()
        Dim k_frames As New Stack(Of Frame)()
        k_frames.Push(New Frame())
        Dim k_pending As Integer = -1       ' break before the next token, with this indent
        Dim k_blankLine As Boolean = False  ' after ";"
        Dim k_lineIndent As Integer = 0

        For k_i As Integer = 0 To k_tokens.Count - 1
            Dim k_token As SqlToken = k_tokens(k_i)
            Dim k_prev As SqlToken = If(k_i > 0, k_tokens(k_i - 1), Nothing)
            Dim k_next As SqlToken = If(k_i + 1 < k_tokens.Count, k_tokens(k_i + 1), Nothing)
            Dim k_frame As Frame = k_frames.Peek()

            If k_token.Kind = TokenKind.LineComment OrElse k_token.Kind = TokenKind.BlockComment Then
                If k_out.Length > 0 Then
                    If k_token.OwnLine Then
                        k_lineIndent = If(k_pending >= 0, k_pending, k_lineIndent)
                        NewLine(k_out, k_lineIndent, k_blankLine)
                        k_blankLine = False
                        k_pending = -1
                    Else
                        k_out.Append(" "c)
                    End If
                End If
                k_out.Append(k_token.Value)
                If k_token.Kind = TokenKind.LineComment OrElse (k_next IsNot Nothing AndAlso k_next.OwnLine) Then
                    If k_pending < 0 Then k_pending = k_lineIndent
                End If
                Continue For
            End If

            ' A word beside a dot, after AS, or glued to a parameter ({prefix}order) is a name, whatever it spells.
            Dim k_isName As Boolean = IsSymbol(k_prev, ".") OrElse IsSymbol(k_next, ".") OrElse IsWord(k_prev, "AS") OrElse
                (IsKind(k_prev, TokenKind.Parameter) AndAlso Not k_token.Gap) OrElse (IsKind(k_next, TokenKind.Parameter) AndAlso Not k_next.Gap)
            Dim k_word As String = If(k_token.Kind = TokenKind.Word AndAlso Not k_isName, k_token.Value.ToUpperInvariant(), String.Empty)
            Dim k_prevWord As String = WordOf(k_prev)
            Dim k_nextWord As String = WordOf(k_next)
            Dim k_top As Boolean = k_frame.Parens = 0
            Dim k_break As Integer = -1
            Dim k_value As String = k_token.Value

            If k_word.Length > 0 Then
                If Reserved.Contains(k_word) OrElse (k_word = "END" AndAlso k_frame.Cases.Count > 0) Then
                    k_value = k_word
                ElseIf IsSymbol(k_next, "(") AndAlso Not k_next.Gap AndAlso Functions.Contains(k_word) AndAlso Not NamesTable.Contains(k_prevWord) Then
                    k_value = k_word
                End If
            End If

            If k_frame.BreakBeforeItem AndAlso Not SelectOptions.Contains(k_word) Then
                k_break = k_frame.Indent + 1
                k_frame.BreakBeforeItem = False
            End If

            Select Case k_word
                Case "SELECT", "FROM", "WHERE", "HAVING", "LIMIT", "UNION", "INTERSECT", "EXCEPT", "WINDOW"
                    If k_top AndAlso Not (k_word = "FROM" AndAlso k_prevWord = "DELETE") Then
                        k_break = k_frame.Indent
                        SetClause(k_frame, k_word, k_tokens, k_i, k_word = "SELECT")
                        If k_frame.Statement.Length = 0 AndAlso k_word = "SELECT" Then k_frame.Statement = k_word
                    End If
                Case "GROUP", "ORDER"
                    If k_top AndAlso k_nextWord = "BY" Then
                        k_break = k_frame.Indent
                        SetClause(k_frame, k_word, k_tokens, k_i, False)
                    End If
                Case "SET"
                    If k_top AndAlso k_frame.Statement = "UPDATE" Then
                        k_break = k_frame.Indent
                        SetClause(k_frame, k_word, k_tokens, k_i, True)
                    End If
                Case "VALUES"
                    If k_top AndAlso k_frame.Statement = "INSERT" AndAlso k_frame.Clause <> "DUPLICATE" Then
                        k_break = k_frame.Indent
                        SetClause(k_frame, k_word, k_tokens, k_i, True)
                    End If
                Case "INSERT", "UPDATE", "DELETE", "ALTER", "CREATE", "DROP"
                    If k_top AndAlso k_frame.Statement.Length = 0 Then k_frame.Statement = k_word
                Case "ON"
                    If k_top Then
                        If k_nextWord = "DUPLICATE" Then
                            k_break = k_frame.Indent
                            SetClause(k_frame, "DUPLICATE", k_tokens, k_i, False)
                            k_frame.ListOnLines = True
                        Else
                            k_frame.Clause = "ON"
                        End If
                    End If
                Case "JOIN", "STRAIGHT_JOIN"
                    If k_top Then
                        If Not JoinModifiers.Contains(k_prevWord) Then k_break = k_frame.Indent
                        SetClause(k_frame, "FROM", k_tokens, k_i, False)
                    End If
                Case "LEFT", "RIGHT", "INNER", "CROSS", "NATURAL"
                    If k_top AndAlso (k_nextWord = "JOIN" OrElse JoinModifiers.Contains(k_nextWord)) AndAlso Not JoinModifiers.Contains(k_prevWord) Then k_break = k_frame.Indent
                Case "BETWEEN"
                    k_frame.Between = True
                Case "AND", "OR"
                    If k_word = "AND" AndAlso k_frame.Between Then
                        k_frame.Between = False
                    ElseIf k_top AndAlso k_frame.Cases.Count = 0 AndAlso (k_frame.Clause = "WHERE" OrElse k_frame.Clause = "HAVING" OrElse k_frame.Clause = "ON") Then
                        k_break = k_frame.Indent + 1
                    End If
                Case "WHEN", "ELSE"
                    If k_top AndAlso k_frame.Cases.Count > 0 AndAlso k_frame.Cases.Peek() >= 0 Then k_break = k_frame.Cases.Peek() + 1
                Case "END"
                    If k_frame.Cases.Count > 0 Then
                        Dim k_case As Integer = k_frame.Cases.Pop()
                        If k_top AndAlso k_case >= 0 Then k_break = k_case
                    End If
            End Select

            Dim k_subquery As Frame = Nothing
            If IsSymbol(k_token, "(") Then
                If k_nextWord = "SELECT" OrElse k_nextWord = "WITH" Then
                    k_subquery = New Frame()
                Else
                    k_frame.Parens += 1
                End If
            ElseIf IsSymbol(k_token, ")") Then
                If k_frame.Parens > 0 Then
                    k_frame.Parens -= 1
                ElseIf k_frames.Count > 1 Then
                    k_break = k_frames.Pop().CloseIndent
                End If
            End If

            ' Write the token.
            Dim k_indent As Integer = If(k_break >= 0, k_break, k_pending)
            k_pending = -1
            If k_out.Length > 0 Then
                If IsSymbol(k_token, ";") Then
                    ' The semicolon stays with its statement, unless a line comment ends that line.
                    If IsKind(k_prev, TokenKind.LineComment) Then NewLine(k_out, 0, False)
                ElseIf k_indent >= 0 Then
                    NewLine(k_out, k_indent, k_blankLine)
                    k_blankLine = False
                    k_lineIndent = k_indent
                ElseIf NeedsSpace(k_prev, k_token) Then
                    k_out.Append(" "c)
                End If
            End If
            k_out.Append(k_value)

            ' What the token asks of what follows.
            If k_word = "CASE" Then k_frame.Cases.Push(If(k_top, k_lineIndent, -1))
            If k_subquery IsNot Nothing Then
                k_subquery.Indent = k_lineIndent + 1
                k_subquery.CloseIndent = k_lineIndent
                k_frames.Push(k_subquery)
                k_pending = k_subquery.Indent
            ElseIf IsSymbol(k_token, ",") AndAlso k_top AndAlso k_frame.Cases.Count = 0 AndAlso k_frame.ListOnLines Then
                k_pending = k_frame.Indent + 1
            ElseIf IsSymbol(k_token, ";") Then
                k_frames.Clear()
                k_frames.Push(New Frame())
                k_pending = 0
                k_blankLine = True
            End If
        Next
        Return k_out.ToString()
    End Function

    ''' <summary>Opens a clause of the frame. With <paramref name="k_list"/> a clause that holds a comma puts every item on its own line, the first one too.</summary>
    Private Shared Sub SetClause(k_frame As Frame, k_clause As String, k_tokens As List(Of SqlToken), k_index As Integer, k_list As Boolean)
        k_frame.Clause = k_clause
        k_frame.Between = False
        k_frame.ListOnLines = k_list AndAlso HasComma(k_tokens, k_index + 1)
        k_frame.BreakBeforeItem = k_frame.ListOnLines
    End Sub

    ''' <summary>True when a comma of this level stands between <paramref name="k_from"/> and the end of the clause.</summary>
    Private Shared Function HasComma(k_tokens As List(Of SqlToken), k_from As Integer) As Boolean
        Dim k_depth As Integer = 0
        For k_i As Integer = k_from To k_tokens.Count - 1
            Dim k_token As SqlToken = k_tokens(k_i)
            If IsSymbol(k_token, "(") Then
                k_depth += 1
            ElseIf IsSymbol(k_token, ")") Then
                If k_depth = 0 Then Return False
                k_depth -= 1
            ElseIf k_depth = 0 Then
                If IsSymbol(k_token, ",") Then Return True
                If IsSymbol(k_token, ";") Then Return False
                Select Case WordOf(k_token)
                    Case "FROM", "WHERE", "UNION", "ORDER", "LIMIT", "SELECT", "ON"
                        Return False
                End Select
            End If
        Next
        Return False
    End Function

    Private Shared Sub NewLine(k_out As StringBuilder, k_indent As Integer, k_blankLine As Boolean)
        k_out.Append(ControlChars.Lf)
        If k_blankLine Then k_out.Append(ControlChars.Lf)
        k_out.Append(" "c, k_indent * IndentWidth)
    End Sub

    ' A space is kept where one was typed (and left out where none was: "COUNT (" is not "COUNT(" for the server); comparisons and commas get theirs.
    Private Shared Function NeedsSpace(k_prev As SqlToken, k_token As SqlToken) As Boolean
        If IsSymbol(k_token, ",") OrElse IsSymbol(k_token, ")") Then Return False
        If IsSymbol(k_prev, ",") Then Return True
        If IsComparison(k_token) OrElse IsComparison(k_prev) Then Return True
        Return k_token.Gap
    End Function

    Private Shared Function IsKind(k_token As SqlToken, k_kind As TokenKind) As Boolean
        Return k_token IsNot Nothing AndAlso k_token.Kind = k_kind
    End Function

    Private Shared Function IsSymbol(k_token As SqlToken, k_symbol As String) As Boolean
        Return k_token IsNot Nothing AndAlso k_token.Kind = TokenKind.Symbol AndAlso String.Equals(k_token.Value, k_symbol, StringComparison.Ordinal)
    End Function

    Private Shared Function IsWord(k_token As SqlToken, k_word As String) As Boolean
        Return String.Equals(WordOf(k_token), k_word, StringComparison.Ordinal)
    End Function

    ''' <summary>The word in capitals; empty for anything that is not a word.</summary>
    Private Shared Function WordOf(k_token As SqlToken) As String
        Return If(k_token IsNot Nothing AndAlso k_token.Kind = TokenKind.Word, k_token.Value.ToUpperInvariant(), String.Empty)
    End Function

    ' ── Reading ────────────────────────────────────────────────────────────────

    ''' <summary>False = a string, a name in backticks or a block comment never closes.</summary>
    Private Shared Function Tokenize(k_sql As String, k_tokens As List(Of SqlToken)) As Boolean
        Dim k_n As Integer = k_sql.Length
        Dim k_i As Integer = 0
        Dim k_gap As Boolean = False
        Dim k_ownLine As Boolean = False
        Do While k_i < k_n
            Dim k_c As Char = k_sql(k_i)
            If Char.IsWhiteSpace(k_c) Then
                k_gap = True
                If k_c = ControlChars.Lf OrElse k_c = ControlChars.Cr Then k_ownLine = True
                k_i += 1
                Continue Do
            End If

            Dim k_kind As TokenKind
            Dim k_end As Integer
            If k_c = "'"c OrElse k_c = """"c OrElse k_c = "`"c Then
                k_kind = TokenKind.Literal
                k_end = QuoteEnd(k_sql, k_i)
                If k_end < 0 Then Return False
            ElseIf k_c = "#"c OrElse (StartsAt(k_sql, k_i, "--") AndAlso (k_i + 2 >= k_n OrElse Char.IsWhiteSpace(k_sql(k_i + 2)))) Then
                k_kind = TokenKind.LineComment
                k_end = k_sql.IndexOf(ControlChars.Lf, k_i)
                If k_end < 0 Then k_end = k_n
            ElseIf StartsAt(k_sql, k_i, "/*") Then
                k_kind = TokenKind.BlockComment
                Dim k_close As Integer = k_sql.IndexOf("*/", k_i + 2, StringComparison.Ordinal)
                If k_close < 0 Then Return False
                k_end = k_close + 2
            ElseIf k_c = "{"c AndAlso k_i + 1 < k_n AndAlso (k_sql(k_i + 1) = "{"c OrElse k_sql(k_i + 1) = "_"c OrElse Char.IsLetter(k_sql(k_i + 1))) Then
                ' {{COMMON_DB}}, {{any Python expression}}, {name}: whole, whatever is inside.
                k_kind = TokenKind.Parameter
                k_end = BraceEnd(k_sql, k_i)
                If k_end < 0 Then Return False
            ElseIf (k_c = "%"c OrElse k_c = ":"c) AndAlso Parameter.Match(k_sql, k_i).Success Then
                k_kind = TokenKind.Parameter
                k_end = k_i + Parameter.Match(k_sql, k_i).Length
            ElseIf IsWordChar(k_c) Then
                k_kind = TokenKind.Word
                k_end = k_i + 1
                Do While k_end < k_n AndAlso IsWordChar(k_sql(k_end))
                    k_end += 1
                Loop
            Else
                k_kind = TokenKind.Symbol
                k_end = k_i + 1
                For Each k_operator As String In Operators
                    If StartsAt(k_sql, k_i, k_operator) Then
                        k_end = k_i + k_operator.Length
                        Exit For
                    End If
                Next
            End If

            Dim k_value As String = k_sql.Substring(k_i, k_end - k_i)
            If k_kind = TokenKind.LineComment Then k_value = k_value.TrimEnd()
            k_tokens.Add(New SqlToken() With {.Kind = k_kind, .Value = k_value, .Gap = k_gap, .OwnLine = k_ownLine OrElse k_tokens.Count = 0})
            k_gap = False
            k_ownLine = False
            k_i = k_end
        Loop
        Return True
    End Function

    Private Shared Function IsWordChar(k_c As Char) As Boolean
        Return Char.IsLetterOrDigit(k_c) OrElse k_c = "_"c OrElse k_c = "$"c OrElse k_c = "@"c
    End Function

    Private Shared Function StartsAt(k_text As String, k_at As Integer, k_part As String) As Boolean
        Return String.CompareOrdinal(k_text, k_at, k_part, 0, k_part.Length) = 0
    End Function

    ''' <summary>The index just after the brace that closes the one at <paramref name="k_start"/> (braces and quotes inside are counted); -1 when it never closes.</summary>
    Private Shared Function BraceEnd(k_text As String, k_start As Integer) As Integer
        Dim k_depth As Integer = 0
        Dim k_j As Integer = k_start
        Do While k_j < k_text.Length
            Dim k_c As Char = k_text(k_j)
            If k_c = "'"c OrElse k_c = """"c Then
                Dim k_close As Integer = QuoteEnd(k_text, k_j)
                If k_close > 0 Then
                    k_j = k_close
                    Continue Do
                End If
            ElseIf k_c = "{"c Then
                k_depth += 1
            ElseIf k_c = "}"c Then
                k_depth -= 1
                If k_depth = 0 Then Return k_j + 1
            End If
            k_j += 1
        Loop
        Return -1
    End Function

    ''' <summary>The index just after the quote that closes the one at <paramref name="k_start"/>; -1 when it never closes.</summary>
    Private Shared Function QuoteEnd(k_text As String, k_start As Integer) As Integer
        Dim k_quote As Char = k_text(k_start)
        Dim k_j As Integer = k_start + 1
        Do While k_j < k_text.Length
            If k_text(k_j) = "\"c AndAlso k_quote <> "`"c Then
                k_j += 2
                Continue Do
            End If
            ' A parameter inside a string may hold quotes of its own: '{{row['name']}}'.
            If k_text(k_j) = "{"c AndAlso StartsAt(k_text, k_j, "{{") Then
                Dim k_close As Integer = BraceEnd(k_text, k_j)
                If k_close > 0 Then
                    k_j = k_close
                    Continue Do
                End If
            End If
            If k_text(k_j) = k_quote Then
                If k_j + 1 < k_text.Length AndAlso k_text(k_j + 1) = k_quote Then
                    k_j += 2
                    Continue Do
                End If
                Return k_j + 1
            End If
            k_j += 1
        Loop
        Return -1
    End Function

    ' Words may differ only in capitals; everything else must be the same, character by character.
    Private Shared Function SameWords(k_before As List(Of SqlToken), k_after As List(Of SqlToken)) As Boolean
        If k_before.Count <> k_after.Count Then Return False
        For k_i As Integer = 0 To k_before.Count - 1
            If k_before(k_i).Kind <> k_after(k_i).Kind Then Return False
            Dim k_how As StringComparison = If(k_before(k_i).Kind = TokenKind.Word, StringComparison.OrdinalIgnoreCase, StringComparison.Ordinal)
            If Not String.Equals(k_before(k_i).Value, k_after(k_i).Value, k_how) Then Return False
        Next
        Return True
    End Function

End Class
