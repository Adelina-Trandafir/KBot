# Proiect de date - etapa 1 (configurare cu sabloane) - AV01-02

PROPUNERE, doar document: nicio tabela creata, niciun DDL rulat, niciun cod. Bazat pe fisele din acest folder si pe
deciziile operatorului din `README.md`. Marcaj: VERIFICAT = citit intr-un fisier/schema; PROPUNERE = alegerea mea, de
confirmat; DE VERIFICAT = nu am citit inca.
Conventii (CLAUDE.md): MariaDB `utf8mb3_general_ci`, nume ASCII, DDL doar in `sql/` (il aplica operatorul), tabelele noi merg in `AVACONT_SURSA` si le creeaza sincronizarea de schema
(nu se inregistreaza nicaieri: verificat in `schema_diff._tables`, AV01-04), stergere = `RESTRICT`, fara cascada pe date contabile.
Etapa 1 are acum cod pentru `TZ_Subunitati`, `TZ_PlanCont` (`sql/AVACONT/Configurari/PlanCont/AV01_04_conturi_sursa.sql`) si pentru soldurile initiale `TZ_Solduri_Conturi`, `TZ_Solduri_Parteneri` (`ME01_46_solduri_conturi_parteneri.sql`).

## 1. Unde stau datele (VERIFICAT)

- Baza **unitatii** (DC, ex. `000_DEMO`): `FX_*`, `EF_*`, `VC_*`, `AD_*`, `Parteneri`, `Clasificatii*`, `Unitati` (un rand =
  un context SS+An). Aici merg toate tabelele contabile, cu prefix **`TZ_`** (decis). `An` numai pe datele care depind de an.
- `AVACONT_COMUN` (nomenclatoare comune): `DefaClsfE/F/V`, `DefaSursaSector`, `Roluri`, `Roluri_Operatii`, `Sectiuni`...
- **`DefaCont` si `DefaClase` EXISTA acum in `AVACONT_COMUN`** (VERIFICAT pe dump-urile reimprospatate de operator la 24.10.2026;
  nu se mai creeaza). Forma reala difera de cea din Access: `DefaCont(Simbol int PK, DENUMIRE tinytext, TIP char(1), CLSFF tinyint,
  CLSFE tinyint)`, 818 randuri, toate cu cod de 7 cifre (Access avea 991, inclusiv grupe de 3 cifre, si bifele `Sector`, `Sursa`,
  `Vizibil`, care aici lipsesc). `TIP`: A=Activ, B=Bifunctional, P=Pasiv (A 378, B 108, P 332). `DefaClase(Clasa int, Denumire)`, 8 randuri,
  fara cheie primara.

## 2. AVACONT_COMUN - tabele noi (PROPUNERE)

| Tabel | Coloane | Nota |
|---|---|---|
| `DefaClase`, `DefaCont` | EXISTA deja (vezi sectiunea 1) | nimic de creat. Optional: cheie primara pe `DefaClase.Clasa` |
| `Roluri` (+ randuri) | `AV_STERGE_NC`, `AV_STERGE_CLSF` cu `Sectiune = 'AV'` (sectiunea `AV` exista deja) | drepturile din decizia «drept de rol»; operatia in `Roluri_Operatii` |

## 3. Baza unitatii - tabele noi (PROPUNERE, prefix `TZ_`)

**TZ_Subunitati** - `IdSubunitate` PK, `Denumire`, `Capitol` varchar(5) (`65.01`), `SursaSector` varchar(3) FK
`DefaSursaSector` (`01A`, `02E`...), `ZecimaleSalarii` tinyint (0/2: inlocuieste bifa `Zec2`), `Activ`. Capitolul se repeta doar intre o subunitate si copiii ei (regula tinuta de ruta de salvare, comutator in `capitol_familie.py`; indexul unic a fost scos prin AV01_04e); `Denumire` ramane unica.
Subunitate = alta unitate subordonata cu contabilitatea ei (decis); capitolul si SS vin din ea (65.01=01A, 65.02=02A,
65.10=02E, 65.11=01A). **O unitate fara subunitati are una implicita**, ca sa nu existe chei nule. **DECIS (operator, 23.10.2026):
`TZ_Subunitati` este SEPARAT de `VC_Subunitati` (VERCON) si FARA nicio legatura intre ele** (fara cheie straina, fara coloana
comuna, fara sincronizare). `VC_Subunitati` ramane neatins.

**TZ_PlanCont** (**pe subunitate - CONFIRMAT de operator, 23.10.2026**; un cont apartine unei singure subunitati) - `IdCont` PK, `IdSubunitate` FK, `Cont` int(11) FK `AVACONT_COMUN.DefaCont.Simbol` (FK intre baze exista deja: `Clasificatii` -> `DefaArticol`), `Analitic` varchar(10) NULL, `ClsfF`, `ClsfE` NULL,
`SimbolCont` varchar(50) (compus: cont + sector + sursa + [ClsfF] + [ClsfE] + [.analitic]; unic pe subunitate), `Denumire`,
`FelCont` char(1) (A/B/P), `Extra` tinyint, `Activ`. Fara `SID/SIC/RPC/RPD` (solduri separate), fara `ContLung`, fara `Expr1`/`TipCont`.
Fara `An`: planul nu depinde de exercitiu; un cont iesit din uz se marcheaza `Activ = 0`. Stergere BLOCATA daca e folosit in
linii de nota, sabloane sau solduri initiale (FK `RESTRICT` + mesaj cu locul de folosire).

