# K-BOT — STATUS, slices 0090–0099

Everything recorded about each slice: its registry row, its «Current focus» notes and its «Open threads» notes. The index in `../KBOT_STATUS.md` says what each slice is.

---

## Slice 0090

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0090 | **`KBOT_STATUS.md` împărțit: index + fișiere de câte zece felii (cererea operatorului, 28.09.2026)** | GATA (doar documente, fără cod) | [0090](../SLICE-0090-status-split.md) | Dimensiunile inițiale/finale, repartizarea pe registre, retragerea project_state.md și comparația celor 1.570 de linii cu cele două excepții: în jurnal. |

### Open threads

- **0090 — două fișiere încă mari:** `KBOT_STATUS_0020-0029.md` (~184 KB) și `KBOT_STATUS_0040-0049.md` (~174 KB). Operatorul a refuzat deocamdată împărțirea lor pe felii.

---

## Slice 0091

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0091 | **Detaliul recepției citit tăiat din FOREXE + viteză/așteptări în Setări → FOREXE (cererea operatorului, 29.09.2026)** | GATA pe cod (build curat; nimic rulat, nimic testat) | [0091](../SLICE-0091-detaliu-taiat-viteza-asteptari.md) | Cele trei semne de detaliu incomplet, recitirea țintită, ritmul și pauza F14 sunt descrise în jurnal; ipotezele rămân istorice. |

### Open threads

- **0091 — nimic rulat.** Testul de viteză depinde de pagina fast.com (`#speed-value.succeeded`, `#speed-units`); dacă își schimbă pagina, butonul spune că măsurarea a eșuat.
- **0091 — presupunere:** semnul 3 («mai puțini indicatori decât angajamentul») se sprijină pe un singur angajament (017_SCNB / AAB2DH3X6SK), unde fiecare recepție completă lista toți cei 7 indicatori. Dacă FOREXE listează altundeva doar o parte, recepțiile acelea vor fi semnalate mereu și RHR-ul lor nu se va mai actualiza — atunci semnul 3 trebuie scos.
- **0091 — F14 e încă în pauză** (`F14_PAUSED` în `prelucrare_asociere.py`, `F14Paused` în `AsociereForm.vb`). Scutirea țintită pe recepțiile tăiate o face inutilă; operatorul decide când se repune.
- **0091 — RHR-ul deja stricat** (017_SCNB: recepțiile 84, 86, 90) se repară la prima recitire în care detaliul lor vine întreg: pasul 4b adaugă liniile lipsă și corectează valorile.

---

## Slice 0092

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0092-03 | **Indicatorul adăugat după definitivare nu mai pornește de la 0 la o descărcare nouă (07.12.2026)** | GATA pe cod (doar sintaxa verificată; **serverul trebuie redeployat**; corecția datelor rulată pe 018_GRRS și verificată) | `SLICE-0092-03-indicator-adaugat-pornea-de-la-zero.md` | 018_GRRS AAB2MN2DC25: AA2/AA4 cu anterior 0 și mărire = total, intrate și în revizia 31. `prelucrare_pasi.py` ține cont și de `Rez_Influenta`. Corecția datelor și căutarea altor cazuri: `sql/0092_03_*`. |
| 0092-02 | **«Angajament nou.» primul la același `Rez_Ord`: fără rezervarea de 0 care ținea «+» și bloca reviziile (07.12.2026)** | GATA pe cod (doar sintaxa verificată; nimic rulat pe MariaDB; **serverul trebuie redeployat**) | `SLICE-0092-02-angajament-nou-primul-la-acelasi-rez-ord.md` | 045_CTER AAB2MB9FMAH: indicator cu `NrCrt` gol → «Initializare angajament» citit înaintea lui «Angajament nou.» → `Rez_Influenta` de 0. Schimbată ordinea în `prelucrare_pasi.py` și `rezervari_reanaliza.py`. Rândurile deja greșite se corectează cu SQL (în worklog). |
| 0092-01 | **Rezervări greșite: butonul «Repară», rândul roșu în arborele principal și ștergerea ultimei luni din istoric (cererea operatorului, 12.10.2026)** | GATA pe cod (build curat KBot.App; nimic rulat pe MariaDB sau pe ecran; **serverul trebuie redeployat**) | `SLICE-0092-01-rezervari-gresite-sterge-luna.md` | August 2026 al unui utilizator pornește de la valorile lui iunie (14 rânduri; verificat pe `Rezervari.txt`). `tree.py` coloana `RezervariGresite` → rând roșu + hover; iconița dreapta-jos din «Rezervări» = «Repară» (reanalizarea existentă); Setări › FOREXE › «Istoric (avansat)» șterge ultima lună din istoric (fără DDF/ORD; cascadă + recepțiile lunii, fără orfane). Ajutor 0000-68; capturile `rezervari*.png` de refăcut. |
| 0092 | **Rezervarea inițială = un singur eveniment, pe ultima zi inițială (cererea operatorului, 29.09.2026)** | GATA pe cod (build curat; nimic rulat) | `SLICE-0092-rezervare-initiala-o-singura-zi.md` | AAB5H2CHDGD: AA2 adăugat «În definitivare» pe 27.08, AAB definitivat pe 28.08 → două rânduri `EInitiala` pe zile diferite → două frunze «Inițială». Varianta A (doar cititorii, fără rescriere în bază): `RezervariView.BuildTree` pune toate rândurile inițiale pe ultima zi inițială; `_SQL_GEN_REZERVARI` folosește aceeași zi (`ZiRez`) pentru regula «cea mai veche zi, cel mai mic tip» și ca dată a reviziei. |

