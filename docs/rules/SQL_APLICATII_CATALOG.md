# Catalogul SQL al aplicațiilor Python

Regulă de proiect · SLICE-SQ01-05, SLICE-SQ01-06

Orice interogare nouă sau modificată în codul Python folosit de aplicații se actualizează în catalogul JSON în aceeași lucrare. Mutarea sau eliminarea unei definiții ori a unui apel se reflectă și în catalog. Regula include SQL-ul scris direct, șabloanele compuse în Python, apelurile de proceduri și interogările încărcate prin resursele de raport folosite la rulare. Testele, preview-urile locale, `schema_sync`, backupurile, exporturile de schemă și utilitarele manuale din afara aplicațiilor sunt în afara catalogului.

KBOTADMIN citește **Interogări pe baze → SQL aplicații** din catalogul `kbot.application-sql-catalog`, versiunea numerică `1`. Păstrează denumirile exacte ale câmpurilor JSON și codarea UTF-8. Catalogul curent și cititorul său sunt sursele de adevăr pentru format. [Catalogul JSON](../../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json) · [Cititorul catalogului](../../KBotAdmin/Server/ApplicationSqlCatalog.vb) · [View-ul SQL aplicații](../../KBotAdmin/Views/ApplicationSqlView.vb)

## Actualizarea catalogului după o schimbare în Python

1. Identifică interogarea la definiție și urmărește apelurile, inclusiv constantele importate, constructorii de SQL și helper-ele de acces la date. Refolosește intrarea și `id`-ul existente când editezi aceeași definiție. O definiție comună apare o singură dată, cu toate locurile de apel în `uses`.
2. Scrie SQL-ul integral și păstrează schema parametrică. Înregistrează apelul, expresia care furnizează SQL-ul, valorile legate și eventualele transformări la execuție. Pentru o interogare calculată, păstrează șablonul complet disponibil și expresiile structurale Python.
3. Calculează coordonatele și amprentele după ultima modificare a fișierului. Actualizează **toate** definițiile și locurile de apel din fișierul schimbat, inclusiv `uses[].location`, `uses[].sql_argument` și coordonatele definițiilor pentru valori. O editare înaintea unei interogări îi deplasează ancora. Orice editare în fișier schimbă `source_sha256` pentru toate definițiile lui, chiar dacă intervalele lor rămân la fel.
4. Refolosește definițiile de selectoare după semnificație, tabelă și context. Adaugă un selector numai când cheia, eticheta și condițiile de încărcare pot fi susținute de codul aplicației. O asociere ambiguă păstrează editorul tipizat.
5. Adu la zi `files`, `counts.entries`, `counts.by_kind`, `counts.by_sql_availability`, `applications[].entries` și contoarele din `parameter_selectors.counts`. Actualizează `evidence` în definițiile selectoarelor unde mutarea codului a schimbat calea sau linia. Păstrează ordinea reproductibilă a intrărilor și referințele valide. La ștergerea unui apel, scoate utilizarea lui. La eliminarea unei definiții, actualizează și `related_definition_ids` care o indicau.

Pentru o definiție nouă folosește un ID unic în forma `sql-` urmat de 24 de cifre hexazecimale mici. Convenția deterministă a catalogului folosește primele 24 de caractere ale SHA-256 pentru calea relativă, funcția sau șirul gol, simbolul sau șirul gol, `kind` și ordinalul de la 1 în acel grup, separate prin caracterul NUL. Folosește următorul ordinal liber dacă rezultatul este deja atribuit. ID-urile existente rămân stabile când se deplasează coordonatele.

## Interogările citite după poziție

După orice schimbare de Python (o interogare trecută pe `dictionary=True`, una nouă, una mutată) se regenerează lista interogărilor blocate la editare în KBOTADMIN:

```powershell
PYTHON\.venv\Scripts\python.exe tools\SqlLocked\generate.py
```

Scrie `KBotAdmin/Json/sql_blocate.json`. O interogare al cărei rezultat e citit după poziție primește lacăt în arbore și nu se poate edita din KBOTADMIN (SLICE-ME23-18).