**TZ_Solduri_Conturi** - `IdSold` PK, `An` int, `IdCont` FK, `SoldDebitor`, `SoldCreditor`, `RulajDebitor`, `RulajCreditor`
decimal(18,2), `CreatedAt`, `UpdatedAt`. Inlocuieste `PlanCont.SID/SIC`. Unic pe (An, IdCont).
**TZ_Solduri_Parteneri** - aceleasi coloane plus `IdPartener` FK `Parteneri` NOT NULL. Inlocuieste `ParteneriSI`. Unic pe
(An, IdCont, IdPartener).
Migrare doar `An = 2026`; valorile `RPC/RPD` NU se aduc (zerouri in toate exemplele; PRESUPUS rulaje precedente).

**TZ_Jurnale** - `IdJurnal` PK, `Cod` varchar(10) unic pe unitate, `Denumire`. Pe unitate (decis). Stergere BLOCATA daca are operatii
sau e in sabloane; schimbarea `Cod` blocata daca are operatii (propunere, lipseste decizia explicita).

**TZ_Sablon** (antet) - `IdSablon` PK, `Explicatie`, `Fel` char(1) (E/P/A), `IdJurnal` FK, `Compartiment` varchar(50) NULL,
`FelOP` varchar(50) NULL, `Cheie` varchar(30) NULL (cheia clasificatiei `65.01.XX.XX.57.02.02`, doar cand sablonul e legat de o
clasificatie), `Tip` char(1) (**M / A, decis 27.10.2026**: `M` = operatie cu clasificatie si partener pe O singura parte, fix sau variabil; `A` = alte operatii, pot lipsi si partenerul si clasificatia; in Access `C` si `M` -> `M`), `Activ`. **Numele tabelelor: `TZ_SablonOperatii` / `TZ_SablonOperatiiLinie`** (in loc de `TZ_Sablon*`), iar cele de salarii `TZ_SablonSalarii*`.
**TZ_SablonLinie** - `IdLinie` PK, `IdSablon` FK, `Forma` varchar(5) (subcapitol), `Explicatie`, `ContDebit`, `ContCredit`
(int(11), FK `AVACONT_COMUN.DefaCont.Simbol`: DOAR contul de baza, decis), `PartDebitMod`/`PartCreditMod` enum(`NIMIC`,`OPERATIE`,`FIX`),
`IdPartDebit`/`IdPartCredit` FK `Parteneri` NULL (obligatoriu cand mod = `FIX`), `Ordonantare`, `PA`, `Chelt` tinyint, `Simpla`
smallint NULL. `Chelt` = «cheltuiala efectiva» (decis, ramane). Contul complet se compune la folosire din cont de baza +
sector/sursa ale subunitatii + clasificatia operatiei (regula `MakeCont`, fisa OCI A1). In `DefaCont` raman doar bifele `CLSFF` si `CLSFE`
(cont cu clasificatie functionala / economica); sector si sursa se presupun ale TUTUROR conturilor (lipsesc bifele din Access) - DE CONFIRMAT.
Fara `IdClsf` concret pe linie (se rezolva la folosire), fara `XXX`.

**TZ_SablonSalarii** (articol) - `IdArticol` PK, `IdSubunitate` FK (capitol din subunitate), `Clasificatie` varchar(12)
(`10.01.01`), `Explicatie`, `ContDebit`, `ContCredit`, `PartDebitMod/IdPartDebit`, `PartCreditMod/IdPartCredit`, `Activ`.
**TZ_SablonSalariiLinie** - `IdLinie` PK, `IdArticol` FK, `Tip` enum(`RETINERE`,`VIRAMENT`,`NUMERAR`), `IdParinte` FK (la linia
RETINERE, pentru VIRAMENT), `Explicatie`, conturi de baza + parteneri ca mai sus, `EsteCM` tinyint (concediu medical, cont 423), `Activ`.
**Regula (decisa):** un articol NU se salveaza fara cel putin o linie `VIRAMENT`; validare in serviciul de pe server, cu mesaj clar
(nu se sterge nimic la inchidere). Randurile `NUMERAR` raman in model; generarea lor automata (lantul ridicare numerar -> casa
-> plata) se decide la etapa 3. «Minim un VIRAMENT» numara si liniile `Activ = 0`? - DE CONFIRMAT.

## 4. Clasificatii Venituri (VERIFICAT pe `AVACONT_SURSA.sql` si `extrase.py`)

