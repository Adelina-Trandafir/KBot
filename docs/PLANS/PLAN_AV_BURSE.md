# Plan — «Burse» în fereastra «Operații contabile»

> Planul nu ține evidența progresului. **Felia: `AV20-mm`** (dată de Adelina, 01.12.2026; în `PLAN_AVACONT.md` bursele sunt etapa 4, dar `AV04-01..04` sunt deja folosite pentru altceva). Diferențele din §5 sunt aprobate, inclusiv §5.3 (persoanele fizice, 02.12.2026).

Fișier de probă: `Surse/conturi burse 2023-2024_IAN - macheta.xlsx` (ignorat de Git prin regula `*.xlsx`; datele lui nu se copiază în plan sau în cod). Ce conține:
- o foaie pe bancă, plus o foaie ascunsă goală;
- antet: A `Nr. Crt.`, B `Nume si prenume copil`, C `Clasa`, D `Tip bursa`, E `Cont IBAN`, F `Nume si prenume titular cont`, G `CNP Titular`, H `Suma`;
- IBAN și CNP sunt goale în probă;
- fiecare foaie se termină cu un rând de total (doar suma);
- numele au diacritice;
- același copil apare de două ori cu tipuri de bursă diferite (în probă diferă și suma).

Surse citite: `Surse/RawExport` — formularele `Burse`, `Burse_sub`, `Burse_Fact`, `Burse_Plati`, `BURSECONFIG`, `BurseColoane`, `BurseFoi`, `MF2019_Burse`; modulul `mdl_Burse` și părțile despre burse din `mdl_Salvare_NoteContabile`, `mdl_Popup2022`, `mdl_2025`, `ExportXML`; interogările `qBURSE*`, `SAV_*Burse*`, `MF2019_Burse`; tabelele `BURSE_*`, `Burse*`, `tmp*Burse*`.

## 1. Cum lucrează Access

### 1.1 Importul din Excel
1. Se cere luna documentelor (`ll/aaaa`, implicit luna curentă); luna se scrie în `BURSE_LUNI` chiar dacă importul se abandonează.
2. Se alege fișierul (`xls`, `xlsx`, `xlsm`).
3. Fereastra «Informații fișier Excel»:
   - legătura coloanelor (câmp AVACONT ↔ coloană Excel), ținută în `BurseColoane`, comună pentru toate unitățile; toate legăturile sunt obligatorii, în afară de rândul cu ID 8 (presupus: explicația);
   - lista foilor: **o foaie = o bancă**; se verifică dacă antetul foii este identic cu cel legat; se arată numărul de rânduri, totalul și erorile; «Preia» doar pentru foile corecte; partener asociat și bifa «Convenție».
4. Se citesc rândurile de la 2 cât timp prima coloană nu e goală; rândurile cu 0 în coloana a 8-a sunt sărite.
5. Numele se scriu fără diacritice. Partenerul copilului se caută după IBAN în `Parteneri`. Fără explicație se pune «Virament burse».
6. BIC-ul băncii vine din primul IBAN al foii; partenerul băncii vine din `BURSE_BANCI` după BIC.
7. Un rând cu același CNP și aceeași sumă ca unul deja salvat în aceeași lună este ascuns.

### 1.2 Operarea
1. Butoane cu băncile care mai au rânduri neoperate. La alegerea băncii toți beneficiarii sunt bifați.
2. Lista beneficiarilor: Nr, Nume titular, CNP, IBAN, Suma, Explicație, Nr. OP, bifă pe rând, selectare / deselectare după explicație, total.
3. Două bife dau trei moduri:

| Mod | «OP / beneficiar» | «Operații / beneficiar» | Operații contabile | Ordine de plată | Partener |
|-----|---|---|---|---|---|
| A — convenție | nu | nu | una evidențiere + una plată pe bancă | un OP pe contul băncii | banca |
| B — implicit | **da** | nu | una evidențiere + una plată pe bancă | **câte un OP pe copil, toate pe aceeași operație de plată** | banca (în notă), titularul (în OP) |
| C | da | da | câte două pe fiecare copil | câte un OP pe copil | titularul fiecărui rând |