## Înlocuirile marcatorilor (`{{...}}`)

După ce catalogul s-a schimbat, se regenerează `KBotAdmin/Json/sql_inlocuiri.json` și `docs/SQL_INLOCUIRI.md` (ce pune
programul în locul fiecărui marcator), numai pe baza locală:

```bash
bash tools/SqlReplacements/run.sh   # inside the local Linux (WSL)
```

Nu se scriu de mână. O explicație nouă pentru un marcator se adaugă în `tools/SqlReplacements/explain.py`.

## Definiția și locul de scriere înapoi

Adaugă fiecare definiție ca obiect în lista `queries` de la rădăcina JSON. Cititorul cere un `id`, obiectul `source` cu `path` și obiectul `sql` pentru fiecare intrare. Pentru o intrare completă de referință, caută `sql-76e57aa0ca9910c187570cdc` (`_SQL_BUDGETS`) în catalog. Conține SQL literal, o ancoră editabilă, parametri cu selector, un loc de apel și expresia de bind. [Catalogul JSON](../../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json)

| Câmp | Ce se salvează |
|---|---|
| `id`, `kind`, `application`, `function`, `symbol`, `operation` | Identitatea, tipul intrării și locurile folosite de arbore. `function: null` înseamnă nivel de modul. `symbol` este numele constantei sau al definiției, când există. |
| `source` | Calea relativă la rădăcina KBOT cu `/`, coordonatele, fragmentul exact `original`, `source_sha256` pentru întregul fișier și `span_sha256` pentru octeții fragmentului. |
| `sql` | Disponibilitatea textului și textul sau șablonul integral. |
| `parameters` | Marcatorii, intrările logice și contextul furnizat la rulare. |
| `uses[]` | Aplicația, funcția, `callee`, `location` pentru apel, `sql_argument` pentru argument când există, `sql_expression` și `binding`. Identifică apelurile din alte fișiere la aceeași definiție. |
| `related_definition_ids` | ID-urile definițiilor care pot furniza SQL pentru un apel dependent de context. |
| `writeback`, `execution` | Forma de înlocuire locală și tipul de execuție. Înlocuirea vizează `source` doar când expresia sursă poate fi reconstruită. |

`files[]` conține o înregistrare per cale, cu `path`, `sha256`, `encoding` fără sufixul `-sig`, `bom_bytes` și `line_endings` ca listă de valori `LF`, `CRLF` sau `CR`. Pentru `source` și celelalte obiecte de poziție, liniile și coloanele sunt indexate de la 1. Coloanele numără caractere Unicode, iar offseturile `start_byte` și `end_byte_exclusive` numără octeții reali de la 0, inclusiv BOM. Ambele capete finale sunt exclusive. `source.original` este decodificarea exactă a intervalului, cu ghilimelele și sfârșiturile de linie originale. În JSON, salvează textul prin serializare, astfel încât `\r\n`, ghilimelele și backslash-urile să fie reprezentate corect.

Pentru Python, ancora unei definiții este nodul AST al șirului sau al expresiei care produce SQL. Ancora se oprește înaintea virgulei și argumentelor de bind. Dacă apelul folosește o constantă, ancora editabilă este valoarea constantei. Coordonatele apelului se salvează separat. Coloanele AST Python sunt offseturi UTF-8, deci conversia la caractere și apoi la octeții fișierului este necesară când apar diacritice sau BOM. Refolosește această metodă de calcul prin citire statică a fișierului.

