# Fisa de citire: Salarii - statele lunare (etapa 3, SLICE-AV03-01)

Ce trebuie sa supravietuiasca din fluxul de salarii din Access, ce se arunca, ce a mers prost, ce a hotarat
operatorul. Document de specificatie, fara cod. Analiza 24-25.11.2026.

Tot ce scrie aici e citit intr-un fisier numit (cod Access sau date). Ce nu e inca hotarat e in sectiunea D, ca intrebare.
NIMIC INVENTAT (operator, 26.11.2026, criteriu blocant): in contabilitate nu se adauga date care nu exista in sursa -
nici randuri puse ca sa iasa o cheie, nici 0 sau text scris in locul unei valori goale. Cand datele reale nu incap in
tabel, se schimba tabelul sau se intreaba operatorul.

Regula operatorului (25.11.2026): NIMIC nu ajunge in baza de date fara sa fie validat prin cheie (FK / PK). Potrivirea
la import sau la verificare (dupa text, dupa valori) e permisa; ce se SALVEAZA se leaga doar prin chei.
Prescurtari: RE = `Surse/RawExport` (exportul din 06.10.2026, MAI NOU decat `AVACONT/EXPORT_VBA`, din care s-a
scris fisa OCS; diferentele dintre ele la `Salarii2015` sunt doar de tema, logica e aceeasi - VERIFICAT prin diff);
PROG = `C:\AVACONT\Avacont.accdb` (fisierul de program; tine tabelul `~SQL`); DATE = `RE/baza2026.accdb` (tabelele).
Ambele `.accdb` au fost citite pe o COPIE, prin ACE.OLEDB, originalele neatinse.

Legatura cu sablonul: [sablon-operatii-ocs.md](sablon-operatii-ocs.md) (VA = Retineri, PC = Viramente,
PN = Plati cu numerar, articolul = Angajament) si tabelele K-BOT `TZ_SablonSalarii` / `TZ_SablonSalariiLinie` (AV01-15).

## 0. Cele trei ferestre si ordinea lor

| Pas | Formular Access | Ce face |
|---|---|---|
| 1 | `Salarii2015` «Adaugare / Modificare salarii» | introducerea statului unei luni (sume pe rand de sablon); salveaza STATUL, nu face note contabile |
| 1b | `LA_STAT` + `Salarii2026` + `mdl_Import_EDUSAL` | statul nou din fisierul Edusal (XLS / CSV / XML F1129), in loc de introducerea de mana |
| 2 | `Salarii2019` «Gestionare state salarii» + `SalariiSavDoc2019` | arborele statelor si generarea operatiilor contabile, in transe, cate un document pe fel |

DECIS (operator, 25.11.2026): statul si operatiile contabile raman DOI PASI separati.

## 1. Salarii2015 - introducerea statului (VERIFICAT: RE/Forms/Salarii2015.txt, tmpSalarii*.txt, queries)

Deschidere: refuza daca niciun capitol din `Clasificatii` nu are sablon (`DefaSalarii.Cap`, mesaj 10376). Trei moduri
(`OpenArgs`): direct; `M1` = modificare ceruta din Salarii2019; `AD2019` = adaugare ceruta din Salarii2019.

Alegeri: Capitol -> Forma (subcapitol) -> Stat (luna existenta sau «+ Adauga», care deschide `LA_STAT`).
In K-BOT capitolul il da subunitatea (decizie AV01), deci alegerea Capitol dispare.

«Incarca stat» umple tabelul de lucru `TmpSalariiX`:
- stat nou: din sablon (`Salarii_Nou_Ang` + `Salarii_Nou_EvPcPn`); conturile se compun cu
  `MakeCont(baza, Cap, Forma, Art)`;
- stat existent: statul salvat (`Incarca_Salarii_2022`) + randurile de sablon adaugate intre timp (`...2022N`);
- din Edusal: deschide `Salarii2026` (sectiunea 3).

Grile: sus articolele (ANG); jos randurile articolului curent pe fel: Retineri (VA), Viramente (PC), Numerar (PN).
Pentru articolele 10.03.xx se deschide pagina Viramente, altfel Retineri (`tmpSalarii.Form_Current`).

