# PLAN AV03 - Salarii (etapa 3 AVACONT)

Planul nu tine progres: progresul sta in `docs/worklog/state/KBOT_STATUS_AV.md`.
Sursa: fisa de citire [salarii-state-lunare.md](../access-map/avacont/salarii-state-lunare.md) (SLICE-AV03-01) si
fisa sablonului [sablon-operatii-ocs.md](../access-map/avacont/sablon-operatii-ocs.md). Deciziile operatorului din
24-25.11.2026 sunt in fisa, sectiunea A (marcate DECIS). Tot ce urmeaza e **PROPUNERE** pana o confirma operatorul.

## Scop

Statul de salarii al unei luni, pe subunitate si forma, introdus de mana sau din fisierul Edusal, apoi transformat
in operatii contabile (in transe, cate un document pe fel), plus revizia DDF a angajamentelor de salarii si
ordonantarea platilor pe card. Doi pasi separati: statul, apoi operatiile contabile.

## Ce exista deja si se foloseste

- Sablonul de salarii: `TZ_SablonSalarii` / `TZ_SablonSalariiLinie` (AV01-15), pe subunitate, conturi de baza.
- Tabelele contabile `TZ_Documente` / `TZ_Oper` / `TZ_Debit` / `TZ_Credit` / `TZ_NoteC` (AV02-01), cu `Fel` = ANG / VA /
  PC / PN si `IdSalariiAccess` / `IdxAccess` pastrate pentru migrare.
- Un singur flux de scriere a notelor: `PYTHON/routes/avacont/introducere_date/operatii/NoteC*.py` (`NoteC.salvare`,
  AV08-04); regulile de data / luna inchisa (`NoteC_reguli.py`, AV08-02).
- `Clasificatii.ClsfSal` (coloana generata) pentru recunoasterea clasificatiei din IBAN-ul platitorului.
- Controlul de arbore `AdvancedTreeControl`; DDF (flux 0124) si ORD (`FX_ORD_TBL`) ale K-BOT.

## Date noi (scriptul: `sql/AVACONT/IntroducereDate/Salarii/AV03_02_salarii.sql`, AV03-02)

| Tabel | Ce tine |
|---|---|
| `TZ_Salarii` (cheie `IdSalariiH`) | antetul statului: subunitate, forma (`ClsfF`), luna + an, explicatie, zecimale (0 sau 2, alese pe fiecare stat); `IdSalariiAccess` pentru migrare (statele se aduc din Access, D7) |
| `TZ_Salarii_Stat` (cheie `IdSalarii`) | randurile ANG, unul pe articol de sablon folosit: clasificatie (doar aici), conturi + parteneri + explicatie COPIATE din sablon la incarcare (statul nu se schimba daca sablonul se schimba mai tarziu), suma |
| `TZ_Salarii_Stat_Linii` (cheie `IdSalariiLinie`) | liniile VA / PC / PN sub un rand ANG: linia de sablon, felul, la PC linia VA platita, conturi, parteneri, CM, suma; fara clasificatie (e a randului ANG) |
| `TZ_SalariiEdusal` | detaliile de plata din fisierul Edusal (Access `SalariiED`): numar OP, data, IBAN platitor, CUI / denumire / IBAN beneficiar, suma, explicatie, clasificatie, linia PC platita (platile vechi din Access fara linie PC: doar cheia antetului) |
| `TZ_SalariiEdusalLegatura` | legaturile tinute minte linie Edusal <-> linie de sablon (linia se recunoaste la import dupa clasificatie + explicatia liniei + IBAN beneficiar; se salveaza cu FK spre subunitate, clasificatie si linia de sablon), ca luna urmatoare sa vina completata |
| `AVACONT_COMUN.TZ_SalariiCuvinteCheie` | aceleasi pentru toate unitatile (D6): cuvantul si felul liniei pe care il da |

Operatiile contabile NU au tabel nou: o operatie ANG tine cheia randului ANG (`TZ_Oper.IdSalarii`), o operatie VA / PC / PN
tine cheia liniei (`TZ_Oper.IdSalariiLinie`); documentul tine cheia antetului (`TZ_Documente.IdSalariiH`). Suma deja
inregistrata = suma operatiilor cu acea cheie. Angajamentele de salarii NU au tabel nou: coloana existenta
`FX_Angajamente.Salarii` (D2). Tabelele de lucru din Access raman in memorie.