### Open threads

- **0092 — AAB5H2CHDGD are DDF doar pe AAB:** AA2 e legat de revizia 262 (`AreDDF = 1`). Dacă 262 conține și AAB, cauza e pasul 3e cazul 2 (exclude revizia «deja folosită», deși o revizie acoperă mai multe rânduri). Aștept rezultatul interogării pe `FX_DDF_REV` / `FX_DDF_REV_SA`.
- **0092 — revizii 0 în plus?** Două «lock NUMARREV=0» în jurnal (12:35, 12:40).

---

## Slice 0093

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0093 | **Parteneri: filtrare, ANAF, banca din IBAN, cod fiscal unic (cererea operatorului, 29.09.2026)** | GATA pe cod (build curat; nimic rulat, nimic testat) | `SLICE-0093-parteneri-anaf-cf-unic.md` | `GET /parteneri` întoarce doar Tip = '1', CodFiscal completat și ≠ `AVACONT_COMUN.Unitati.CF` (DC-ul sesiunii), `Ascuns = 0`, un singur partener pe cod fiscal (primul după IdPartener; codurile comparate doar pe cifre). Banca goală → din IBAN (car. 5-8) prin `AVACONT_COMUN.BIC`, pe server (GET + POST) și în fereastră la tastarea IBAN-ului. Rută nouă `GET /parteneri/anaf/<cf>` (refolosește `routes/inregistrare/anaf.py`, v9). Fereastra: Tip și «Arată partenerii ascunși» scoase, «Alte detalii» → «Adresa», «Cod fiscal *» obligatoriu; la ieșirea din câmp / Enter se caută la ANAF și se completează denumirea + adresa. Salvarea refuză codul unității și un cod fiscal deja folosit (verificare în Python, NU constrângere MariaDB — datele din Access au dubluri; un partener vechi cu cod dublat rămâne editabil cât timp nu-și schimbă codul). Tip scris mereu '1'. |