4. Clasificația: doar cele care au șabloane (cheia `capitol.XX.XX.articol.alineat`). Contul plătitor se compune din clasificație.
5. În modurile A și B: partener (bancă), cod client, cont bancar (roșu = niciunul, verde = mai multe).
6. «Document evidențiere» (șabloane de fel E) → tabel NC, Data, Document, Fel «EV. BURSE», Valoare, Plătit. Data, NC și documentul se propagă pe rândurile goale de dedesubt; numărul documentului pornește de la lună.
7. «Document plată» (șabloane de fel P) → tabel NC, Data, Nr. OP, Explicație, Valoare, Cod angajament, Cod indicator.
8. Salvarea cere **și** evidențierea, **și** plata. În modul C creează (cu întrebare) partenerii lipsă, câte unul pe IBAN, `Tip = 3`, cu CNP-ul drept cod fiscal. Ține minte codurile de angajament pe partener + clasificație.
9. Se scriu: `NoteC`, `Documente` (fel `EB` / `PB`), `Oper`, `Debit`, `Credit`, `OPuri`, `PlatiFacturi`, `BURSE_COPII`, `BURSE_BANCI`, `BURSE_Oper`, `BURSE_Opuri`.

### 1.3 După salvare
- «Rapoarte»: ordonanțare, trei feluri de angajamente, propuneri, tipărire OP, OPME nou / adăugare în OPME / export.
- Din «Modificare» (`MF2019` → `MF2019_Burse`): lista copiilor plătiți cu o operație; cei debifați se elimină și sumele se recalculează (în `OPuri`, `Debit`, `Credit`, `PlatiFacturi`); dacă nu rămâne niciunul, se șterge tot. Refuzat dacă există o lună de burse mai nouă. Tipărirea OP-ului unui copil.
- Ștergerea operației de plată șterge și copiii ei din `BURSE_COPII`; ștergerea evidențierii nu îi atinge.

## 2. Greșeli găsite în codul Access (nu se portează ca atare)

1. Partenerul și «Convenție» alese în lista foilor nu ajung în import: bifa de convenție rămâne mereu nebifată, iar modul A se obține doar debifând manual «OP / beneficiar».
2. Numărul de rânduri al foii este numărul ultimului rând (cu unu mai mult).
3. Filtrul «sumă zero» folosește fix coloana a 8-a, nu coloana legată la sumă.
4. Evidențierea citește partenerul de debit dintr-un control care nu există în formular.
5. Numărul unei bănci noi se calculează din tabelul temporar și se poate suprapune cu o bancă existentă.
6. Eliminarea unui copil în modul C pune pe operațiile copilului eliminat totalul celor rămași.
7. Ștergerea evidențierii lasă copiii legați de o operație inexistentă.
8. La reimport, o a doua bursă cu aceeași sumă pentru același CNP este ascunsă ca «deja operată».

## 3. Ce se portează

| Parte | Hotărâre propusă |
|---|---|
| Import Excel cu legarea coloanelor și alegerea foilor | PORT |
| Operarea pe bancă, cele trei moduri | PORT |
| Evidențiere + plată + OP | PORT, prin serviciile `NoteC*` existente |
| Eliminarea beneficiarilor dintr-o plată salvată | PORT |
| Migrarea `BURSE_*` (anul curent) | PORT (pas nou în `AVC.Migrator`) |
| Tipărire OP, OPME, export XML | MAI TÂRZIU (formularul OPME nu e portat) |
| Ordonanțare | DE DECIS, după regulile ALOP |
| Angajamente / propuneri (rapoartele vechi) | ELIMINAT (ALOP vechi) |
| Bifa FX, `Cont8067`, `NrAng`, `NrOrd` | ELIMINAT (reguli deja stabilite) |
| `Actiuni` | EXISTĂ (jurnalul de operațiuni) |
| `ExportBurseXML` (buton inexistent), `GenerateXMLFile`, `Burse_PickIBAN`, `SAV_Burse_Tip2` | ELIMINAT (cod nefolosit) |

## 4. Blocaj de rezolvat primul: un OP pe operație

`TZ_OPuri` are cheia unică `UK_TZ_OPuri_Oper (IdOper)`. Modul implicit Access (B) pune **mai multe OP-uri pe aceeași operație de plată**. Consecințe astăzi:
- bursele în modul A/B nu se pot salva în K-BOT;
- pasul «Plăți» din `AVC.Migrator` refuză asemenea date («Mai multe ordine pe aceeași operație de plată»).

