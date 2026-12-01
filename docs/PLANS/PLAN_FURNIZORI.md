# Plan — `Furnizori` în baza comună, separați de codurile contabile

> Planul nu ține evidența progresului. **Felia: `AV19-mm`** (dată de Adelina), câte un număr pentru fiecare pas (§11).
> Singurul plan pentru parteneri de aici înainte. Înlocuiește părți din [`PLAN_PARTENERI_CONTURI.md`](PLAN_PARTENERI_CONTURI.md) (§9).
> **`KBot.Migrator` este scos din uz (Adelina, 01.12.2026): numai `AVC.Migrator` se mai folosește.** Nimic din acest plan nu îl atinge.

## 1. Cerința (Adelina, 01.12.2026)

- Logica codurilor contabile (conturile speciale) se separă de furnizori; furnizorii nu mai au dubluri.
- Migratorul aduce numai partenerii folosiți.
- Partenerii din burse devin `Tip = 3`.
- `Parteneri_Coduri` nu se mai aduce și nu se mai folosește.

## 2. Hotărât

| # | Hotărâre |
|---|---|
| H1 | O singură tabelă nouă: `Furnizori`, în **`AVACONT_COMUN`**. |
| H2 | Un cod intră în `Furnizori` numai dacă **este cod fiscal** și **ANAF răspunde** cu el. Dacă ANAF nu răspunde, nu se salvează în `Furnizori`. CNP-urile nu intră: persoanele rămân numai în `Parteneri`, la instituție. |
| H3 | `Furnizori` se populează din datele care există deja în MariaDB pentru furnizorii sincronizați cu ANAF (`Parteneri_Anaf`). Aceștia se iau **ca atare**, nu se mai întreabă ANAF. |
| H4 | `AVC.Migrator` primește un **pas inițial, separat de migrare**, care pregătește furnizorii: cei de pe server și cei noi din Access; pentru cei nesincronizați trimite cerere la ANAF. |
| H5 | Legătura **`CodPartener` ▸ `IdFurnizor`** este coloana `Parteneri.IdFurnizor`. Nu există tabelă de legătură. |
| H6 | În `Parteneri` intră numai codurile **folosite** în Access (§6.2, toate sursele cumulate). Restul nu se mai aduc. |
| H7 | Codurile nefolosite aflate deja în MariaDB se șterg, după ce lista este văzută. |
| H8 | Conturile bancare și codul de client rămân în baza instituției, nu în `Furnizori`. |
| H9 | `EF_FurnizorPartener` dispare. Nu se ține minte niciun cod contabil preferat pentru un furnizor. |
| H10 | Furnizor nou din fereastra «Parteneri»: datele furnizorului merg în `AVACONT_COMUN.Furnizori`, `CodPartener` se salvează local, în `Parteneri`. |
| H11 | Doi utilizatori salvează deodată același furnizor: serverul păstrează ce a salvat primul și le întoarce celorlalți cheia acelui rând. |
| H12 | `KBot.Migrator` este scos din uz. |
| H13 | Vechea preluare a partenerilor din Access din K-BOT se scoate: tot ce aducea este deja migrat. |
| H14 | `VER_CF` se rescrie numai în VB.NET, pentru `AVC.Migrator`. Serverul nu o repetă: la salvarea din K-BOT hotărăște răspunsul ANAF. |
| H15 | Sumele negative din `ParteneriSI` sunt valabile: nu opresc și se migrează. |
| H16 | Un furnizor nou se adaugă **întâi în «Parteneri»**, unde primește codul. La contare nu se propune și nu se creează niciun cod. Cu mai multe coduri, operatorul alege de fiecare dată (H9). |
| H17 | Diferențele `VER_CF` față de Access sunt cele din §4. |
| H18 | Același CUI sincronizat în mai multe baze, cu date diferite: se iau datele cu sincronizarea cea mai recentă. |
| H19 | Un rând din `Furnizori` se schimbă numai prin sincronizarea ANAF; ea nu schimbă denumirea codurilor contabile locale. |
| H20 | Un cod rămas fără furnizor fiindcă ANAF nu a răspuns se leagă mai târziu prin «Sincronizează ANAF». |
| H21 | Se scoate interdicția sumelor negative și la soldurile **pe conturi**: există solduri introduse negativ. |
| H22 | Partenerul creat de VERCON la transferul BU (unitatea ca furnizor) rămâne așa. |
| H23 | `Tip = 3` primesc numai partenerii folosiți în burse; cei deja `Tip = 3` rămân. Raportul îi arată pe cei schimbați, cu detalii. Altceva nu se schimbă. |
| H24 | `Parteneri_Coduri` nu se mai aduce și nu se mai folosește: rolul ei îl are `Parteneri_Angajamente`. |
| H25 | Legăturile cu angajamentele se fac ca azi: din partenerii DDF-ului (`FX_Angajamente.IDDF`) și din alegerea în recepții. Un angajament fără DDF rămâne nelegat. Din Access nu se aduc. |
| H26 | Angajamente are numai un furnizor cu cod de partener. Partenerii fără furnizor (interni, persoane, negăsiți la ANAF) nu au angajamente. |
| H27 | Codul fiscal al unei legături **nu** se înlocuiește după DDF. Un angajament poate avea mai mulți furnizori: la **poprire**, furnizorul de pe DDF emite facturile pe codul lui, iar plățile merg la alte coduri fiscale, legate de același angajament (`000_DEMO`, `AAB3BPGF3N4`: BIN GO și trei birouri de executori). |
| H28 | Tabelă nouă, `Parteneri_Beneficiari`: leagă un furnizor care emite facturi de mai mulți furnizori beneficiari ai plății (poprire). |
| H29 | Legăturile din `Parteneri_Beneficiari` stau în baza fiecărei unități, nu în `AVACONT_COMUN`: fiecare școală are alți beneficiari. Comune sunt numai datele furnizorilor. |
| H30 | O legătură de beneficiar este valabilă pentru toată baza (toate subunitățile). Ține `IdFurnizorEmitent` și `IdFurnizorBeneficiar` (către `AVACONT_COMUN.Furnizori`), fiecare pereche o singură dată, plus `CreatedAt`, `UpdatedAt`. Nu ține angajamentul. |
| H31 | Beneficiarii îi completează operatorul în «Parteneri», pe furnizorul emitent. La plată, dacă emitentul are beneficiari, operatorul alege; nimic nu se alege singur. Din Access nu se aduc. |
| H32 | În «Parteneri», fiecare tabel existent devine view-ul lui, se adaugă view-ul «Beneficiari», iar deasupra lor stă o listă de navigare cu iconițe: «Conturi», «Coduri», «Solduri», «Beneficiari» (§7.1). |
| H33 | `Furnizori` păstrează și răspunsul primit de la ANAF (`RaspunsAnaf`, JSON, cum a venit), ca datele să se poată căuta direct în el. Se folosește cât timp are sub o lună; apoi se întreabă iar ANAF și se salvează cel nou. La început este gol și se completează pe măsură ce se sincronizează. |
| H34 | (Adelina, 01.12.2026) `Parteneri_Angajamente.IdFurnizor` este obligatoriu (NOT NULL), unic cu `CodAng`; `Parteneri_Beneficiari` are id propriu (`IdLegBen`) și pereche unică emitent–beneficiar. |
| H35 | (Adelina, 01.12.2026) E-Factura, contarea, operațiile, ordonanțările și VERCON citesc **numai ce există în unitatea curentă** (partenerii din `Parteneri` cu `IdFurnizor`), niciodată direct din `AVACONT_COMUN.Furnizori`. Un furnizor care există în `Furnizori` dar nu are partener în unitate nu există pentru ele. În cod: `furnizori.id_in_unit` / `in_unit`. Doar «Parteneri» și formularul VERCON de creare scriu în `Furnizori`. |

