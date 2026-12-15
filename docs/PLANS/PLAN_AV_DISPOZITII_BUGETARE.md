# PLAN - Dispozitii bugetare (AVACONT, etapa 5 din PLAN_AVACONT.md)

Plan fara progres. Diferentele din §4 sunt aprobate de Adelina (14.12.2026).

## 1. Cum lucra Access

Sursa: `Surse/RawExport` (formularele `Disp2020`, `Disp2020_sub`, `Disp2020_S`, `Disp2020_T`).

| Tabel | Ce tine | Coloane |
|---|---|---|
| `Disp2020_H` | dispozitia | IdDisp, Numar, Data, Cap, CCB, DTQ |
| `Disp2020_S` | totalul pe titlu | IDDispTitlu, IDDisp, Titlu, Suma, Explicatie, DTQ |
| `Disp2020_T` | desfasurarea pe clasificatii | IDDispSub, IdDispTitlu, IdClsf, Clsf, Valoare, Explicatie, DTQ |

Relatii (cascada la modificare si la stergere): H -> S, S -> T, `Clasificatii` -> T.

Operarea:
1. Antet: numar, data, cont de credite bugetare (CCB = sector + sursa), capitol. Un numar deja folosit este refuzat.
2. Titlurile capitolului apar singure (fara titlul 85).
3. Pe fiecare titlu se deschide desfasurarea cu toate clasificatiile capitolului si titlului; se scriu valorile.
4. Suma titlului = suma clasificatiilor. Explicatia implicita: «DESCHIDERE CR. <titlu>», la suma negativa «RETRAGERE CR. <titlu>».
5. La salvare se scot randurile cu valoare 0 si titlurile ramase fara clasificatii.

Dispozitiile **nu genereaza note contabile**. Contul 8062 se calcula la cerere din `Disp2020_T`.

Nu se aduc: `tmp_*`, `@Disp2020_*` (tabele de lucru), `dispozitii_sub` (varianta de dinainte de 2020, goala in cele trei fisiere).

## 2. Ce arata datele

Cele trei fisiere de proba (LOCAL / ISJ / BURSE): 5 / 20 / 31 dispozitii, 14 / 26 / 43 titluri, 34 / 70 / 149 randuri pe clasificatii.
Fara randuri orfane, fara numere repetate, fara sume negative sau zero, fara titlu cu suma diferita de desfasurare,
fara clasificatie lipsa.

In extrasele din `000_DEMO` (`FX_Extrase`):
- o dispozitie apare cu `NrDoc` = `DB<numar>` (litere mari sau mici), platitor primaria / inspectoratul;
- **cate o linie pentru fiecare titlu**, nu o singura linie pe toata dispozitia;
- contul extrasului (`FX_Extrase_H.Cont`) spune sectorul-sursa (caracterele 1-3) si titlul (caracterele 10-11);
- toate cele 40 de titluri din LOCAL si ISJ se gasesc exact o data dupa numar + sector-sursa + titlu + suma;
  39 au si aceeasi data (DB 102: 09.01.2026 in Access, 13.01.2026 in extras);
- fisierul BURSE nu are corespondent in extrasele din demo;
- 40 de linii `DB` din extrase (din iunie incolo) nu au inca dispozitie in fisierele de proba.

## 3. Tabele in MariaDB (`AVACONT_SURSA`)

Nume (hotarate de Adelina). In restul planului H, S, T inseamna aceste tabele:

| Access | MariaDB |
|---|---|
| H = `Disp2020_H` | `TZ_Disp_Capitol` |
| S = `Disp2020_S` | `TZ_Disp_Titlu` |
| T = `Disp2020_T` | `TZ_Disp_Articol` |

Numele coloanelor raman cele din Access. `utf8mb3_general_ci`. **N** = coloana care nu exista in Access.

| H | tip | legatura |
|---|---|---|
| IdDisp | int, cheie, auto | |
| N IdSubunitate | int, obligatoriu | `TZ_Subunitati` |
| N IdDispAccess | int, gol la cele facute in K-BOT | |
| Numar | varchar(255), obligatoriu | |
| Data | date, obligatoriu | |
| Cap | varchar(5), obligatoriu | |
| CCB | varchar(3), obligatoriu | |
| N UN, CreatedAt, UpdatedAt | CreatedAt = DTQ | |

| S | tip | legatura |
|---|---|---|
| IDDispTitlu | int, cheie, auto | |
| IDDisp | int, obligatoriu | H |
| Titlu | varchar(2), obligatoriu | `AVACONT_COMUN.DefaTitlu` |
| Suma | decimal(18,2), obligatoriu | |
| Explicatie | varchar(255) | |
| N IDFXE | int, gol = nelegat, unic | `FX_Extrase` |
| N CreatedAt, UpdatedAt | | |

