# KBOTADMIN — IntelliSense, verificare SQL și Ctrl+Z

Slice propus `SLICE-ME23-02`, continuarea `SLICE-ME23-01`. Acest document conține propunerea tehnică și fragmentele de implementare pentru Claude. Fragmentele se integrează în sursele indicate. Nu au fost compilate sau rulate.

## Decizii ale Adelinei (10.12.2026)

- Sugestiile folosesc un control NOU in `KBot.Controls`, construit pe scheletul lui `KBotDropDownMenu`, nu `KBotDropDownMenu` refolosit si nu modificat.
- Prefixul `p_` este al lui Codex; in KBOT, pentru Claude, se foloseste `k_` (regula din `CLAUDE.md`), fara nume care pot umbri un membru sau un tip.
- Feliile: `ME23-02` Ctrl+Z (facut), `ME23-03` «Verifica SQL» (facut), `ME23-04` completarea automata (facut, controlul se numeste `KBotSense`).

## Cererea

În **Baze de date → Răsfoire → Interogări pe baze**, editorul să ofere:

- Sugestii pentru tabele după `FROM` și `JOIN` și pentru coloane după `tabel.` sau `alias.`. Lista se deschide și cu `Ctrl+Space`, se filtrează cât timp scriu și afișează tipul coloanei. Aleg cu săgețile, `Enter` sau mouse-ul. `Esc` închide lista.
- Butonul **Verifică SQL**, separat de **Rulează**. Verifică fiecare instrucțiune pe o singură bază aleasă, afișează mesajele MariaDB și mută selecția la prima instrucțiune cu probleme.
- `Ctrl+Z` pentru editare, lipire, acceptarea unei sugestii și inserarea din arbore. `Ctrl+Y` reface operația. Culorile, deschiderea listei și verificarea SQL nu sunt operații în istoricul de editare.

Punctele de plecare sunt `KBotSqlBox`, `SchemaScanner` și cheia de navigare `interogari-baze`. Execuția existentă prin `query-run-many`, rezultatele și celelalte ecrane SQL rămân în afara intervenției. Folosiți `AGENTS.md`, prefixul `p_` pentru orice parametru nou sau redenumit și inițializări explicite în `*.Designer.vb`. Fragmentele de mai jos presupun `Option Strict On`.

## 1. Ctrl+Z și integrarea cu RichEdit

În `src/KBot.Controls/RichText/KBotSqlBox.vb`, `Highlight()` selectează textul și îi schimbă culoarea și fontul. `WM_SETREDRAW` controlează desenarea. Pentru a păstra separat istoricul textului, suspendă înregistrarea operațiilor Undo în RichEdit pe durata formatării. Activează mecanismul printr-o proprietate booleană `PreserveTextUndo`, implicit `False`, setată la `True` doar pe `MultiQueryView.txtSql`.

Folosește istoricul nativ WinForms pentru tastare, ștergere și comenzile standard `Ctrl+Z` / `Ctrl+Y`. Pentru editările pornite din cod, folosește `EM_REPLACESEL` cu `wParam = True`. Grupează editarea cu `EM_STOPGROUPTYPING`, înainte și după, ca sugestia, lipirea sau tragerea să fie anulabile separat.

~~~vb
' Membri propuși în KBotSqlBox.vb.
<DefaultValue(False)>
Public Property PreserveTextUndo As Boolean

Private Const EM_REPLACESEL As Integer = &HC2
Private Const EM_STOPGROUPTYPING As Integer = &H458

<DllImport("user32.dll", EntryPoint:="SendMessageW", CharSet:=CharSet.Unicode)>
Private Shared Function SendEditText(p_handle As IntPtr, p_message As Integer,
                                     p_undo As IntPtr, p_text As String) As IntPtr
End Function

Public Sub ReplaceSelectionAsEdit(p_text As String)
    If ReadOnly Then Return
    SendMessage(Handle, EM_STOPGROUPTYPING, 0, 0)
    Try
        SendEditText(Handle, EM_REPLACESEL, New IntPtr(1), p_text)
    Finally
        SendMessage(Handle, EM_STOPGROUPTYPING, 0, 0)
    End Try
End Sub
~~~