## 3. Ce s-a găsit

- Fiecare instituție are baza ei (de exemplu `000_DEMO`), cu `Parteneri` și tabelele contabile; `AVACONT_COMUN` este comună tuturor.
- Un rând din `Parteneri` este un cod contabil, unic pe (`IdUnitate`, `CodPartener`). Toate tabelele contabile trimit la el prin `IdPartener`.
- Ordonanțările, DDF-urile și recepțiile VERCON țin în `CodPartener` codul fiscal, nu codul contabil.
- Sincronizarea ANAF de azi schimbă numai denumirea și adresa. Le scrie și pe celelalte rânduri cu același cod fiscal, dar marchează în `Parteneri_Anaf` numai rândul cerut.
- În copia locală `000_DEMO`, `Parteneri_Anaf` are un singur rând: acolo aproape toți furnizorii vor fi întrebați la ANAF.
- `000_DEMO`: 528 de rânduri, 304 coduri fiscale de furnizor (cu tot cu CNP-uri), 64 cu mai multe coduri, 32 dintre ele cu denumiri diferite.
- ANAF primește până la 100 de coduri într-o cerere (`VERCON/VRC.Migrator/VrcAnaf.vb` face deja așa, cu o secundă între cereri).
- În Access, soldurile din `ParteneriSI` sunt în coloanele `SID` și `SIC`. Are și rulaje (`RPD`, `RPC`), care nu se migrează.
- Legături de la baza unei instituții către `AVACONT_COMUN` prin cheie străină există deja (de exemplu `Clasificatii`).
- În codul K-BOT nu există azi o verificare a cifrei de control a CUI-ului.
- `AVC.Migrator` folosește clase din proiectul `KBot.Migrator` (citirea Access, scriptul SQL, conturile), deci proiectul rămâne în soluție ca bibliotecă.
- `FX_Angajamente` nu are coloană de partener; are `IDDF`. Azi K-BOT scrie o legătură la salvarea partenerilor unui DDF și la alegerea angajamentului în recepții.
- `Parteneri_Coduri` nu mai este citită de server sau de K-BOT; au rămas numai mențiuni în comentarii.
- La ștergerea unui partener, baza șterge singură rândurile lui din `FX_ORD_TBL`, `FX_DDF_REV_SA`, `FX_DDF_REV_SB`, `Parteneri_Anaf` și `Parteneri_Conturi`; `FX_Extrase`, `VC_FACTURI` și `EF_FurnizorPartener` îl țin fără cheie străină. Curățarea (§6.3) ține cont de toate.
- Pe zece baze există legături de angajament cu cont ținute pe codul unității (34 de rânduri): sunt ale partenerilor interni.