Propunere: se scoate unicitatea (rămâne un index simplu), se scoate refuzul din migrator și se revăd locurile care citesc ordinul după operație (editorul «Notă manuală», ștergerea plății, blocarea OP-ului, «Modificare operații», lista din «Facturi și plăți»). În celelalte fluxuri regula «un OP = o plată» rămâne în cod.

Varianta respinsă: câte o operație de plată pe fiecare copil — schimbă contabilitatea față de Access și nu rezolvă migrarea.

## 5. Diferențe față de Access, de aprobat

**Hotărât (Adelina):**

| # | Hotărâre |
|---|---|
| D5 | Se acceptă **toate** rândurile. Numele se păstrează cum sunt în fișier; la generarea OP-urilor diacriticele se elimină **fără mesaj** (așa e gândit). Serverul are deja `text_op` (diacritice → literă simplă, virgulă → spațiu, tăiere la limită). |
| D12 | Va trebui să se poată prelucra și fișiere Excel cu structură necunoscută dinainte — **pas ulterior**. |
| D13 | Fiecare rând primește o amprentă; același rând nu se importă de două ori în aceeași lună / an. Cheia: **CNP + nume copil + IBAN + sumă + explicație** (02.12.2026; detalii în §5.1). |
| D14 | La import: `trim` pe IBAN, apoi validare CNP (validatorul de CNP) și IBAN; **un rând greșit blochează tot importul**, cu mesaj prin `KBotMessage` care numește rândurile. MariaDB **nu** verifică IBAN-ul; migrarea nu verifică nimic (§5.4). |
| D15 | Tipul de bursă / explicația este text liber (§5.4). |

**Aprobate de Adelina (01.12.2026): D1–D4, D6–D11 și amănuntele D13 (§5.1).**

| # | Access | Propunere K-BOT |
|---|---|---|
| D1 | mai multe OP-uri pe aceeași operație de plată | la fel; se scoate unicitatea din `TZ_OPuri` (§4) |
| D2 | rândurile importate și neoperate stau local și dispar la următorul import | rămân pe server; un reimport adaugă doar rândurile noi; un rând neoperat se poate șterge din tabel (coloana standard de ștergere) |
| D3 | partener nou `Tip = 3`; potrivire după IBAN (primul găsit) | rămâne `Tip = 3`; **un singur partener pe CNP**, cu mai multe conturi: partenerul se caută după CNP, iar IBAN-ul rândului se adaugă la conturile lui dacă lipsește (§5.2 și `PLAN_PARTENERI_CONTURI.md`, C5). Un rând fără CNP nu se poate salva și este numit. |
| D4 | partenerul și «Convenție» alese la foaie se pierd | se aplică băncii importate |
| D6 | un rând cu același CNP și aceeași sumă ca unul salvat este ascuns | recunoscut după amprentă; la import se arată, pe foaie, câte rânduri existau deja |
| D7 | se citește până la primul `Nr. crt` gol; sumă zero = coloana a 8-a | se citesc toate rândurile care au copil sau titular; rândul de total e sărit; suma zero (coloana legată la sumă) e sărită, ca în Access |
| D8 | numărul de OP se poate schimba, restul se renumerotează | număr provizoriu pe ecran, real la salvare (ca în rest) |
| D9 | beneficiarii se elimină din «Modificare» | direct pe pagina «Burse», la banca operată; cu greșeala 6 reparată; modificare pe loc, ID-urile rămân |
| D10 | ștergerea evidențierii lasă copiii legați de nimic | refuzată cât timp există plata; apoi copiii redevin neoperați |
| D11 | legarea coloanelor e comună tuturor unităților | pe unitate (`TZ_Settings`) |

Rămân ca în Access: salvarea cere evidențiere și plată; o lună se închide când există una mai nouă (pe lângă regulile de perioadă din K-BOT); `Fel` = `EB` / `PB`; coloana `Clasa` nu se salvează.

### 5.1 Amprenta rândului (D13)