În `OnKeyDown`, pentru `Ctrl+V` și `PreserveTextUndo = True`, apelează `ReplaceSelectionAsEdit(Clipboard.GetText())` după verificarea existentă a clipboardului. În `MultiQueryView.Source.vb`, în handlerul `TxtSql_DragDrop`, păstrează calculul poziției și selecției, apoi înlocuiește `txtSql.SelectedText = k_text` cu `txtSql.ReplaceSelectionAsEdit(k_text)`. La acceptarea unei sugestii folosește aceeași metodă, după selectarea fragmentului de înlocuit. Lasă RichEdit să trateze Undo și Redo, inclusiv când lista de sugestii a fost deschisă.

Pentru recolorare, interfața nativă `ITextDocument` se obține pe firul UI prin `EM_GETOLEINTERFACE` și `QueryInterface`. `ITextDocument` este o interfață duală. Poziția lui `Undo` din exemplu include 7 sloturi IUnknown și IDispatch și cele 15 metode declarate înaintea lui în `tom.h`.

~~~vb
' Membri propuși în KBotSqlBox.vb sau într-un helper intern folosit doar aici.
Private Const EM_GETOLEINTERFACE As Integer = &H43C
Private Const TomSuspend As Integer = -9999995
Private Const TomResume As Integer = -9999994
Private Const TextDocumentUndoSlot As Integer = 22
Private Shared ReadOnly TextDocumentId As New Guid("8CC497C0-A1DF-11CE-8098-00AA0047BE5D")

<UnmanagedFunctionPointer(CallingConvention.StdCall)>
Private Delegate Function TextDocumentUndo(p_document As IntPtr, p_count As Integer,
                                           p_actual As IntPtr) As Integer

<DllImport("user32.dll", EntryPoint:="SendMessageW")>
Private Shared Function GetOleInterface(p_handle As IntPtr, p_message As Integer,
                                        p_wParam As IntPtr, ByRef p_result As IntPtr) As IntPtr
End Function

Private Shared Function SuspendUndo(p_handle As IntPtr, ByRef p_document As IntPtr,
                                    ByRef p_undo As TextDocumentUndo) As Boolean
    Dim ole As IntPtr = IntPtr.Zero
    Try
        If GetOleInterface(p_handle, EM_GETOLEINTERFACE, IntPtr.Zero, ole) = IntPtr.Zero Then Return False
        Dim iid As Guid = TextDocumentId
        If Marshal.QueryInterface(ole, iid, p_document) < 0 OrElse p_document = IntPtr.Zero Then Return False

        Dim methods As IntPtr = Marshal.ReadIntPtr(p_document)
        Dim undoMethod As IntPtr = Marshal.ReadIntPtr(methods, TextDocumentUndoSlot * IntPtr.Size)
        p_undo = Marshal.GetDelegateForFunctionPointer(Of TextDocumentUndo)(undoMethod)
        Return p_undo(p_document, TomSuspend, IntPtr.Zero) = 0
    Finally
        If ole <> IntPtr.Zero Then Marshal.Release(ole)
    End Try
End Function
~~~

În `Highlight()`, extrage corpul existent într-o metodă privată `ApplyHighlighting()`, inclusiv selecția, culorile și restaurarea desenării. Păstrează verificările de la începutul metodei publice. După ele, pune acest bloc în `Highlight()`:

~~~vb
Dim document As IntPtr = IntPtr.Zero
Dim undo As TextDocumentUndo = Nothing
Dim suspended As Boolean = False
Try
    If PreserveTextUndo Then
        suspended = SuspendUndo(Handle, document, undo)
        If Not suspended Then Return
    End If
    ApplyHighlighting()
Finally
    Try
        If suspended Then Marshal.ThrowExceptionForHR(undo(document, TomResume, IntPtr.Zero))
    Finally
        If document <> IntPtr.Zero Then Marshal.Release(document)
    End Try
End Try
~~~

`ApplyHighlighting()` restaurează selecția, scrollul și valoarea `Modified` chiar dacă se întrerupe colorarea. Respectă mecanismul existent de logare la erori. Dacă suspendarea nativă nu este disponibilă, treci peste recolorare pentru acea trecere. Istoricul textului trebuie să rămână funcțional. Nu folosi `ClearUndo` sau rescrierea proprietății `Text` pentru colorare, Undo, sugestii sau tragere. Verifică semnătura și ordinea vtable în SDK-ul Windows înainte de a integra fragmentul.