## 4. Verificarea codului fiscal (`VER_CF`)

Se rescrie în VB.NET, în `AVC.Migrator` (H14): hotărăște ce coduri sunt trimise la ANAF.

Regula din Access: se scot «RO» și spațiile; codul se completează la stânga cu zerouri până la 10 cifre; suma primelor 9 cifre înmulțite cu 7, 5, 3, 2, 1, 7, 5, 3, 2, înmulțită cu 10, modulo 11 (10 devine 0), trebuie să fie a zecea cifră.

Diferențe față de Access (H17):

| Intrare | Access | `AVC.Migrator` |
|---|---|---|
| gol, «0», numai zerouri | **trece** (iese cod corect) | nu trece |
| o singură cifră | trece numai «0» | nu trece (minim 2 cifre) |
| peste 10 cifre (CNP) | eroare de execuție | nu trece |

În `Furnizori` codul se scrie cum îl întoarce ANAF (numai cifre, fără «RO» și fără zerouri în față), deci același furnizor nu intră de două ori. În `Parteneri` rămâne cum a fost scris.

În `Furnizori` intră numai codurile cu `Tip = 1` care trec verificarea. Cele cu `Tip` diferit de 1 (interni, burse, necompletat) și codul unității nu intră, chiar dacă trec.

## 5. Structura