Calculele (`tmpSalarii`, `tmpSalariiS1`, `tmpSalariiS2` - `Valoare_AfterUpdate`). «PC de rest» = viramentul cu contul
si partenerul de debit = contul si partenerul de CREDIT al articolului:
- suma unei retineri -> viramentul ei (`IDVAA`) primeste aceeasi suma; PC de rest = articol - retinerile al caror debit
  e creditul articolului - numerarul cu acel debit. Retinerile cu ALT debit nu scad restul;
- suma articolului -> PC de rest = articol - TOATE retinerile articolului (fara filtru pe debit, vezi C12);
- numerar: cel mult articol - retineri (mesaj 10454); aceeasi suma intra in toate randurile PN goale, restul pe card
  (scade toate retinerile, vezi C12);
- suma tuturor retinerilor articolului nu poate depasi articolul («Valoare introdusa este prea mare!», vezi C13);
  totalul afisat sub grila Retineri sare randurile CM (`=Sum(IIf([cm],0,[Valoare]))`);
- caseta de total a articolului = toate viramentele articolului + numerarul cu debit = creditul articolului;
  diferenta fata de articol e semnalata («ANG<>PLATA», `Expl_Salarii`);
- singurele reguli de corespondenta semnalate: PC legat de o retinere are debitul = creditul retinerii si aceeasi suma.
  NU exista nicio regula «debitul retinerii = creditul articolului»;
- un rand inregistrat pe mai multe operatii nu se mai modifica (10417); golirea unei sume deja inregistrate in
  contabilitate cere confirmare (10455).

### Articolul 10.03.06 (contributii pentru concedii si indemnizatii) - caz special (operator, 26.11.2026)

Articol: 6450500 -> 4310700 / 006. Are doua feluri de retineri (VERIFICAT: `DefaSalarii*`, `baza2026.accdb`, IDS 16):
- `IDVA` 1015 «Concedii din FNUASS»: 4310700 / 006 -> 4210000 / 001. Debitul e creditul articolului: scade restul;
  nu are virament propriu;
- `IDVA` 1016-1022 (impozit, sanatate, somaj, CAR, popriri, asigurari sociale, sindicat pe CM): DEBIT 4210000 / 001
  -> contul fiecareia; fiecare are viramentul ei (`IDPC` 1027, 1029-1034) spre 7700000. Nu scad restul articolului;
- `IDPC` 1028 «plata concediu medical»: 4310700 / 006 -> 7700000 = PC de rest = articol - 1015.
In articol nu exista virament care sa plateasca din 4210000.
In editorul sablonului (`DefaSalariiVA.Form_BeforeInsert`) debitul unei retineri noi = creditul articolului doar ca
VALOARE PROPUSA, campul ramane editabil; copierea retinerilor intre articole (`OCS`) il forteaza. Edusal: pentru
10.03.06 liniile sunt doar viramente (retineri doar la 10.01 si 10.03.08), deci retinerile se tasteaza.
In datele verificate niciun stat nu foloseste articolul: fluxul e verificat in cod si sablon, nu pe state salvate.

DECIS (26.11.2026): daca migrarea gaseste DATE pe 10.03.06 (randuri de stat sau operatii de salarii), se opreste si
se vede intai cum au lucrat. Daca exista DOAR sablonul, avertisment si se aduce numai partea normala: angajamentul,
«Concedii din FNUASS» si «plata concediu medical»; restul liniilor (cele pe 421 si platile lor) nu se porteaza.

«Zecimale» (`Zec2`): rotunjeste toate sumele la 0 sau 2 zecimale; doar la stat nou. DECIS (26.11.2026): se alege pe fiecare stat (`TZ_Salarii.Zecimale`), ca in Access; exista si setarea pe subunitate din AV01 (`TZ_Subunitati.ZecimaleSalarii`).

«Salveaza stat» (o tranzactie): sterge si rescrie `Salarii` / `SalariiVA` / `SalariiPC` / `SalariiPN`; antetul
`SalariiH` doar la stat nou; la modificare actualizeaza sumele operatiilor contabile deja generate (Debit, Credit,
Cont8067), sterge operatiile aduse la 0 si documentele ramase goale; mesaj 10442 daca au ramas randuri cu suma dar
fara operatie.

## 2. Salarii2019 + SalariiSavDoc2019 - generarea operatiilor contabile

