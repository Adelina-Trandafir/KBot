# SLICE-ORG0-02 — Finantare.Org: toate versiunile de buget, istoric în MariaDB legat prin cheie de Clasificații, sector 02 fix

Cererea Adelinei, 04.12.2026 (slice dat de ea). Plan: [PLAN_ORG0.md](../PLANS/PLAN_ORG0.md).

**Deciziile ei:** istoricul în tabele MariaDB; doar versiunile cu dată (nu «Rectificare in lucru»); prima dată toate, apoi doar cele noi; tabela se leagă de Clasificații cu `IdClsf`, **doar prin cheie**; sursa din bara de sus nu contează (se alege singur sectorul 02, descărcarea cuprinde toate sursele).

## Ce s-a schimbat și de ce

**Server (nepublicat):**
- `sql/ORG0_02_buget_istoric.sql`: `ORG_Buget` (o versiune; cheie unică `IdBugetFinantare`, numărul bugetului de pe site), `ORG_BugetCheltuiala` (`IdClsf` NOT NULL, FK la `Clasificatii`), `ORG_BugetVenit` (`IdClsfV` NOT NULL, FK la `Clasificatii_Venituri`). Două tabele pentru ca fiecare cheie să fie NOT NULL și FK simplu (RESTRICT), după regula din 03.12.2026. Liniile nu repetă codurile ca text.
- `PYTHON/routes/forexe/finantare_buget.py` (importat în `__init__.py`): `GET` și `POST /api/forexe/finantare/bugete`. O versiune se scrie o singură dată, întreagă, într-o tranzacție; nu se rescrie. Sumele circulă ca text.
- **Potrivirea cheii** (exactă, un singur rând, altfel versiunea e refuzată cu 409 `CLASIFICATIE_LIPSA` și toate liniile numite): cheltuială = `SS` (sector + sursă) + `ClsfF` (cap+scap+par) + `ClsfE` (titlu+art+alin), în unitățile cu `SursaSector = SS`, `An` = anul din fișier, neascunse; venit = linia cu economicul `00.00.00`, potrivită cu `SS` + `Capitol` + `SubCapitol` + `Paragraf`.

**Client:**
- `finantare - Buget.wfl`: citește rândurile sectorului, întoarce lista versiunilor cu dată care nu sunt păstrate (`{{KNOWN}}`), apoi `ForEachVar`: caută rândul după numărul bugetului din `href`, «Descarca XML» › «Pe programe» › «Salveaza», fișier `buget_<id>.xml`. Dacă fereastra de export a versiunii anterioare e încă acolo, reîncarcă pagina și alege din nou sectorul.
- `KBot.Forexe`: `Download` rezolvă acum `[[...]]` în `fileName` și `saveFolder`; `JobRequest.ReturnVariables` (variabilele cerute ajung în `JobResult.Data` după `RunAsync`, și la eșec; secretele nu ies).
- `FinantareBugetRobot`: sector constant «02»; un folder pe rulare (`Finantare.Org\yyyyMMdd_HHmmss`); o rulare oprită la jumătate predă ce a adus, cu motivul.
- `KBot.Domain/Finantare/FinantareBuget.vb`, `KBot.Api/ApiClient.FinantareBuget.vb`, `IFinantareApi` (două metode noi).
- `SetariFinantareView`: fără sesiune și fără sector din bara de sus; butonul «Descarcă bugetele»; arbore cu istoricul (versiune › sursă/program › Cheltuieli / Venituri › linie). Cheltuielile și veniturile nu se adună împreună.
- Ajutor: secțiunea «Pagina «Finantare.Org»» din `contabil/setari.md` (`<!-- slice: ORG0-01, ORG0-02 -->`).

## Corecții după prima rulare a Adelinei (04.12.2026)

Prima rulare a descărcat 15 versiuni; toate au fost refuzate pentru trei clasificații. Cauza: contul finantare.org era al altei unități (CUI 29169530, Școala Toma Caragiu) decât baza în care era logată (DEMO, CUI 21015411). Refuzul a fost corect, dar au ieșit două lipsuri ale mele: nimic nu verifica a cui e bugetul, iar fișierele descărcate nu se refoloseau.