| 0093-01 | **Parteneri: butonul «Preia date din Access» in ribbon (grupul formularului) - partenerii noi din fisierele Access ale tuturor unitatilor bazei curente intra in `Parteneri`, lista se reincarca singura (cererea operatorului, 03.11.2026)** | INCHIS 03.11.2026 (build curat; ruta pusa pe server si butonul incercat de operator: «a mers»; fara ajutor - regula «nimic Access in ajutor») | `SLICE-0093-01-parteneri-preia-date-din-access.md` | Citire in KBot.Access (`AccessPartnersReader`, `IAccessBridge.ReadPartners`), scriere prin `POST /parteneri/preia-access` (`parteneri_access.py`): doar cheia `(IdUnitate, CodPartener)` care lipseste, nimic nu se actualizeaza, `Provenienta='avacont'`. Butonul apare cat «Parteneri» e pe ecran si `AccessFeature.Enabled`. |
| 0093-02 | **Parteneri: «Selecteaza Parteneri Sincronizare Anaf» / «Sincronizeaza ANAF» in ribbon (grupul formularului) - lista arata toti partenerii (si ascunsii) cu casute de bifat, trei alegeri rapide in meniul capului listei, apoi denumirea si adresa celor bifati se citesc de la ANAF, unul cate unul (cererea operatorului, 03.11.2026)** | GATA pe cod (build curat KBot.App; `py_compile` OK; nimic rulat, nevazut pe ecran; **server nedeployat, tabela `Parteneri_Anaf` neinfiintata**) | `SLICE-0093-02-parteneri-sincronizare-anaf.md` | Server: `parteneri_anaf_sync.py` (`POST .../parteneri/<id>/anaf-sync`, un apel = o cerere ANAF, 1,1 s intre cereri), `parteneri_edit.py` (`anaf_sincronizat` in lista), `sql/0093_02_Parteneri_Anaf.sql` (tabela noua, `Parteneri_Anaf`: marcajul «sincronizat»). Client: `ParteneriForm.Anaf.vb`, `ParteneriForm.vb`, `AvacontMain` (doua butoane, schimbate intre ele), `KbotForm.Nomenclatoare.vb`, `INomenclatoareApi`/`ApiClient.Nomenclatoare`, `Nomenclatoare.vb`. Doar coduri fiscale numerice de 6-12 cifre. Ajutor: `0000-147`. |
| 0093-03 | **Parteneri: cautare si dupa codul fiscal in copac; salvarea (si sincronizarea ANAF) scrie denumirea/adresa si la celelalte randuri cu acelasi cod fiscal, ca sa nu revina datele vechi (cererea operatorului, 03.11.2026)** | GATA pe cod (build curat; `py_compile` OK; nimic rulat; **server nedeployat**; ajutor 0000-148) | `SLICE-0093-03-parteneri-cautare-cf-si-actualizare-furnizor.md` | `TreeItem.SearchExtra` (KBot.Controls), `propagate_to_same_cf` in `parteneri_edit.py`. Cauza datelor vechi dedusa din cod (editorul DDF grupeaza dupa CodFiscal peste toate randurile), nevazuta pe ecran. |
| 0093-04 | **Arbore (`AdvancedTreeControl`): clic pe lupa din antet deschide banda si pune focusul in caseta de cautare (`FocusSearchBox`), ca operatorul sa taste direct (cererea operatorului, 06.11.2026)** | GATA pe cod (build curat; nimic rulat, nevazut pe ecran) | `SLICE-0093-04-arbore-lupa-pune-focus-in-casuta.md` | `OnMouseDown` + `FocusSearchBox` in KBot.Controls (FileVersion 1.85.0.1). Banda permanenta (fara lupa) neschimbata. Ajutor neschimbat. |
| 0093-06 | **«Parteneri» ca fereastra popup (modala), de marimea ferestrei «Operatii contabile», cu butoanele pastrate in ribbon (cererea operatorului, 28.11.2026)** | GATA pe cod (build 0 erori; nimic rulat, nevazut pe ecran) | `SLICE-0093-06-parteneri-fereastra-popup.md` | `ParteneriForm` : `KBotModalForm`; grupul formularului in ribbon si sub fereastra modala; nu mai intra in istoricul machetelor; `menu:parteneri` (tur / captura) deschide amanat. Ajutor: `0000-192`. |
| 0093-08 | **Arbore (`AdvancedTreeControl`): text simplu in stanga subsolului (`FooterLeftText`, ca la grila) si numarul de facturi din arborele «Facturi primite» E-Factura (cererea operatorului, 06.12.2026)** | GATA pe cod (build `KBot.App` 0 erori, 0 avertismente); nerulat, nevazut pe ecran; ajutor `0000-209` | `SLICE-0093-08-arbore-text-stanga-subsol-numar-facturi.md` | Proprietate noua, implicit goala (zero linii in designer): se deseneaza intre iconita din stanga si textul/iconita din dreapta, nu se deseneaza cat `FooterCaption` e la stanga sau simplu. `FacturiCumparareView.ShowInvoiceCount` din `BuildTree` («169 de facturi»). KBot.Controls 1.86.1.2, KBot.App 1.1.6.5. Meniul antetului: a patra alegere «Afisare facturi fara receptii» (`Receptii` goala). Cautarea din antet intra in numar (`SearchFilterChanged`, `SearchFilterActive`, `IsShownBySearch`). |

### Open threads

