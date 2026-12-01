# SLICE-ME09-02 — KBotAdmin: tabele din AVACONT_COMUN, grupuri Parteneri_/Clasificatii_, «-Run» la AVC.Migrator, panouri in «Interogari unice» (01.12.2026)

## Ce s-a schimbat si de ce

1. **«Baze de date» > «Tabele» pe radacina.** Cu radacina arborelui principal aleasa («TOATE BAZELE»), pagina arata acum tabelele din
   `AVACONT_COMUN` (inainte: mesajul «alegeti o singura baza»). Serverul refuza schema comuna in `db-*`; `_one_db` o accepta acum, doar la citire.
   Grupul `_Interogari` nu apare pe `AVACONT_COMUN` (interogarile ruleaza doar pe bazele unitatilor).
2. **Grupuri noi in arborele de tabele:** `Parteneri_` si `Clasificatii_`, ca `EF_`, `TZ_` etc. Tabelul numit exact ca prefixul
   (`Parteneri`, `Clasificatii`) ramane in grup ca tabel propriu: clic pe grup il deschide, la expand apar celelalte tabele (fara prefix in nume).
3. **`publish-avc-migrator.ps1 -Run`** porneste `AVC.Migrator.exe` dupa publicare (si semnare); in pagina «Scripturi» e bifa `run`.
4. **«Interogari unice»:** textul interogarii, jurnalul si istoricul sunt in `SplitContainer`-e, redimensionabile cu mouse-ul
   (sus text, jos jurnal | istoric), in locul randurilor cu procente din `tlyMain`.

## Fisiere atinse

`KBotAdmin/Views/DbBrowserView.vb`, `PYTHON/routes/admin_cli/admin_dbview.py`, `publish-avc-migrator.ps1`,
`KBotAdmin/Scripts/ScriptCatalog.vb`, `KBotAdmin/Views/OnceQueryView.Designer.vb`.

## Verificare

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 erori (dupa fiecare dintre cele patru schimbari). Nerulat, nevazut pe ecran; scriptul `-Run` nerulat;
Python necompilat/netestat. Fara ajutor (KBotAdmin e privat).

## Ramas

- `admin_dbview.py` trebuie pus pe server de operator; pana atunci radacina da «Baza ceruta nu este valida».
- Pozitiile initiale ale separatoarelor din «Interogari unice» (180 px sus, 370 px jurnal) sunt alese de mine, nevazute.
