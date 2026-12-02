# SLICE-ME01-47 - KBotAdmin: fereastra nu primeste clicuri cat lucreaza serverul

Data: 02.12.2026. Cerere: partea care comunica cu serverul sa emita «StartWorking si StopWorking pe care toate
elementele (initial toate - apoi vedem care raman) sa le asculte», plus «ErrorWorking care sa dea enabled si el,
dupa ce se pune eroarea in log». Hotarat: dezactivare, fara overlay. Plan: [PLAN_KBOTADMIN_SERVER_WORK.md](../PLANS/PLAN_KBOTADMIN_SERVER_WORK.md).

## Ce s-a facut

- `KBotAdmin/Server/ServerWork.vb` (nou): un singur contor pentru toata munca pe server si trei evenimente:
  `StartWorking` (primul inceput), `StopWorking` (ultimul terminat cu bine), `ErrorWorking(k_error)` (ultimul
  terminat cu eroare). `Begin()` la inceputul fiecarei usi spre server, `Done(eroare sau Nothing)` in `Finally`,
  deci dupa ce `Catch` a scris eroarea in `harness_errors.log`. Lucrari una in alta sau suprapuse: interfata se
  reactiveaza abia la ultima.
- Usile care il ridica: `AdminClient` (`ConnectAsync`, `CallRawAsync`, `CallAsync`, `CallStreamAsync`,
  `StreamLinesAsync`, `StreamAsync`, `UploadBytesAsync`, `DeleteRemoteAsync`), `PushService.Scan`,
  `DeploymentPublisher.Execute` (deci Publish / ListDebug / ForgetMissing / DeleteMissing), `LoginApi.SendAsync`.
- Refuzurile serverului (`AdminException`) se scriu acum in log si la usa (inainte le scria numai `UiRun.Guard`), ca
  `ErrorWorking` sa plece dupa log; prin `Guard` apar deci de doua ori in `harness_errors.log` (o data cu sursa usii, o
  data cu sursa paginii).
- `MainForm.ServerWork.vb` (nou, partial, inregistrat in `.vbproj` ca `Code`): asculta cele trei evenimente si
  dezactiveaza `ribbon` si `tlyMain` (arborele + paginile). Raman active bara de titlu (minimizare, inchidere in tray) si
  bara de stare (bara de progres, textul). Se comuta numai cele doua containere, deci fiecare control isi pastreaza
  propriul `Enabled`. Controlul care avea focusul il primeste inapoi. Evenimentele venite de pe alt fir (Publicare
  ruleaza in `Task.Run`) se trimit pe firul ferestrei; cine le aplica citeste starea din acel moment (`ServerWork.IsWorking`).
- Firul aplicatiei NU se blocheaza (s-ar opri redesenarea, bara de progres si liniile care curg).
- `KBotAdmin` FileVersion 1.2.0.20.

## Fisiere

- `KBotAdmin/Server/ServerWork.vb` (nou), `KBotAdmin/MainForm.ServerWork.vb` (nou)
- `KBotAdmin/Server/AdminClient.vb`, `KBotAdmin/Server/PushService.vb`, `KBotAdmin/Server/DeploymentPublisher.vb`,
  `KBotAdmin/Server/LoginApi.vb`, `KBotAdmin/MainForm.vb` (un rand: `ListenToServerWork()`), `KBotAdmin/KBotAdmin.vbproj`
- `docs/PLANS/PLAN_KBOTADMIN_SERVER_WORK.md` (nou)

## Test

- `dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 erori, 0 avertismente.
- Nerulat, nevazut pe ecran.

## De stiut / ramas

- Ribbonul nu se deseneaza gri cand e dezactivat (doar nu mai primeste clicuri); arborele si paginile da. Griul
  ribbonului ar fi o schimbare in `KBot.Controls`.
- Exceptiile (ce ramane activ) sunt de hotarat. Primul candidat: caseta de jurnal a sincronizarii, care in timpul unei
  rulari lungi nu se mai poate derula. Un control dintr-un container dezactivat nu poate fi activat singur: o exceptie
  cere dezactivarea cu un nivel mai jos pe pagina respectiva.
- Ferestrele de dialog nu asculta. Doua cheama serverul cat sunt deschise: `RightsForm` isi dezactiveaza deja singura
  grila pe durata apelului; `LinkValueForm` cauta pe server in timp ce operatorul scrie, deci dezactivarea i-ar fura
  tastele (lasata intentionat activa). `ConnectionForm` ruleaza inainte de MainForm.
- Mersul cu sagetile prin arborele de baze sau prin «Tabele» asteapta acum fiecare incarcare: arborele e dezactivat
  pana vine raspunsul, apoi primeste focusul inapoi.
- Fara ajutor: KBotAdmin nu are ajutor (nu ajunge la clienti).