```python
import ast
import codecs
import hashlib
import io
import re
import tokenize
from pathlib import Path

p_path = Path("PYTHON/routes/forexe/clasificatii_edit.py")
p_raw = p_path.read_bytes()
p_encoding = tokenize.detect_encoding(io.BytesIO(p_raw).readline)[0]
p_bom = len(codecs.BOM_UTF8) if p_raw.startswith(codecs.BOM_UTF8) else 0
p_codec = "utf-8" if p_encoding == "utf-8-sig" else p_encoding
p_text = p_raw[p_bom:].decode(p_codec)
p_lines = re.split(r"(?<=\n)|(?<=\r)(?!\n)", p_text)
p_tree = ast.parse(p_text, filename=str(p_path))
p_node = next(
    p_stmt.value for p_stmt in p_tree.body
    if isinstance(p_stmt, ast.Assign)
    and any(isinstance(p_target, ast.Name) and p_target.id == "_SQL_BUDGETS"
            for p_target in p_stmt.targets)
)

def p_offset(p_line, p_utf8_column):
    p_prefix = p_lines[p_line - 1].encode("utf-8")[:p_utf8_column].decode("utf-8")
    p_before = sum(len(p_row.encode(p_codec)) for p_row in p_lines[:p_line - 1])
    return p_bom + p_before + len(p_prefix.encode(p_codec)), len(p_prefix) + 1

p_start, p_start_column = p_offset(p_node.lineno, p_node.col_offset)
p_end, p_end_column = p_offset(p_node.end_lineno, p_node.end_col_offset)
p_span = p_raw[p_start:p_end]
p_source = {
    "path": p_path.as_posix(),
    "start_line": p_node.lineno,
    "start_column": p_start_column,
    "end_line": p_node.end_lineno,
    "end_column_exclusive": p_end_column,
    "start_byte": p_start,
    "end_byte_exclusive": p_end,
    "source_sha256": hashlib.sha256(p_raw).hexdigest(),
    "span_sha256": hashlib.sha256(p_span).hexdigest(),
    "original": p_span.decode(p_codec),
}
```

### Forme de SQL și de înlocuire

| Situație | Reprezentare în catalog |
|---|---|
| SQL literal complet | `kind: "statement"`, `sql.availability: "complete"`, `sql.text` integral. Pentru un șir literal Python folosește `writeback.mode: "replace_python_string_literal"`, `target: "source"`. Pentru o expresie compusă exclusiv din literali folosește `replace_python_expression_with_string_literal`. |
| SQL compus în Python | `sql.availability: "template"`, `text: null` când textul concret cere valori Python, `template` și `parts` în ordinea concatenării. Un segment literal are `kind: "literal"` și `text`. Cele dinamice păstrează expresia și datele de formatare. Folosește `edit_python_expression_preserving_inputs` cu `target: "source"` doar pentru o formă pe care scrierea înapoi o poate reconstrui. |
| Fragment SQL | `kind: "fragment"` și `sql.availability: "fragment"`. Salvează clauza integrală și leagă locul unde intră în interogarea completă, dacă este identificabil. |
| Apel dependent de context sau SQL primit la rulare | `kind: "operation_call"` ori `"runtime_input"`, `sql.availability: "runtime"`, `text: null`. Păstrează punctul de execuție și `related_definition_ids` când există definiții. Folosește `writeback.mode: "resolve_source_definition"` și `target: null`. |
| Procedură | `kind: "procedure"`, `operation: "CALL"`, `sql.availability: "procedure"`, `procedure_name` sau `procedure_name_template` și argumentele din `uses[].binding`. Pentru numele procedurii, catalogul folosește `edit_procedure_name_expression`. |
| Resursă SQL încărcată de rapoartele VERCON | `kind: "report_template"`, `sql.availability: "template"`, `sql.text` integral, `table_markers` cu numele din `{{TABLE:Nume}}`. Pentru întregul fișier folosește `replace_sql_file_content`, cu intervalul de la `bom_bytes` până la sfârșit. |

`writeback.preserve_sql_parameter_contract: true` documentează obligația de a păstra contractul de bind. La aplicare, KBOTADMIN compară markerii și ordinea lor. `edit_procedure_name_expression` consemnează expresia de schimbat în Python și cere editarea codului. Folosește `target: null` pentru formele care trebuie editate în sursă sau rezolvate prin altă definiție.