- **Cheia (Adelina, 02.12.2026): CNP + nume copil + IBAN + sumă + explicație.** Se calculează pe server. **Nu** intră numele titularului, `Nr. crt`, foaia sau clasa. Același CNP apare legitim pe mai multe rânduri (un părinte cu mai mulți copii); rândurile se deosebesc prin numele copilului, cont, sumă și explicație.
- **Textul exact** (migratorul `AvcBurseFingerprint` și serverul îl fac la fel): `CNP|COPIL|IBAN|SUMA|EXPLICATIE`, apoi SHA-256, hex cu litere mici (64 de caractere, `Burse_Copii.AmprentaRand`). CNP și IBAN: fără niciun spațiu, litere mari. COPIL și EXPLICATIE: fără diacritice (descompunere Unicode, fără semnele combinate), litere mari, orice șir de spații devine unul. SUMA: două zecimale, cu punct.
- Înainte de calcul: litere mari, fără diacritice, spații unite, IBAN curățat (§5.4), suma cu două zecimale. Un fișier corectat doar la diacritice dă același rând.
- Se compară în aceeași subunitate, an și lună.
- Rânduri identice în același fișier se primesc toate: dacă fișierul are N rânduri cu o amprentă și baza are M, se adaugă N − M (niciodată negativ).
- De aceea amprenta **nu** are cheie unică în bază (și migrarea primește orice rând din Access). Migratorul o calculează și pentru rândurile aduse.
- «Tip bursă / explicație» devine legătură obligatorie: fără ea, două burse de aceeași sumă ale aceluiași copil nu se deosebesc.
- Un rând corectat în fișier (nume copil, sumă, IBAN, CNP, explicație) are altă amprentă și intră ca rând nou; cel vechi, dacă e neoperat, se șterge din tabel (D2). O corectură doar la numele titularului nu schimbă amprenta: rândul se consideră deja importat.
- Doi frați au nume diferite, deci amprente diferite; regula N − M de mai sus rămâne pentru rândurile cu totul identice.

### 5.4 Verificarea CNP și IBAN (Adelina, 02.12.2026)

- **Import:** `trim` pe IBAN (și pe CNP), apoi scoaterea oricărui spațiu din interior (unii pun spațiu după `RO`), **înainte** de validare și de semnare. Se salvează valoarea curățată.
- CNP: validatorul existent, `utils/persoane.cnp_of` (aceeași regulă ca `vercnp`). IBAN: `utils/partner_accounts.compact` + `is_iban` + `check_digits_ok` (ISO 13616, mod 97); pentru `RO`, și lungimea de 24. De confirmat: dacă un IBAN străin trece doar cu `is_iban` + mod 97.
- **Un singur rând respins blochează tot importul** (Adelina, 02.12.2026): nu se importă nimic, nici rândurile bune, nici celelalte foi, și nu se scrie nimic în bază (nici luna). Operatorul primește un mesaj de eroare prin `KBotMessage.Show` (nu bandă roșie, nu coloană de erori), care spune clar că **importul nu s-a făcut**, urmat de lista erorilor: foaia, rândul din Excel, ce e greșit (CNP / IBAN) și valoarea. Operatorul corectează fișierul și îl importă din nou. Nu se corectează nimic pe tăcute.
- **Baza de date nu verifică IBAN-ul** (nicio constrângere în MariaDB). Verificarea este în K-BOT, la **orice adăugare** de rând (import sau scriere de mână), ca să nu mai ajungă date greșite de acum încolo. **Minimum obligatoriu: lungimea** (24 pentru `RO`), după `trim` și scoaterea spațiilor.
- **Migrarea** aduce rândurile din Access așa cum sunt, fără verificare (regula «primește orice rând»). În `baza2026_BURSE.accdb` sunt 10 IBAN-uri cu altă lungime decât 24 (9 de 23, 1 de 25): greșeli de introducere din Access; apar în raportul migrării, nu se opresc.
- «Tip bursă / explicație» rămâne **text liber**; ce scrie, se salvează (fără listă fixă).

### 5.5 Modurile de lucru, confirmate de datele reale

- În `baza2026_BURSE.accdb` unele bănci au câte un OP pe copil, altele câte un OP pe bancă; unii folosesc OPME, alții nu. Cele trei moduri din §1.2 (A, B, C) acoperă asta: A = un OP pe bancă, B = un OP pe copil pe aceeași plată, C = câte o operație (evidențiere + plată) și câte un OP pe copil.
- OPME rămâne **opțional** și pentru burse; formularul OPME nu e portat (§3, MAI TÂRZIU), deci OP-urile se salvează fără OPME.
- Datele reale au o evidențiere și o plată pe grupul lună + bancă, cu 1–92 de OP-uri pe o plată: confirmă §4.

### 5.2 Partenerii de burse (`Tip = 3`)

