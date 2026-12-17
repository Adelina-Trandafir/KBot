# Plan pentru Codex sau Claude Code — uniformizarea marcatorilor SQL

Slice `SLICE-SQ01-09` · **Verifică fezabilitatea propunerii. Modificările încep după aprobarea explicită a Adelinei.**

Scopul este să reducem variațiile de denumire din familia marcatorilor `{{…}}` și, unde rolul este clar, să uniformizăm și numele din Python. Fiecare apariție trebuie să poată fi urmărită până la expresia care o produce, inclusiv atunci când același nume are mai multe sensuri. Cele 25 de grupe sunt punctul de plecare. Numărul final de etichete și excepțiile se stabilesc după verificarea fezabilității.

## Fișiere de pornire

1. Pornește de la rezumatul și exemplele din [catalogul de decizie](../SLICE-SQ01-08-catalog-decizie-marcatori-sql.md). Folosește [inventarul pe 25 de grupe](../SLICE-SQ01-07-marcatori-sql-aplicatii.md) ca index al aparițiilor pentru implementare.
2. Consultă [ghidul catalogului](../rules/SQL_APLICATII_CATALOG.md) și [regulile proiectului](../../AGENTS.md). Folosește [JSON-ul activ](../../PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json) punctual pentru a lămuri contractul pe care se bazează o propunere.
3. Verifică punctele existente care decid fezabilitatea. Urmărește `sql.parts[].expression` și `sql.parts[].placeholder`, pregătirea copiei de probă și înlocuirea locală. [Cititorul catalogului](../../KBotAdmin/Server/ApplicationSqlCatalog.vb) · [Rularea de probă](../../KBotAdmin/Views/ApplicationSqlView.vb) · [Scrierea în sursă](../../KBotAdmin/Server/ApplicationSqlSourcePatch.vb)

## Etapa 1 — Verificarea fezabilității

Folosește inventarul existent. Limitează citirea de cod din această etapă la fragmentele care decid dacă soluția propusă funcționează. Etapa este de analiză, fără editări.

1. Stabilește dacă eticheta comună poate păstra expresia originală, inclusiv când aceeași etichetă are mai multe apariții cu sensuri diferite în aceeași interogare. Verifică pe exemple reprezentative dacă mecanismul existent acceptă legarea pe apariție și poate păstra atât ordinea fragmentelor, cât și ordinea parametrilor SQL.
2. Stabilește ce tipuri de schimbări sunt fezabile prin redenumire locală în Python, ce cazuri pot refolosi un helper cunoscut și când este necesară o adaptare în parser sau în KBOTADMIN. Pentru cazurile speciale de mai jos, consultă implementarea numai dacă exemplul și contractul existent nu sunt suficiente pentru decizie.
3. Dă un verdict scurt pentru fiecare tip de schimbare propus. Indică ce se poate aplica direct, ce necesită adaptare și ce ar trebui păstrat în forma existentă. Arată motivul și un exemplu pentru fiecare diferență de comportament. Folosește inventarul existent pentru amploarea estimată.

**Oprește-te aici și așteaptă confirmarea explicită a Adelinei.** Confirmarea poate selecta grupe sau cazuri individuale. Când apare la implementare o schimbare care lărgește comportamentul aprobat, prezint-o separat înainte de a o implementa.

### Cazuri de confirmat înainte de uniformizare

| Caz | Ce trebuie să păstrezi |
|---|---|
| `{{coloana}}`, `{{column}}` și `{{COLUMN}}` | Eticheta `{{COLOANA}}` este potrivită pentru un nume de câmp. În FOREXE, apelul stabilește `IDREV` sau `IDDF`. În lista de subunități, `S.SursaCont` sau `NULL` formează o proiecție condițională și cere o regulă proprie. |
| `not_project(...)` | Eticheta comună păstrează helperul și coloana calificată exactă din fiecare apel. |
| `fara_receptii_sterse(...)` | Păstrează aliasul și limita temporală, inclusiv bindul introdus de varianta cu `%s`. |
| `{{TABLE:Nume}}` în VERCON | Păstrează sintaxa și numele folosite de rezolvarea existentă a tabelei și a contextului de raport. |
| Liste de parametri și liste `IN` | Păstrează cum se calculează lungimea listei, ordinea valorilor și comportamentul pentru lista goală. |

## Etapa 2 — Modificări după confirmare

1. Folosește inventarul pentru a găsi toate aparițiile aprobate și citește fișierele respective pentru a aplica modificarea la fiecare definiție și apel relevant. Exclude testele, preview-urile locale, `schema_sync`, backupurile, exporturile de schemă și utilitarele manuale din afara aplicațiilor. Pentru Python, redenumește simbolul împreună cu referințele lui din același domeniu și cu apelanții aprobați, inclusiv argumentele numite unde se aplică. Respectă prefixul `p_` pentru numele nou sau redenumit. Într-un f-string, sursa rămâne o expresie Python de forma `{p_coloana}`. Eticheta `{{COLOANA}}` se scrie în catalog.
2. Folosește în JSON câmpul `placeholder` pentru etichetă atunci când formatul existent o poate reprezenta. Păstrează `expression` și metadatele de formatare. Dacă o etichetă apare de mai multe ori în aceeași interogare, păstrează legarea pe apariție, în ordinea segmentelor. Dacă parserul nu poate distinge două rezolvări, folosește identificatori diferențiați sau adaptarea aprobată. Ține distincte baza aleasă la rulare și schemele explicite, cum ar fi `AVACONT_COMUN`.
3. Actualizează JSON-ul în aceeași lucrare cu sursa. Păstrează ID-urile existente, bindurile, selectoarele și filtrele, structura șabloanelor și datele variantelor de la apel. Recalculează coordonatele, fragmentele originale și amprentele pentru toate definițiile și apelurile afectate în fișierele atinse, inclusiv intrările neredactate care își schimbă poziția. Actualizează inventarul și catalogul de decizie pentru a reflecta rezultatul aprobat și excepțiile rămase.
4. Fă o comparație statică înainte și după. Urmărește toate aparițiile aprobate, referințele din Python, ordinea și numărul parametrilor SQL, maparea fragmentelor și compatibilitatea cu rularea de probă și scrierea înapoi. Păstrează SQL-ul executat echivalent pentru aceleași valori și aceleași ramuri. Auditul și comparația se fac pe fișiere. Testele, compilarea și rularea SQL pe MariaDB necesită o cerere separată.
5. Prezintă fișierele modificate, numărul de forme uniformizate și cazurile păstrate sau amânate, cu motiv. Confirmarea pentru implementare acoperă modificările locale. Înregistrarea lor pentru publicare se face separat, după confirmarea versiunii modificate, conform regulilor proiectului.

## Mesaj de pornire pentru agent

> Citește planul `docs/plans/SLICE-SQ01-09-uniformizare-marcatori-sql.md`. Pornește de la inventarul și propunerile existente și verifică doar dacă soluția este fezabilă. Spune-mi ce se poate aplica direct, ce cere adaptare și ce excepții ai găsit, apoi așteaptă confirmarea mea. După confirmare, aplică etapa 2 în toate locurile aprobate și actualizează catalogul în aceeași lucrare.
