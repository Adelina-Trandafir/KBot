# AVC.Migrator - utilizare

<!-- slice: AV01-05 -->
<!-- slice: AV02-03 -->

Utilitar Windows separat, pe modelul `ADE.Migrator`, pentru baza Access Avacont (`baza2026.accdb`) -> tabelele `TZ_` din baza MariaDB a unitatii.
`KBot.Migrator` nu se modifica si nu se foloseste pentru Avacont. Ordinea migrarilor: `KBot.Migrator`, apoi E-Factura, apoi `AVC.Migrator`.

## Inainte de prima rulare

1. Scriptele `sql/AVACONT/Configurari/PlanCont/AV01_04_conturi_sursa.sql`, `AV01_04b_plancont_sursasector.sql`, `AV01_04d_subunitati_unitate_parinte.sql` si `ME01_46_solduri_conturi_parteneri.sql` (tabelele de solduri `TZ_Solduri_Conturi` si `TZ_Solduri_Parteneri`) sunt rulate pe `AVACONT_SURSA`, apoi «Sincronizare schema» le copiaza in baza unitatii. Tabelele de solduri au si coloanele de rulaje (le foloseste fereastra «Plan de conturi»), desi valorile lor nu se migreaza.
2. `sql/AVACONT/Configurari/Migrare/AV04_01_chei_migrare_v2.sql` rulat ca **«Interogare unica»** (nume `AV04_01_chei_migrare_v2`) pe `AVACONT_SURSA` si pe baza unitatii; fara el verificarea blocheaza.
3. O baza migrata inainte de ME01-43 (fara numerele din Access pe sabloane) se goleste intai (vezi «Migrare repetata si golire»), altfel sabloanele intra a doua oara.
4. Completați datele subunităților în grila de unități și bifați pasul **Subunități**. Pasul creează subunitățile lipsă în aceeași migrare.
5. Bazele de date ale unitatii si cea comuna (`AVACONT_COMUN`) exista pe server.
6. Pentru pasul **Plati**: `sql/AVACONT/IntroducereDate/Operatii/ME01_44_plati_coloane_access.sql` (dupa `AV02_02_plati_op_setari.sql`) pe `AVACONT_SURSA`, apoi «Sincronizare schema»; fara el verificarea blocheaza.

## Pasii (ca la KBot.Migrator)

1. **Registrul**: alegeti `cale.accdb` (de obicei `C:\AVACONT\cale.accdb`), completati parola fisierelor daca sunt protejate, apoi butonul cu pictograma baza de date. Din registru vin DC-urile, unitatile si caile fisierelor fiecarei unitati.
2. **DC**: alegeti DC-ul. Este si baza MariaDB in care se scrie (se vede la «Baza-tinta»). Lista de unitati arata unitatile DC-ului; **bifati-le pe cele de transferat**. Codul fiscal este propus din registrul Windows si il puteti corecta (se scrie in antetul jurnalului SQL).
3. **Server**: gazda, port, utilizator, parola, baza comuna (`AVACONT_COMUN`).
4. **Citeste unitatile bifate**: citeste fisierele Access (`baza2026.accdb`) ale unitatilor bifate. Doar citire, nu atinge serverul.
5. **Subunități**. Grila are o linie pentru fiecare unitate a DC-ului. Bifati unitatile de portat (se pot mai multe odata); *Denumirea* vine din `cai.AlteDetalii`, *Capitolul* din `cai.SURSA` (01A = 65.01, 02A = 65.02, 02E = 65.10; un al doilea 01A, de exemplu 65.11, se completeaza de mana), *Zecimale salarii* implicit 0 - toate se corecteaza in grila. Aceleasi reguli ca in fereastra «Plan de conturi». O unitate cu `IdUnitateParinte` pastreaza legatura (citeste clasificatiile si bugetul parintelui): parintele trebuie portat inainte sau odata cu ea. Prima subunitate scrisa in baza este cea implicita (nu se alege).
6. **Verifica**: verifica parola, baza si structura, apoi compara ce s-a citit cu nomenclatoarele. Nu scrie nimic. Constatarile sunt grupate: *blocaje* (opresc migrarea), *atentionari* (de citit), *informatii*.
7. **Migreaza** se activeaza doar dupa o verificare fara blocaje. Orice modificare (DC, bife de unitati, server, bife de pasi) cere o noua verificare. Totul se scrie intr-o singura tranzactie; **Opreste** cere rollback inainte de COMMIT.