- Access: `Tip` 1 = furnizor / client, 2 = intern, 3 = «OP-uri / Burse». În «Parteneri» cei de burse sunt ascunși până la bifa «Arată parteneri Burse».
- K-BOT azi: fereastra «Parteneri» și lista de furnizori din DDF arată doar `Tip = 1`, deci `Tip = 3` ține părinții în afara lor. Paginile de operații contabile arată toți partenerii, indiferent de tip. Migrarea aduce tipul așa cum este.
- Regula din `CLAUDE.md` are acum și `Tip = 3`.

**Fereastra «Parteneri»** (cerut de Adelina): două alegeri noi în meniul butonului din dreapta antetului listei, lângă «fără activitate», «sold inițial» și «angajamente»:

| Alegere | Adaugă în listă |
|---|---|
| «Parteneri interni» | `Tip = 2`, plus partenerii vechi de alt tip care au drept cod fiscal codul unității (regula din `CLAUDE.md`) |
| «Beneficiari burse» | `Tip = 3` fără codul unității |

- Ca celelalte alegeri, sunt bifabile, nebifate la deschidere, și **adaugă** parteneri la lista de azi.
- Serverul (`parteneri_edit.py`) trimite azi doar `Tip = 1`, cu cod fiscal, altul decât al unității, câte unul pe cod fiscal. Trebuie să trimită și `2` / `3`.
- Partenerii interni nu se grupează și nu se compară după codul fiscal.
- Beneficiarii de burse: **un singur partener pe CNP** în listă (hotărât); conturile lui stau în `Parteneri_Conturi`.
- Salvarea păstrează tipul partenerului (azi scrie mereu `1`); un partener nou rămâne `1`. Refuzul «codul unității» nu se aplică partenerilor interni.
- Sincronizarea cu ANAF îi lasă deoparte pe cei de `Tip` 2 și 3.
- Lista de furnizori din DDF rămâne doar `Tip = 1`.
- De văzut: comanda KBotAdmin «Facturi și plăți pe CodFiscal» ia tot ce nu e `Tip = 2`, deci și beneficiarii de burse.

### 5.3 Persoanele fizice (`IdOm`)

**Hotărât (Adelina, 01.12.2026):**

| # | Hotărâre |
|---|---|
| P1 | Tabel nou pentru persoanele fizice. Intră **toți partenerii cu CNP valid**, oricare ar fi `Tip`-ul (burse, salarii, transport...). |
| P2 | Persoana își păstrează rândul în `Parteneri` (`CodPartener` e cerut de datele din Access); `Parteneri.IdOm` trimite la persoană. Operațiile contabile nu se schimbă: trimit tot la `IdPartener`. |
| P3 | `Tip` rămâne în `Parteneri`: `IdOm` spune că partenerul e om, `Tip` spune ce fel de partener e codul. Tabelul de persoane **nu** ține tip (varianta A): un om poate avea mai multe roluri, iar Access are doar `Tip` 1 / 2 / 3, fără «Transport» sau «Salarii». |
| P4 | `Parteneri_Conturi` se leagă și de tabelul de persoane. |
| P5 | Tabelul de persoane stă în baza fiecărei instituții, nu în `AVACONT_COMUN`. |
| P6 | `IdOm` este cheia unică (primară) a tabelului de persoane, iar **CNP-ul este unic** în el. Partenerii dublați din Access (același CNP pe mai multe coduri) se leagă prin CNP de același `IdOm`. |
| P7 | Tabelul se numește `Persoane`: `IdOm`, CNP, nume, adresă, `CreatedAt` / `UpdatedAt`. |
| P8 | `Parteneri.DenumirePartener` rămâne până se mută cititorii (158 de fișiere citesc `Parteneri`), apoi se scoate. |
| P9 | Un partener fără CNP valid rămâne fără `IdOm` și apare în raportul migrării; nu se inventează CNP-uri și nu se unesc persoane după nume. |
| P10 | Felia tabelului de persoane: `AV20-01`. |

Consecințe: D3 se face prin tabelul de persoane (persoana se caută după CNP, IBAN-ul rândului se adaugă la conturile ei); tabelul `Tip` / `CodFiscal` din `CLAUDE.md` primește rândul «persoană = partener cu `IdOm`» odată cu tabelul.

### 5.6 Salvarea si scoaterea din operatii (Adelina, 03.12.2026)