VERIFICAT: RE/Forms/Salarii2019.txt, SalariiSavDoc2019.txt, tmp_CSAV_Sal_nou.txt, RE/queries/Salarii2021.sql,
PROG `~SQL` ID 20001-20008, RE/Modules/mdl_Popup2022.bas.txt (`Popup_Salarii_2024`, `GenDDF2026`).

Arbore: Forma -> Luna -> Stat; sub fiecare stat frunzele Angajamente, Retineri, Card, Numerar (Numerar doar daca
exista). Iconita compara suma din stat cu suma deja inregistrata in contabilitate: albastru = nimic, verde = tot,
portocaliu = partial, rosu = diferente. Textul statului e rosu cand Angajamente - Card - Numerar <> 0.
DECIS (25.11.2026): arborele NOSTRU (`AdvancedTreeControl`), nu un port al `clsTreeView`.

Grila documentului nou (`~SQL` `ANG_Nou` / `VA_Nou` / `PC_Nou` / `PN_Nou`), pe fiecare rand din stat:
- **suma deja inregistrata** = suma din debitul operatiilor existente ale randului (`Oper.IDX` = id-ul randului de
  SABLON: `IDS` la ANG, `IDVA`, `IDPC`, `IDPN`) in documentele de acelasi fel ale aceluiasi stat;
- **de generat acum** = suma din stat - suma deja inregistrata; randurile inregistrate complet nu mai apar; nici cele
  fara cont debit sau credit;
- operatorul bifeaza randurile; «de generat acum» se poate micsora => un stat se inregistreaza IN TRANSE, in mai
  multe documente (Access: maxim 6 pe stat si fel, doar pentru ca fereastra avea 6 butoane).
- Grila documentului existent (`~SQL` `ANG` / `VA` / `PC` / `PN`): operatiile acelui document, citite din note.

Document (`SalariiSavDoc2019`): Numar N.C., Numar document, Data, Fel, Jurnal, Compartiment - toate obligatorii.
Se scrie un document pe fel (`Documente.Fel` = ANG / VA / PC / PN) si cate o operatie pe rand bifat
(`Oper.Tip = 10`, `Oper.Fel` = felul, `Oper.IDX` = id-ul randului de sablon), suma = «de generat acum»; operatiile VA
  nu au clasificatie (`~SQL` `VA_Nou` nu o ia; pe `baza2026.accdb`: 135 din 135):
- ANG: Angajament + Propunere; VA: nimic; PC: Ordonantare;
- PN: Ordonantare doar pe randul cu contul de credit `770...` (ridicarea din trezorerie) - regula din `~SQL` `PN_Nou`.
La modificarea unui document: se sterge si se scrie din nou. Totul intr-o tranzactie. Conturile si partenerii se
verifica inainte, cu lista completa a celor lipsa (mesajele 80 / 81).

Reguli de pastrat: data in anul de lucru; nimic in luna inchisa (in K-BOT: regula AV08-02); la un stat din anul
anterior se pot adauga doar plati (Card / Numerar).

Meniul pe frunza Angajamente: «Genereaza Document Fundamentare» / «Genereaza Revizie Noua» (`GenDDF2026`): ia
`SalariiH.CodAngajament`, pregateste o revizie noua a DDF-ului («Stat Salarii Luna MM/AAAA») cu suma lunii adunata
peste reviziile anterioare pe fiecare clasificatie / indicator (sectiunea A: precedent + curent; sectiunea B: credite
de angajament si bugetare, anterior + curent) si deschide fereastra DDF din Access. Operator: in Access nu era dus la
capat. Meniul pe frunza Card: «Genereaza Document Ordonantare» cheama `GenOrd2026`, care NU EXISTA nicaieri.

## 3. Salarii2026 + importul Edusal

VERIFICAT: RE/Modules/mdl_Import_EDUSAL.bas.txt, RE/Forms/Salarii2026*.txt, LA_STAT.txt,
RE/queries/Salarii_EDUSAL_FINAL.sql, Salarii_SAV_CARD.sql, `mdl_Popup2022` (`Popup_STAT_LA`, `STAT_LA`).