Anul este fix 2026 (aceeasi decizie ca la KBot.Migrator: anul curent plus soldurile initiale).

## Pregatire furnizori (inaintea migrarii)

<!-- slice: AV19-03 -->

Buton separat de migrare. Cere registrul citit (parola de Admin), DC-ul ales, unitatile bifate si «Cod fiscal»; nu cere «Citeste» sau «Verifica».
Inainte de prima rulare: `sql/AV19_02_01_comun.sql` pe `AVACONT_COMUN`, `sql/AV19_02_02_sursa.sql` pe `AVACONT_SURSA` si «Sincronizare», apoi
`sql/AV19_04_01_conturi_furnizor.sql` ca «Interogare unica» pe baza.

1. Citeste partenerii din baza aleasa si din fisierele Access ale unitatilor bifate. Conteaza numai `Tip` 1, fara codul unitatii, cu un cod fiscal care
   trece verificarea (regula Access `VER_CF`; spre deosebire de Access nu trec codul gol, numai zerourile, o singura cifra si peste 10 cifre).
2. Arata ce va face si cere confirmarea. Codurile deja in `AVACONT_COMUN.Furnizori` raman neschimbate; cele sincronizate cu ANAF in orice baza din
   `AVACONT_COMUN.Unitati` (`Parteneri_Anaf`) intra cu datele de acolo, cea mai recenta sincronizare; restul se intreaba la ANAF, cate 100, la o secunda.
   Se salveaza numai ce ANAF intoarce cu denumire, impreuna cu raspunsul (`RaspunsAnaf`).
3. Pune `Parteneri.IdFurnizor` pe randurile bazei alese, numai dupa codul fiscal; un furnizor deja pus ramane.
4. «Raport HTML»: coduri care nu trec verificarea, negasite sau incomplete la ANAF, denumiri diferite de ale furnizorului.

Conturile partenerilor care au furnizor trec la furnizor (un IBAN pe care furnizorul il are deja ramane o singura data, iar indicatorii trec pe randul ramas).

Nu este o singura tranzactie: datele de pe server, fiecare cerere ANAF, legaturile si mutarea conturilor se confirma separat. Daca ANAF nu raspunde (sau la «Opreste»),
pasul se opreste, ce s-a scris ramane, iar legaturile se pun la rularea urmatoare. Se poate rula de oricate ori. Jurnalul SQL: ca la migrare.