În `execution`, completează `mode` și `reason` după forma existentă în catalog. Modurile sunt `read_candidate` pentru o citire posibilă, `render_python_template` și `render_report_template` pentru șabloane, `enclosing_statement` pentru fragmente, `application_context` și `script_or_context` pentru cazurile care cer contextul aplicației ori un script. Câmpul documentează intenția. Posibilitatea de rulare o stabilește KBOTADMIN după materializare și regulile fluxului de citire.

Pentru un f-string salvează fiecare expresie exactă ca `{"kind":"formatted_python_expression","expression":"p_alias"}`, cu `conversion` și `format_spec` când există. În șablon, segmentul apare ca `{{p_alias}}`. Pentru concatenări și condiții există segmentele `python_expression` și `conditional_expression`. Pentru `.format()` folosește `string_format` cu `field`, iar pentru formatarea Python cu `%` folosește `percent_format` cu `format`. Când expresia are nevoie de o etichetă stabilă pentru marcator, completează `placeholder`. O variantă constatată la apel intră la `uses[].transformation.sql_variant` cu `text`, `complete` și marcatorii ei. Păstrează funcțiile, condițiile sau transformările care rămân dependente de Python. [Modelele SQL](../../KBotAdmin/Server/ApplicationSqlCatalog.vb) · [Înlocuirea în sursă](../../KBotAdmin/Server/ApplicationSqlSourcePatch.vb)

## Parametri și legături

- `parameters.placeholders[]` descrie fiecare apariție în ordine. `position` pornește de la 1, `offset` de la 0 în textul SQL sau în șablon, măsurat în caractere Unicode. `marker` păstrează forma originală `%s`, `%(name)s`, `?` sau `:name`. Un marcator denumit are și `name`. `sql_target` poate păstra coloana și operatorul, de exemplu `"c.IdClsf ="`. Exclude marcatorii aparenți din șiruri și comentarii. `{{TABLE:VC_NIR}}`, expresiile unui f-string și elementele de formatare Python sunt structurale. Un `%s` produs de formatarea Python se contabilizează ca parametru SQL doar dacă ajunge ca marcator la driver.
- `parameters.inputs[]` descrie ce introduce operatorul. Marcatorii poziționali folosesc nume `p1`, `p2` etc. Un parametru denumit păstrează numele real și grupează toate aparițiile în `positions`. Completează `type`, `role` și `sql_target` când sunt susținute de cod. Tipuri recunoscute de dialog sunt `int`, `decimal`, `number`, `float`, `date`, `bool`, `bytes`, `text`, `uuid` și `datetime`. Lasă tipul necompletat când este necunoscut. `parameters.style` consemnează `positional`, `named`, `mixed`, `none_detected`, `runtime` sau `procedure`.
- `uses[].binding` păstrează expresia Python reală din apel. Pentru un tuplu sau dicționar identificabil, completează `items[]` cu `position` sau `name`, `expression`, tipul și legătura SQL când se cunosc. Pentru valori extinse prin `*` sau `**`, păstrează expresia și `expands_at_runtime` unde se poate dovedi. Pentru `executemany`, marchează `kind: "batch"` și sursa lotului. Pentru `callproc`, folosește `kind: "procedure_arguments"`.
- `parameters.context_supplied[]` ține valorile furnizate de aplicație. În VERCON, `scope_s`, `scope_g` și, când generatorul o cere, `scope_e` sunt valorile pentru subunitate, gestiune și exercițiu. Înregistrează numele, tipul, rolul și sursa din cod. Un context care nu apare în textul implicit poate deveni parametru după materializarea șablonului. [Generatorul VERCON](../../PYTHON/routes/vercon/report_query.py)

Exemplu din catalog pentru parametrul de clasificație al interogării `_SQL_BUDGETS`. Al doilea parametru, anul, folosește editorul de număr. [Definiția și apelul](../../PYTHON/routes/forexe/clasificatii_edit.py) · [Formarea parametrilor](../../KBotAdmin/Server/ApplicationSqlParameters.vb)