Intrare: in `LA_STAT` meniul «Adauga stat manual» / «Incarca din EDUSAL»; se alege fisierul.
- XLS: «Situatie centralizatoare privind plata salariilor (Anexa 3)», recunoscuta dupa textul din AC2;
- CSV;
- XML: declaratia ANAF **F1129** (ordin de plata multiplu, namespace `mfp:anaf:dgti:f1129:declaratie:v1`), randuri
  `rand_op` cu `nr_op`, `cui_beneficiar`, `den_beneficiar`, `iban_beneficiar`, `iban_platitor`, `suma_op`,
  `explicatii`. Edusal o scoate inainte de plata. DECIS: toate trei formatele, XML este cel principal.

Clasificatia se gaseste dupa 12 caractere din IBAN-ul platitorului (`Clasificatii.ClsfSal`; coloana exista deja in
MariaDB, generata). Randurile se grupeaza pe clasificatie + explicatie; felul se ghiceste din text: «card pentru
luna» = card, «numerar pentru luna» = numerar, fara «Plat» = retinere.

Fereastra de asociere: arbore cu liniile Edusal pe clasificatie; operatorul leaga fiecare linie de randurile
sablonului (retineri / viramente / numerar), cu sume; culori: negru ok, albastru lipseste plata, verde lipseste
evidentierea, rosu ambele. «Continua» construieste randurile statului si revine in Salarii2015. La salvarea
statului, detaliile de plata (beneficiar, IBAN, suma, numar OP) se scriu in `SalariiED` (99 de randuri in DATE).

## A. Reguli de afaceri de pastrat

A1. Statul = sume pe randurile sablonului; conturile, partenerii si explicatia vin din sablon si DOAR SE AFISEAZA;
    singura casuta editabila este suma (DECIS 25.11.2026).
A2. Statul se face CA IN ACCESS (DECIS 29.11.2026, inlocuieste regula pe cont si partener din 26.11); difera numai:
    - cont: cel impartit pe clasificatie, altfel cel simplu, altfel eroare pe rand (inactiv = lipsa);
    - statul nou se filtreaza ca statul existent; calculul sta doar pe server;
    - legaturile vin din sablon (IDS, IDLVA); contul alege numai PC-ul «de rest» (debitul = creditul ANG);
    - PC de rest = ANG - VA - PN, si cand se scrie ANG; doar in articolul curent;
    - PN: aceeasi suma pe toate randurile, socotita o data; peste limita = 0 pe toate;
    - peste orice PC se poate scrie, cu avertisment; ANG fara VA are exact un PC;
    - la modificare: explicatia se salveaza; schimbari intre timp = refuz; rand cu mai multe operatii nu se schimba nici
      prin calcul; modificarea sumei unei operatii cere confirmare (cu 2 zecimale comparate la ban, altfel la leu);
      golire sau 0 (orice fel): operatia se sterge, cu intrebare; intrebarile se pun la schimbarea randului, nu la salvare; ANG ramas fara linii isi pierde si operatia; luna inchisa, plata
      sau ordonantare = refuz; se sterg doar documentele goale ale statului.
A3. Un ANG cu suma fara nicio linie cu suma pe clasificatia lui nu se salveaza, fara mesaj, ca in Access (DECIS
    29.11.2026; retrage mesajul de eroare din 25.11). VA / PC / PN cu suma si ANG gol = refuz.
A4. Suma deja inregistrata / de generat acum (sectiunea 2), inregistrare in transe, un document pe fel.
A5. Felurile ANG / VA / PC / PN si bifele lor (sectiunea 2); ordonantarea la numerar = randul cu credit `770`.
A6. Numerar: in sablon 3 randuri pe articol, aceeasi suma pe toate: 7700000 -> 5810101 (ridicare din trezorerie),
    5810101 -> 5310101 (intrare in casa), 5310101 -> 4210000 / 4230000 (plata). VERIFICAT pe DATE (`DefaSalariiPN`).
    DECIS (25.11.2026): numerarul are MEREU aceste trei randuri.
A7. Partenerul de pe randurile de salarii: doar FIX sau niciunul. DECIS: «XXX» (partenerul operatiei) exista DOAR
    la operatii diverse.
A8. Importul Edusal: verificarea CUI-ului unitatii; o clasificatie negasita OPRESTE tot importul cu mesaj; orice
    eroare se afiseaza (DECIS). Data din fisier nu conteaza pentru stat: data se pune la generarea operatiilor.