| T | tip | legatura |
|---|---|---|
| IDDispSub | int, cheie, auto | |
| IdDispTitlu | int, obligatoriu | S |
| IdClsf | int, obligatoriu | `Clasificatii` |
| Clsf | varchar(255) | |
| Valoare | decimal(18,2), obligatoriu | |
| Explicatie | varchar(255) | |
| N CreatedAt, UpdatedAt | | |

Fara chei unice in plus: serverul refuza, cum facea formularul, numarul repetat (pe subunitate si an) si acelasi titlu de doua
ori in aceeasi dispozitie.

## 4. Diferente fata de Access (aprobate 14.12.2026)

| # | Access | K-BOT propus | De ce |
|---|---|---|---|
| 1 | stergere si modificare in cascada H -> S -> T | chei straine simple; serverul sterge T, S, H intr-o singura tranzactie | regula din 03.12.2026 |
| 2 | stergerea unei clasificatii sterge tacut randurile din dispozitii | stergerea este refuzata | aceeasi regula |
| 3 | `IdClsf` = numarul din Access | acelasi nume, numarul din MariaDB (gasit prin `IdClsfAcc` + unitate) | alt sir de numere |
| 4 | unitatea = fisierul | coloana `IdSubunitate` | o singura baza |
| 5 | - | coloana `IdDispAccess` | `IdDisp` se repeta intre fisiere |
| 6 | - | coloana `IDFXE` pe S | legatura cu extrasul |
| 7 | - | cheie straina `Titlu` -> `DefaTitlu` | |
| 8 | DTQ | `CreatedAt`, `UpdatedAt`, `UN` | regula tabelelor noi |
| 9 | Double | decimal(18,2) | ca restul tabelelor `TZ_` |
| 10 | campuri care pot fi goale | obligatorii cele marcate in §3 | formularul le cerea; datele de proba le au |
| 11 | salvarea sterge titlurile si le rescrie | modificare pe loc, ID-urile raman | regula contabila; altfel se pierde legatura cu extrasul |
| 12 | butonul «Curata disp.» (sterge dispozitiile din alt an) | nu se face | era pentru fisierul copiat de la un an la altul |
| 13 | explicatia implicita «... BUNURI SI SERVICII» cu diacritice, din denumirea scurta | denumirea din `AVACONT_COMUN.DefaTitlu` (fara diacritice, fara denumire scurta) | nomenclatorul comun |
| 14 | la inchiderea desfasurarii, explicatia titlului este rescrisa de fiecare data | se completeaza numai daca e goala sau e inca textul implicit | ce scrie operatorul nu se schimba tacut |
| 15 | clasificatiile se aleg dupa capitol + titlu (fisierul = unitatea) | dupa subunitate + sector-sursa + capitol + titlu | o singura baza |
| 16 | capitolul se pune singur din CCB | la fel cand sursa are un singur capitol; cand are mai multe, il alege operatorul | o sursa poate avea mai multe capitole |
| 17 | numarul folosit o data este refuzat in tot fisierul | refuzat in aceeasi subunitate si acelasi an | o singura baza, mai multi ani |

## 5. Legarea de extrase

Legatura salvata: `TZ_Disp_Titlu.IDFXE` -> `FX_Extrase.IDFXE`. Un titlu apare o singura data intr-o dispozitie (acelasi titlu
din nou inseamna alta dispozitie), deci o linie de extras = un titlu; nu trebuie tabel de legatura.

Linia se recunoaste dupa: `NrDoc` = `DB<numar>`; anul; sector-sursa unitatii extrasului (`FX_Extrase_H.IdUnitate`) = CCB
al dispozitiei; titlul din cont (caracterele 10-11). In baza ramane numai cheia. (DISP-04: importul pune pe extras unitatea
sursei, deci nu deosebeste doua subunitati de pe aceeasi sursa; cand doua dispozitii raspund, nu se leaga nimic.)
Suma liniei se ia numai cand o singura parte (debit / credit) are o valoare pozitiva.

Verificarea, dupa **numar / data**:
- dispozitia cu numarul si data liniei exista: se leaga automat, fara mesaj;
- nu exista: mesaj (`KBotMessage`) care ofera prelucrarea ei direct in macheta de adaugare, cu numarul, data, CCB, titlurile
  si totalurile completate; operatorul scrie doar clasificatiile;