- Pasii 3, 4 si 5 sunt feliile AV20-09, AV20-10 si AV20-11 (ajutor 0000-205). Operatiile burselor au `Tip` / `Fel` **EB** (evidentiere, document «EV. BURSE») si **PB** (plata, document «OP»).
- Evidentierea si plata se salveaza **impreuna**. Modul B cauta partenerul titularului dupa CNP (nu il creeaza; fara partener, ordinul ramane fara `IdPartener`, cu numele si CNP-ul scrise pe el); modul C il creeaza (`Tip 3`) dupa «Da».
- Scoaterea unor burse dintr-o plata micsoreaza si evidentierea cu suma lor; fara burse ramase se sterg plata, ordinele ei si evidentierea (propunere de confirmat).
- Contul unitatii vine din macheta de conturi / unitate (de legat la OP). **BIC apare numai pe raport**, din `AVACONT_COMUN.BIC`; nu se scrie pe ordin.
- Codurile de angajament se iau din configurarea partenerului sau se scriu pe randul de plata; **nu se tin minte** pe partener + clasificatie (§1.2.8 nu se porteaza).

### 5.7 Pagina refacuta (Adelina, 03.12.2026; AV20-12, AV20-13)

Schita din §8 este inlocuita: arbore (Toate bursele > luna > banca) cu DGV de beneficiari, clasificatia in combo cu grupuri, liste de sabloane si tabelele documentelor ca la «Facturi si plati», fara bara de stare (avertismentele si erorile prin mesaje, restul in log). Partenerul bancii nu mai are combo: se asociaza din meniul de la hover pe banca («Partener asociat»); modurile A / B il cer.

## 6. Date (propunere; se compară cu datele reale înainte de DDL)

Cele cinci tabele Access, fără coloane sau chei unice în plus, cu `Id*Access`, `CreatedAt` / `UpdatedAt`, `utf8mb3_general_ci`, chei străine `RESTRICT`:

| K-BOT | Access | Conținut |
|---|---|---|
| `Burse_Luni` | `BURSE_LUNI` | subunitate, an, lună, total |
| `Burse_Banci` | `BURSE_BANCI` | denumire, BIC, partener, convenție, NrOPME, data, total |
| `Burse_Copii` | `BURSE_COPII` | lună, bancă, partener, NrCrt, copil, titular, IBAN, CNP, sumă, explicație, amprentă (`AmprentaRand`, index simplu) |
| `Burse_Oper` | `BURSE_Oper` | copil ↔ operație, `E` / `P` |
| `Burse_Opuri` | `BURSE_Opuri` | copil ↔ OP |

Un copil fără rând în `Burse_Oper` = neoperat (înlocuiește `tmpBurse`).

## 7. Server

- `PYTHON/routes/avacont/introducere_date/burse/burse.py`: rute (context, luni și bănci, beneficiari, import, salvare, eliminare).
- Tot ce scrie note: `NoteC_burse.py` lângă celelalte `NoteC*` (sub 500 de rânduri), peste `rezolva_nota`, `operatie_din_sablon`, `numar_op_urmator`, `creeaza_op`, `aloca_pe_operatii` și regulile din `NoteC_reguli`. O singură tranzacție.
- Șabloanele: `Sablon_Operatii` fel `E` / `P` ale subunității, după `Cheie`. Codurile și contul: `Parteneri_Coduri`.
- Ștergerea comună de operații și de plată învață legăturile burselor.

## 8. Client

- A patra pagină în `OperatiiSabloaneForm`: element «Burse» în `navOperatii`, `ISablonRibbonPage` (`CommitAsync`, `HasPending`).
- `Avacont/IntroducereDate/Burse/Views/`: `BursePage` (parțiale: `.Banci`, `.Beneficiari`, `.Documente`, `.Salvare`, `.Ribbon`), `BurseImportForm`. Toate controalele în Designer.
- `KBot.Api` `IBurseApi`, `KBot.Domain` modele. Excelul se citește pe client, trimis ca rânduri.
- Ribbon: «Importă Excel», «Salvează», «Renunță»; «Elimină debifații» doar pe o bancă operată.

### Schița paginii