```json
{
  "placeholders": [
    {"position": 1, "marker": "%s", "offset": 109, "sql_target": "IdClsf ="},
    {"position": 2, "marker": "%s", "offset": 121, "sql_target": "An ="}
  ],
  "inputs": [
    {
      "name": "p1",
      "positions": [1],
      "marker": "%s",
      "sql_target": "IdClsf =",
      "type": "int",
      "selector": {
        "ref": "forexe.clasificare_cheltuieli",
        "targets": [{"table": "Clasificatii_Buget", "column": "IdClsf", "operator": "="}],
        "evidence": "sql_column_and_application_lookup",
        "dependency_bindings": [
          {"key": "sursa_sector", "source": "execution_context"},
          {"key": "unitate_contabila", "source": "execution_context"}
        ]
      }
    },
    {"name": "p2", "positions": [2], "marker": "%s", "sql_target": "An =", "type": "int"}
  ],
  "style": "positional"
}
```

## Selectoarele din dialog

Toate definițiile sunt în `parameter_selectors.definitions`, sub o cheie stabilă precum `vercon.gestiune`. Leagă `inputs[].selector.ref` sau `context_supplied[].selector.ref` la acea cheie. `selector.targets[]` descrie tabela și coloana **din interogare**, inclusiv operatorul când este determinabil. `definition.value` indică tabela și cheia **din lista de opțiuni**. Pot fi tabele diferite, cum sunt `Clasificatii_Buget.IdClsf` și `Clasificatii.IDClsf`. Pentru nume ambigue, caută relația din cod înainte de asociere. De exemplu, contul contabil și contul bancar al partenerului au selectoare diferite pentru `IdCont`.

| Câmp în definiția selectorului | Efect și format |
|---|---|
| `label`, `database` | Denumirea din dialog. `selected_unit` citește din baza aleasă, iar `AVACONT_COMUN` citește din baza comună. Interogarea rulează pe o singură bază aleasă, inclusiv când unele opțiuni vin din baza comună. |
| `value` | Obiect cu `table` și `column`. Valoarea citită din această coloană este cheia transmisă SQL-ului. |
| `display.fields`, `display.separator` | Câmpuri `{table,column}` în ordinea în care apar în eticheta comboboxului. Formatele implementate pe câmp sunt `date`, `abs` și `vat_percent`. |
| `order_by` | Listă cu `table`, `column`, `type`, `direction` și `culture` pentru text românesc. Folosește `text` cu `ro-RO`, `number` pentru numere sau `date` pentru date. Separă ordinea reală de eticheta compusă. |
| `depends_on` | Cheia logică `key`, coloana de filtrare `column` unde există și `required`. Selectorul își recitește lista când se schimbă acel context. Păstrează dependențe fără ciclu. |
| `join` | Dacă e necesară o a doua tabelă, forma acceptată este `{"table":"...","columns":["..."]}`. Coloanele enumerate trebuie să aibă același nume în ambele tabele. Cititorul le leagă cu egalitate. |
| `lookup_filters` | Filtre aplicate efectiv. Fiecare are `table`, `column` și o `value` JSON tipizată. `null_as_zero: true` aplică `COALESCE(câmp,0)` pe partea coloanei. `filters_observed`, `evidence` și `notes` sunt documentare. |
| `evidence[]` | Calea relativă și linia nomenclatorului sau a relației, plus `symbol` când este cunoscut. |

În `selector.dependency_bindings[]`, o dependență dată de alt parametru se scrie ca `{"key":"subunit","source":"parameter","parameter_name":"scope_s"}`. `parameter_name` este numele exact din `inputs` sau `context_supplied`. Pentru contextul stabilit la rulare folosește `{"key":"subunit","source":"execution_context"}` și lasă fără nume de parametru până îl poți dovedi din SQL. Cerințele suplimentare de context au rezolvarea în codul selectorului. Un filtru care are nevoie de altă structură decât cea acceptată de cititor se consemnează ca evidență, fără expresii SQL libere în câmpurile de identificatori sau în `lookup_filters`. Folosește în catalog definițiile deja confirmate și editorul tipizat pentru legăturile neclare. [Modelele selectoarelor](../../KBotAdmin/Server/ApplicationSqlSelectorDtos.vb) · [Rezolvarea contextului](../../KBotAdmin/Server/ApplicationSqlSelectorFields.vb) · [Citirea opțiunilor](../../KBotAdmin/Server/ApplicationSqlSelectorLookup.vb)