## Sub-felii propuse (ordinea de lucru)

| Sub-felie | Continut |
|---|---|
| AV03-01 | fisa de citire + acest plan (fara cod) |
| AV03-02 | datele: DDL pentru tabelele de mai sus + legaturile operatie -> rand ANG / linie |
| AV03-03 | serverul statului (`/api/avacont/salarii/*`): incarcarea din sablon, calculul (doar pe server), salvarea intr-o tranzactie cu modificarea operatiilor deja generate. Regulile: «ca in Access», cu diferentele din fisa, A2 |
| AV03-04 | pagina «Salarii» in fereastra `OperatiiSabloane` (decis 25.11.2026): grila cu doar suma editabila, calculul cerut serverului, totalurile si avertismentele primite, «Zecimale» ale statului, explicatia ca in Access (cel mult 8 caractere, litere mari, implicit «SALARII»); ajutor |
| AV03-05 | importul Edusal: XML F1129 intai, apoi XLS si CSV; CUI, clasificatie negasita = oprire cu mesaj, orice eroare afisata; cuvinte cheie editabile; fereastra de asociere cu legaturile tinute minte; `TZ_SalariiEdusal`; o plata fara linie PC nu se salveaza (mesaj); ajutor |
| AV03-06 | arborele statelor (`AdvancedTreeControl`) + generarea operatiilor contabile in transe prin `NoteC.salvare`: suma deja inregistrata / de generat acum, un document pe fel, bifele pe fel, ordonantare la numerar pe randul `770`, an anterior = doar plati; ajutor |
| AV03-07 | bifa «Angajament Salarii» in ribbon-ul ferestrei principale K-BOT (ca asocierea partenerilor), scrie `FX_Angajamente.Salarii`; legatura stat -> angajamente prin `FX_Indicatori`; ajutor |
| AV03-08 | revizia DDF generata din stat - AMANAT: felul nu e hotarat (D3); fluxul 0124 nu se atinge fara operator |
| AV03-09 | ordonantarea platilor pe card din stat, pe ordonantarea K-BOT - AMANAT: felul nu e hotarat (D4) |
| AV03-10 | migrarea statelor din Access (decis: se aduc), in AVC.Migrator; vezi «Migrarea» mai jos |

Dupa etapa: legarea platilor din Edusal cu Extrasele (potrivire dupa IBAN beneficiar + suma + numar OP; legatura salvata cu FK spre randul Edusal si randul de extras), ca sa se vada daca
s-a platit tot (cererea operatorului, 25.11.2026).

## Migrarea (AV03-10): ce cere si ce s-a vazut in date

Legatura din Access: `Oper.IDX` = id-ul randului de SABLON (nu al randului de stat), impreuna cu `Documente.IDSalarii`
si `Fel`. AVC.Migrator aduce deja `TZ_Oper.Fel` + `IdxAccess` si `TZ_Documente.IdSalariiAccess`, fara cheile noi.
Pe `baza2026.accdb`: 417 operatii de salarii, toate cu `Fel` egal pe document si operatie, cu `IDX`, cu rand de stat
corespunzator; un rand de sablon apare o singura data intr-un stat.

Ordinea in `AvcCatalog`: ... «Sabloane de salarii» -> «State de salarii» -> «Operatii» -> ... Toate intr-o singura rulare
«golire + migrare de la inceput» (o singura tranzactie).

1. Pasul sablonului tine in memorie corespondenta (unitate, fel, id Access) -> `IdArticol` / `IdLinie` (sablonul nu
   are coloane cu id Access si nu se adauga). Un articol existent deja in tinta nu intra in corespondenta.
2. Pasul statelor scrie `TZ_Salarii` (cu `IdUnitateAccess` + `IdSalariiAccess`), randurile ANG (`IdxAccess` = `IDS`),
   apoi liniile VA, apoi PC si PN (`IdxAccess` = `IDVA` / `IDPC` / `IDPN`), apoi `SalariiED`. Clasificatiile,
   conturile compuse si partenerii se rezolva ca la operatii (cod, apoi cod fiscal, apoi partener adaugat, spus).
   `ClsfF` = capitolul + forma (65.01 + 04.02 = 650402). `EsteCM` si `Ordine` nu exista pe randul de stat: vin din
   randul de sablon Access (de acolo citeste si Access `CM`; PN = fara CM).
   Blocant, cu randul numit: rand fara rand de sablon migrat (ascuns, lasat pe dinafara), fara antet sau fara rand ANG,
   clasificatie / cont / partener negasit, linie fara suma, suma cu mai mult de doua zecimale, rand dublat, linie PC / PN
   cu alta clasificatie decat ANG, PC care plateste un VA absent, plata EDUSAL care contrazice linia ei PC, antet
   incomplet. Un stat existent deja in tinta ramane neschimbat.
