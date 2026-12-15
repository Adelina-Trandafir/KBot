# PLAN ME13 - K-BOT fara nicio legatura cu Access

Cererea operatorului (15.12.2026): din K-BOT dispare orice legatura cu Access. Ramane DOAR `AVC.Migrator`, care
preia date din vechiul program. In rest nu mai exista pagina de setari Access, butoanele «Trimite in Access» /
«Preia din Access», nici tipul de build diferit pentru Access / fara Access. `KBot.Migrator` este deprecated si nu
mai conteaza. Modulele Python ale migrarii nu se sterg: raman in afara programului si se documenteaza ca deprecated.

## Ordinea

1. **ME13-01 - clientul.** Butoanele din panglica (`AvacontMain`), handlerul din `ClasificatiiBugetView`, E-Factura
   (`FacturiCumparareView.Access.vb`), `AccessBridge` / `AccessFeature`, `ServerSettings.AccessEnabled`,
   `AppSettings.AccessRegistryPath`, `KBot.Access`, DTO-urile Access din `KBot.Domain`, interfata Access din
   `IEFacturaApi`, fereastra de proba Access din DevHarness, `ClientProfile` si `IAccessTypeApi`; actualizarile nu
   mai intreaba «ce fel de client este». Ajutorul.
2. **ME13-02 - build unic si serverul.** Un singur pachet: `publish-release.ps1`, `push-update.ps1`,
   `push-last-zip.ps1`, `rollback-update.ps1`, `publish-debug.ps1`, `KBot.iss`, `KBotAdmin` (Scripturi), `KBot.sln`,
   `KBot.App.vbproj`. Serverul: `routes/update.py` ignora `?access=`; `routes/access.py` ramane doar ca raspuns fix pentru
   clientii mai vechi; `routes/migrare` si `routes/efactura/primite_access*` scoase din program (nu sterse).

3. **ME13-03 - parola.** Schimbarea parolei nu mai e oglindita pe serverul vechi (client + `auth.py`).

## Ramane (decizia operatorului)

- `AVC.Migrator` si tot ce citeste fisiere Access pentru el (inclusiv `KBot.Common/AccessFilePassword.vb`, `FastExit.vb`).
- Rutele Python pe care aplicatia Access (VBA) le apeleaza cu cheia X-Api-Key (`require_access_sync`, ex. in
  `routes/clasificatii.py`) si `Setari.Access` din bazele unitatilor: nu sunt legaturi ale clientului K-BOT; de hotarat separat.
