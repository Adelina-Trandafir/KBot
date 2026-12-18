# ADECHIT — starea detaliată AD20–AD29

## Slice AD20

Corecții pentru asocierea extraselor și introducerea manuală a documentelor în Alte plăți.

### Registry

| Subfelie | Livrabil | Stare | Worklog |
|---|---|---|---|
| SLICE-AD20-01 | Închide jos-stânga, Previzualizare automată lângă Asociază jos-dreapta; Număr primul câmp editabil, obligatoriu și unic pe subunitate/an calendaristic, cu refuz în dialogul comun | SCRIS LOCAL; fără teste, SQL sau publicare; înregistrare în așteptarea confirmării explicite | [Butoane și număr Alte plăți](../SLICE-AD20-01-extrase-butoane-numar-alte-plati.md) |
| SLICE-AD20-02 | Prima coloană a listei încasărilor afișează DataBanca cu titlul Data bancă | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Data bancă în asociere](../SLICE-AD20-02-asociere-data-banca.md) |
| SLICE-AD20-03 | Căutare copil după nume/CNP în toate grupele vizibile, fără limitare la lună, cu selectare și poziționare automată pe grupă/copil | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Căutare copil în asociere](../SLICE-AD20-03-cautare-copil-asociere-extrase.md) |
| SLICE-AD20-04 | Selectare integrală a textului la intrarea în căutarea copilului; eticheta în stânga comboboxului | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Text selectat și etichetă în stânga](../SLICE-AD20-04-cautare-selectare-text-eticheta-stanga.md) |
| SLICE-AD20-05 | Panou de înregistrare în dreapta de la partea de sus a tabelului de extrase; butoane în footer de 56 px, dublu față de anterior | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Panou sus în dreapta și butoane duble](../SLICE-AD20-05-panou-inregistrare-dreapta-butoane-duble.md) |
| SLICE-AD20-06 | Copii lărgit pentru CNP complet și SID-ul lunii; suma propusă din SID sau întreaga încasare dacă SID este zero; Plătitori fără Banca | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [CNP, SID, sumă și fără Banca](../SLICE-AD20-06-copii-cnp-sid-suma-fara-banca.md) |
| SLICE-AD20-07 | Transfer integral către Plătitori a 25% din lățimea listei Copii | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Lățime Copii transferată Plătitori](../SLICE-AD20-07-latime-copii-transfer-platitori.md) |
| SLICE-AD20-08 | Casetă cu următorul număr anual din AlteDoc, număr distinct pentru fiecare copil repartizat și verificare la salvare | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Numere distincte la asociere](../SLICE-AD20-08-numere-documente-asociere-copii.md) |
| SLICE-AD20-09 | Ultimul număr AlteDoc calculat numai în anul calendaristic în curs, după data curentă din România, la propunere și salvare | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Anul calendaristic în curs](../SLICE-AD20-09-numar-an-calendaristic-in-curs.md) |
| SLICE-AD20-10 | Număr document editabil, memorat individual pe copil și verificat pentru unicitate/disponibilitate în anul curent | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Număr document editabil](../SLICE-AD20-10-numar-document-editabil-asociere.md) |
| SLICE-AD20-11 | SIC lângă SID în lista Copii, pentru aceeași lună a înregistrării | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [SIC în lista Copii](../SLICE-AD20-11-sic-in-lista-copii-asociere.md) |
| SLICE-AD20-12 | Suma propusă din extras minus repartizări, validare la lost focus și salvare numai cu total exact egal cu extrasul | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Sumă din extras și validare](../SLICE-AD20-12-suma-extras-rest-validare-lost-focus.md) |
| SLICE-AD20-13 | Data_extras din antetul XML în DGV-ul asocierii și imediat după Încărcat în istoricul încărcărilor | TESTAT ȘI VALIDAT DE ADELINA (versiunea finală); ÎNREGISTRAT PENTRU SERVER | [Data extras în cele două liste](../SLICE-AD20-13-data-extras-asociere-istoric.md) |
| SLICE-AD20-14 | Arbore LUNA/ANUL și filtrarea încasărilor după Data_extras din antetul XML | VALIDAT DE ADELINA; ÎNREGISTRAT PENTRU SERVER | [Arbore după data antetului](../SLICE-AD20-14-arbore-perioade-data-header-extras.md) |
| SLICE-AD20-15 | SQL manual pentru ștergerea plăților din extrase în noiembrie 2026 și eliberarea repreluării, cu păstrarea legăturilor copil–plătitor | SCRIS LOCAL; SQL NERULAT; NEÎNREGISTRAT, în așteptarea confirmării explicite | [Resetare plăți din extrase](../SLICE-AD20-15-reset-plati-extrase-luna-curenta.md) |
| SLICE-AD21-01 | Fila Extrase în secțiunea de jos; mod «Asocieri curente» și ștergere completă a unei repartizări din luna deschisă, cu reapariția diferenței în lista de neasociate | SCRIS LOCAL; fără teste, MariaDB sau browser; fără SQL nou | [Fila Extrase și Asocieri curente](../SLICE-AD21-01-fila-extrase-asocieri-curente-stergere.md) |
| SLICE-AD21-02 | Lista extraselor arată numai plătitori cu CNP (13 cifre); Referința intră în cheia de import, ca două plăți identice ale aceleiași persoane să se preia ambele | SCRIS LOCAL; fără teste, MariaDB sau browser; fără SQL nou | [Doar CNP și Referința în cheie](../SLICE-AD21-02-extrase-doar-cnp-referinta-in-cheie.md) |
| SLICE-AD21-03 | Lista extraselor încarcă toată luna extraselor aleasă (până la 2000 de încasări), nu doar primele 150; butonul «Mai multe încasări» rămâne numai peste limită | PROBAT DE ADELINA; VERIFICAT PE BAZA LOCALĂ 000_DEMO; ÎNREGISTRAT PENTRU SERVER; fără SQL nou (interogarea existentă primește `LIMIT %s`) | [Luna întreagă în listă](../SLICE-AD21-03-extrase-luna-intreaga-in-lista.md) |

