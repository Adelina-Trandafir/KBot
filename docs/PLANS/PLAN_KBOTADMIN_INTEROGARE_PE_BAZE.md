# PLAN - KBotAdmin: pagina «Interogari pe baze» (citire pe mai multe baze o data)

Slice: SLICE-ME23-01 (familie automata KBOTADMIN). Plan scris dupa schita ei din 10.12.2026. Fara progres aici: progresul merge in fisierul de status al familiei slice-ului.

## Ce vrea Adelina

O pagina noua in KBotAdmin, in care scrie una sau mai multe interogari si le ruleaza pe mai multe baze de date deodata (cele bifate in arborele principal, sau cea aleasa, sau toate). Vede rezultatul fiecarei interogari. Cand sunt mai multe baze, randurile apar grupate pe baza.

## Schita (ca in desen)

```
+--------------+---------------------------------------+------------------------+
| A. ARBORE    | B. CONTROL SQL (KBotSqlBox,           | C. ARBORE TABELE SURSA |
|  PRINCIPAL   |    cel din «Interogari unice»)        |  Tabel                 |
|  (cel din    |                                       |   +- coloana           |
|  stanga al   |   SELECT ...                          |   +- coloana           |
|  ferestrei)  |   FROM ...                            |  Tabel                 |
|              |                                       |   +- ...             |
|  [x] TOATE   |   [Ruleaza]                              |  multi-select, coloanele|
|   [x] baza1  |                                       |  se TRAG peste B  <----|
|   [x] baza2  +-------------+-------------------------+------------------------+
|   [ ] baza3  | D. ARBORE   | E. NAVLIST cu interogarile (apare doar daca > 1)  |
|   ...        |  REZULTAT   +---------------------------------------------------+
|              |             | F. DGV: rezultatul interogarii alese in E         |
|              |  TOATE (n)  |    - grupat pe baza cand sunt mai multe baze      |
|              |   baza1 (r) |    - HScroll, latimea coloanelor automata         |
|              |   baza2 (r) |                                                   |
+--------------+-------------+---------------------------------------------------+
| linie de stare: «Rulat pe 12 baze, 2 interogari, 3 baze cu eroare»              |
+---------------------------------------------------------------------------------+
```

Toate panourile A..F sunt redimensionabile cu mouse-ul (arbori si grila stau in panouri redimensionabile, regula proiectului). Casetele nu sunt in panouri redimensionabile.

## Ce exista deja si se refoloseste

| Piesa | Unde | Rol aici |
|-------|------|----------|
| Arborele principal | `MainForm.treeDb` (AdvancedTreeControl, are `CheckBoxes`, `MultiSelect`, drag) | A: pe pagina asta primeste bife |
| Contextul | `AdminContext.SelectedDb` / `Databases` | baza aleasa, lista bazelor |
| Controlul SQL | `KBotSqlBox` (`OnceQueryView.txtSql`) | B |
| Arborele tabelelor SURSEI | `SchemaScanner` (KBotAdmin/Corpus/SchemaCorpus.vb) citeste `MariaDB_Schema\AVACONT_SURSA.sql`: tabele + coloane, fara server | C |
| Rularea unei interogari | verbul `query-run` (admin_query.py) + `DbTableResult` | rezultat per baza |
| Grila | `AdminDataView` (KBotDataView) are grupare pe benzi | F |
| Bara de interogari | `KBotNavList` orizontala | E |

## Ce spune serverul acum (limite reale ale lui `query-run`)

- O singura instructiune, pe o singura baza de unitate; niciodata COMUN sau SURSA.
- Doar SELECT / WITH / SHOW / DESCRIBE / EXPLAIN, conexiune READ ONLY, 60 secunde, cel mult 5000 de randuri.
- Deci pagina e **doar pentru citire**. Interogarile care scriu raman in «Interogari unice».

## Cum ruleaza

1. Textul din B se imparte in instructiuni dupa `;` (clientul tine cont de ghilimele si comentarii). N instructiuni = N intrari in E.
2. Bazele tinta: bifatele din A; daca nu e nimic bifat, baza aleasa in arbore; cu «TOATE BAZELE» ales, toate.
3. Tot lotul (fiecare instructiune pe fiecare baza) pleaca la server intr-un SINGUR apel SSH, verbul nou `query-run-many` (o conexiune, instructiune cu instructiune). Apelul nu poate fi oprit pe jumatate, deci nu exista «Opreste». Limite: 5000 de randuri pe rezultat, 100.000 pe lot, 50 de instructiuni, 30.000 de octeti de text.
4. O baza cu eroare (de ex. lipseste un tabel) nu opreste restul: apare in F si in D ca rand de eroare cu textul ei.
5. Rezultatele raman in memorie pana la urmatoarea rulare.

Verbul `query-run-many` e in `PYTHON/routes/admin_cli/admin_query.py` (fisier schimbat; Adelina il pune pe server de mana).

## Ce arata fiecare panou

- **A**: bifele apar doar cat timp pagina e deschisa; pe alte pagini arborele ramane ca azi (fara bife). Bifa pe radacina «TOATE BAZELE» le bifeaza pe toate. Bifele se pun doar pe baze, nu pe conturi.
- **C**: tabelele SURSEI cu coloanele, in aceleasi grupari ca arborele din «Tabele» (regulile sunt in `Core/TableGrouping.vb`, folosite de ambii). Selectie multipla; tragerea peste B insereaza numele. Daca dump-ul lipseste, panoul spune asta si ma opresc sa intreb, nu ghicesc. Structura unitatilor poate fi in urma SURSEI (sincronizarea o aduce).
- **D**: radacina «TOATE» (numar total de randuri) si cate o baza cu numarul ei de randuri (sau semn de eroare). Click pe radacina = F arata toate bazele, grupate pe baza; click pe o baza = F arata doar baza aceea.
- **E**: apare doar cu mai mult de o instructiune; fiecare intrare are numarul de randuri. Alegerea schimba ce arata F.
- **F**: coloanele interogarii alese. Gruparea pe baza (banda de grup cu numele bazei) exista DOAR cand in D e ales «TOATE»; cu o baza aleasa in D, grila arata randurile ei fara nicio grupare. Coloane cu latime automata dupa tip, HScroll. Cate randuri au fost taiate la 5000 se spune in linia de stare, pe baza.

## Fisiere (de creat, toate declarate in Designer; fisiere sub ~700 de linii)

- `KBotAdmin/Views/MultiQueryView.vb` + `.Designer.vb` + parti `.Run.vb`, `.Results.vb`, `.SourceTree.vb` (fiecare cu `<Compile Update>` in vbproj)
- `KBotAdmin/Server/MultiQueryRunner.vb` (impartirea in instructiuni, apelul unic `query-run-many`, rezultatul)
- `AdminContext.vb`: `CheckedDatabases`; `MainForm.vb`: bife pornite/oprite la schimbarea paginii, cheia `"interogari-baze"` in `_views`, buton nou in grupul «Rasfoire» langa «Tabele» (ribbon, `MainForm.Designer.vb`)
- Formatarea celulelor si latimea coloanelor stau acum in `DbBrowserView.vb` (2000 de linii): se scoate in ajutor comun, nu se copiaza
- `KBotAdmin/README.md`: pagina noua

## De decis la implementare (propun implicit)

- Ce insereaza tragerea: coloane dintr-un singur tabel -> `col1, col2`; din mai multe tabele sau un tabel intreg -> `Tabel.col` / `Tabel`.
- Numele din ribbon: «Interogari pe baze».
- Fara teste scrise si fara rulari de test, doar compilare.