Jurnalele SQL sunt in `Jurnale\AVC\<baza>\<data_ora>\` (langa executabil), ca la `ADE.Migrator`: instructiunile se scriu inainte de executie, `_99_final.txt` spune COMMIT sau rollback.
Erorile merg in `Logs\harness_errors.log`; la fiecare lansare jurnalul anterior se arhiveaza cu prefixul `AVC`.

## Curatare parteneri

<!-- slice: AV19-04 -->

Buton separat (langa fisierul de facturi primite, in dreapta). Aceleasi date ca la «Pregatire furnizori»; cere macar un partener cu furnizor in baza si
tabelele `Debit` si `Credit` in fiecare fisier bifat. Arata raportul, apoi cere confirmarea, apoi sterge intr-o singura tranzactie (jurnal SQL):

- codurile unitatilor bifate pe care Access nu le foloseste si la care nu trimite nimic din MariaDB. Orice cheie straina catre `Parteneri` tine codul,
  la fel `VC_FACTURI.PARTENER_ID`, `EF_FurnizorPartener` si `FX_Extrase.CodPartener`; nu il tin `Parteneri_Anaf`, `Parteneri_Conturi` (daca un
  indicator al unei legaturi ramase nu foloseste contul) si `Parteneri_Coduri`, care se sterg odata cu el;
- legaturile de angajament al caror cod fiscal nu are furnizor (cu conturile de pe indicatori), din toata baza.

## Ce migreaza

<!-- slice: AV04-01 -->
<!-- slice: ME01-43 -->

O singura lista de pasi, in ordinea rularii. Se migreaza un singur an (2026), deci anul nu intra in nicio cheie.

### Configurarea (pana la operatiile contabile)

| Pas | Cheia | Ce se intampla |
|---|---|---|
| Subunitati | unitatea Access | o subunitate pe unitate, din grila |
| Plan de conturi | `SimbolCont`, singura | acelasi simbol in doua fisiere = un singur rand; un simbol care s-ar scrie altfel decat in Access opreste migrarea; conturile nefolosite, fara sold, refuzate de nomenclatoare raman pe dinafara, cu avertisment |
| Parteneri (cei folositi, cu codul de client) | `IdUnitate` + `CodPartener` | numai codurile folosite (`Debit`, `Credit`, `DefaNote`, sabloanele si statele de salarii, `ParteneriSI` cu sold, `OPuri`, `PlatiFacturi.CodP`, `BURSE_COPII`, `BURSE_BANCI`); randul nou primeste `IdFurnizor`, contul lui merge pe furnizor (altfel pe cod); cei din `BURSE_COPII` intra cu `Tip` 3. Cod nou: intra cum e in Access. Cod existent: nu se migreaza, diferentele se listeaza; se completeaza numai `CodClient`, cand e gol in MariaDB si Access il are (doua coduri de client diferite pentru acelasi rand = blocaj) |
| Parteneri de burse (Tip 3) | `IdUnitate` + `CodPartener` | apare numai cand fisierele au burse: partenerii existenti din `BURSE_COPII` primesc `Tip` 3; raportul ii arata, cu tipul vechi |
| Jurnale | codul | fara sector si sursa; acelasi cod = un singur jurnal, prima denumire |
| Sabloane de operatii | unitate + `IDA`; linia: `DefaNote.ID` | sabloanele identice intra toate; doua linii de aceeasi forma sunt primite; jurnalul se cauta dupa cod |
| Sabloane de salarii | unitate + `IDS`; linia: `IDVA` / `IDPC` / `IDPN` | articolele cu acelasi nume intra toate |

### Datele

| Pas | Din Access | In MariaDB |
|---|---|---|
| Solduri initiale pe conturi | `PlanCont.SID` / `SIC` | `TZ_Solduri_Conturi` (anul 2026, debit inainte de credit; rulajele NU se migreaza). Contul se cauta dupa `SimbolCont`. Cont lipsa, sold negativ sau acelasi simbol cu sold in doua randuri Access = blocaj. Un sold existent ramane (cu avertisment daca sumele difera) |
| Solduri initiale pe parteneri | `ParteneriSI` | `TZ_Solduri_Parteneri`; contul dupa `SimbolCont`, partenerul dupa unitate + cod. Un sold al carui cont sau partener lipseste NU se scrie si este numit in verificare (ATENTIE); celelalte se scriu |
| State de salarii | `SalariiH`, `Salarii`, `SalariiVA`, `SalariiPC`, `SalariiPN`, `SalariiED` | `Salarii`, `Salarii_Stat`, `Salarii_Stat_Linii`, `Salarii_Edusal`; documentele si operatiile de salarii primesc cheile lor (`IdSalariiH`, `IdSalarii`, `IdSalariiLinie`) |
| Operatii contabile | `NoteC`, `Documente`, `Oper`, `Debit`, `Credit` | `TZ_NoteC`, `TZ_Documente`, `TZ_Oper`, `TZ_Debit`, `TZ_Credit` (anul 2026; `CreatedAt` = `DTQ` din Access; id-urile Access in coloanele `*Access`; sablonul `IDA` devine `IdSablon`, iar randul lui (`IdSablonLinie`) este cel cu acelasi cont debit si credit in `DefaNote`; ce nu iese exact ramane gol si apare la verificare; `AngajamentLegal` / `DataAngLeg` si `Simpla` nu se duc) |
| Plati | `OPME`, `OPuri`, `PlatiFacturi`, `Scheme` / `LEGUNIT` | `TZ_OPME`, `TZ_OPuri`, `TZ_PlatiFacturi`, `TZ_Settings` (`PlajaComunaOPuri`); `PlatiFacturi.OP`, `IDOP`, `ValoareOP`, `CodP` devin `NrOP`, `IdOPAccess`, `ValoareOP`, `IdPartener` (golul ramane gol); `IDEFT` nu se citeste |
| BurseDate (AV20-05) | `BURSE_LUNI`, `BURSE_BANCI`, `BURSE_COPII`, `BURSE_Oper`, `BURSE_Opuri` | `Burse_Luni`, `Burse_Banci`, `Burse_Copii`, `Burse_Oper`, `Burse_Opuri` (scripturile `sql/AV20_03_01_burse.sql`, apoi `sql/AV20_15_01_redenumire_burse.sql`, prin «Interogari unice»); dupa `Operatii` si `Plati`; toate randurile ca in Access, fara verificare de IBAN / CNP (doar raportate), `AmprentaRand` calculata (plan `PLAN_AV_BURSE.md` §5.1); an din doua cifre = 20nn |
| Dispozitii bugetare (DISP-03) | `Disp2020_H`, `Disp2020_S`, `Disp2020_T` | `TZ_Disp_Capitol`, `TZ_Disp_Titlu`, `TZ_Disp_Articol` (scriptul `sql/AVACONT/IntroducereDate/DispozitiiBugetare/DISP_01_dispozitii.sql` pe `AVACONT_SURSA`, apoi «Sincronizare schema»); dupa `Subunitati` si `Unitati`; clasificatia dupa `IdClsfAcc` (unitatea, apoi parintele); toti anii din fisier; `CreatedAt` = `DTQ`; numarul Access in `IdDispAccess` (o repetare sare dispozitia intreaga); la sfarsit leaga dispozitiile migrate de liniile `DB` deja descarcate (numar, an, sursa, titlu, suma, aceeasi data; DISP-09) |

«Operatii» si «State de salarii» cauta jurnalul numai dupa cod si contul numai dupa `SimbolCont`. Avertismentele «are nevoie de ..., care nu e
bifat» sunt doar avertismente. Legatura operatiei de sablon cere si scriptul `AV04_01_oper_linie_sablon.sql`, rulat ca «Interogare unica».
Sablonul se gaseste dupa unitate + `IDA`, randul dupa `DefaNote.ID`; operatiile fara exact un rand cu conturile lor sunt scrise fara rand
si sunt listate (avertisment).

### Nimic pierdut, nimic completat (Operatii, Plati)

<!-- slice: ME01-44 -->

Fiecare rand Access ajunge scris, apare ca «exista deja» sau **opreste migrarea** si este numit, la verificare si la scriere:

- o unitate bifata fara un tabel obligatoriu (`NoteC`, `Documente`, `Oper`, `Debit`, `Credit`; `PlatiFacturi`, `OPuri`);
- un rand fara numarul de identificare;
- o linie de debit / credit fara operatie, o operatie cu document inexistent, un document cu nota inexistenta, o nota cu documente dar fara data, un numar de nota repetat;
- o suma (la plati si un numar obligatoriu) goala ori care nu se poate aduce exact: nimic nu devine 0 si nimic nu se rotunjeste;
- un ordin sau o alocare fara operatia de plata ori de evidentiere, un al doilea ordin pe aceeasi operatie, un ordin cu OPME inexistent.

Raman doar atentionari: o nota contabila fara niciun document (nu se migreaza) si o alocare fara ordin sau cu mai multe ordine pe aceeasi operatie de plata.

**Parteneri** (operatii, state, plati): dupa unitate + cod; lipsa dupa cod, dar cu cod fiscal, trece pe partenerul unitatii cu acel cod fiscal (avertisment; mai multi = blocaj); codul fiscal al unitatii (sursa si tinta) si partenerii interni (`Tip` 2) nu leaga nimic; altfel partenerul din Access se adauga. Cand se face o astfel de mutare, «Cod fiscal» trebuie completat pe formular.
**Clasificatii:** ale unitatii, apoi ale unitatii-parinte; altfel blocaj. Orice scriere ruleaza in modul strict al serverului: un text prea lung este refuzat, nu taiat.

Verificarea tine cont atat de datele deja existente, cat si de cele pregatite de pasii bifati; la scriere, pasii folosesc cheile din aceeasi
tranzactie. Puteti rula pasii si separat. Pasul **Unitati si clasificatii** (primul din lista, slice ME01-46) creeaza in `Unitati` unitatea bifata care lipseste (Detalii din `UNIT`, apoi `AlteDetalii`, apoi nume; `CodProgram` din `UNIT`, altfel 0000002510 la sursa 01A si 0000000000 la rest) si aduce din `Clasificatii` (Access) randurile care lipsesc la unitate (cheia `IdUnitate` + `IdClsfAcc`; fara TOTAL si Trim1..4); un rand existent nu se schimba, un rand pe care baza l-ar refuza e lasat pe dinafara si numit. Un rand care nu se poate migra la
«Operatii» opreste migrarea si este numit. Legaturile facturilor: `EF_PrimiteOperatii.IdOperatie` este mereu `TZ_Oper.IdOper` si este cheie
straina (slice AV22-01); numarul din Access sta in coloana `IdOperatieAccess`. Pasul «E-Factura» (care ruleaza dupa «Operatii») scrie o
legatura numai cu cheia operatiei ei, gasita prin numar Access + unitate; un rand EFT_O fara numar de operatie, fara unitate sau a carui operatie
nu e in `TZ_Oper` opreste migrarea si este numit. Legaturile facute in K-BOT (`IdOperatieAccess` gol) nu se ating. Inainte de prima migrare,
aplicati scripturile `sql/AVACONT/IntroducereDate/Operatii/AV02_01_operatii.sql`, `sql/00EF_66_primite_operatii_id_access.sql` si
`sql/AV22_01_primite_operatii_fk.sql` conform instructiunilor din fisiere.

Sabloanele (de operatii si de salarii) si statele de salarii cer baza in forma data de `sql/AVACONT/IntroducereDate/Salarii/AV03_11_salarii_chei.sql`
(interogare unica, dupa `AV03_02_salarii.sql`). Un «XXX» intr-un sablon de salarii opreste migrarea. Statele cer, in ACEEASI migrare,
pasii **State de salarii** si **Operatii**, pe tabele de date golite: operatiile se leaga de randurile de stat. Sabloanele de salarii trebuie
sa fie deja in baza cu numerele din Access sau sa vina cu pasul **Sabloane de salarii** din aceeasi migrare. Un rand de stat sau o operatie de
salarii care nu se poate lega opreste migrarea si este numit. Platile EDUSAL vechi fara linie PC se aduc doar cu legatura spre stat.

**Scrierea pe grupuri** (conturi, parteneri, jurnale, sabloane, solduri pe conturi): un drum pana la server tine cam 40 ms, deci nu se trimite
cate un rand. Ce exista deja se citeste dintr-o intrebare (comparatia o face tot baza de date), iar randurile pleaca cate 200 intr-un INSERT,
in mod strict. La sabloane: antetele, apoi cheile lor noi citite dupa numerele din Access, apoi liniile (la salarii intai VA, apoi PC si PN).
Daca serverul refuza un grup din cauza unui rand, grupul se reia rand cu rand, mesajul numeste randul si totul se anuleaza. Jurnalul `.sql`
are cate un INSERT pe grup.

<!-- slice: AV19-04 -->
**Operatii, state de salarii, plati** (`AvcBatch`): fiecare rand are un parinte (nota, document, operatie, stat, linie, OP) a carui cheie trebuie cunoscuta de
copii, deci nu se pot trimite ca randurile de mai sus. Instructiunile raman aceleasi, in aceeasi ordine, in aceeasi tranzactie, dar pleaca
cate 200 intr-o singura cerere; cheia unui rand nou ramane intr-o variabila de sesiune (`SET @avcN := LAST_INSERT_ID()`), iar copiii o numesc. Jurnalul
are tot cate o instructiune pe rand. Daca serverul refuza un grup, mesajul spune primul si ultimul rand al lui (nu stie care dintre ele) si cuvintele
serverului; totul se anuleaza ca pana acum. La proba din 01.12.2026 operatiile (3.529 instructiuni) durasera 106 s, la cca 30 ms pe cerere.

## Doua coduri fiscale

<!-- slice: ME01-45 -->

O baza de proba (`000_DEMO`) nu are date proprii: se muta in ea fisierele altei unitati.

- **Codul sursa** se citeste la «Citește» din fisierele unitatilor bifate (`UNIT.CUI`). Lipsa lui sau coduri diferite intre unitati opresc verificarea.
- **Codul tinta** este cel din «Cod fiscal» (obligatoriu).
- Mesajele de e-factura primite si codul propriu al partenerilor se recunosc dupa codul sursa.
- La scriere, `EF_Mesaje.CuiUnitate` al mesajelor noi si `Parteneri.CodFiscal` al partenerilor adaugati care au codul sursa primesc codul tinta (cu «RO» daca valoarea din Access il are). Nu se schimba: alte coduri fiscale, continutul XML, randurile deja existente.
- Cand cele doua coduri sunt egale (o unitate reala) nu se rescrie nimic. Verificarea afiseaza ambele coduri si cate randuri primesc alt cod.
- `Unitati_Date` (datele furnizorului) se scrie din fisierul unitatii numai cand lipseste, cu codul din fisier.

## Migrare repetată și golire

Migrarea se poate rula de mai multe ori: fiecare pas adaugă doar ce lipsește (după cheile Access păstrate în coloanele `*Access`, după simbolul contului, după codul jurnalului, după unitate + cod la parteneri) și nu modifică ce există deja, cu o singură excepție: codul de client gol al unui partener. Ce s-a adăugat în Access după o rulare intră la următoarea; ce s-a modificat sau șters în Access după aceea NU se actualizează în MariaDB. Pentru a începe de la zero: KBotAdmin ▸ Comenzi ▸ AVACONT ▸ «Golire date contabile» (golește tabelele `TZ_` și `EF_PrimiteOperatii` ale bazei alese; partenerii rămân), apoi migrarea și importul E-Factura din Access.

## Pasul «E-Factura» (mutat din fila E-Factura a KBot.Migrator)

Ultimul pas al listei. Bifat **singur** inseamna «doar e-facturi»: se poate rula oricand, ca sa aduca ce e nou, fara sa atinga pasii contabili. Muta din Access in baza unitatii: datele furnizorului (`Unitati_Date`), clientii, facturile emise cu liniile lor, facturile primite cu liniile, notele si mesajele lor (doar mesajele cu codul fiscal al unitatii), legaturile facturilor primite cu operatiile contabile (`EFT_O`) si legaturile cu receptiile. Lucrul il face `EfImporter` (ramas in KBot.Migrator ca biblioteca), pe conexiunea si tranzactia migrarii: o eroare anuleaza tot.

- <!-- slice: ME01-44 -->
  **Nicio legatura factura - operatie pierduta**: legatura vine din `EFT_O`; `Oper.IDEFT` nu se copiaza, dar verificarea il cauta intre legaturile care vin. Blocheaza: o legatura a unei unitati bifate a carei factura nu se aduce, fara numar de operatie sau fara suma; o legatura fara unitate cu numarul unei operatii bifate; un `Oper.IDEFT` fara legatura. Doar atentionare: o legatura catre o operatie care nu este in `Oper` (se aduce fara operatie contabila, cu numarul operatiei din Access).
- **Randurile existente raman cum sunt** (ce s-a lucrat in K-BOT nu se suprascrie); se adauga doar ce e nou in Access.
- **Exceptie, legaturile cu operatiile (`EFT_O`)**: cele venite din Access se sterg si se citesc din nou la fiecare rulare, ca sa fie toate (o operatie stearsa in Access nu lasa legatura). Cele facute in K-BOT raman. Fiecare legatura primeste `IdOperatie` = `TZ_Oper.IdOper` (numarul din Access sta in `IdOperatieAccess`); daca operatiile nu sunt migrate inca, se leaga la pasul «Operatii».
- **Fisiere**: furnizorul, clientii si facturile emise vin din fisierul primei unitati bifate care are fisier; cele primite din `<dosarul lui cale.accdb>\EFACTURA\ef_<an>.accdb` sau din calea scrisa in `avc-migrator-settings.json` la `EfReceivedFile`. Anul este cel al migrarii (2026): pentru alt an se scrie calea.
- Are nevoie de **codul fiscal** completat pe formular, de scriptul `sql/00EF_66_primite_operatii_id_access.sql` si de clasificatiile mutate de KBot.Migrator.
- Fila «E-Factura» din KBot.Migrator nu mai exista.

Conturile fiecărei unități intră în subunitatea ei, identificată prin `TZ_Subunitati.IdUnitateAccess`. Puteți transfera mai multe unități odată. Dacă o subunitate lipsește din țintă și pasul «Subunități» nu o poate crea în rularea curentă, verificarea raportează un blocaj.

## Cum se adauga o migrare noua

O subclasa `AvcStep` in `Configurari/<Modul>/` (citeste tabelul Access, verifica tinta, scrie tabelele `TZ_`) si un rand in `AvcCatalog.Create()`, in ordinea rularii.
