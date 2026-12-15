# SLICE-ME13-01 - K-BOT: eliminarea legaturii cu Access din client

## Ce s-a schimbat si de ce
Cererea operatorului, 15.12.2026 (plan: `docs/PLANS/PLAN_ME13_ELIMINARE_ACCESS.md`): K-BOT nu mai are nicio legatura cu Access; ramane doar `AVC.Migrator`.
- Panglica `AvacontMain`: dispar «Trimite in Access» si «Preia din Access» (grupul formularului, fereastra Facturi primite) si «Trimite in Access» din fereastra Clasificatii (`ClasificatiiBugetView`: butonul, tasta, handlerul `RunSendAccess`). Designer + `.resx` curatate.
- Facturi primite: `FacturiCumparareView.Access.vb` sters, impreuna cu `PreiaDinAccessAsync` / `TrimiteInAccessAsync` din `FacturiCumparareForm` si `RunPrimiteAccess` din `KbotForm.EFactura.vb`.
- `KBot.Common`: `AccessBridge.vb` (puntea catre `KBot.Access.dll`, `AccessFeature`) sters; `ServerSettings.AccessEnabled` / `KeyAccess` scoase; `AppSettings.AccessRegistryPath` (calea `cale.accdb`, fosta pagina «Access» din Setari) scoasa; `ClientProfile.vb` sters. Raman `AccessFilePassword` si `FastExit` (le foloseste `AVC.Migrator`).
- `KBot.Api`: `IAccessTypeApi` / `AccessTypeApi` sterse; `ApiClient.EFactura.Access.vb` sters si cele 4 metode Access din `IEFacturaApi`; `IUpdateApi` / `UpdateApi` fara varianta cu `access`.
- `KBot.Domain`: `AccessEfDtos.vb`, `AccessPartners.vb` sterse.
- Proiectul `KBot.Access` sters (si din `KBot.sln`); `KBot.DevHarness`: `AccessProbeForm` sters; `StartupLauncherForm`: pornirea «Proba Access» scoasa.
- Actualizarile: `AppUpdateService` nu mai afla «ce fel de client e»; verificarea de la pornire ruleaza ca la orice client (`Program.vb`), `LoginForm` pierde cronometrul si intrebarea (`UpdateCheckPending`, `ExitForUpdate`, parametrul `updates`), `UpdateProgressForm` fara parametrul `access`; `KBot.Tray` (`SignerWindows`) apeleaza `LoginForm` fara argumentul `Nothing`.
- Ajutor: `clasificatii.md` fara sectiunea «Trimite in Access» (eticheta `ME13-01`).

## Fisiere
`KBot.App` (Avacont/AvacontMain*, Avacont/Nomenclatoare/ClasificatiiBugetView.vb + ClasificatiiForm.vb, EFactura/Forms/FacturiCumparareForm.vb, EFactura/Views/.../FacturiCumparareView.Access.vb [sters], KBotForm/Integrations/KbotForm.EFactura.vb, Auth/LoginForm*.vb, Update/*, Program.vb, Startup/StartupLauncherForm.vb, Setari/Views/SetariInfoView.vb, KBot.App.vbproj, HelpContent/contabil/nomenclatoare/clasificatii.md), `KBot.Common` (ServerSettings, AppSettings, AccessBridge [sters], ClientProfile [sters]), `KBot.Api` (IEFacturaApi, IUpdateApi, UpdateApi, 3 fisiere sterse), `KBot.Domain` (2 sterse), `KBot.DevHarness` (AccessProbeForm* [sters]), `KBot.Access` [sters], `KBot.Tray/SignerWindows.vb`, `KBot.sln`.

## Teste
`dotnet build KBot.sln`: 0 erori, 0 avertismente. Teste nerulate (regula: nu se ruleaza). Nu am modificat teste; `UpdateApiTests` foloseste doar apelurile fara `access`, care raman.

## Neverificat / lasat
- Nerulat si nevazut pe ecran (nici pornirea, nici login, nici panglica Facturi primite / Clasificatii).
- Ajutorul: tag cu `ME13-01`; numarul `0000-NN` al slice-ului de ajutor il da operatorul.
- Mesajul «Serverul vechi (Access) NU a putut fi actualizat» (parola schimbata, `LegacyUpdated`) ramane: legatura cu serverul vechi nu a fost cerut explicit; de hotarat.
- Fisierele vechi `KBot.Access.dll` ramase pe PC-urile care s-au actualizat nu mai sunt incarcate de nimeni; actualizatorul nu sterge ce nu e in pachet.