- **0093-03 — cauza "datelor vechi" nedovedita pe ecran:** daca operatorul vede date vechi in alta fereastra deja deschisa (care isi citeste lista la deschidere), propagarea nu o ajuta; randurile deja diferite se uniformizeaza la urmatoarea salvare/sincronizare.
- **0093-02 — nimic rulat; server nedeployat:** ruta si tabela `Parteneri_Anaf` (script `sql/0093_02_Parteneri_Anaf.sql`, de rulat pe fiecare baza prin aplicatia admin) cer deploy/rulare de mana; pana atunci lista merge (toti «nesincronizati»), iar «Sincronizeaza ANAF» primeste 404/500 cu mesaj. Nu exista iesire din modul fara sincronizare (cererea: fara bife nu face nimic). Limita ANAF (1 cerere/s) nu e verificata.
- **0093-01 — se aduc toti partenerii noi** (si fara cod fiscal / alt Tip); mesajul final spune cati nu apar in lista. Partenerii existenti nu se actualizeaza din Access. Testul operatorului a fost fara detalii («a mers»).
- **0093 — nimic rulat.** Nici ruta ANAF, nici fereastra nu au fost încercate pe server/ecran.
- **0093 — partenerii ascunși / cu alt Tip / fără CF nu mai apar deloc** în fereastră; un partener marcat «Ascuns» la salvare dispare din listă. Cererea operatorului, dar nu mai există cale din K-BOT de a-l reafișa.
- **0093 — cod dublat ascuns:** verificarea de unicitate pe server include și partenerii ascunși sau cu alt Tip (mesajul spune «partener ascuns»); fereastra nu-i vede, deci operatorul află doar la salvare.

---

