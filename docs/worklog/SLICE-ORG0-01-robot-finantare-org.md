# SLICE-ORG0-01 — robotul Finantare.Org: cont per unitate, descărcarea bugetului F1103, arbore

Cererea Adelinei, 04.12.2026. Familie nouă **ORG0** (numărul exact după «ORG0-» nu a fost scris în cerere; s-a presupus 01 pentru că familia e nouă; de confirmat). Planul: [PLAN_ORG0.md](../PLANS/PLAN_ORG0.md).

**Regulă respectată:** Claude nu a intrat pe finantare.org. Selectoarele vin din HTML-ul dat de Adelina, iar comportamentul paginii din jurnalele pe care le-a rulat ea în consolă (04.12.2026).

## Ce s-a schimbat și de ce

**Server (nepublicat):**
- `sql/ORG0_01_finantare_cont.sql` — tabela `ORG_FinantareCont` (un singur rând pe bază, `IdCont = 1` cu CHECK; `Email`, `ParolaCriptata`, `CreatedAt`, `UpdatedAt ON UPDATE`). Salvarea se face pe loc (`ON DUPLICATE KEY UPDATE`), fără ștergere și recreare.
- `PYTHON/routes/forexe/finantare_cont.py` (importat în `routes/forexe/__init__.py`): `GET /api/forexe/finantare/cont` (e-mailul și dacă există parolă, NICIODATĂ parola), `PUT` (salvează; parola goală păstrează parola salvată), `POST /api/forexe/finantare/cont/acces` (e-mailul și parola în clar, pentru robotul care rulează pe PC-ul clientului). Parola e token Fernet (`routes/efactura/cripto.py`, cheia `EF_TOKEN_KEY`, citită, niciodată scrisă; `config.py` neatins). Rolurile Secretar/Administrator nu au acces. Nicio linie de log nu conține parola.

**Client:**
- `KBot.Domain/Finantare/`: `FinantareCont`, `FinantareAcces` (`ToString` fără parolă), `F1103.vb` (cititorul fișierului: `F1103Reader`, `F1103Document/Buget/Indicator`; atributele lipsă rămân goale sau `Nothing`, nu zero). **Fișierul de pe site declară `encoding="utf-16"` dar are octeți pe un singur octet**: se citește ca text și se parsează din șir.
- `KBot.Api`: `IFinantareApi` + `ApiClient.Finantare.vb`.
- `KBot.Forexe`: acțiunea `Fill` are atributul nou **`secret="true"`** (jurnalul spune «********»; model, parser, `WflWriter`, executor). `JobRequest.Secrets`: valori care nu trec prin textul `.wfl`, nu intră în istoric și se pun doar în memoria executorului (`[[NUME]]`). `ForexeRunner.RunAsync` aplică acum și parametrii simpli `{{NUME}}` (XML-escape și `$` dublat) și secretele (înainte, `RunAsync` nu aplica niciun parametru). `WorkflowCatalog.FinantareBugetFile`.
- `KBot.Forexe/Workflows/finantare - Buget.wfl`: login (`IfExists` pe câmpul e-mail), așteptare lista de sectoare, `Select` pe sector, apoi `WaitForJS` care e adevărat doar când pe ecran e un rând **al sectorului ales** (sectorul e în `href` la «Vizualizeaza») și marchează ultimul rând cu data vizibilă; click «Descarca XML», fereastra «Alege tipul de export», «Pe programe», «Salveaza» + `Download`.
- `KBot.App/Finantare/FinantareBugetRobot.vb`: rulează robotul cu un `ForexeRunner` ȘI browser propriu (sesiunea FOREXE nu e atinsă), citește contul de pe server, șterge fișierul vechi, închide browserul la sfârșit. Sectorul = primele două cifre din `SessionContext.SectorSursa`; refuz cu mesaj la «Toate sursele».
- `KBot.App/Setari/Views/SetariFinantareView` (+ Designer; nav «Finantare.Org» în `SetariForm`): e-mail, parolă mascată (câmpul rămâne gol după salvare), «Salvează», «Descarcă bugetul», sectorul din bara de sus, arborele într-un `SplitContainer` redimensionabil (bloc bugetar → cod funcțional → linie; suma din dreapta = `cb_an_0`).
- Ajutor: secțiunea «Pagina «Finantare.Org»» în `contabil/setari.md` (`<!-- slice: ORG0-01 -->`).