| Tabelă | Unde | Un rând înseamnă | Coloane |
|---|---|---|---|
| `Furnizori` (nouă) | `AVACONT_COMUN` | un furnizor, o singură dată pentru toate instituțiile | `IdFurnizor`; `CodFiscal` (**unic**); `Denumire`; `Adresa`; `DataSincronizare` (gol = nesincronizat); `RaspunsAnaf` (H33, gol până la prima sincronizare); `CreatedAt`, `UpdatedAt` |
| `Parteneri` (existentă) | baza instituției | un cod contabil folosit | în plus **`IdFurnizor`** (cheie străină către `AVACONT_COMUN.Furnizori`; gol = fără furnizor) |

- Între codul contabil și furnizor nu există tabelă de legătură: perechea `CodPartener` ▸ `IdFurnizor` stă pe rândul din `Parteneri`.
- Între furnizori: `Parteneri_Beneficiari` (H28), emitentul facturii ▸ beneficiarii plății, în baza fiecărei unități (H29–H31).
- Un cod nefolosit nu are rând în `Parteneri`, deci nici legătură, cont sau cod de client în baza instituției. Furnizorul lui rămâne în `Furnizori`.
- Conturile: `Parteneri_Conturi`, pe `IdFurnizor`; la codurile fără furnizor, pe codul contabil (`IdPartener`). Coloana `CodFiscal` din tabelă se scoate (Adelina, 01.12.2026). Când un cod primește furnizor, conturile lui trec la furnizor; dacă furnizorul are deja același IBAN, rândul dublu dispare, iar indicatorii trec pe cel rămas, cu raport.
- Codul de client: `Parteneri.CodClient`, ca azi.
- `utf8mb3_general_ci`.

## 6. `AVC.Migrator`

### 6.1 Pasul «Pregătire furnizori» (separat, înaintea migrării)

O rulare lucrează pe **DC-ul ales** (Adelina, 01.12.2026). Pentru alt DC pasul se rulează din nou.

1. Citește codurile fiscale din `Parteneri` din baza aleasă și din fișierele Access ale unităților bifate.
2. Păstrează numai codurile care trec verificarea din §4.
3. Cele deja în `Furnizori` rămân neschimbate.
4. Cele marcate în `Parteneri_Anaf` intră cu denumirea, adresa și data de pe server. Marcajele se caută în **toate** bazele din `AVACONT_COMUN.Unitati`; câștigă sincronizarea cea mai recentă (H18).
5. Restul se întreabă la ANAF, în grupuri de 100. Cele găsite intră cu denumirea și adresa de la ANAF și cu răspunsul lor (H33); un răspuns salvat de sub o lună nu se mai cere.
6. Pune `IdFurnizor` pe rândurile din `Parteneri` din baza aleasă, după codul fiscal. Nimic altceva nu leagă: nici denumirea, nici contul. Alte baze nu se schimbă.
7. Raport: coduri care nu trec verificarea; negăsite sau incomplete la ANAF; coduri a căror denumire diferă de cea a furnizorului (aici se văd firmele diferite cu același cod fiscal; se corectează în Access, apoi pasul se rulează din nou).

Pasul se poate rula de mai multe ori. Dacă ANAF nu răspunde, se oprește și spune; ce a primit până atunci rămâne.

La migrare, un rând nou din `Parteneri` primește `IdFurnizor` prin aceeași căutare exactă.

### 6.2 Numai codurile folosite (H6)

Un cod (`IdUnitate`, `CodPartener`) intră în `Parteneri` dacă apare în **oricare** dintre:

| Sursa Access |
|---|
| `Debit`, `Credit` |
| Șabloane diverse (`PartDebit`, `PartCredit`) |
| Șabloane de salarii (`PartD`, `PartC`) |
| `ParteneriSI` cu `SID` sau `SIC` diferit de zero (H15) |
| State de salarii (`PartD`, `PartC`) |
| Ordine de plată (`OPuri`) și plăți pe facturi (`PlatiFacturi.CodP`) |
| Burse (`BURSE_COPII`, `BURSE_BANCI`) |