- **Unitatea se verifică pe server:** `cui_ip` din fișier trebuie să fie codul fiscal al unității (`utils.partner_accounts.unit_cui`: `Unitati_Date.CodFiscal`, altfel `Unitati.CF`), altfel 409 `ALTA_UNITATE`. `GET .../bugete` trimite și `cui_unitate`.
- **Oprire devreme:** `JobRequest.DownloadCheck` (executorul îl cheamă după fiecare `Download`); robotul se oprește la primul fișier al altei unități.
- **Refolosire:** robotul scrie `versiuni.json` în folderul rulării; «Descarcă bugetele» salvează întâi din fișierele de pe calculator (numai cele cu CUI-ul unității, cea mai nouă rulare câștigă) și cere site-ului doar ce lipsește.
- **Rularea din 04.12.2026 (`20261204_130953`):** `versiuni.json` scris o singură dată de mine, din denumirile și datele din captura Adelinei, puse în ordinea crescătoare a numerelor de buget; verificat că `luna_r` din fiecare dintre cele 15 fișiere este luna datei.
- Observat: unele versiuni au fișiere identice (R3=R4, R5=R6, R8=R9, R11=R12=R13); neverificat pe site.
- Verificare: `dotnet build src/KBot.App` 0 erori, 0 avertismente; `ast.parse` curat. Nimic rulat de mine. Serverul: `finantare_buget.py` trebuie publicat din nou.
- Fișiere în plus: `src/KBot.Domain/Finantare/F1103.vb`, `FinantareBuget.vb`, `src/KBot.Forexe/Executor/WorkflowExecutor.Core.vb`.

## Fișiere atinse

Noi: `sql/ORG0_02_buget_istoric.sql`, `PYTHON/routes/forexe/finantare_buget.py`, `src/KBot.Domain/Finantare/FinantareBuget.vb`, `src/KBot.Api/ApiClient.FinantareBuget.vb`, acest jurnal.
Modificate: `PYTHON/routes/forexe/__init__.py`, `src/KBot.Api/IFinantareApi.vb`, `src/KBot.Forexe/JobModels.vb`, `ForexeRunner.vb`, `Executor/Actions/WorkflowExecutor.Actions.Download.vb`, `Workflows/finantare - Buget.wfl`, `src/KBot.App/Finantare/FinantareBugetRobot.vb`, `src/KBot.App/Setari/SetariForm.vb`, `Setari/Views/SetariFinantareView.vb` + `.Designer.vb`, `HelpContent/contabil/setari.md`, `docs/PLANS/PLAN_ORG0.md`, `docs/worklog/state/KBOT_STATUS_ORG0.md`, `docs/worklog/KBOT_STATUS.md`.

## Rezultate de verificare

- `dotnet build src/KBot.App` (în folder separat): **0 erori, 0 avertismente**.
- `.wfl`: XML valid; cele două expresii JavaScript trec de verificarea de sintaxă. `ast.parse` curat pe fișierele Python. Niciun test scris sau rulat.

## Neverificat sau amânat

- **Nimic nu a rulat**: robotul, bucla pe versiuni, scriptul SQL, rutele, pagina pe ecran.
- Nu se știe dacă fereastra de export se închide singură după «Salveaza» (de aceea există reîncărcarea) și dacă după reîncărcare contul rămâne logat.
- Dacă tabelul de bugete de pe site are paginare sau un selector de an, robotul ia numai rândurile afișate (în jurnalul din 04.12.2026 erau 16).
- Regula «linie de venit = economic 00.00.00» vine dintr-o singură linie din fișierul de probă (`02E 30.05.30`), care se regăsește în `Clasificatii_Venituri`.
- Ordinea versiunilor în arbore: după numărul bugetului de pe site, descrescător (se presupune că numerele cresc în timp). Data se păstrează ca textul de pe site.
- Legătura nouă către `Clasificatii` (RESTRICT) împiedică ștergerea unei clasificații folosite într-un buget păstrat.
- Server: scriptul ORG0_02 pe SURSA + «Sincronizează unitățile»; publicarea `finantare_buget.py` și `__init__.py` cu repornire (împreună cu cele din ORG0-01).
- Nimic comis.