- exista, dar titlul liniei lipseste din ea sau suma difera: nu se leaga; mesaj care numeste titlul si cele doua sume;
- numarul exista cu alta data: se intreaba operatorul, cu ambele date in mesaj; la «Da» se leaga, iar data dispozitiei
  nu se schimba.

Dispozitiile se pot scrie si de mana (DISP-07, Adelina 14.12.2026); se leaga cand vine extrasul.

Cand se verifica:
- dupa fiecare descarcare de extrase din K-BOT, si cand nu vine nimic nou: se leaga tot ce se poate (si dispozitiile aduse la
  migrare); mesajul apare numai pentru liniile `DB` aduse de descarcarea aceea si ramase fara dispozitie;
- la salvarea unei dispozitii: se leaga liniile ei sosite deja.

Mai multe dispozitii noi la aceeasi descarcare: un singur mesaj cu toate, apoi pe rand in macheta.
Ce nu se prelucreaza atunci ramane in lista liniilor `DB` nelegate din fereastra dispozitiilor, de unde se poate porni oricand.
Extrasele intrate din ADECHIT (incarcare manuala / e-mail) nu afiseaza mesaj; liniile lor apar in aceeasi lista.
Verificarea ruleaza numai in bazele care au subunitati (contabilitate AVACONT).

Suma desfasurata pe clasificatii trebuie sa fie egala cu suma liniei legate, altfel salvarea este refuzata.
Importul de extrase doar adauga linii, deci legatura nu se pierde la un import nou.

## 6. Server si fereastra

- `PYTHON/routes/avacont/introducere_date/dispozitii/`: lista, citire, salvare, stergere, linii de extras nelegate, legare / dezlegare.
- Importul de extrase (`routes/forexe/extrase.py`) spune ce linii `DB` noi a scris; in client, verificarea porneste din
  `KbotForm.Extrase.vb`, dupa descarcare.
- `KBot.Domain` / `KBot.Api` / `KBot.App` in `Avacont/IntroducereDate/DispozitiiBugetare/`.
- Fereastra, dupa `Disp2020`: lista dispozitiilor (numar, data, suma, stare legatura ca pictograma); antetul; grila titlurilor;
  grila clasificatiilor titlului ales. Grilele stau in panouri redimensionabile. Machetele se stabilesc cu Adelina inainte de cod.
- Ajutor (`0000-NN`).

## 7. Migrare si KBotAdmin

- Pas nou in `AVC.Migrator`, dupa subunitati si clasificatii: un rand Access = un rand in tinta.
  Un rand a carui clasificatie nu se gaseste opreste pasul si este numit. Dupa scriere, pasul leaga dispozitiile migrate de extrasele
  deja descarcate, cu regulile din §5 (DISP-09, Adelina 14.12.2026); liniile cu alta data nu se leaga, le intreaba K-BOT.
- KBotAdmin, pagina «Tabele»: familia `TZ_Disp` in `DbBrowserView.Tree.vb` (AVACONT > Disp > Capitol, Titlu, Articol).
- «Golire date contabile» le goleste deja (prefixul `TZ_`).

## 8. Etapa rapoartelor (nu intra acum)

- Dispozitii bugetare dupa data / dupa numar, cu export Excel (`DispozitiiBugetare`, `DispozitiiBugetare_numar`).
- Disponibil pe clasificatie: dispozitii minus ordonantari (`Fise_Dispozitii`, `Disponibil_Dispozitii`).
- Fisa contului 8062 (`FisaCont_Dispozitii`) si contul 8062 in balanta (`Cont_8062`).
- Listarea desfasurarii unui titlu (`Disp202_R`).
- Creditele pe clasificatie (`ClasificatiiBugetare_Credite`), centralizatorul ordonantarilor (`CentrOrd`),
  numarul si suma dispozitiilor din registre (`CalculDispISJ+/-`).

## 9. De hotarat

1. Hotarat (14.12.2026): numar gasit, dar cu alta data decat in extras -> se intreaba operatorul (§5).
2. Cum apare in extras o retragere de credite: nu se stie inca (in demo nu exista niciuna). Pana se vede una, nu se trateaza.

## 10. Pasi

1. Scriptul SQL pentru `AVACONT_SURSA` (`sql/AVACONT/IntroducereDate/DispozitiiBugetare/`) si familia din KBotAdmin.
2. Pasul din `AVC.Migrator`.
3. Serverul.
4. Domain + API.
5. Fereastra.
6. Legarea de extrase si adaugarea din extras.
7. Ajutorul.

Numerotare: `DISP-nn` pentru toti pasii (Adelina, 14.12.2026).
