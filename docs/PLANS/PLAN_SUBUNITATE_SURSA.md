# Plan: subunitatea decide sursa și programul

Slice: 0133. Mersul lucrării: `docs/worklog/state/KBOT_STATUS_0130-0139.md`.
Scripturi SQL, în ordine: [1: coloane noi](PLAN_SUBUNITATE_SURSA_script.sql),
[2: crearea subunităților](PLAN_SUBUNITATE_SURSA_script_2.sql),
[3: mutarea cheilor străine, după publicarea serverului](PLAN_SUBUNITATE_SURSA_script_3.sql),
[4: ștergerea tabelei Unitati, la sfârșit](PLAN_SUBUNITATE_SURSA_script_4.sql).

## 1. Reguli stabilite (08.12.2026)

1. În K-BOT (VB.NET) selectorul de sector-sursă este înlocuit peste tot de cel de subunitate.
2. Sursa curentă se decide într-un singur loc în VB și într-un singur loc în Python.
3. `TZ_Subunitati` înlocuiește tabela `Unitati` din baza unității.
4. `TZ_Subunitati` are coloana `CodProgram`; programul se deduce din subunitate.
   Orice sursă de sector `01` are `0000002510`, restul `0000000000`.
5. Singurul selector de program rămâne la adăugarea DDF.
6. «Toate» arată toate sursele peste tot unde se poate. Unde nu se poate, un mesaj de informare
   (`KBotMessage`) cere alegerea unei subunități. Nu există sursă păstrată pe ascuns.
7. La descărcări robotul nu alege sursa. O alege la crearea unui angajament nou și la «Încarcă rezervare»
   când adaugă un indicator nou (FOREXE o cere pe rândul nou).
8. Câmpurile de sursă din formulare (linia DDF, editorul de subunitate, contul, clasificațiile) rămân,
   precompletate din subunitate.
9. La un angajament existent (ORD, revizie DDF) programul este al subunității angajamentului
   (cea de care țin indicatorii lui), chiar dacă în bară e «Toate» sau altă subunitate.

10. Planul de conturi rămâne cum e: un cont nu ține de o subunitate, fiecare vede conturile sursei ei.
    Separarea pe subunitate se face pe operațiile contabile.

## 2. Ce există acum

- Selectorul de sursă din bara de titlu este ascuns, dar încă ține starea.
- AVC.Migrator scrie în `TZ_Subunitati` (pasul «Subunități»), inclusiv programul, anul, marcajul de proiect
  și părintele (ME01-51/53). Pasul «Unități» scrie încă în `Unitati`.
- Înregistrarea unei unități noi (`provizionare.py`) scrie doar `Unitati`, nicio subunitate.
- 17 tabele au coloana `IdUnitate`; 10 dintre ele au cheie străină spre `Unitati`.
- Regula programului scrisă în cod dă `0000002510` doar lui `01A` în `ddf_program.py` și
  `DdfSectiuneaAReguli.vb`.

## 3. Cum se înlocuiește `Unitati`

Numerele rămân. `IdUnitate` din cele 17 tabele este același număr ca `TZ_Subunitati.IdUnitateAccess`,
care are deja cheie unică. Cheile străine se mută spre el, fără nicio rescriere de date.
O subunitate adăugată de mână primește de la server următorul număr liber numai dacă sursa ei nu are încă
niciuna cu număr; a doua subunitate a unei surse lucrează pe clasificațiile celei dintâi.

Condiție: fiecare rând din `Unitati` are subunitatea lui. Scriptul 2 le creează:

- denumirea = `Unitati.Detalii`, neschimbată; unică împreună cu sursa, nu singură;
- capitolul = primul capitol al clasificațiilor unității; o unitate fără clasificații rămâne în raport;
- `Activ` = invers față de `Ascuns`; `Proiect`, `An`, `CodProgram` copiate;
- zecimalele salariilor și legătura de părinte există doar în Access: le pune AVC.Migrator;
- subunitatea implicită = cea cu cel mai mic număr, dacă baza nu are una.

`100_ISJP` are doar Vercon și Adechit: nu se sincronizează, scripturile o sar și își păstrează `Unitati`.
Citirile Vercon din `Unitati` (la crearea furnizorilor) trebuie să meargă și acolo.

**Golirea datelor contabile** (`avacont_wipe.py`) păstrează `TZ_Subunitati` (ME01-54). Versiunea asta
trebuie să fie pe server **înainte** de mutarea cheilor străine.