A9. Cuvintele cheie care dau felul liniei Edusal raman, dar EDITABILE de utilizator (DECIS).
A10. Legaturile linie Edusal <-> rand de sablon se PASTREAZA, ca luna urmatoare sa vina completate; utilizatorul le
    poate reface (DECIS).
A11. `SalariiED` se PASTREAZA in baza (DECIS); pasul urmator dupa port: legarea platilor Edusal cu Extrasele, ca sa se
    vada daca s-a platit tot. Potrivirea: IBAN beneficiar + suma + numar OP (toate din F1129); legatura gasita se
    SALVEAZA ca chei (rand Edusal -> rand de extras, FK).
A12. Angajamentele de salarii: NU un singur `CodAngajament` pe stat (prost in Access). Utilizatorul marcheaza unul sau
    mai multe angajamente FOREXE (`FX_Angajamente`) ca angajamente de salarii; legatura cu statul se face prin
    `FX_Indicatori` (tine clasificatiile) (DECIS). Marcarea: pe subunitate, din fereastra principala K-BOT, cu o bifa
    «Angajament Salarii» in partea dreapta a ribbon-ului, la fel ca asocierea partenerilor (`SumarPartnersForm`); se
    scrie in coloana existenta `FX_Angajamente.Salarii` (`tinyint(1)`, VERIFICAT in `MariaDB_Schema/000_DEMO.sql`) (DECIS 25.11.2026).
A13. Din stat K-BOT TREBUIE sa genereze revizia DDF si ordonantarea platilor pe card - ambele OBLIGATORII, prin
    fluxurile DDF / ORD proprii K-BOT (DECIS).

## B. Mecanisme Access care se arunca

B1. Tabelele de lucru `TmpSalariiX`, `tmp_CSAV`, `tmpSavSal`, `tmp_Salarii2021`, `tmpEdu`, `tmpEduXml`, `tmpEDUSAL`,
    `tmpEDUSAL_D` / `_VA` / `_PC` / `_PN`: in memorie (DECIS: ce nu trebuie pastrat sta in memorie).
B2. Parametri cititi din formulare (`[forms]![Salarii2015]!...`), interogari tinute ca date in `~SQL`.
B3. Indicatori text `A/V/C/N`, butoanele Doc1..Doc6 (limita de 6 documente), colorarea din `Expl_Salarii` si
    butonul «?» (DECIS: nu mai trebuie), butonul de dezvoltare `Command81`.
B4. Tot ce tine de 8067 / angajament legal (ALG, «Data FX»), `NrAng` / `NrOpe` (regula AVACONT 23.10.2026).
B5. Id-uri calculate cu `DMax + 1` (`IdSalarii`, `ObtineIDURI`): pe server, numerotare automata.

## C. Defecte gasite in Access

