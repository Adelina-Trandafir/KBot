# Plan — «Burse» în fereastra «Operații contabile»

> Planul nu ține evidența progresului. Numărul feliei **nu este încă dat** (în `PLAN_AVACONT.md` bursele sunt etapa 4, dar `AV04-01..04` sunt deja folosite pentru altceva). Diferențele din §5 sunt aprobate; până la numere nu se scrie cod.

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
| D13 | Fiecare rând primește o amprentă; același rând nu se importă de două ori în aceeași lună / an. `Nr. crt` nu intră în ea (detalii în §5.1). |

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

- Se calculează pe server din: copil, titular, CNP, IBAN, tip bursă / explicație, sumă. **Nu** intră `Nr. crt`, foaia sau clasa.
- Înainte de calcul: fără diacritice, litere mari, spații unite, IBAN fără spații, suma cu două zecimale. Un fișier corectat doar la diacritice dă același rând.
- Se compară în aceeași subunitate, an și lună.
- Rânduri identice în același fișier se primesc toate: dacă fișierul are N rânduri cu o amprentă și baza are M, se adaugă N − M (niciodată negativ).
- De aceea amprenta **nu** are cheie unică în bază (și migrarea primește orice rând din Access). Migratorul o calculează și pentru rândurile aduse.
- «Tip bursă / explicație» devine legătură obligatorie: fără ea, două burse de aceeași sumă ale aceluiași copil nu se deosebesc.
- Un rând corectat în fișier (sumă, IBAN, nume) are altă amprentă și intră ca rând nou; cel vechi, dacă e neoperat, se șterge din tabel (D2).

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

## 6. Date (propunere; se compară cu datele reale înainte de DDL)

Cele cinci tabele Access, fără coloane sau chei unice în plus, cu `Id*Access`, `CreatedAt` / `UpdatedAt`, `utf8mb3_general_ci`, chei străine `RESTRICT`:

| K-BOT | Access | Conținut |
|---|---|---|
| `TZ_BurseLuni` | `BURSE_LUNI` | subunitate, an, lună, total |
| `TZ_BurseBanci` | `BURSE_BANCI` | denumire, BIC, partener, convenție, NrOPME, data, total |
| `TZ_BurseCopii` | `BURSE_COPII` | lună, bancă, partener, NrCrt, copil, titular, IBAN, CNP, sumă, explicație, amprentă (`AmprentaRand`, index simplu) |
| `TZ_BurseOper` | `BURSE_Oper` | copil ↔ operație, `E` / `P` |
| `TZ_BurseOpuri` | `BURSE_Opuri` | copil ↔ OP |

Un copil fără rând în `TZ_BurseOper` = neoperat (înlocuiește `tmpBurse`).

## 7. Server

- `PYTHON/routes/avacont/introducere_date/burse/burse.py`: rute (context, luni și bănci, beneficiari, import, salvare, eliminare).
- Tot ce scrie note: `NoteC_burse.py` lângă celelalte `NoteC*` (sub 500 de rânduri), peste `rezolva_nota`, `operatie_din_sablon`, `numar_op_urmator`, `creeaza_op`, `aloca_pe_operatii` și regulile din `NoteC_reguli`. O singură tranzacție.
- Șabloanele: `TZ_SablonOperatii` fel `E` / `P` ale subunității, după `Cheie`. Codurile și contul: `Parteneri_Coduri`.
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

1. Tabelele + scoaterea unicității pe `TZ_OPuri` + pasul din `AVC.Migrator`. Înainte de pasul 3 trebuie făcut `Parteneri_Conturi` (`PLAN_PARTENERI_CONTURI.md`).
2. Server: import, luni, bănci, beneficiari; client: pagina (citire) și fereastra de import.
3. Salvarea (evidențiere, plată, OP, parteneri noi), cele trei moduri; împreună cu ea, alegerile noi din «Parteneri» (§5.2).
4. Eliminarea beneficiarilor și integrarea cu ștergerile existente.
5. Ajutor (`0000-NN`). Apoi, separat: OP / OPME / XML; fișiere Excel cu structură necunoscută (D12).

## 10. De verificat / de primit

- Un fișier cu IBAN și CNP completate (în probă sunt goale), ca să se vadă cum sunt scrise.
- Datele `BURSE_*` dintr-o copie de `baza2026.accdb`: bănci dublate, copii fără legături, operații cu mai multe OP-uri.
- Contul unității (`ContUnitate`) și BIC-ul pe OP: întrebare deschisă încă din `AV02-02`.
- Schema din `MariaDB_Schema/` la momentul DDL-ului.