**Decizii luate pe date, nu din presupunere:**
- Nu s-a făcut monitorul pentru pagină (`FinantareMonitor.js`) din plan: jurnalul de pe site a arătat că tabelul se ascunde în aceeași clipă cu alegerea sectorului, iar condiția «un rând al sectorului ales e pe ecran» (după `href`) e deterministă fără monitor. Scriptul din consolă rămâne doar pentru diagnostic.
- Locul paginii: Setări (are `SessionContext`, deci sectorul din bara de sus), nu o fereastră nouă în AVACONT — alegere de implementare, de confirmat.

## Fișiere atinse

Noi: `sql/ORG0_01_finantare_cont.sql`, `PYTHON/routes/forexe/finantare_cont.py`, `src/KBot.Domain/Finantare/FinantareCont.vb`, `src/KBot.Domain/Finantare/F1103.vb`, `src/KBot.Api/IFinantareApi.vb`, `src/KBot.Api/ApiClient.Finantare.vb`, `src/KBot.Forexe/Workflows/finantare - Buget.wfl`, `src/KBot.App/Finantare/FinantareBugetRobot.vb`, `src/KBot.App/Setari/Views/SetariFinantareView.vb` + `.Designer.vb`, `docs/PLANS/PLAN_ORG0.md`, `docs/worklog/state/KBOT_STATUS_ORG0.md`.
Modificate: `PYTHON/routes/forexe/__init__.py`, `src/KBot.Forexe/JobModels.vb`, `ForexeRunner.vb`, `WorkflowCatalog.vb`, `KBot.Forexe.vbproj`, `Models/WorkflowModels.FillAction.vb`, `Services/WorkflowParser.vb`, `Services/WflWriter.vb`, `Executor/Actions/WorkflowExecutor.Actions.Fill.vb`, `src/KBot.App/Setari/SetariForm.vb`, `SetariForm.Designer.vb`, `src/KBot.App/HelpContent/contabil/setari.md`, `tools/HelpCheck/Check-Help.ps1` (ramură nouă pentru familia ORG0), `docs/worklog/KBOT_STATUS.md`.

## Rezultate de verificare

- `dotnet build` pe `KBot.Api`, `KBot.Domain`, `KBot.Forexe`: **0 erori, 0 avertismente**. `KBot.App` compilat într-un folder separat (`-p:OutDir`, fiindcă KBot.App rula sub Visual Studio și ține DLL-urile): **0 erori, 0 avertismente**.
- Python: `ast.parse` curat pe `finantare_cont.py` și `routes/forexe/__init__.py`. Niciun test scris sau rulat (regula «fără teste»).

## Neverificat sau amânat

- **Nimic nu a rulat.** Robotul nu a fost pornit; `.wfl`-ul nu a fost parsat de executor; selectoarele (`WaitForJS` cu șablon backtick, `button[href*=bugetCheltuieli]`, `tr[data-kbot-pick='1']`) sunt scrise după HTML-ul dat, nu probate pe pagină. Prima rulare o face Adelina.
- Login: pașii vin doar din HTML-ul câmpurilor, fără jurnal; o autentificare refuzată se vede ca expirarea așteptării listei de sectoare.
- Descărcarea: linkul `download` pe blob (`2026_11_02_buget`, fără extensie) ar trebui să declanșeze `WaitForDownloadAsync`; neprobat. Fișierul se salvează sub numele fix `buget_finantare.xml`.
- `ForexeRunner.RunAsync` cu certificat `Nothing` și runner propriu: ocolește politica de certificate (`If _certificate Is Nothing Then Return`), dar `PinWindowGuardian` pornește și pentru acest job; neverificat că nu deranjează.
- Dacă executorul mai scrie undeva variabilele lui în clar (jurnal de depanare) nu s-a verificat: `Fill` e mascat, dar variabilele din memorie nu au fost auditate.
- Pagina Setări nevăzută pe ecran (designer scris de mână, la 144 dpi); tema nevăzută.
- Serverul: **scriptul SQL nerulat, ruta nepublicată**; fără el pagina arată «tabela nu există». Pași: scriptul pe SURSA («Interogare pe SURSA»), «Sincronizează unitățile», apoi publicarea `finantare_cont.py` și `__init__.py` cu repornirea serviciului. Serverul trebuie să aibă `cryptography` și `EF_TOKEN_KEY` (le are deja pentru E-Factura).
- Salvarea XML-ului într-un tabel: **nefăcută** (cerere explicită: deocamdată doar arbore). Cheia propusă e în plan, nehotărâtă.
- Nimic comis (regula casei: Adelina testează întâi; înregistrarea pentru Git abia după proba ei).