## Slice 0094

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0094 | **KBotComboBox pe Control și editor combo în KBotDataView** (cererea operatorului, 29.09.2026) | GATA pe cod (build Controls/App/Migrator/Theming/Updater **0 / 0**) / **nevăzut pe ecran, fără teste** | [0094](../SLICE-0094-combo-own-control-grid-editor.md) | Colecția/afișarea elementelor, lista unică, tastatura, alinierea, migrarea celor 14 designere și versiunile: în jurnal. |
| 0094-02 | Editor DDF — partener principal și listă asociată | GATA pe cod (build curat, nerulat, nevăzut; SQL-ul și serverul nedeployate) | [0094-02](../SLICE-0094-02-ddfedit-pagina-parteneri.md#slice-0094-02) | Tabela/rutele/controlul: 0084-02; ajutor 0000-28. Contracte și ordine în jurnal. |
| 0094-03 | Editor DDF — fila Parteneri urmează bifa | GATA pe cod (build curat, nevăzut) | [0094-03](../SLICE-0094-02-ddfedit-pagina-parteneri.md#slice-0094-03) | Partenerii non-principali ascunși rămân salvați; decizia este deschisă. |

### Current focus

- **Slice 0094 — combo-ul propriu (29.09.2026). Next:** operatorul îl vede în aplicație (grila DDF Secțiunea A, Parteneri, combo-urile din Setări / login / MainForm).

### Open threads

- **0094:** [limitele și diferențele de comportament](../SLICE-0094-combo-own-control-grid-editor.md#left-unverified-or-deferred) păstrează alinierea nemăsurată pentru combo, AssemblyVersion 1.0.0.0, ajutoarele EDIT-ului nativ din `KBot.Theming/Interop/NativeMethods.vb` rămase nefolosite, rotița și Items.Clear(); fără probă nouă pe ecran.
- **0094-02:** [ordine de instalare și probe UI](../SLICE-0094-02-ddfedit-pagina-parteneri.md#slice-0094-02); nimic văzut/deployat la checkpoint.

---

## Slice 0095

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0095 | **Istoric: nod rădăcină «Tot istoricul»** (cererea operatorului, 29.09.2026) | GATA pe cod (build KBot.App **0 erori**) / **nevăzut pe ecran, fără teste** | [0095](../SLICE-0022-01-istoric-endpoint.md#slice-0095) | Ierarhia, filtrele/intervalul FOREXE, numărătoarea cu rânduri fără dată și FileVersion: în jurnalul 0095. |
| 0095-02 | Extrase — subsolul, fereastra și lățimea meniului | GATA pe cod (build KBot.App **0 avertismente, 0 erori**) / **nevăzut pe ecran, fără teste** | [0095-02](../SLICE-0096-extrase-display-menu.md#slice-0095-02) | Subpas separat de Istoric 0095; ipoteze, limite și FileVersion în jurnal. |

### Open threads

- **0095-02:** [butonul strâns, alinierea și tooltipul](../SLICE-0096-extrase-display-menu.md#slice-0095-02); nevăzute.

---

## Slice 0096

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0096 | Extrase — antet/operații sau operații/detalii | GATA pe cod (build KBot.App **0 avertismente, 0 erori**) / **nevăzut pe ecran, fără teste** | [0096](../SLICE-0096-extrase-display-menu.md#slice-0096) | Ipotezele privind data, gruparea și păstrarea alegerii sunt în etapă. |

### Open threads

- **0096:** [ipotezele de afișare și alegere a modului](../SLICE-0096-extrase-display-menu.md#slice-0096); de confirmat cu operatorul.

---

## Slice 0097

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0097 | Corecturi inițiale: meniuri, unități și autentificare | GATA pe cod (build KBot.App **0 avertismente, 0 erori**) / **nevăzut pe ecran, fără teste; server nedeployat** | [0097](../SLICE-0097-corective.md#slice-0097) | Regulile inițiale pentru avansate sunt amendate în 0097-04/05; probele și limitele rămân pe etapă. |
| 0097-02 | A doua trecere: tur, browser și recepție pe aceeași dată | GATA pe cod (build KBot.App **0 avertismente, 0 erori**; `node --check` pe script) / **nerulat, nevăzut pe ecran, fără teste** | [0097-02](../SLICE-0097-corective.md#slice-0097-02) | Contracte, ajutor, probe și limite în etapa legată. |
| 0097-03 | Anul și Sursă/Sector în bara de titlu | GATA pe cod (build **0 avertismente, 0 erori**) / **nevăzut pe ecran**, nimic rulat | [0097-03](../SLICE-0097-corective.md#slice-0097-03) | Regula de ascundere la sortare este amendată în 0097-06; ajutor 0000-33, captura restantă în jurnal. |
| 0097-04 | Parola memorată: aplicare independentă de avansate | GATA pe cod (build curat, netestat, nevăzut) | [0097-04](../SLICE-0097-corective.md#slice-0097-04) | Contracte, ajutor, probe și limite în etapa legată. |
| 0097-05 | Avansatele permit schimbarea setărilor salvate | GATA pe cod (build curat, netestat, nevăzut) | [0097-05](../SLICE-0097-corective.md#slice-0097-05) | Contracte, ajutor, probe și limite în etapa legată. |
| 0097-06 | Sursa «Toate» și evenimentul global de perioadă | GATA pe cod (build curat, netestat, nevăzut) | [0097-06](../SLICE-0097-corective.md#slice-0097-06) | Contracte, ajutor, probe și limite în etapa legată. |
| 0097-07 | Angajament nou salvat în «Browser FOREXE»: flux propriu, fără lista de angajamente | GATA pe cod (build curat, nimic rulat) / **flux nou nerulat pe FOREXE, nevăzut** | [0097-07](../SLICE-0097-corective.md#slice-0097-07) | Ajutor în `browser.md`; limitele în etapa legată. |
| 0097-08 | Citirea istoricului de la sfârșit: dacă nu întâlnește rândul cunoscut, se reia o singură dată după ce apare paginatorul (cazul AAB2MPRG2ND: recepție scrisă fără instantaneu) | GATA pe cod (KBot.Forexe + KBot.App build curat); NERULAT pe FOREXE, netestat | [0097-08](../SLICE-0097-corective.md#slice-0097-08) | KBot.Forexe 1.0.21.0; limitele în etapa legată. |
| 0097-09 | Istoric comun în ribbon/CAPBAR (două setări, implicit ribbon), meniu îngust și Ctrl+Tab cu miniaturi în ordinea ultimei utilizări; Ctrl+Shift+Tab invers, eliberarea Ctrl confirmă, Esc anulează; Help și Noutăți 1.1.5.3 | Implementat; compilare, teste și probe nerulate | [0097-09](../SLICE-0097-09-capbar-istoric-navigare.md) | Așteaptă proba și confirmarea explicită a Adelinei înaintea înregistrării pentru închidere. |
| 0097-10 | «Descarcă angajamente NOI»: lista citită de la început (cel mai nou primul) până la primul angajament cunoscut; la eroarea FOREXE (ErrorPage) se păstrează ce s-a citit (cererea operatorului, 20.11.2026; ajutor lista.md + tur) | GATA pe cod (build curat); nerulat pe FOREXE, netestat; a.last/a.prev nevăzute pe această pagină | [0097-10](../SLICE-0097-10-lista-angajamente-de-la-sfarsit.md) | KBot.Forexe 1.0.25.0 (cu corectivul «a.last»), KBot.Api 1.0.32.0. |
| 0097-11 | Opțiune avansată: «Nu acoperi browserul în timpul lucrului robotului» (Setări › FOREXE), fără masca peste pagina FOREXE (cererea operatorului, 20.11.2026; ajutor avansat/index.md) | GATA pe cod (build curat); nevăzut pe ecran, netestat | [0097-11](../SLICE-0097-11-browser-fara-masca.md) | KBot.Forexe 1.0.25.0, KBot.Common 1.5.16.0. |
| 0097-12 | Plafonul așteptării Wicket al robotului: 5 s → 10 s (cererea operatorului, 20.11.2026; fără ajutor) | GATA pe cod (build curat); nerulat pe FOREXE | [0097-12](../SLICE-0097-12-asteptare-wicket-10s.md) | KBot.Forexe 1.0.27.0 (cu jurnalele [Wicket]). |
| 0097-13 | Intrarea in K-BOT cu tokenul ANAF («Intră cu token»), tokenul pastrat activ (FOREXE si reautentificare), inrolare per utilizator in Setari › Autentificare; o ruta noua pe server, restul refolosit din portal (cererea operatorului, 01.12.2026; ajutor autentificare.md + setari.md) | GATA pe cod (build KBot.sln 0/0); nimic rulat, nevazut; **server nedeployat** | [0097-13](../SLICE-0097-13-intrare-cu-token.md) | Plan: `docs/PLANS/PLAN_LOGIN_TOKEN.md`. De verificat pe server golirea antetelor X-SSL-* pe hostul principal. Ajutor: 0000-200. |
| 0097-14 | «Sumar Angajamente»: buton nou in ribbon (Angajamente › Navigare, langa «Lista angajamentelor») care deschide ca pagina a ferestrei principale angajamentele active din FOREXE — robotul descarca dupa fiecare conectare Excel-ul «Afisare informatii complete angajamente active» › «Export XLS», aplicatia il citeste direct si trimite liniile serverului, care pastreaza **versiuni** (versiune noua DOAR cand lista s-a schimbat; verificarea fara schimbari nu ridica versiunea); pagina are in stanga un arbore cu versiunile, in dreapta liniile versiunii alese; pe versiunea curenta lista e pusa langa K-BOT: semn «Buget» (credit bugetar FOREXE ≠ ultima varianta de buget + rectificari, `budget_on_day`), semn «Oper.» (rezervari / receptii / plati diferite) si butonul «Sincronizeaza» pe rand (descarcarea completa a angajamentului, prin coada robotului); tabele noi `FX_SumarAng_Versiuni` / `FX_SumarAng_Linii` (`sql/0097_14_sumar_angajamente_versiuni.sql`), rute `POST /api/forexe/sumar-angajamente` (K-BOT azi) si `.../versiuni` (cererea operatorului, 04.12.2026) | GATA pe cod (build KBot.App 0 avertismente, 0 erori); **nerulat pe FOREXE, nevazut pe ecran, fara teste; tabelele nu sunt create, server nedeployat; inregistrarea in registrul de deployment e depasita (se reface dupa proba)** | [0097-14](../SLICE-0097-14-sumar-angajamente.md) | Plan: `docs/PLANS/PLAN_SUMAR_ANGAJAMENTE.md`. De confirmat maparea cifrelor (rezervari = «Credit bugetar rezervat definitiv — An curent»; receptii si plati = totalurile). Ajutor: 0000-208. |
| 0097-15 | Sumar Angajamente refacut (worklog `SLICE-0097-15-sumar-angajamente-regrupat.md`): `status` unic (rosu buget / portocaliu operatii, ambele in tooltip, semn si pe grup), grupare pe `cod` strans la deschidere, `KBotButtonKind.Sync` + `KBotDataColumn.GroupHeaderButton` + `GroupFormatting.Image/Button*` (control nou `KBotDataView.GroupHeaderCells.vb`), coloana `sursa` (SS = sector + sursa) legata de selectorul din bara prin `SumarAngajamenteView.SetSursa`, cifre K-BOT diferite rosu ingrosat, `Sincronizeaza` in subsolul arborelui (scos «Descarca din nou»), descarcare o data pe zi (`AFostVerificatAstaziAsync`), rezervari FOREXE 0 ascunse + «Arata Angajamentele Inactive» in antetul arborelui | GATA pe cod: build curat, 0 avertismente; nimic rulat, nevazut; SS din Excel (coloanele Sector / Sursa) neverificat pe date reale; ajutor `contabil/vederi/sumar-angajamente.md` (etichete 0097-15) |
| 0097-16 | Sesiunea tine 30 de minute de la ultima cerere (fara plafon de la autentificare); fereastra «Setări» se reautentifica singura; la fel pagina FOREXE (marcaj, verificarea rezervarilor), nota de corectie si documentul semnat; cat lucreaza robotul un semnal la 10 minute tine sesiunea (cererea operatorului, 07.12.2026) | GATA pe cod; 35 de teste server trecute, build curat; server nepublicat, nerulat, nevazut | [0097-16](../SLICE-0097-16-sesiune-30-minute-setari.md) | Se aplica si VERCON / portalului parintilor ADECHIT; ajutor 0000-219 |
| 0097-17 | Cu parola salvata («Ține minte parola»), fereastra de conectare nu mai apare in timpul lucrului: fereastra principala, lista directorului si fereastra restransa se reconecteaza singure (cererea operatorului, 08.12.2026) | GATA pe cod (build 0/0); nerulat, nevazut, fara teste | [0097-17](../SLICE-0097-17-parola-salvata-fara-fereastra.md) | La pornire fereastra apare ca inainte. Se aplica si editiei de semnare (KBot.Tray 1.0.1.0). Ajutor 0000-227. |
| 0097-18 | Un singur mesaj pentru unitate / an / subunitate din bara de titlu, primit de toate ferestrele abonate (E-Factura, Extrase, Clasificatii, restul): `SessionContext.ContextChanged` cu `Kinds`, `HoldEvents` (un mesaj pe operatie), `IContextAware` + dispecer in `AvacontMain`, intrebare inainte de schimbare pentru date nesalvate (cererea operatorului, 18.12.2026) | **INCHIS 18.12.2026**: build 0/0; **rulat si verificat de operator**; fara teste scrise; anulare `_undo/0097-18/undo.ps1` | [0097-18](../SLICE-0097-18-context-unic-bara-titlu.md) | Plan: [PLAN_CONTEXT_CAPBAR](../../PLANS/PLAN_CONTEXT_CAPBAR.md). Amanat: `SubunitPicked` (Plan de conturi, «Contari») ramane a doua cale. Ajutor: `autentificare.md` cu eticheta 0097-18, sub-slice 0000-NN de numerotat. |
| 0097-19 | Robotul isi fixeaza tinta (unitate, an, subunitate, sursa, program) la punerea in coada: `SessionContext.WorkSnapshot`, `WorkScope`, `RobotQueue` o ia la punerea in coada si o pune la rulare, `ForexeController` o citeste; sarcina pe o unitate schimbata nu ruleaza; schimbarea unitatii refuzata si cat coada are ceva in asteptare (cererea operatorului, 18.12.2026) | **INCHIS 18.12.2026**: build 0/0; **rulat si verificat de operator**; fara teste scrise; anulare `_undo/0097-19/undo.ps1` (inaintea celei din 0097-18) | [0097-19](../SLICE-0097-19-tinta-robotului-fixata.md) | Rutele care merg doar pe token (ingest, receptii, rezervari) nu pot fi directionate pe alta baza fara server: de aceea si refuzul la unitate. Ajutor: `forexe/coada.md` cu eticheta 0097-19, sub-slice 0000-NN de numerotat. |
| 0097-20 | Unitatea fiecarei cereri a robotului, verificata de server: antetul `X-Unit` pus de client din tinta fixata (0097-19), garda `require_session` il verifica in `Unitati_Utilizatori` (cache pe durata sesiunii) si lucreaza pe unitatea ceruta (cererea operatorului, 18.12.2026) | **INCHIS 18.12.2026**: server verificat pe baza locala WSL; client **rulat si verificat de operator**; fisierele de server le urca operatorul; anulare `_undo/0097-20/undo.ps1` | [0097-20](../SLICE-0097-20-unitate-pe-cerere.md) | Server + client; interogare noua pe nume (reguli SQL, catalog, `sql_blocate.json`); verificare doar pe baza locala (WSL); fisierele pe server le urca operatorul. Refuzul schimbarii unitatii (0097-19) ramane. |

### Open threads

- **0097:** [server, testul vechi, eticheta DPI și schimbarea unității](../SLICE-0097-corective.md#slice-0097); încă neîncercate la checkpoint.
- **0097-02:** [probele vizuale, confirmările și recepția pe aceeași dată](../SLICE-0097-corective.md#slice-0097-02); workflow-ul nou nerulat și apelul direct din afara cozii sunt consemnate acolo.

---

## Slice 0098

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0098 | Coada robotului și poarta serverului — inițial | GATA pe cod (build KBot.App **0 avertismente, 0 erori**) / **nevăzut pe ecran, fără teste** | [0098](../SLICE-0098-robot-queue-server-gate.md#slice-0098) | Blocarea citirilor este înlocuită în 0098-02; ajutorul și versiunile la checkpoint sunt în jurnal. |

### Open threads

- **0098/02:** [poarta, ordinea, fereastra, modalele și apelanții direcți](../SLICE-0098-robot-queue-server-gate.md); nimic rulat/văzut la checkpoint. Bancul 02 rămâne nerulat; numai scrierile sunt ținute după amendament.

### 0098-02

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0098-02 | Citirile trec, banc simulat și deschidere peste o acțiune | GATA pe cod (build Debug + Release **0 avertismente, 0 erori**) / **bancul nerulat** | [0098-02](../SLICE-0098-robot-queue-server-gate.md#slice-0098-02) | Bancul scrie fișiere PROBA-* și mesaje [SIMULARE]; nu a fost rulat. |

---

## Slice 0099

### Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| 0099 | **PrintCount și lista de tipărire ORD/DDF** (cererea operatorului, 01.10.2026): contorul din partea 1, lista și comenzile din partea 2. Contractele, câmpurile și limitele rămân în jurnal. | GATA pe cod (build KBot.App Debug + Release **0 avertismente, 0 erori**) / **nimic rulat: nicio tipărire, nicio rută chemată, SQL neaplicat; fără teste** | [0099](../SLICE-0099-print-count.md) | Partea 1 nu are nimic vizibil; partea 2 e vizibilă și e în ajutor (`contabil.vederi.ord`, `contabil.ddf`, etichetă 0099). KBot.Controls 1.59.0.0, KBot.Api 1.0.17.0, KBot.Domain 1.2.9.0; KBot.App la `push-update.ps1`. Ordinea de deploy: SQL-ul pe fiecare bază + `AVACONT_SURSA`, apoi `print_count.py` + `__init__.py` pe VPS, apoi clientul. `PrintCount` nu e afișat nicăieri. |

### Open threads

- **0099 — nimic rulat.** De probat pe banc (DevHarness → semnarea PDF): Ctrl+P în Adobe, apoi liniile «[Adobe] Tipărire…» din jurnal.
- **0099 — observarea tipăririi:** [ipotezele și limitele](../SLICE-0099-print-count.md#left-unverified-or-deferred) păstrează numele lucrării, titlul/clasa ferestrei, ritmurile 2 s/250 ms, riscul nemăsurat Microsoft Print to PDF/Salvare ca (capcana neatinsă), rețeaua, sesiunea expirată fără reautentificare și nota CAB fără PDF. Nicio probă nouă.
- **0099 — lista de tipărire, nerulată și nevăzută:** [probele UI și limitele părții 2](../SLICE-0099-print-count.md#left-unverified-or-deferred-part-2) păstrează comenzile, dependența `printto`, copiile/numărarea la terminarea programului (nu confirmarea hârtiei), PDF-ul semnat luat de pe server și generarea celui nesemnat în TempPdf. Fără handler `printto`, fiecare document raportează mesajul shellului.
- **0099 — de deployat:** `sql/0099_print_count.sql` (în `AVACONT_SURSA` întâi `sql/0088_04`, tabela `FX_NoteCAB_Recipisa` lipsește acolo în dump-ul din 22.09.2026), `print_count.py`, `routes/forexe/__init__.py`. `sql/AVACONT_SURSA.sql` și `MariaDB_Schema/` neactualizate.
