# SLICE-ME21-01 — Sincronizarea de schema din KBotAdmin: masuratoare, comparatie limitata, executie din planul confirmat (03.12.2026)

## Ce s-a schimbat si de ce

Cererea operatorului: «de ce merge asa de prost sincronizarea pe SURSA din KBotAdmin». Din jurnalul unui plan real
(AV22_01, 5 instructiuni, 8 obiecte, 26 de baze): interogarea pe SURSA a durat ~1 s, dar planul de sincronizare ~2 min 40 s
(3-4 s pe baza, `001_GR23` 34 s), iar executia reala il refacea de la zero. Cauzele din cod (citite, nemasurate): fiecare
baza isi citea toata schema din `information_schema` (196 de tabele, 4 interogari), fiecare cheie straina noua facea un
`COUNT(*) ... LEFT JOIN` pe datele reale, iar `--run` recalcula comparatia in loc sa execute planul aratat. Trei schimbari,
una pe cerere (a, b, c), toate cerute de operator:

**a) Masuratoare** (nu schimba comportamentul). `build_diff` scrie in jurnal, pentru fiecare baza, o linie
`timp: citire schema X s, comparare Y s, din care verificarea datelor Z s pentru N chei (cea mai lenta: `tabel` (coloane), T s)`,
plus timpul citirii sursei si totalul comparatiei. Liniile vechi (`<baza>: N instructiuni.`) raman neschimbate.

**b) Comparatie limitata.** `schema_sync.py --tables A,B,C` (modul nou `schema_scope.py`) compara doar tabelele date si cele
legate de ele prin chei (cele spre care arata cheile lor + cele care arata spre ele, un pas, citite din SURSA). Sursa se
citeste o data, intreaga; tintele se citesc doar pe tabelele din domeniu (`read_schema(..., only_tables=...)`, `TABLE_NAME IN (...)`
pe toate cele 4 interogari). `rename_cleanup` vede si el doar domeniul, ca un marcaj `rename:` din afara lui sa nu fie sters
inainte ca redenumirea sa ajunga pe unitati. KBotAdmin, «Interogare pe SURSA» > «Sincronizeaza unitatile»: lista tabelelor vine
din obiectele interogarii (fara instructiunile de date; la o redenumire de tabel intra ambele nume). O interogare doar cu date
nu mai are ce sincroniza: mesaj, nimic nu porneste (inainte rula sincronizarea intregii scheme si apoi nu marca interogarea).

**c) Executie din planul confirmat.** `--view` tipareste `Amprenta planului: <16 hex>` (SHA-256 peste instructiunile in asteptare,
in ordinea executiei, fara id-uri). Optiunea noua `--run-plan <amprenta>` nu mai compara: ia randurile in asteptare, recalculeaza
amprenta si refuza cu codul **4** (nimic executat) daca difera sau nu mai e nimic; altfel trece prin aceeasi poarta ca `--run`
(distructiv refuzat fara `--allow-destructive`, copie, `DA`, executie) — poarta a fost mutata in `_execute_plan`, folosita de ambele.
KBotAdmin foloseste `--run-plan` si in «Sincronizare» (pagina), si in «Interogare pe SURSA». Daca serverul nu tipareste amprenta
(fisiere Python neurcate), KBotAdmin se opreste cu un mesaj, nu ghiceste.

## Fisiere atinse

Python: `PYTHON/routes/schema_sync/schema_scope.py` (nou), `schema_introspect.py`, `schema_diff.py`, `schema_generate.py`,
`schema_execute.py`, `schema_sync.py`. KBotAdmin: `Server/AdminClient.vb` (`SyncCommand` cu `k_tables` si `k_planToken`, validate),
`Views/SyncView.vb`, `Views/SourceQueryView.vb`, `README.md`. Anulare: `_undo/ME21-01/undo.ps1`.

## Verificare

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 avertismente, 0 erori. Python: `py_compile` curat pe cele sase fisiere. Fara teste
(regula proiectului). Fara ajutor (KBotAdmin e privat, nu are subiecte in HelpContent).

**Rulat de Adelina pe server, 03.12.2026, din pagina «Sincronizare» (toate bazele, fara `--tables`), jurnalul in mana:**
- a) merge: fiecare baza are linia `timp:`. Citirea schemei dureaza 3.6-4.1 s pe baza (sursa 4.6 s), comparatia si verificarea datelor
  0.0 s; planul pe 26 de baze: 102.9 s, apoi 109.8 s. Citirea schemei din `information_schema` e deci aproape tot costul.
- c) merge: planul a tiparit amprenta `8dcb5a92421597bf`, executia a spus «Execut planul confirmat (amprenta 8dcb5a92421597bf, 234
  instructiuni), fara o noua comparatie» si a terminat 234 reusite, 0 esuate. DDL-ul propriu-zis a durat ~2.5 s; ~46 s din cele ~50 s
  ale executiei au fost cele 26 de copii mysqldump (~1.1 GB), cerute de cele 52 de DROP de chei straine marcate DISTRUCTIV (refacute
  de acelasi plan prin ADD).
- b) NEexersat: pagina «Sincronizare» nu da lista de tabele. `--tables` se foloseste doar din «Interogare pe SURSA» > «Sincronizeaza unitatile».

## Ramas / nedovedit

- **Ipoteza «verificarea datelor explica cele 34 s de la `001_GR23`» e INFIRMATA de masuratoare**: verificarea datelor a durat 0.0 s pe
  toate bazele, iar `001_GR23` a avut 3.7 s si 4.9 s in cele doua planuri. Cele 34 s din 03.12.2026 (prima rulare) nu s-au repetat si nu
  se explica din aceste linii; cauza lor ramane necunoscuta (posibil incarcare concurenta pe server la acea ora, nedovedit).
- Costul real al planului complet e citirea schemei (~3.7 s x 26 de baze). Doar `--tables` (b) o taie, si numai pe «Interogare pe SURSA».
  Pagina «Sincronizare» ramane la ~100 s pe 26 de baze; care din cele 4 interogari `information_schema` costa, nu s-a masurat inca.
- Pe server trebuie puse de mana `routes/schema_sync/*.py` (inclusiv `schema_scope.py`, fisier nou) INAINTE de a folosi KBotAdmin nou:
  un KBotAdmin nou cu fisiere vechi se opreste cu mesaj la plan (argumentele noi sunt necunoscute serverului vechi).
- Limita comparatiei limitate: o cheie straina care exista doar intr-o tinta (sursa nu o are) si arata spre un tabel din domeniu nu
  e vazuta; o reparatie de charset sub ea ar esua la executie cu errno 1832/1833 (inregistrat), iar sincronizarea completa o prinde.
- Executia din plan nu reverifica datele: daca intre plan si executie apar randuri orfane, un `ADD` de cheie esueaza cu 1452 si
  executia se opreste la prima eroare (ca inainte).
- `schema_diff.py` avea deja 1016 linii (peste ~1000) si creste cu ~60; nu l-am impartit: `build_diff` este importat din `admin_cli.py`
  si mutarea lui ar fi schimbat un import neinrudit. De impartit intr-o felie proprie.
- `AvacontPush/SchemaSyncService.vb` (alt program) are propria linie de comanda si nu a fost atins.
