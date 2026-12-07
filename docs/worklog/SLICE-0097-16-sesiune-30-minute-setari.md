# SLICE-0097-16 - sesiunea tine 30 de minute de la ultima cerere; «Setări» se reautentifica

Cererea operatorului, 07.12.2026, dupa jurnalul `jurnale_alti_utilizatori/jurnal_20261207_195154.txt` («Sesiune necunoscută»
la «Salvează» in Setari > Finantare.Org). Slice-ul: «ultimul care a lucrat pe conectare / sesiune / server» = 0097
(0097-13), primul sub-slice liber = 16.

## Ce s-a schimbat si de ce

- **Cauza:** serverul taia sesiunea la 30 de minute de la autentificare, oricat se lucra, iar paginile din «Setări» chemau
  serverul fara reautentificare.
- **Server (`session_store.py`):** fereastra de inactivitate 20 -> 30 de minute; plafonul de la autentificare scos. Il
  pastreaza doar sesiunea de schimbare a parolei initiale (10 minute). Cheia Redis traieste cu 10 minute peste sesiune, ca
  motivul sa ramana «expirata», nu «necunoscuta».
- Acelasi magazin de sesiuni serveste si ce mai foloseste `require_session` (de ex. VERCON), plus portalul parintilor ADECHIT
  (aceeasi clasa, spatiu separat): regula noua li se aplica si lor.
- **Client:** `SetariForm.UseReauth`; `KbotForm.DeschideSetari` ii da plasa `WithReauth`. Trec prin ea: Finantare.Org, Semnare
  DDF, Unitate (date + conturi), FOREXE (stergerea lunii din istoric). La schimbarea parolei trece intai o cerere fara efect
  (`GetMyUnitsAsync`), pentru ca serverul raspunde 401 si la parola actuala gresita.
- Daca reautentificarea se face pe alta unitate, cererea nu se mai trimite.

## Fisiere atinse

- Server: `PYTHON/routes/auth/{session_store,guard}.py`.
- Teste server: `PYTHON/tests/test_{session_store,redis_session_store,auth_login_session}.py`.
- Client: `src/KBot.App/KBotForm/KbotForm.Chrome.vb`, `Setari/SetariForm.vb`, `Setari/Views/Setari{Aplicatie,Finantare,Forexe,Info,SemnareDdf,Unitate}View.vb`.
- Teste client: `tests/KBot.App.Tests/SetariReauthTests.vb` (nou).
- Ajutor: `HelpContent/contabil/autentificare.md` (0000-219).

## Rezultate

- Pytest, cele trei fisiere de sesiune: 35 trecute.
- `SetariReauthTests`: 2 trecute. `dotnet build src/KBot.App`: 0 avertismente, 0 erori.
- `dotnet build KBot.sln`: 2 erori in `tests/KBot.Api.Tests/ApiClientTests.vb` (liniile 246 si 864, `Salarii` nu mai exista),
  in fisiere neatinse de aceasta felie.

## Neverificat / amanat

- **Server nepublicat**; pana la publicare ramane regula veche (20 / 30 de minute). Nimic vazut pe ecran.
- Probate prin test doar Finantare.Org si Semnare DDF; celelalte pagini sunt doar compilate.
- «Tokenul meu» (Setari > Autentificare) are sesiunea lui, cu parola si cod: neschimbat.
- Alte ferestre din afara «Setari» nu au fost verificate pentru aceeasi problema.
- `contabil/online.md` descrie portalul web, care are cronometrele lui: neschimbat.
- Neinregistrat pentru publicare (se face dupa proba). Nimic comis.

## Partea a doua (07.12.2026): pagina FOREXE, note de corectie, document semnat, robot

Cererea operatorului, dupa verificarea celorlalte ferestre.

### Ce s-a schimbat si de ce

- **Plasa pentru codul fara fereastra:** `KBot.Common/ShellReauth.vb` + `KBot.App/Auth/ShellReauthNet.vb`. O pun fereastra
  principala si ferestrele directorului. Muta apelul pe firul ferestrei si nu repeta nimic pe alta unitate.
- **Pagina FOREXE (urgent):** marcajul si verificarea «rezervari fara revizie» trec prin plasa. Pagina astepta 8 secunde si
  apoi salva fara marcaj; acum K-BOT o anunta cand deschide fereastra de conectare (`waitMarcaj`) si asteapta fara limita.
  Fara conectare, salvarea NU se trimite si rezervarea nu incepe (alegere facuta de mine, de confirmat). La alte erori
  (server cazut) comportamentul vechi ramane.
- **Nota de corectie:** «Salveaza», omiterea si incarcarea PDF-ului se reautentifica.
- **Document semnat:** incarcarea (si reincercarea copiilor pastrate) trece prin plasa.
- **Robot:** semnal de viata, nu stare pe server (hotarat de operator dupa varianta cu «pauza» de 8 ore, scoasa): o citire
  mica (`GET /api/auth/my-units`) la pornirea rularii, apoi la fiecare 10 minute cat tine (o rulare mai scurta nu trimite
  nimic intre) si la sfarsit sau eroare. Daca K-BOT cade, sesiunea expira singura. Autentificarea trece de poarta inchisa
  a robotului, ca o reconectare sa nu se blocheze dupa el. In `auth.py` nu se pune nimic.
- **Conversia Excel pe server:** niciun workflow din proiect nu o cere (`parseExcel`); neschimbata.

### Fisiere atinse

- Server: nimic in plus fata de prima parte.
- `KBot.Common/{ShellReauth (nou),MarcajeRecente}.vb`, `KBot.Api/AuthApi.vb`.
- `KBot.Forexe/Executor/WorkflowExecutor.Watch.vb`, `Services/JavaScripts/ForexeWatch.js`.
- `KBot.App`: `Auth/ShellReauthNet.vb` (nou), `Program.vb`, `Forexe/Robot/ForexeController.vb`, `KBotForm/{KbotForm,KbotForm.Chrome}.vb`,
  `KBotForm/Operations/KbotForm.CabNotes.vb`, `KBotForm/Views/NoteCab/CabNoteForm.vb`, `Documents/Signing/PendingPdfUploads.vb`,
  `Director/{DirectorForm,DeSemnatRestransForm}.vb`.
- Ajutor: `HelpContent/contabil/autentificare.md` (0000-219).

### Rezultate

- Build `KBot.App` si `KBot.App.Tests`: 0 avertismente, 0 erori. `node --check` pe `ForexeWatch.js`: trecut.
- Pytest, cele trei fisiere de sesiune: 35 trecute.

### Neverificat / amanat

- Nimic rulat in aplicatie sau pe FOREXE: asteptarea paginii, fereastra de conectare peste browserul andocat, semnalele
  robotului sunt doar compilate. Fara teste noi de client.
- **Server de publicat:** `session_store.py` si `guard.py` din `routes/auth/`.
- Ramase neschimbate: deschiderea / tiparirea PDF-urilor, «Trimite eroarea», jurnalele serverului, numaratoarea tiparirilor.