Pentru un selector local cu dependență, folosește ca reper `vercon.gestiune`. Citește `VC_Gestiuni.GestiuneId` din `selected_unit`, afișează `Name` și cere subunitatea pentru filtrul pe `SubunitId`, împreună cu filtrul `Active = 1`. Pentru un selector cu sursă comună, exemplul de mai jos arată `avacont.sursa_sector`. Baza de rulare rămâne cea aleasă în KBOTADMIN. [Catalogul JSON](../../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json) · [Nomenclatorul folosit în AVACONT](../../PYTHON/routes/avacont/configurari/plan_cont/conturi.py)

```json
{
  "label": "Sector și sursă",
  "database": "AVACONT_COMUN",
  "value": {"table": "AVACONT_COMUN.DefaSursaSector", "column": "SursaSector"},
  "display": {
    "fields": [
      {"table": "AVACONT_COMUN.DefaSursaSector", "column": "SursaSector"},
      {"table": "AVACONT_COMUN.DefaSursaSector", "column": "Denumire"}
    ],
    "separator": " · "
  },
  "order_by": [
    {"table": "AVACONT_COMUN.DefaSursaSector", "column": "SursaSector", "type": "text", "direction": "asc", "culture": "ro-RO"},
    {"table": "AVACONT_COMUN.DefaSursaSector", "column": "Denumire", "type": "text", "direction": "asc", "culture": "ro-RO"}
  ],
  "depends_on": [],
  "evidence": [
    {"path": "PYTHON/routes/avacont/configurari/plan_cont/conturi.py", "line": 119, "symbol": "get_nomenclator_conturi"}
  ]
}
```

JSON-ul stochează metadatele, iar opțiunile și cheile se citesc din bază la deschiderea dialogului. Catalogul nu transportă rânduri din baze sau valori de probă. Dialogul folosește `KBotComboBox` pentru selectoarele identificate și editorul tipizat pentru ceilalți parametri. [Dialogul de parametri](../../KBotAdmin/Dialogs/QueryParamsForm.Selectors.vb)

## Aplicarea unei modificări de către operator în KBOTADMIN

Operatorul poate proba o interogare de citire din **Interogări pe baze → SQL aplicații**. În KBOTADMIN, operatorul alege o singură bază, completează parametrii și pornește rularea din interfață. KBOTADMIN execută citirea și afișează rezultatele. Pentru SQL-ul dinamic, operatorul poate completa contextul în copia de probă. Valorile introduse se folosesc doar la acea rulare. [Editor și rulare](../../KBotAdmin/Views/ApplicationSqlView.vb)

Întreținerea catalogului de către Codex sau Claude se face pe fișierele locale. Agentul citește codul sursă și actualizează JSON-ul pe baza relațiilor documentate în proiect. Această procedură nu presupune conectarea agentului la MariaDB sau executarea interogărilor de către agent.

Pentru a salva o modificare din KBOTADMIN, operatorul deschide diferența și confirmă **Aplică local**. KBOTADMIN verifică versiunile sursei și catalogului, salvează ambele fișiere și actualizează ancorele din catalog. Definițiile suprapuse care cer interpretarea din nou a codului și schimbările contractului de bind se tratează împreună în sursă și în JSON. [Salvarea locală](../../KBotAdmin/Server/ApplicationSqlCatalogWriteback.vb)

`writeback_files` este lista căilor de sursă editate prin **Aplică local**. Păstrează cheile existente cât timp sursele apar în `files`. La publicarea unei surse din listă se bifează și catalogul. Publicarea compară amprentele fișierelor din lot cu catalogul. O sursă urmărită poate lipsi din lotul unui catalog nou dacă versiunea identică se află deja pe server. [Verificarea lotului](../../KBotAdmin/Server/ApplicationSqlCatalogPublication.vb) · [Publicarea existentă](../deployment/README.md)