`Clasificatii_Venituri` (nomenclator comun, fara `IdUnitate`) ramane NEATINS: `extrase.py` citeste doar `Capitol, SubCapitol,
Paragraf, IdClsfV`, fara filtru pe unitate, deci orice schimbare de coloane o strica. Coloanele `Trim1..4 int` raman, nefolosite.
Se aduc la modelul clasificatiilor normale doar partile care lipsesc:
- **`Clasificatii_Venituri_Buget`** (nou, ca `Clasificatii_Buget`): `IdBuget` PK, `IdClsfV` FK, `IdUnitate` FK, `An`, `DataInceput`
  (o linie = o versiune), `Trim1..4` double NULL, `TOTAL` coloana generata; unic pe (`IdClsfV`, `IdUnitate`, `An`, `DataInceput`).
- **`Clasificatii_Venituri_Rectificari`** (exista, `Trim1..4` sunt `varchar(255)`, fara `IdUnitate`): se aduce la modelul
  `Clasificatii_Rectificari`: `Trim` double, `IdUnitate` adaugat, unic pe (`IdClsfV`, `IdUnitate`, `Data`, `Document`). DE VERIFICAT
  inainte de ALTER: tabela e goala? (e in schema din 09.09.2026, probabil nefolosita.)
- Fereastra: copie a `ClasificatiiForm` (arbore + buget pe versiuni + rectificari), cu modificare si stergere ca la cheltuieli.
- Nomenclatorul `DefaClsfV` e extins (AV01-03, rulat de operator, VERIFICAT pe dump 24.10.2026): `Capitol`/`Subcapitol`/`Paragraf` generate +
  `Tip` (`VN` venituri / `CH` cheltuieli); 1430 randuri: VN 1085, CH 341, fara Tip 4 (`140310`, `141310`, `333400` = venituri; `630000` = cheltuieli,
  dupa denumire). Fereastra de venituri filtreaza pe `Tip = 'VN'`.

## 5. Setari si drepturi

- Setari Avacont: **per utilizator**, in magazinul local de setari al aplicatiei (`app_settings.json`, pagina «Avacont» sub «Aplicatie»,
  langa «Documente» si «KBOT»), fara DB. Dintre cele 4 bife ramase din ribbon, in setari ramane doar «Afiseaza cod
  partener» (`TextPart`). «Stergere N.C.» si «Stergere clasificatii» NU sunt setari: sunt drepturile `AV_STERGE_NC` / `AV_STERGE_CLSF`.
  «Protectie operatii» nu e setare (vezi mai jos). Fisa Setari mai propune 3 setari (`NDes`, `MNC_C6`, `MNC_T0`) - de confirmat inainte sa intre.
- «Protectie operatii» = regula a ecranului Note (etapa 2), nu setare.

## 6. Migrare din `baza2026.accdb` (Migrator) - PROPUNERE

`DefaClase` (CSV), `DefaCont` -> COMUN; `PlanCont` -> `TZ_PlanCont` (subunitatea implicita); `PlanCont.SID/SIC` + `ParteneriSI` ->
`TZ_Solduri_Conturi` + `TZ_Solduri_Parteneri` (An 2026); `Jurnale` -> `TZ_Jurnale`; `DefaNoteA/DefaNote` -> `TZ_Sablon*` (contul complet din Access se TAIE la contul
de baza; liniile cu `XXX` devin mod `OPERATIE`); `DefaSalarii*` -> `TZ_SablonSalarii*`; `Parteneri` fara cod fiscal -> `Parteneri` (analitice).
Extinderea `src\KBot.Migrator\Transfer\TableMaps.vb`. Numaratori de control (randuri sursa vs tinta) la fiecare tabel.
Atentie: 54 din 92 de linii de sablon au `XXX`, deci mod `OPERATIE` va fi cel mai frecvent.

## 7. Ordinea codului etapei 1 (dupa confirmare)

1. Subunitati + `DefaClase`/`DefaCont` + `TZ_PlanCont` (fereastra Conturi). 2. `TZ_Jurnale`. 3. Clasificatii Venituri (buget + rectificari).
4. `TZ_Sablon*` (OCI). 5. `TZ_SablonSalarii*` (OCS). 6. Pagina Setari «Avacont». Fiecare: DDL in `sql/`, ruta Flask, `KBot.Api` + `KBot.Domain`,
view in `KBot.App\Views\`, buton in ribbon (tab Configurari), ajutor `0000-NN`, migrare.

## 8. Ce NU stiu inca (DE VERIFICAT / DE CONFIRMAT)

- `DefaNote.Tip` (1/2/4) si `Simpla`. (`Tip` de antet M/A: hotarat 27.10.2026, vezi mai sus.)
- Sector si sursa la TOATE conturile din `DefaCont` (bifele din Access lipsesc) - de confirmat; 818 vs 991 de randuri (gruparile de 3 cifre au disparut?).
- `ParteneriForm`/0121-0123: impun cod fiscal? (conditioneaza analiticele fara CF).
- (Rezolvat) planul de conturi pe subunitate; `TZ_Subunitati` fara legatura cu `VC_Subunitati`.
- Daca `DefaCont`/`DefaClase` exista deja in COMUN dupa 16.10.2026.
