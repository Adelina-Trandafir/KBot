# Statul lunar de burse: structura tabelelor (propunere)

**BRS0-01 · 12 decembrie 2026 · aprobat de Adelina** (tabelele, rotunjirea la leu pe fiecare lună, butonul «Stat burse»
la secretar). Pornește de la [planul SC01-13](SLICE-SC01-13-stat-lunar-burse.md) (autor Codex).

## 1. Ce s-a hotărât (Adelina, 12.12.2026)

- Lista de elevi nu există. Se pornește de la un prim import (din surse diferite) și se salvează din el lista inițială.
- Un beneficiar al plății poate avea mai mulți copii.
- Lucrează de principiu secretarul; contabilul are și el voie.
- Zilele libere nu se numără de două ori în formulă, tabelele noi se aprobă înainte de script.
- Pagina «Burse» (AV20-09 … AV20-14) și zilele libere (SC01-12) sunt testate.

## 2. Ce arată fișierul real de septembrie + octombrie 2026

`Surse/conturi burse 2026-2027_sept+oct.xlsx`, numai totaluri (fără date personale):

- o foaie pe bancă; coloanele `Nr. Crt. | Nume si prenume copil | Clasa | Tip bursa | Cont IBAN | Nume si prenume titular cont | CNP Titular | Suma`;
- titulari cu 2 sau 3 copii pe aceeași foaie;
- `Tip bursa` = `merit`, `venit mic`, `orfan`, `medicală` (ultimele trei sunt temeiuri de bursă socială);
- `Clasa` = text de forma `VI B`, `P A`, `VIII iv`;
- sumele sunt 716, 600 și 300. **716** = merit pe septembrie + octombrie: 450×18/22 (368,18) + 450×17/22 (347,73) = 715,91.
  Deci formula din art. 21 corespunde, iar unitatea rotunjește **la leu**, nu la bani. **De confirmat.**

## 3. Surse pentru lista inițială

| Sursă | Ce aduce | Ce lipsește |
|---|---|---|
| Statul Excel (macheta de mai sus) | copil, clasă, tip, titular, CNP titular, IBAN, bancă (= foaia) | CNP-ul copilului, perioada |
| Rândurile deja din `Burse_Copii` | copil, titular, CNP, IBAN, bancă, explicația | clasa |
| OPME (F1129) | nimic despre copil | nu se folosește la lista de elevi |

Reguli la import:

- un copil = (CNP titular, numele copilului), potrivire exactă după scoaterea diferențelor de majuscule, spații și semne;
- dacă nu se potrivește exact, operatorul alege «același copil» sau «copil nou»; nimic nu se ghicește;
- fiecare text distinct din `Tip bursa` se leagă o singură dată, de operator, la unul din cele 4 tipuri, și se ține minte;
- clasa se citește din fișier; azi importul contabil o aruncă, importul de listă o păstrează.

## 4. Tabelele

Toate: `utf8mb3` / `utf8mb3_general_ci`, `CreatedAt` + `UpdatedAt`, cheie străină pe fiecare coloană ID, fără `ON DELETE` /
`ON UPDATE`. Prefixul este `BurseStat_`, **nu** `Burse_`: «Golire date contabile» golește tot ce începe cu `Burse_` și ar
șterge lista de elevi.

Tipurile de bursă (`Tip char(2)`): `ME` merit, `SO` socială, `TE` tehnologică, `MM` mame minore.

### 4.1 `BurseStat_Elevi`

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdElev` | int, auto | nu | cheia |
| `IdSubunitate` | int → `TZ_Subunitati` | nu | subunitatea |
| `Nume` | varchar(255) | nu | numele elevului |
| `IdOm` | int → `Persoane` | da | CNP-ul elevului, când este cunoscut |
| `IdOmTitular` | int → `Persoane` | da | cine primește banii; **același om la mai mulți copii** |
| `IdCont` | int → `Parteneri_Conturi` | da | contul titularului folosit pentru acest copil |
| `IdBanca` | int → `Burse_Banci` | da | banca din stat (foaia din Excel) |
| `Plata` | char(1) | da | `V` virament, `N` numerar; gol = nestabilit |

Unic: (`IdSubunitate`, `IdOm`).

### 4.2 `BurseStat_Clase`

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdClasa` | int, auto | nu | cheia |
| `IdSubunitate` | int → `TZ_Subunitati` | nu | |
| `AnScolar` | smallint | nu | anul de început (2026) |
| `Nivel` | tinyint | nu | 0 = pregătitoare, 1–13 |
| `Litera` | varchar(20) | nu | cum e scrisă: `B`, `iv` |
| `DataSfarsitCursuri` | date | da | doar la clasele terminale |
| `DataRezultateExamen` | date | da | pentru socială la examene (art. 15) |