### Current focus

18.12.2026: AD21-03 face ca lista extraselor să încarce toată luna aleasă (până la 2000 de încasări), după ce o unitate vedea decembrie doar de la 9.12 din cauza paginii de 150. Probat de Adelina în aplicație; interogarea veche și cea nouă verificate pe baza locală 000_DEMO (SELECT).

13.11.2026: AD21-02 filtrează lista extraselor la CNP (doar afișare) și adaugă Referința la cheia de import (`routes/forexe/extrase.py`, comună cu FOREXE). Scris local, neprobat.

12.11.2026: AD21-01 (felie dată de Adelina) adaugă fila Extrase și modul «Asocieri curente» cu ștergerea completă a unei repartizări din luna deschisă; extrasul parțial asociat reapare cu diferența. Scris local, neprobat.

05.11.2026: AD20-15 pregătește numai fișierul SQL manual pentru plățile provenite din extrase în luna curentă, precizată de Adelina: noiembrie 2026. Păstrează plătitorii și istoricul lor; elimină rezervările extras–plată pentru repreluare. SQL-ul nu a fost executat și fișierele noi nu sunt înregistrate. AD20-14 are cele șase fișiere înregistrate după «validat. inregistreaza-l»; AD20-01–13 rămân validate și înregistrate anterior (31 de fișiere distincte, 103 înregistrări). Agentul nu a executat teste, publicare sau Git. Următoarea subfelie liberă: **AD20-16**.

### Open threads

- AD21-03: PROBAT DE ADELINA, înregistrat pentru server; publicarea și Git pe server nu au fost executate de agent. Interogarea cu `LIMIT %s` rulată pe baza locală 000_DEMO: identică cu cea veche fără lună, aceleași rânduri cu luna întreagă, cursorul `next` corect la limită mică. Rămas: limita de 2000 și avertizarea nu au fost încercate pe volum mare (datele locale au 4 încasări). Ajutor actualizat în lista de încasări; fără capturi noi.

- AD21-02: SCRIS LOCAL, neprobat. De probat: lista și arborele de luni arată numai CUI de 13 cifre; un extras cu două plăți identice (data, nr. document, CNP, sumă) le preia pe ambele. Extrasul deja încărcat din imagine trebuie șters și reîncărcat de mână (altfel e refuzat ca același fișier). Ajutor actualizat în secțiunea asocierii manuale; fără capturi noi.

- AD21-01: SCRIS LOCAL, neprobat pe MariaDB sau în browser. De probat: fila Extrase (valoare extras vs. asociată, extras împărțit), modul «Asocieri curente», ștergerea în luna deschisă (documentul și plata dispar, numărul se eliberează), reapariția diferenței în lista de neasociate cu coloana Rămas, refuzul în luna închisă, reasocierea diferenței cu AD_15 instalat. Capturile de ajutor pentru fila nouă lipsesc.
- AD20-15: rularea manuală și confirmarea rezultatelor de către Adelina rămân de făcut; înregistrarea celor cinci fișiere proprii așteaptă confirmarea explicită. Scriptul refuză lunile închise și situațiile salvate afectate, fără a le modifica.
- AD20-01–14 sunt validate și înregistrate; publicarea efectivă și Git pe server nu au fost executate de agent în această etapă.
- Capturile 12/13/14 pentru încărcare/asociere și 16 pentru Alte plăți rămân de refăcut cu blur puternic pe datele sensibile; nu s-au realizat capturi noi. Ajutorul și ghidul textual sunt actualizate.

## Slice AD22

### Registry

| Subfelie | Livrabil | Stare | Worklog |
|---|---|---|---|
| SLICE-AD22-01 | Dublu clic în Prezență deschide direct editorul copilului cu datele actuale; editarea zilelor și dreptul Catalog se păstrează | SCRIS LOCAL; fără teste, verificări executate sau publicare; neînregistrat | [Editare copil din Prezență](../SLICE-AD22-01-prezenta-dubluclick-editare-copil.md) |