| # | Unde | Ce |
|---|---|---|
| C1 | `Salarii2015.SavStat_Click` | `DELETE FROM Documente WHERE IdDocument Not In (SELECT IdDocument FROM Oper)` sterge TOATE documentele fara operatii din baza, nu doar ale statului |
| C2 | `Salarii2015.SavStat_Click` | la modificare `SalariiH` nu se rescrie: explicatia schimbata se pierde |
| C3 | `Salarii_SAV_ANG` | articolul fara randuri de detaliu dispare fara mesaj (vezi A3) |
| C4 | `tmpSalarii.Valoare_AfterUpdate` | viramentul de rest se calculeaza fara filtru pe articol (`WHERE ContD Like .. AND PartD Like .. AND Tbl='C'`); aici formula ignora numerarul, in grila Retineri il scade |
| C5 | `Salarii_Nou_Ang` vs `Incarca_Salarii_2022N` | statul nou ia sablonul fara filtre (alte capitole, randuri ascunse, articole fara clasificatie sau fara virament); statul existent are toate filtrele |
| C6 | `Salarii2015.Add_Click` | pe ramura cu `IdSalarii` gol, `DLookup` primeste criteriul `IdSalarii=` fara valoare -> eroare. Drumul, citit in cod: «+ Adauga» in combo (`LA_BeforeUpdate` goleste `IdSalarii`), `LA_STAT` inchis cu «Iesire» (`Iesire_Click` doar inchide, nu completeaza nimic), apoi «Incarca stat» |
| C7 | `Salarii2026.Actualizeaza_Numarer` | la importul Edusal, cand se scrie suma de numerar, codul citeste randurile de numerar ale articolului (`SELECT * FROM DefaSalariiPN WHERE IDD=.. AND Articol<>'-1'`) si opreste cu «Config. pentru numerar nu este corecta! Modifica in Sablon Salarii mai intai!» daca NU sunt exact 2. Sablonul are 3 (A6), deci verificarea e gresita; trece doar cand `Articol` e gol pe unul din randuri (un rand cu `Articol` gol nu e numarat), iar atunci suma ajunge doar pe celelalte 2. Pe DATE: articolele 4, 19, 20, 22 au un rand cu `Articol` gol, articolele 1 si 6 au `0` pe toate trei -> eroare. VERIFICAT in cod si pe DATE, nevazut pe ecran. In K-BOT: verificarea devine «exact 3 randuri», suma pe toate trei |
| C8 | `mdl_Import_EDUSAL` XLS | verificarea CUI-ului unitatii comentata; clasificatie negasita = `Stop`. Operatorul: verificarea CUI la XML a refacut-o deja in Access |
| C9 | `mdl_Import_EDUSAL` XML | data documentului nu se salveaza (rezultatul `ParseDataZZLLAAAA` e aruncat) - irelevant pentru stat (A8); randurile neclasificate sunt sarite si importul continua; orice alta eroare e inghitita |
| C10 | `Salarii2019`, `tmpSalariiS1`, `SalariiSavDoc2019` | mesaje directe `MsgBox` (unul de succes cu iconita de eroare); in K-BOT prin `KBotMessage` |
| C11 | meniul Card | `GenOrd2026` nu exista: butonul da eroare |
| C12 | `tmpSalarii.Valoare_AfterUpdate`, `tmpSalariiS2.Valoare_AfterUpdate` | la scrierea sumei articolului sau a numerarului, PC de rest scade TOATE retinerile, desi la scrierea unei retineri scade doar pe cele cu debit = creditul articolului: la 10.03.06 rezultatul difera |
| C13 | `tmpSalariiS1.Valoare_BeforeUpdate` | limita «retineri <= articol» aduna si retinerile cu alt debit; la 10.03.06 (suma din FNUASS + retinerile din ea) poate opri valori corecte |
| C14 | caseta de total (`tmpSalarii.TotalPlati`) | la 10.03.06 totalul = articol - 1015 + retinerile 1016-1022, deci difera de articol cu netul ramas in 421 si apare avertismentul «ANG<>PLATA» |

## D. Intrebari deschise

1. REZOLVAT (25.11.2026): statul este o PAGINA «Salarii» in fereastra `OperatiiSabloane` (langa «Operatii diverse»
   si «Facturi si plati»), nu fereastra proprie.
2. REZOLVAT (25.11.2026): vezi A12 (pe subunitate, bifa «Angajament Salarii» in ribbon, coloana `FX_Angajamente.Salarii`).
3. AMANAT (25.11.2026, operatorul: «nu mi-e clar inca cum va fi»). Revizia DDF din stat (A13): fluxul DDF 0124 e cel dictat de operator si nu se schimba fara intrebare - cum intra
   statul in el (ce sectiuni, cine semneaza)?
4. AMANAT (25.11.2026, operatorul: va folosi ordonantarea K-BOT, felul ramane de vazut). Ordonantarea pentru Card (A13): pe ORD-ul K-BOT (`FX_ORD_TBL`)? Una pe stat sau una pe document de plata?
5. REZOLVAT (25.11.2026): randurile CM se deosebesc DOAR prin faptul ca nu intra in totalul retinerilor.
6. REZOLVAT (25.11.2026): cuvintele cheie Edusal sunt ACELEASI pentru toate unitatile, tinute in `AVACONT_COMUN`.
7. REZOLVAT (25.11.2026): statele din Access (10 state si 99 de randuri `SalariiED` in DATE) se ADUC in K-BOT
   (cu `IdSalariiAccess` / `IdxAccess` din AV02-01).
8. REZOLVAT (25.11.2026): legaturile Edusal tinute minte (A10) se gasesc la import dupa campurile din fisier
   (clasificatie, explicatia liniei, IBAN beneficiar) - potrivire permisa; se SALVEAZA cu chei (subunitate, clasificatie,
   linie de sablon, FK).
9. REZOLVAT (25.11.2026): legarea cu Extrasele (A11) - vezi A11.