Unic: (`IdSubunitate`, `AnScolar`, `Nivel`, `Litera`).

### 4.3 `BurseStat_Inscrieri` (elev în clasă; păstrează transferurile)

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdInscriere` | int, auto | nu | cheia |
| `IdElev` | int → `BurseStat_Elevi` | nu | |
| `IdClasa` | int → `BurseStat_Clase` | nu | |
| `DeLa` | date | da | gol = de la începutul anului școlar |
| `PanaLa` | date | da | gol = încă înscris |
| `FaraSocialaVara` | tinyint(1) | da | hotărârea școlii pentru vara aceea; gol = neconfirmat |
| `PrezentExamen` | tinyint(1) | da | la terminali; gol = neconfirmat |

### 4.4 `BurseStat_Drepturi` (lista aprobată)

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdDrept` | int, auto | nu | cheia |
| `IdElev` | int → `BurseStat_Elevi` | nu | |
| `AnScolar` | smallint | nu | |
| `Tip` | char(2) | nu | `ME` / `SO` / `TE` / `MM` |
| `Criteriu` | varchar(100) | da | `venit mic`, `orfan`, `medicală` |
| `DeLa` / `PanaLa` | date | da | gol = tot anul școlar |
| `SumaSupliment` | decimal(18,2) | da | gol = dreptul de bază; completat = supliment |
| `SursaSupliment` | varchar(255) | da | |
| `ActNumar` / `ActData` | varchar(50) / date | da | actul de aprobare |
| `MotivIncetare` | varchar(255) | da | |

Un singur drept de bază activ pe elev și tip în același interval: verificat de server.

### 4.5 `BurseStat_TipuriText` (ce înseamnă textele din fișiere)

`IdTipText` (cheia), `Text` varchar(255) unic, `Tip` char(2), `Criteriu` varchar(100) gol permis.

### 4.6 `BurseStat_Vacante`

`IdVacanta`, `AnScolar`, `Denumire`, `DeLa` date, `PanaLa` date. Se completează o dată pe an, cu vacanța mobilă a județului.
Sărbătorile vin din `AVACONT_COMUN.ZileLibere`.