[ITextDocument](https://learn.microsoft.com/en-us/windows/win32/api/tom/nn-tom-itextdocument) · [Constante TOM](https://learn.microsoft.com/en-us/windows/win32/api/tom/ne-tom-tomconstants) · [EM_GETOLEINTERFACE](https://learn.microsoft.com/en-us/windows/win32/controls/em-getoleinterface) · [EM_REPLACESEL](https://learn.microsoft.com/en-us/windows/win32/controls/em-replacesel)

## 2. IntelliSense local

### Metadate și context

În `MultiQueryView.Source.vb`, păstrează în memorie lista de `SchemaTable` deja citită de `ReadSourceTreeAsync()`. Dă aceeași listă lui `FillSourceTree` și funcției de completare. Materializeaz-o o dată după filtrarea pe SURSA. Resetează lista pentru sugestii dacă dump-ul lipsește. `SchemaTable.Columns` conține `SchemaColumn.Name` și `TypeText`. Folosește metoda `Quoted` existentă la inserarea identificatorilor.

În `KBotAdmin/Server/MultiQueryRunner.vb` extinde `SqlSplitter` să expună `SplitWithSpans(p_text As String) As List(Of SqlStatementSpan)`. Mută scanarea existentă în această metodă și fă `Split` să proiecteze `.Text`, pas cu pas, cu aceleași reguli și aceeași ordine. Salvează poziția segmentului la fiecare separator exterior și elimină spațiul de la margini ajustând poziția. `Start` și `Length` sunt indici UTF-16 în textul original. Pentru IntelliSense permite și segmentul curent încă neterminat. La verificare păstrează filtrul actual pentru segmentele care conțin numai spații și comentarii.

~~~vb
Friend NotInheritable Class SqlStatementSpan
    Public Sub New(p_text As String, p_start As Integer)
        Text = p_text
        Start = p_start
    End Sub

    Public ReadOnly Property Text As String
    Public ReadOnly Property Start As Integer
    Public ReadOnly Property Length As Integer
        Get
            Return Text.Length
        End Get
    End Property
End Class

' În SqlSplitter. Friend pentru metoda nouă, în aceeași asamblare cu pagina.
Public Shared Function Split(p_text As String) As List(Of String)
    Return SplitWithSpans(p_text).Select(Function(p_span) p_span.Text).ToList()
End Function

' Cheamă acest helper în cele două locuri care fac acum k_list.Add(...),
' cu începutul segmentului brut. Actualizează începutul la k_i după fiecare separator.
Private Shared Sub AddStatement(p_spans As List(Of SqlStatementSpan), p_segment As String,
                                p_segmentStart As Integer)
    Dim leading As Integer = p_segment.Length - p_segment.TrimStart().Length
    Dim text As String = p_segment.Trim()
    If text.Length > 0 Then
        p_spans.Add(New SqlStatementSpan(text, p_segmentStart + leading))
    End If
End Sub
~~~

În scannerul existent, mută identificarea comentariilor și citatelor într-o singură parcurgere din care se pot obține și tokenuri cu poziție. Refolosește `QuoteEnd`, cu o stare explicită pentru citat neînchis. Pentru completare contează cuvintele, identificatorii între backtick-uri, `.`, `,`, parantezele și adâncimea lor. Păstrează diferența dintre punctul din `alias.coloană` și punctul dintr-un șir. Fără sugestii în comentarii sau șiruri. Backtick-urile duble din identificatori decodifică un backtick literal.

Calculează contextul pentru instrucțiunea de sub caret, inclusiv partea din dreapta caretului. În `SELECT d.| FROM FX_DDF AS d`, sursa lui `d` se află după caret. În prima etapă rezolvă sursele de la nivelul exterior `FROM tabel [AS] alias` și `JOIN tabel [AS] alias`. Ignoră cuvintele rezervate care încep clauza următoare, de exemplu `WHERE`, `ON`, `USING`, `GROUP`, `ORDER`, `LIMIT` și tipurile de `JOIN`. Dacă sursa e o subinterogare sau un CTE, nu atribui din greșeală aliasului coloanele unui tabel cu același nume. Poți oferi sugestii de cuvinte SQL când schema lipsește și contextul permite. Sugestiile pentru tabele provin din dump și validarea ulterioară consultă baza de unitate.

Acesta este nucleul rezolvării aliasurilor. `p_tokens` sunt tokenurile instrucțiunii curente, fără comentarii și spații. `SqlToken.Value` are textul identificatorului decodificat, `IsName` include cuvinte și identificatori citați, iar `IsKeyword` se aplică numai unui cuvânt necitat și compară fără diferențe de majuscule. `p_tables` și `p_cteNames` sunt construite o dată pentru sesiunea de completare a textului curent. Dacă scannerul întâlnește un `WITH` pe care nu îl poate interpreta pentru a stabili ce nume ascunde, poate omite sugestiile de coloane pentru acea instrucțiune până la o extindere ulterioară.

~~~vb
Private Shared ReadOnly ClosesTableSource As New HashSet(Of String)(
    {"AS", "WHERE", "JOIN", "LEFT", "RIGHT", "INNER", "OUTER", "CROSS", "NATURAL",
     "STRAIGHT_JOIN", "ON", "USING", "GROUP", "HAVING", "ORDER", "LIMIT", "OFFSET",
     "UNION", "INTERSECT", "EXCEPT", "WINDOW", "FOR", "LOCK", "USE", "IGNORE",
     "FORCE", "PARTITION", "INTO", "PROCEDURE"},
    StringComparer.OrdinalIgnoreCase)

Private Shared Function ResolveOuterSources(
    p_tokens As IReadOnlyList(Of SqlToken),
    p_tables As IReadOnlyDictionary(Of String, SchemaTable),
    p_cteNames As ISet(Of String)) As Dictionary(Of String, SchemaTable)

    Dim bound As New Dictionary(Of String, SchemaTable)(StringComparer.OrdinalIgnoreCase)
    For index As Integer = 0 To p_tokens.Count - 2
        Dim token As SqlToken = p_tokens(index)
        If token.Depth <> 0 OrElse
           Not (token.IsKeyword("FROM") OrElse token.IsKeyword("JOIN")) Then Continue For

        Dim source As SqlToken = p_tokens(index + 1)
        If Not source.IsName OrElse source.Depth <> 0 Then Continue For
        Dim aliasIndex As Integer = index + 2
        If aliasIndex < p_tokens.Count AndAlso p_tokens(aliasIndex).Value = "." Then Continue For

        Dim qualifier As String = source.Value
        If aliasIndex < p_tokens.Count AndAlso p_tokens(aliasIndex).IsKeyword("AS") Then aliasIndex += 1
        If aliasIndex < p_tokens.Count Then
            Dim candidate As SqlToken = p_tokens(aliasIndex)
            If candidate.IsName AndAlso candidate.Depth = 0 AndAlso
               (candidate.IsQuotedName OrElse Not ClosesTableSource.Contains(candidate.Value)) Then
                qualifier = candidate.Value
            End If
        End If

        Dim table As SchemaTable = Nothing
        If Not p_cteNames.Contains(source.Value) Then p_tables.TryGetValue(source.Value, table)
        If Not bound.TryAdd(qualifier, table) Then bound(qualifier) = Nothing
    Next
    Return bound
End Function
~~~

Un alias asociat cu `Nothing` înseamnă sursă necunoscută, ambiguitate sau nume ascuns de un CTE. Nu relua căutarea în catalog pentru un astfel de alias. În contextul de după punct citește calificatorul pe baza tokenului din stânga punctului, iar pentru `FROM/JOIN` verifică tokenul semnificativ din stânga identificatorului editat. Prefixul merge de la începutul identificatorului până la caret. Intervalul de înlocuire acoperă tot identificatorul și ghilimelele lui, inclusiv când se află la dreapta caretului.

### Formarea listei și inserarea

Păstrează separat textul filtrat, textul afișat și textul inserat. Fragmentul următor este filtrarea finală în `MultiQueryView`, după ce scannerul a stabilit contextul. `p_scopeTable` este tabelul rezolvat pentru aliasul din fața punctului. `p_catalog` este lista materializată mai sus.

~~~vb
Private Shared ReadOnly SqlSuggestionOrder As StringComparer =
    StringComparer.Create(Globalization.CultureInfo.GetCultureInfo("ro-RO"), True)

Private Shared Function CompleteNames(p_catalog As IReadOnlyList(Of SchemaTable),
                                       p_scopeTable As SchemaTable,
                                       p_wantsTable As Boolean,
                                       p_prefix As String) As List(Of (Name As String, Detail As String))
    Dim names As IEnumerable(Of (Name As String, Detail As String))
    If p_scopeTable IsNot Nothing Then
        names = p_scopeTable.Columns.Select(Function(p_column) (p_column.Name, p_column.TypeText))
    ElseIf p_wantsTable Then
        names = p_catalog.Select(Function(p_table) (p_table.Name, "Tabel"))
    Else
        Return New List(Of (Name As String, Detail As String))()
    End If

    Return names.Where(Function(p_name) p_name.Name.StartsWith(p_prefix, StringComparison.OrdinalIgnoreCase)).
                 OrderBy(Function(p_name) p_name.Name, SqlSuggestionOrder).
                 ToList()
End Function

Private Sub InsertSqlSuggestion(p_start As Integer, p_length As Integer, p_name As String)
    txtSql.Select(p_start, p_length)
    txtSql.ReplaceSelectionAsEdit(Quoted(p_name))
End Sub
~~~

`Ctrl+Space` forțează calculul în instrucțiunea curentă. Pentru lista automată, actualizează după `TextChanged` cu un timer propriu scurt și după mutarea caretului când lista este deschisă. Deschide după punct dacă este rezolvat un tabel sau alias și după `FROM/JOIN` când se editează numele sursei. La acceptarea unei sugestii, înlocuiește tot identificatorul de sub caret, inclusiv sufixul său din dreapta, cu `Quoted(p_name)`. Păstrează calificatorul și punctul. Validează că textul și poziția corespund încă instantaneului folosit pentru listă. Ascunde lista la schimbarea paginii, pierderea focusului, editarea în comentarii sau lipsa potrivirilor.

Reutilizează `KBotDropDownMenu` din `src/KBot.Controls/Menu/`. Acesta poate ancora rândurile lângă caret prin `ShowAt` și păstrează focusul editorului. `CustomPopup` își ia focusul, deci aici componenta mai apropiată este `KBotDropDownMenu`. În `KBotDropDownMenu.Input.vb`, modul normal consumă toate tastele și caracterele. Adaugă un mod explicit, implicit dezactivat, în care lista preia numai săgețile sus/jos, `Enter` și `Esc` fără modificatori. La `Ctrl+Z`, `Ctrl+Y`, `Ctrl+V`, `Ctrl+X`, `Tab` sau navigarea orizontală, închide lista și propagă tasta. Restul caracterelor ajung editorului, inclusiv spațiul și caracterele din clipboard. Păstrează filtrul de clicuri din afara listei. `ItemClicked` vine după închiderea meniului, deci pune propunerea și intervalul în `KBotMenuItem.Tag` și păstrează-le până la acel eveniment.

~~~vb
' În modul opt-in din MenuMessageFilter. Ramura obișnuită rămâne după acest fragment.
If _menu.KeepEditorInput Then
    Select Case m.Msg
        Case WM_KEYDOWN, WM_SYSKEYDOWN
            Dim key As Keys = CType(CInt(m.WParam.ToInt64() And &HFFFF), Keys)
            Dim modifiers As Keys = Control.ModifierKeys
            If modifiers = Keys.None Then
                Select Case key
                    Case Keys.Up, Keys.Down, Keys.Enter, Keys.Escape
                        Return _menu.HandleKey(key)
                    Case Keys.Left, Keys.Right, Keys.Home, Keys.End, Keys.Tab
                        _menu.Close()
                End Select
            ElseIf modifiers = Keys.Control Then
                Select Case key
                    Case Keys.Z, Keys.Y, Keys.V, Keys.X
                        _menu.Close()
                End Select
            End If
            Return False
        Case WM_CHAR, WM_SYSCHAR
            Return False
    End Select
End If
~~~

În pagină, construiește `KBotMenuItem` cu chei unice, `Text = nume` și `ShortcutText = tip`. Ancorează lista la `txtSql.PointToScreen(txtSql.GetPositionFromCharIndex(txtSql.SelectionStart))` adăugând înălțimea liniei. Dacă o actualizare redeschide lista, păstrează selecția logică unde încă există. În timpul acceptării inhibă redeschiderea din evenimentele de editare. Atașează meniul și timerul containerului `components` al paginii pentru eliberare la `Dispose`.

## 3. Verificarea MariaDB, fără executarea interogării

În `MultiQueryView.Designer.vb` adaugă `btnCheckSql` lângă `btnRun`. Refolosește `TargetDatabases()`. Dacă dă o singură bază, verifică pe aceasta. Dacă dă mai multe, folosește baza selectată în arbore numai dacă se află între ținte. În celelalte cazuri cere selectarea explicită a unei baze și afișează numele ei în rezultat. Nu trimite implicit către toate bazele.

În `PYTHON/routes/admin_cli/admin_query.py`, adaugă un verb `query-check` în `register`, alături de cele existente. Refolosește `_load_statements`, `_checked_text` și `_resolve_db`. `PREPARE` pregătește exact o instrucțiune. `DEALLOCATE PREPARE` o eliberează. Pentru mesajul pe linie, `_scan` elimină comentariile, astfel că pozițiile din mesajul MariaDB pot fi relative la textul trimis. Selectează intervalul instrucțiunii din textul original și afișează diagnosticul brut. Precizia pe token necesită păstrarea unei hărți de poziții, care rămâne în afara primei implementări.

~~~python
# Import nou în admin_query.py.
from mysql.connector import Error as DbError


def cmd_query_check(p_args):
    statements = _load_statements(p_args.statements_b64)
    if p_args.db.upper() == "ALL":
        raise AdminError("Alegeți o singură bază pentru verificare.")

    conn = connect()
    try:
        db, = _resolve_db(conn, p_args.db)
        conn.database = db
        cur = conn.cursor()
        try:
            cur.execute("SET SESSION sql_mode = REPLACE(@@sql_mode, 'NO_BACKSLASH_ESCAPES', '')")
            cur.execute("SET SESSION max_statement_time = %d" % STATEMENT_SECONDS)
            cur.execute("START TRANSACTION READ ONLY")
            diagnostics = []
            for index, sql in enumerate(statements):
                try:
                    text = _checked_text(sql, "")
                except AdminError as err:
                    diagnostics.append({"statement": index, "kind": "rule", "message": str(err)})
                    continue
                cur.execute("SET @kbot_check_sql = %s", (text,))
                try:
                    cur.execute("PREPARE kbot_check FROM @kbot_check_sql")
                except DbError as err:
                    if not conn.is_connected():
                        raise
                    kind = "server"
                    if err.errno in (1064, 1149):
                        kind = "syntax"
                    elif err.errno in (1054, 1146):
                        kind = "schema"
                    diagnostics.append({"statement": index, "kind": kind,
                                        "message": str(err), "errno": err.errno})
                else:
                    cur.execute("DEALLOCATE PREPARE kbot_check")
            return {"db": db, "diagnostics": diagnostics}
        finally:
            cur.close()
    finally:
        conn.close()


# La sfârșitul lui register(p_sub), ori cu numele parametrului existent dacă nu îl redenumești.
check = p_sub.add_parser("query-check")
check.add_argument("--db", required=True)
check.add_argument("--statements-b64", required=True)
check.set_defaults(fn=cmd_query_check)
~~~

`query-check` păstrează regulile paginii de citire și folosește o conexiune dedicată care se închide la final. Valoarea SQL este transmisă ca parametru al comenzii fixe `SET`. În funcție de versiunea MariaDB, unele forme `SHOW` și alte instrucțiuni acceptate la rulare pot fi indisponibile prin `PREPARE`. Afișează mesajul serverului în categoria `server`, distinct de sintaxă. Un client deconectat, un verb încă nepublicat sau o eroare de transport reprezintă o verificare indisponibilă. Nu cădea înapoi la `query-run`, `EXECUTE` sau `EXPLAIN ANALYZE`. Verificarea nu schimbă schema și nu are DDL de instalat.

~~~vb
' DTO-uri pentru răspunsul JSON, în KBotAdmin/Server.
Friend NotInheritable Class SqlCheckResult
    Public Property Db As String
    Public Property Diagnostics As List(Of SqlCheckDiagnostic)
End Class

Friend NotInheritable Class SqlCheckDiagnostic
    Public Property Statement As Integer
    Public Property Kind As String
    Public Property Message As String
    Public Property Errno As Integer?
End Class

' Nucleul apelului din handlerul asincron, în MultiQueryView.
' db este baza validată după regula de mai sus.
Dim snapshot As String = txtSql.Text
Dim spans As List(Of SqlStatementSpan) = SqlSplitter.SplitWithSpans(snapshot)
If spans.Count = 0 Then Return
Dim texts As String() = spans.Select(Function(p_span) p_span.Text).ToArray()
Dim payload As String = Convert.ToBase64String(
    System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(texts))
Dim result As SqlCheckResult = Await _context.Client.CallAsync(Of SqlCheckResult)(
    "query-check", "--db", db, "--statements-b64", payload)
~~~

Rulează apelul prin `UiRun.Guard` cu stare locală `_checkingSql`. `SetButtons` dezactivează verificarea și rularea cât timp un apel rulează. Restabilește starea în `Finally`. Prezintă toate diagnosticele cu numărul instrucțiunii și numele bazei. După închiderea mesajului de diagnostic, selectează prima instrucțiune cu eroare și folosește `ScrollToCaret()` numai dacă snapshot-ul încă este identic cu textul din editor. Nu modifica selecția pentru un răspuns devenit caduc. La succes afișează în `lblState` „Verificate N instrucțiuni pe BAZĂ”. Aici `result` gol sau un răspuns nevalid înseamnă verificare indisponibilă.

[MariaDB PREPARE](https://mariadb.com/docs/server/reference/sql-statements/prepared-statements/prepare-statement) · [MariaDB DEALLOCATE PREPARE](https://mariadb.com/docs/server/reference/sql-statements/prepared-statements/deallocate-drop-prepare)

## Condiții de acceptare

Exemple pentru proba lui Adelina, după integrarea locală și publicarea separată a verbului Python. Nu reprezintă instrucțiuni de a rula probe fără cerere.

| Acțiune | Rezultat așteptat |
|---|---|
| Scriu `SELECT d.` în `SELECT d. FROM FX_DDF AS d` | Lista propune coloanele tabelului după care e definit aliasul, chiar dacă `FROM` urmează după caret. |
| Continui să tastez cu lista deschisă și apoi apăs `Esc` | Lista se filtrează, textul rămâne în editor, `Esc` închide lista. |
| Tastez, aștept recolorarea, apăs `Ctrl+Z`, apoi `Ctrl+Y` | Se anulează și se reface editarea textului. Schimbarea culorilor nu consumă o etapă și nu goleşte istoricul Redo. |
| Lipesc SQL, aleg o sugestie sau trag o coloană din arbore | Fiecare inserare se anulează separat. Textul și caracterele cu diacritice se păstrează la refacere. |
| Verific `SELECT 1; SELECT FROM; SELECT 2;` | Apare eroarea pentru instrucțiunea 2. Selecția sare la instrucțiunea 2. Nicio instrucțiune nu se execută. |
| Verific o coloană din SURSA absentă din baza aleasă | Mesajul identifică baza și eroarea de schemă. |
| Verific un text cu punct și virgulă în șir, de exemplu `SELECT 'a;b'; SELECT 2;` | Verificarea trimite două instrucțiuni. |
| Nu există dump-ul SURSA sau verbul nu e publicat | Sugestiile din catalog, respectiv verificarea, au o stare inteligibilă. Editarea și `Ctrl+Z` sunt disponibile. |

Pentru integrare, verifică la sursă eventualele schimbări intervenite după acest document. Înregistrează fișierele create sau modificate în procedura KBOT numai după confirmarea explicită a Adelinei, după proba ei.