**Unitățile comasate** (nu sunt proiecte) merg pe sistemul din Access, care rămâne neschimbat:
`cai.IdUnitateParinte` devine `IdSubunitateParinte`. Legătura vine numai din Access, prin AVC.Migrator;
nu se deduce din nume.

**Regula capitolului** (`capitol_familie.py`, cu textele aferente) rămâne: același capitol îl au doar o
subunitate și copiii ei. Se adaugă o singură excepție: subunitățile de proiect pot avea capitolul
principalei. Bifa de proiect din KBOTADMIN scrie și `TZ_Subunitati.Proiect`.

## 4. Sursa curentă și sursa datelor

- **Sursa curentă** = ce a ales operatorul în bară. Pe ea se aplică regula «un singur loc».
- **Sursa datelor** = cea scrisă pe indicator, clasificație, linie DDF, cont sau pagina FOREXE.
  Rămâne citită din date.

## 5. Locul unic în VB

Clasă nouă în `KBot.Common`, ținută de `SessionContext`:

- alegerea curentă: subunitatea (denumire, număr, sursă, program); goală pe «Toate»;
- în bară apar toate subunitățile active, și cele de proiect (paginile contabile iau subunitatea de acolo);
  cele inactive nu apar;
- o singură metodă care o schimbă și un singur eveniment (`PeriodChanged`);
- `SectorSursa`, `CodProgram`, `ToateSursele` devin proprietăți numai de citire;
- ultima subunitate aleasă se ține minte în setările de pe calculator.

Dispar: `SetPeriod` cu sursă dată din afară, `SsAles`, `ApplySourceKey`, `CurrentSubunitSs`,
`SubunitSourceOf`, funcțiile `CurrentSs` / `SsFilter` din ferestre, lista de rezervă din `Unitati`
în bară și selectorul `SelectorSector` din `KBotCaptionBar`. Ferestrele separate (`PopupPeriod`)
folosesc aceeași clasă, pe copia lor de sesiune.

## 6. Locul unic în Python

Modul nou `PYTHON/utils/current_source.py`:

- primește subunitatea, întoarce sursa și programul din `TZ_Subunitati`;
- refuză o subunitate care nu există;
- tot el dă programul unui angajament existent, prin subunitatea indicatorilor.

Rutele care primesc azi `ss` de la client trec prin el: `tree.py`, `clasificatii_venituri.py`,
`parteneri_edit.py`, `auth.py` (`last-ss`). `NoteC_reguli.subunitate_pentru` se sprijină pe el.
Serverul acceptă `ss` până când toate calculatoarele au versiunea nouă.

## 7. Pași

1. **Adelina:** rulează cele două scripturi în Navicat. Apoi se regenerează declanșatoarele de jurnal din
   KBOTADMIN, ca să prindă coloanele noi.
2. **Regula capitolului** se schimbă.
3. **Cine creează unități scrie subunități:** `provizionare.py`, editorul de subunitate și
   `clasificatii_edit.py`.
4. **Server:** citirile din `Unitati` trec pe `TZ_Subunitati`; modulul unic din secțiunea 6.
   Intră aici și `utils/unitati_proiect.py`, comanda de unități de proiect din KBOTADMIN și Vercon.
5. **Baza de date:** cheile străine se mută pe `TZ_Subunitati`; `Unitati` se șterge abia după ce nimic
   nu o mai citește.
6. **VB, baza și fereastra principală:** clasa unică, bara de titlu, autentificare, schimbare unitate,
   arbore, «Sumar Angajamente», Setări > Informații, raport de erori, Grupe, mod director (pe «Toate»).
7. **VB, celelalte ferestre:** nomenclatoare, plan de conturi, clasificații de venituri, șabloane,
   operații contabile, `AvacontMain`, `PopupPeriod`. Înainte de cod: lista locurilor care nu pot lucra
   pe «Toate» (acolo apare mesajul).
8. **Robot:** lista de angajamente nu mai primește `SURSA` (`JobBuilder`, blocul `{{SURSA}}` din
   «Lista Angajamente Curente», cheia listei din `ForexeController`, mesajul despre «Toate»).
9. **Program:** regula «orice 01» în locul celei «doar 01A»; la angajament nou, selectorul din DDF
   pornește cu programul subunității.
10. **Ajutor și noutăți:** fereastra, turul ferestrei, «schimbă unitatea și anul», DDF, verificare buget.

După fiecare pas cu cod: build pe `src`. Proba o face Adelina.

## 8. Nu se schimbă

Portalul web, descărcarea bugetelor de pe finantare.org (sector fix `02`), `AVACONT_COMUN.Unitati`
(lista bazelor, altă tabelă).