`ParteneriAng` nu mai este o sursă (H25). Pașii care azi creează partenerul lipsă (`AvcPartnerEnsure`) lucrează pe aceeași listă.

### 6.3 Curățarea (H7)

Buton separat în `AVC.Migrator`, «Curățare parteneri» (Adelina, 01.12.2026): lucrează pe DC-ul ales și numai pe unitățile bifate, arată listele, cere confirmarea, apoi șterge într-o singură tranzacție. Marcajul ANAF (`Parteneri_Anaf`), conturile codului și `Parteneri_Coduri` **nu** țin un cod: se șterg odată cu el și apar în listă. Orice alt rând care trimite la cod îl ține.

Se listează codurile din MariaDB nefolosite în Access și la care nu trimite niciun rând din MariaDB. Se șterg numai după ce lista este văzută.

La fel se listează întâi, apoi se șterg, legăturile de angajament care rămân fără furnizor (H26), între care cele ținute pe codul unității. Pentru angajamentele fără furnizor (salarii, burse etc.) operatorul a confirmat: se șterg legătura și conturile de pe indicatori; angajamentul, DDF-ul și indicatorii lui rămân.

### 6.4 Sume negative (H15, H21)

Se scoate refuzul sumelor negative, la solduri pe conturi și pe parteneri. Nu depinde de `Furnizori`, deci se poate face separat.

| Unde | Ce refuză azi |
|---|---|
| Baza de date | `CK_TZ_Solduri_Conturi_Pozitiv`, `CK_TZ_Solduri_Parteneri_Pozitiv` (amândouă cuprind și rulajele) |
| Server | `plan_cont/solduri.py` (`_suma`, folosită și de `solduri_parteneri.py`) |
| K-BOT | sumele scrise de operator: `PlanContConturiView`, `PlanContSolduriView`, `ParteneriForm.Solduri` |
| `AVC.Migrator` | `AvcSoldContStep` (cu `AvcPlanContSet`), `AvcParteneriSiStep` |

### 6.5 Burse (H23)

Partenerii din `BURSE_COPII` (`CodPartener`) se scriu cu `Tip = 3`, și când în Access au alt tip. Băncile (`BURSE_BANCI`) rămân cum sunt. Bazele fără burse nu au pasul. Raportul listează fiecare partener schimbat: unitatea, codul, denumirea, codul fiscal, tipul vechi.

## 7. Furnizor nou din «Parteneri» (H2, H10, H11)

1. Serverul caută codul în `AVACONT_COMUN.Furnizori`. Dacă există, folosește acel rând.
2. Altfel întreabă ANAF. Dacă ANAF răspunde cu firma, o scrie în `Furnizori` cu datele de la ANAF. Cheia unică pe `CodFiscal` face ca al doilea utilizator să nu poată scrie un rând nou: primește `IdFurnizor` al celui existent (`INSERT … ON DUPLICATE KEY UPDATE IdFurnizor = LAST_INSERT_ID(IdFurnizor)`), fără să îi schimbe datele.
3. În aceeași tranzacție salvează local rândul din `Parteneri`: `CodPartener` și `IdFurnizor`.
4. Dacă ANAF nu răspunde cu firma (cod necunoscut, răspuns incomplet, serviciu căzut, persoană, cod intern): numai rândul local, fără `IdFurnizor`.

### 7.1 Fereastra «Parteneri» (H32)

```
┌─ partenerii ─┬─ datele partenerului ────────────────────────────┐
│              │ [Conturi]  [Coduri]  [Solduri]  [Beneficiari]    │  listă de navigare, cu iconițe
│              ├──────────────────────────────────────────────────┤
│              │ view-ul ales                                     │
└──────────────┴──────────────────────────────────────────────────┘
```

- Lista de navigare este `KBotNavList`, orizontală.
- «Conturi», «Coduri», «Solduri»: tabelele de azi, fiecare în view-ul lui (control separat, cu toate controalele în Designer).
- «Beneficiari», nou: legăturile din `Parteneri_Beneficiari` ale furnizorului ales.
- Un partener fără furnizor nu are coduri de angajament și nici beneficiari (H26, H30).