### Current focus

16.11.2026: AD22-01 înlocuiește deschiderea administrării plătitorilor din Prezență cu formularul existent «Modifică copilul». Datele se citesc după IDP, independent de grupa istorică a rândului. Ajutorul și ghidul sunt actualizate. Următoarea subfelie liberă: **AD22-02**.

### Open threads

- AD22-01: de probat de Adelina deschiderea directă, salvarea și Renunță, copil mutat față de luna consultată, lipsa dreptului Catalog și păstrarea editării zilelor. Nu s-au rulat teste sau alte verificări. Înregistrarea fișierelor așteaptă confirmarea explicită a Adelinei după probă, conform AGENTS.md.

## Slice AD23

Selectorul de unitate, deconectarea din meniul siglei A și alegerea automată a copilului la asocierea manuală a extraselor.

### Registry

| Subfelie | Livrabil | Stare | Worklog |
|---|---|---|---|
| SLICE-AD23-01 | Selectorul de unitate rămâne în bara de sus când contul are mai multe unități; schimbarea este refuzată cu modificări nesalvate | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Selector unitate](../SLICE-AD23-01-selector-unitate-ramane-vizibil.md) |
| SLICE-AD23-02 | «Deconectare» în meniul siglei A, cu întrebare când există modificări nesalvate | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Deconectare](../SLICE-AD23-02-deconectare-in-meniul-siglei-a.md) |
| SLICE-AD23-03 | La alegerea unei încasări cu plătitor cunoscut (cod fiscal + cont, potrivire unică) se aleg singure grupa, copilul și plătitorul; suma este restul; salvare directă | SCRIS LOCAL; rută și două interogări noi în catalog; rulat pe 000_DEMO cu depozit de probă; neînregistrat | [Copil cunoscut](../SLICE-AD23-03-asociere-extras-copil-cunoscut-automat.md) |
| SLICE-AD23-04 | În bara de sus rămâne numai sigla A, fără textul ADECHIT; sigla este butonul meniului aplicațiilor | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Sigla fără text](../SLICE-AD23-04-sigla-fara-text-adechit.md) |
| SLICE-AD23-05 | Sigla A: efect clar la hover (fără chenar, umbră albastru deschis cu 2 px mai mare), și la tastatură | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Hover sigla](../SLICE-AD23-05-sigla-hover-inel-alb.md) |
| SLICE-AD23-06 | Combo, combo cu arbore, calendar și meniu: aceeași deschidere de sus în jos (în sus când nu e loc); lista combo nu mai crește de la stânga la dreapta | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Deschidere liste](../SLICE-AD23-06-deschidere-liste-sus-in-jos.md) |
| SLICE-AD23-07 | Unitatea și contul nu se mai afișează în antet (rămân în meniul siglei A) | SCRIS LOCAL; nevăzut în browser; neînregistrat | [Context ascuns](../SLICE-AD23-07-context-ascuns-din-antet.md) |
| SLICE-AD23-08 | Grila web: «Se încarcă…» peste celule (fără redesenarea headerului); listele Grupe/Copii/Plătitori din asociere o folosesc; cronometre pentru click pe copil | SCRIS LOCAL; cauza lentorii încă necunoscută; neînregistrat | [Încărcare grile](../SLICE-AD23-08-incarcare-grile-si-cronometre.md) |

### Current focus

18.12.2026: AD23-01..08 cerute de Adelina după o probă în aplicație. Următoarea subfelie liberă: **AD23-09**.

### Open threads

- AD23-08: de citit în `forexe_timing.log` (blocul `ade.bank-extract-payers`) și în consola browserului (`[ADE bank] child …`) unde se duc cele ~2 s; apoi se corectează cauza.
- AD23-06: de văzut în browser: taxa zilnică (lista de 360 px nu mai crește pe lățime), un combo care se deschide în sus, combo cu arbore, calendar sus/jos; durata se reglează din `menu.css`.
- AD23-05: de văzut în browser efectul la hover și la Tab pe sigla A (și în tema întunecată).
- AD23-04: de văzut în browser că în stânga sus se vede numai sigla A și că ea deschide meniul; partea VERCON este VC27-01.
- AD23-01: de probat cu un cont cu mai multe unități: schimbarea unității, refuzul cu modificări nesalvate, subunitatea ținută minte pe unitate.
- AD23-02: de probat «Deconectare» din meniul siglei A, cu și fără modificări nesalvate; VERCON are meniu propriu, nemodificat.
- AD23-03: de probat pe server cu o încasare al cărei plătitor este cunoscut și cu una ambiguă; verificat doar cu depozit de probă (000_DEMO nu are subunități ADE). Fișierele Python noi (`bank_known_child.py`, `extras_routes.py`) și catalogul așteaptă înregistrarea după probă.
