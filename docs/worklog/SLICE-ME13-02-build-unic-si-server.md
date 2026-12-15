# SLICE-ME13-02 - un singur pachet K-BOT (fara tip Access / fara Access) si serverul

## Ce s-a schimbat si de ce
Cererea operatorului, 15.12.2026: «tipul de build NU va mai diferi pentru access/nonaccess». Continuare a ME13-01.
- `KBot.App.vbproj`: scoase `KBotAudience`, referinta catre `KBot.Access` si tinta `CopyAccessComponent`.
- `publish-release.ps1`: fara `-Audience` si `-KBotMigrator`, fara intrebarea «pentru cine», fara publicarea `KBot.Migrator` si `KBot.Access`; numele zip / setup fara `_noaccess`; `AVC.Migrator` ramane optional (`-AvcMigrator Yes`).
- `push-update.ps1`, `push-last-zip.ps1`, `rollback-update.ps1`: un singur pachet `KBot_<versiune>.zip`; `latest.json` scris plat (blocul ESTE fisierul, plus `driver`); citirea serverului fara `?access=`; pachetul care contine `KBot.Access.*` sau `Migrare\` este refuzat; `push-last-zip` pastreaza blocul `driver` al serverului (inainte il pierdea). Zipurile `_noaccess` vechi nu mai sunt luate in calcul.
- `publish-debug.ps1`: fara `KBot.Migrator` / `Migrare\`. `tools/KBotInstaller/KBot.iss`: fara `WithAccess`, `WithKBotMigrator`, componenta «Migrare» si scurtatura ei.
- `KBotAdmin/Scripts/ScriptCatalog.vb`: comutatoarele «Access», «Fara Access», «KBot.Migrator» dispar; ramane «AVC.Migrator».
- Server (`PYTHON/`): `routes/update.py` ignora `?access=` si serveste un singur pachet (un `latest.json` vechi, cu doua blocuri, tot se citeste: `non_access`, altfel `access`); instalatorul pentru utilizatori noi este `KBot_Setup_*.exe`. `routes/access.py` ramane DOAR ca raspuns fix `{"access": 0}` pentru clientii mai vechi (altfel ei nu mai verifica actualizarile); de sters cand nu mai exista clienti mai vechi decat ME13-02. `routes/migrare` si `routes/efactura/primite_access_routes` nu mai sunt importate / inregistrate (fisierele raman, cu `DEPRECATED.md` langa ele).

## Fisiere
`KBot.App/KBot.App.vbproj`, `publish-release.ps1`, `push-update.ps1`, `push-last-zip.ps1`, `rollback-update.ps1`, `publish-debug.ps1`, `tools/KBotInstaller/KBot.iss`, `KBotAdmin/Scripts/ScriptCatalog.vb`, `PYTHON/main.py`, `PYTHON/routes/update.py`, `PYTHON/routes/access.py`, `PYTHON/routes/efactura/__init__.py`, `PYTHON/routes/migrare/DEPRECATED.md` (nou), `PYTHON/routes/efactura/DEPRECATED_ACCESS.md` (nou).

## Teste
`dotnet build KBot.sln`: 0/0. Cele cinci scripturi `.ps1` si `.iss`: scripturile trec de parserul PowerShell; `update.py`, `access.py`, `main.py`, `efactura/__init__.py`: `py_compile` curat. Teste nerulate.

## Neverificat / de hotarat de operator
- Niciun script nu a fost rulat (nici publicarea, nici trimiterea pe server); `KBot.iss` necompilat (ISCC nerulat).
- **Tranzitia pe server:** primul `push-update.ps1` nou scrie `latest.json` in forma plata si urca `KBot_<v>.zip`; un client mai vechi care cere `?access=0` primeste acelasi pachet. Fisierele `_noaccess.zip` / `_noaccess.exe` vechi de pe server pot ramane; instalatorul nou trebuie urcat cu numele `KBot_Setup_*.exe`.
- Serverul nu a fost publicat (regula: deploy-ul il face operatorul). Pana atunci scripturile noi si serverul vechi se potrivesc doar partial (serverul vechi cere `?access=` doar pentru dezambiguizare si citeste forma plata ca pe blocul «access»).
- Ramase: rutele pe care aplicatia Access (VBA) le apeleaza cu X-Api-Key (`require_access_sync`, `routes/clasificatii.py` etc.), sincronizarea parolei cu serverul vechi (`legacy_updated`), randul `Setari.Access` din bazele unitatilor (`sql/0104_setari_access.sql`).