## 8. De hotărât

Nicio întrebare deschisă.

## 9. Ce se schimbă față de hotărârile vechi

- Cerința de a șterge partenerii fără cod fiscal real nu mai există: se șterg numai codurile nefolosite (H7).
- `PLAN_PARTENERI_CONTURI.md` C1: titularul contului nu mai este codul fiscal, ci furnizorul; la codurile fără furnizor, codul contabil.
- 26.11.2026 «codul fiscal nu leagă și nu mută nimic»: acum codul fiscal leagă codul de furnizor. Codul contabil nu se atinge.
- `Parteneri_Angajamente` (legat azi pe codul fiscal) trece pe `IdFurnizor`; `CodFiscal` rămâne coloană, fără cheie unică.

## 10. Locuri de schimbat

| Zonă | Ce |
|---|---|
| SQL | `AVACONT_COMUN.Furnizori` și drepturile pe ea; `Parteneri.IdFurnizor`; `Parteneri_Conturi`, `Parteneri_Angajamente`; `Parteneri_Beneficiari`; scoaterea `EF_FurnizorPartener` |
| `AVC.Migrator` | verificarea codului fiscal; pasul de pregătire; regula codurilor folosite; `Tip = 3` la burse, cu raportul (§6.5); `AvcParteneriStep`, `AvcPartnerEnsure`, `AvcPartnerAccounts` |
| Server | «Parteneri» (`parteneri_edit`, `parteneri_anaf_sync`, `partner_links`, `partner_accounts`), ordonanțări, DDF, E-Factura (`primite_parteneri`, contare), operații (`NoteC_*`), VERCON |
| Client | «Parteneri», beneficiarii ordonanțării, alegerea partenerului în E-Factura |
| Furnizor fără cod în unitate (H16) | contare și operații: nu se creează nimic, operatorul este trimis în «Parteneri»; formularul VERCON «Furnizori (Parteneri)» (`supplier_create.py`) urmează pașii din §7 |
| De scos (H13), server | `routes/parteneri.py` (`/api/parteneri/syncdb`, `/upsert`) și înregistrarea lui în `main.py`; `routes/forexe/parteneri_access.py` |
| De scos (H13), client | «Preia date din Access» la parteneri: `ParteneriForm.Access`, butonul din panglica Avacont, `RunParteneriAccess`, `PreiaParteneriAccessAsync`. Preluarea din Access a facturilor E-Factura nu intră aici. |
| Ajutor | `0000-NN` |

Fiecare fișier se citește înainte de schimbare.

Structura din `AV19_01_01_sursa.sql` este deja aplicată (`Parteneri_Conturi`, goală pe `000_DEMO`, și `IdCont`); rescrierea pornește de la ea. Mutarea conturilor (`AV19_01_02`), scoaterea coloanelor (`AV19_01_03`) și serverul lor nu se mai rulează și nu se publică în forma de acum.

## 11. Ordinea

| Felia | Pas |
|---|---|
| `AV19-02` | Tabela și coloana. |
| `AV19-03` | Verificarea codului fiscal și pasul «Pregătire furnizori», rulat și verificat pe `000_DEMO`. |
| `AV19-04` | Migrarea cu numai codurile folosite și `Tip = 3` la burse; conturile pe `IdFurnizor`; curățarea. |
| `AV19-05` | Mutarea în `Parteneri_Conturi` a conturilor aflate deja pe server în coloanele vechi (script nou, rulat odată cu publicarea). Serverul și ferestrele: legăturile de angajament pe `IdFurnizor`, `Parteneri_Beneficiari` (tabela, serverul, alegerea la plată), «Parteneri» pe view-uri (§7.1). |
| `AV19-06` | Scoaterea a ce nu mai e folosit. |
| `0000-NN` | Ajutor. |

Sumele negative (§6.4) primesc următorul număr liber când se fac.