### 4.7 `BurseStat_Absente`

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdAbsenta` | int, auto | nu | cheia |
| `IdElev` | int → `BurseStat_Elevi` | nu | |
| `An`, `Luna` | smallint, tinyint | nu | luna |
| `NrNemotivate` | smallint | nu | rândul lipsă = neconfirmat; 0 = zero confirmat |
| `Decizie` | char(1) | da | `S` suspendat, `R` restabilit |
| `ActDecizie` | varchar(100) | da | |

Unic: (`IdElev`, `An`, `Luna`).

### 4.8 `BurseStat_Luni` (un stat pe lună de drept și revizie)

`IdStat`, `IdSubunitate` → `TZ_Subunitati`, `An`, `Luna`, `Revizie` smallint, `Stare` char(1) (`L` în lucru, `C` calculat,
`V` validat), `ValidatDe` varchar(100), `ValidatLa` datetime, `Motiv` varchar(255) (de ce există o revizie nouă).
Unic: (`IdSubunitate`, `An`, `Luna`, `Revizie`).

### 4.9 `BurseStat_Randuri`

| Coloană | Tip | Gol? | Ce ține |
|---|---|---|---|
| `IdRand` | int, auto | nu | cheia |
| `IdStat` | int → `BurseStat_Luni` | nu | |
| `IdElev` | int → `BurseStat_Elevi` | nu | |
| `IdDrept` | int → `BurseStat_Drepturi` | nu | |
| `IdClasa` | int → `BurseStat_Clase` | da | clasa de la calcul |
| `IdEditie` | int → `AVACONT_COMUN.BURSE_EDITII` | da | ediția valorilor folosită |
| `Cuantum` | decimal(18,2) | nu | |
| `NZL`, `NZV` | tinyint | da | zilele folosite |
| `Suma` | decimal(18,2) | da | gol = poziție blocată |
| `Motiv` | varchar(255) | da | de ce e zero sau blocat |
| `IdRandInitial` | int → `BurseStat_Randuri` | da | rectificare |
| `NumeElev`, `NumeTitular` | varchar(255) | nu / da | cum erau la calcul |
| `CNPTitular`, `IBAN`, `Plata` | varchar(13), varchar(34), char(1) | da | cum erau la calcul |
| `IdBursa` | int → `Burse_Copii`, unic | da | rândul contabil creat la preluare |

### 4.10 Nomenclatorul de valori cu istoric (`AVACONT_COMUN`)

Înlocuiește tabelul de cuantumuri din prima variantă ([planul SC01-13](SLICE-SC01-13-stat-lunar-burse.md), §5.1).

`BURSE_EDITII`: `IdEditie`, `IdEditieAnterioara` (gol la prima), `DeLa`, `PanaLa` (gol = în vigoare), `DataAct`,
`VersiuneMetoda`, `Descriere`.

`BURSE_VALORI`: `IdValoare`, `IdEditie`, `Cod`, `Valoare`, `Unitate`, `Act`, `Articol`, `Sursa`. Unic: (`IdEditie`, `Cod`).

Prima ediție, de la 01.09.2026: merit 450, socială 300, tehnologică 300, mame minore 700, pragurile 10 / 10 / 10 / 60 și
termenele din metodologie.

**Publică numai Adelina**, cu un script rulat din KBotAdmin (model: `BRS0_editie_noua_model.sql`). Aplicația doar arată
valorile și istoricul. Ediția unei luni este cea care acoperă toată luna; o corecție (aceeași primă zi, cu trimitere la
ediția corectată) o înlocuiește; o lună atinsă de două ediții sau neacoperită rămâne de lămurit.

## 5. De ținut minte la implementare

- «Golire date contabile» golește `Burse_*`: trebuie să golească și legăturile `IdBursa` și `IdBanca` din `BurseStat_*`.
- Secretarul are azi doar fereastra restrânsă cu documentele lui (`DeSemnatRestransForm`); pentru statul de burse îi trebuie
  o intrare acolo. Fără acces la alte DDF.
- Parametrii și variabilele noi poartă prefixul `k_`.

## 6. Reguli de calcul aplicate

Confirmate de Adelina:

- zile lucrătoare = luni–vineri fără sărbătorile legale; zile de vacanță = aceleași zile aflate într-o vacanță;
- suma se rotunjește la leu pe fiecare lună.

Din lege: merit și tehnologică `cuantum × (NZL − NZV) / NZL` (art. 21); socială întreagă și în vacanțe (art. 15); pragul de
10 absențe nemotivate, 60 la mame minore (art. 18–19); terminalii au merit / tehnologică pe perioada examenului până la
rezultate (art. 5), socială cu formula proprie (art. 15).

**Alese la implementare, de verificat de Adelina:**

- un drept se dă numai pe luni întregi (regula pentru o lună parțială nu e stabilită);
- regula de vară a bursei sociale (art. 15 (2)) se aplică lunilor iulie și august;
- un supliment se plătește întreg și într-o lună cu vacanță parțială, nu se plătește într-o lună cu vacanță completă și
  se suspendă odată cu bursa;
- mame minore într-o lună cu vacanță parțială: poziție de lămurit, fără calcul;
- orice dată lipsă (clasă, vacanțe, zile libere, absențe, confirmare) lasă poziția «de lămurit», iar statul nu se validează.

Încă neprogramate: rectificarea după preluarea în «Burse»; numerarul nu are circuit contabil, doar lista.