3. Pasul operatiilor cauta prin chei in ce a scris pasul statelor (aceeasi tranzactie): document -> `IdSalariiH` dupa
   (unitate, `Documente.IDSalarii`); ANG -> `IdSalarii`, VA / PC / PN -> `IdSalariiLinie` dupa (unitate, stat, fel,
   `IDX`). Operatiile VA raman fara clasificatie (ca in Access). Celelalte operatii raman cu cheile goale.
4. Blocant: o operatie de salarii fara stat sau fara rand de stat, ori cu alt fel decat documentul; un document de
   salarii al carui stat nu se aduce. Nicio operatie de salarii nu se scrie fara cheie.

Hotarat (operator, 26.11.2026):
- Pot exista plati Edusal vechi fara linie PC in stat (`baza2026.accdb`: 4 din 99, statul 272, `IDPC` 98, 122, 126,
  1020; 17.835 lei). Se aduc asa cum sunt: cu cheia antetului (`TZ_SalariiEdusal.IdSalariiH`), fara linie. Nu se
  creeaza nicio linie. De acum, in K-BOT, o plata fara linie PC nu se salveaza.
- Nimic inventat: randurile de stat migrate iau TOATE valorile din randul Access (niciodata din sablonul K-BOT); ce e
  gol in Access ramane gol (2 randuri ANG fara suma, statele 268 si 270: `Suma` ramane goala); `CreatedAt` = `DTQ`,
  gol daca `DTQ` e gol.

Sabloanele au aceleasi reguli peste tot (debitul unui VA = creditul articolului; calculele statului: fisa, A2). In
AVC.Migrator, pentru 10.03.06:
- exista DATE pe 10.03.06 (randuri `Salarii` / `SalariiVA` / `SalariiPC` / `SalariiPN` / `SalariiED` ale articolului sau
  operatii de salarii cu `IDX` al liniilor lui) -> constatare blocanta, migrarea se opreste;
- exista DOAR sablonul -> avertisment cu liniile lasate; se aduc angajamentul, «Concedii din FNUASS» si «plata
  concediu medical» (VA / PC cu debit = creditul articolului); celelalte VA si platile lor nu se porteaza.
In `baza2026.accdb`: sablonul exista (IDS 16), 0 randuri de stat si 0 operatii -> avertisment; raman afara 7 VA si 7 PC.
Hotarat (operator, 26.11.2026): salvarea sablonului pe server nu mai inlocuieste debitul unui VA; cand nu e creditul
articolului, REFUZA salvarea si numeste linia (nimic din ce a scris operatorul nu se schimba fara mesaj) (AV01-19).

## Primeste orice rand din Access (hotarat 26.11.2026; se codeaza doar cand spune operatorul)

Fiecare rand de sablon si de stat din Access intra ca rand de sine statator, recunoscut numai dupa numarul lui din
Access impreuna cu unitatea. Nimic nu se cauta dupa nume; nimic identic nu se sare, nu se uneste, nu se refuza.
Datele probabil nu se mai migreaza (`PLAN_AV_MIGRARE_CONFIGURARI.md`): ce priveste randurile de stat aduse din Access si
legaturile lor (punctul 7) conteaza numai daca se mai migreaza.

1. Sabloanele pastreaza numerele din Access: `TZ_SablonSalarii` (unitate + `IDS`), `TZ_SablonSalariiLinie` (`IDVA` /
   `IDPC` / `IDPN`), `TZ_SablonOperatii` (unitate + `IDA`), `TZ_SablonOperatiiLinie` (cheia liniei, `DefaNote.ID`). «Exista deja» si
   legarea statului se fac dupa ele.
2. Randurile de stat pastreaza si numarul propriu (`IdAngajament`, `IdRetinere`, `IdPlataC`, `IdPlataN`); dispar cheile
   unice «un articol o data pe stat», «o linie de sablon o data sub un rand ANG» si cele doua pe numarul de sablon.