```
┌─ Operații contabile · burse · 2026 ───────────────────────────── Sursa/Sector [02A ▾] ─┐
│ ▌Diverse        │ Clasificația [▾]   Partener (bancă) [▾]  Cod client [   ]  IBAN [▾] │
│ ▌Facturi/plăți  ├──────────────────┬──────────────────────────────────────────────────┤
│ ▌Salarii        │ Luna [11/2026 ▾] │ Beneficiari     [x] OP pe beneficiar             │
│ ▌Burse  ◄       │ ▾ De operat      │                 [ ] Operații pe beneficiar       │
│                 │    BCR  42  21.000│ [x] Nr │Titular │Copil │CNP │IBAN │Suma │Expl│OP │
│                 │    BRD  17   8.500│ [x] 1  │ ...                                     │
│                 │ ▾ Operate        │ [ ] 3  │ ...  (deja operat)                      │
│                 │    CEC  30  15.000│ Total bifat                           29.500,00  │
│                 ├──────────────────┼──────────────────────────────────────────────────┤
│                 │ Document         │ Evidențiere                                      │
│                 │ evidențiere      │ NC │ Data │ Document │ Fel │ Valoare │ Plătit    │
│                 │  • șablon 1      │                                                  │
│                 ├──────────────────┼──────────────────────────────────────────────────┤
│                 │ Document plată   │ Plată                                            │
│                 │  • șablon 1      │ NC │ Data │ Nr.OP │ Explicație │ Valoare │ A │ I │
└─────────────────┴──────────────────┴──────────────────────────────────────────────────┘
```

- Coloana «Nr. OP» apare doar cu «OP pe beneficiar». «Operații pe beneficiar» se poate bifa doar cu prima bifată; partenerul, codul și IBAN-ul de sus se estompează atunci, iar tabelele de jos au un rând pe copil.
- Selectarea după explicație: meniu pe antetul coloanei de bife.
- O bancă «operată»: beneficiarii cu bife pentru eliminare, tabelele de jos doar de citit.

### Fereastra de import

```
┌─ Import burse din Excel ───────────────────────────────────────────────┐
│ Luna [11/2026 ▾]   Fișier [ ........................... ] [Alege]     │
│ Coloanele                 │ Foile din fișier                           │
│ Nr. crt        [A ▾]      │ Preia│Foaie│Rând.│ Total │Partener│Conv│Erori│
│ Nume copil     [B ▾]      │  [x] │ BCR │  42 │21.000 │   ▾    │ [ ]│     │
│ Nume titular   [C ▾]      │  [ ] │ X   │   0 │     0 │        │    │  !  │
│ CNP            [D ▾]      │                                            │
│ IBAN           [E ▾]      │                                            │
│ Suma           [H ▾]      │                                            │
│ Tip bursă      [D ▾]      │                                            │
│ [Renunță]                                                  [Continuă]  │
└────────────────────────────────────────────────────────────────────────┘
```

## 9. Ordinea lucrului (numerele le dă Adelina)

1. Tabelul de persoane (§5.3) + tabelele burselor + scoaterea unicității pe `TZ_OPuri` + pasul din `AVC.Migrator`. Înainte de pasul 3 trebuie făcut `Parteneri_Conturi` (`PLAN_PARTENERI_CONTURI.md`), legat și de persoane (P4).
2. Server: import, luni, bănci, beneficiari; client: pagina (citire) și fereastra de import.
3. Salvarea (evidențiere, plată, OP, parteneri noi), cele trei moduri; împreună cu ea, alegerile noi din «Parteneri» (§5.2).
4. Eliminarea beneficiarilor și integrarea cu ștergerile existente.
5. Ajutor (`0000-NN`). Apoi, separat: OP / OPME / XML; fișiere Excel cu structură necunoscută (D12).

## 10. De verificat / de primit

- Primit (02.12.2026): `Surse/RawExport/baza2026_BURSE.accdb` (1646 de copii, 8 bănci, 10 luni) și `demo_excel_burse.xlsx`. **Sunt date diferite, fără legătură între ele**; Excelul este doar un demo de structură (IBAN și CNP goale), așa că forma reală a IBAN-ului și a CNP-ului se vede în Access. De comparat cu baza: coloana `IDBU` din `BURSE_COPII` (completată peste tot, nefolosită în plan), `BURSE_BANCI.IdLuna` (gol).
- Contul unității (`ContUnitate`): vine din macheta de conturi / unitate (Adelina, 03.12.2026), încă nelegat la OP. BIC-ul apare **numai pe raport**, din `AVACONT_COMUN.BIC`.
- Schema din `MariaDB_Schema/` la momentul DDL-ului.