3. Migratorul nu mai lasa pe dinafara articole cu aceeasi clasificatie si nume, nu mai pastreaza doar primul sablon
   de operatii identic, nu mai refuza un rand de sablon repetat intr-un stat.
4. Doua linii de aceeasi forma intr-un sablon de operatii sunt primite de baza si de migrare (dispare cheia
   `UK_TZ_SablonOperatiiLinie_Forma`).
5. Salvarea sablonului si facturile / platile refuza in continuare doua linii pe aceeasi forma (operator, 27.11.2026:
   «ramane refuzat»).
6. Raman: cel mult o linie «CM» pe fel; o operatie = un ordin de plata.

7. `Oper.IDX` arata spre randul de SABLON. Cand acelasi rand de sablon e de doua ori in acelasi stat, randurile se
   primesc, dar daca o operatie arata spre el, migrarea se opreste si numeste operatia si randurile (hotarat
   26.11.2026: «Opreste si arata-mi»). La fel, fara alegere, pentru celelalte legaturi care trec prin randul de
   sablon: linie -> rand ANG (`IDD`), PC -> VA (`IDVAA`), plata EDUSAL -> PC (`IDPC`).

Verificat 26.11.2026 in date: in
`baza2026_LOCAL` sablonul 324 («compensare united west/bing go solution», tip A, doua linii pe 04.02 cu aceeasi
clasificatie) are 44 de operatii, 22 pe linie, fiecare cu un singur debit si un singur credit, in documentul ei. La
sabloanele de facturi si plati (`Fel` E / P) niciunul dintre cele doua fisiere nu are doua linii pe aceeasi forma; dupa cod
(`SAV_Oper_EV` / `SAV_Oper_PL`, `IdOperatie` cheie primara, rulate cu `dbFailOnError`) salvarea Access ar esua (nevazut
rulat).

### Chei Access care nu se pastreaza (verificat 26.11.2026 pe `baza2026_ISJ`; in plus fata de punctele 1-2, de hotarat)

- `Oper.IDA` (sablonul folosit de operatie): 74 din 530 de operatii il au; `TZ_Oper.IdSablon` ramane gol.
- Plata EDUSAL veche fara linie PC (4): `IDD`, `IDVA`, `IDPC` nu au unde sta.
- Pastrate: `NoteC.NumarNC`, `Documente.IdDocument`, `Oper.IdOperatie`, `SalariiH.IdSalarii`, `SalariiED.IDSALEDU`,
  `OPuri.IDOP`, `OPME.IDOPME`, `PlatiFacturi.ID`, `PlanCont.SimbolCont` (identic cu simbolul compus),
  `Parteneri.CodPartener`, `Jurnale.CodJurnal`. Fara cheie in Access: `Debit`, `Credit`, `ParteneriSI`.
- Anul, conturile, jurnalele si partenerii: vezi `PLAN_AV_MIGRARE_CONFIGURARI.md`.

## In afara planului

8067 / angajament legal / «Data FX», `NrAng` / `NrOpe`, butonul «?» cu `Expl_Salarii`, limita de 6 documente,
id-uri cu `DMax`. Partenerul «XXX» nu exista la salarii (doar la operatii diverse).

## Regula de salvare

Nimic nu ajunge in baza fara validare prin cheie (FK / PK): fiecare tabel nou de mai sus are chei straine spre ce
foloseste (subunitate, clasificatie, linie de sablon, rand de stat, operatie, rand de extras). Potrivirea la import sau
la verificare poate folosi text si valori; rezultatul ei se salveaza doar ca chei.

NIMIC INVENTAT (operator, 26.11.2026, criteriu blocant): in contabilitate nu se adauga date care nu exista in sursa -
nici randuri puse ca sa iasa o cheie, nici 0 sau text scris in locul unei valori goale. Cand datele reale nu incap in
tabel, se schimba tabelul sau se intreaba operatorul.

## Intrebari care blocheaza sub-felii

Lista completa: fisa, sectiunea D. Rezolvate D1, D2, D5, D6, D7, D8, D9. Amanate (felul nu e hotarat): D3 -> AV03-08,
D4 -> AV03-09. AV03-02..07 si AV03-10 nu mai asteapta nicio intrebare.
