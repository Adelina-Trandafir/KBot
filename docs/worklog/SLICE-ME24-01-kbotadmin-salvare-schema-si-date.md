# SLICE-ME24-01 - KBotAdmin, «Tabele»: salvare schema si date in fisier

## What changed and why

Operator request (14.12.2026). On the page «Tabele» the right end of the ribbon gets, from left to right, before «Publica Admin»:

| Group | Buttons | What is saved | Shown |
|---|---|---|---|
| Avacont_Sursa | «Salvează schema» | structure of AVACONT_SURSA | always on the page |
| Baza de date | «Salvează schema», «Salvează schema + date» | the database chosen in the left tree; «TOATE BAZELE» = AVACONT_COMUN | always on the page |
| Tabele | «Salvează schema», «Salvează schema + date» (+ «Jurnal navigare») | the table chosen in the tree of tables | buttons only on a bold row |

- Every button asks for the file (`SaveFileDialog`); the last path of EACH button is kept in `admin_settings.json` (`DumpPaths`) and offered again,
  also when another table or database is chosen.
- New server verb `schema-dump` (`PYTHON/routes/admin_cli/admin_schema_dump.py`, read only): mariadb-dump into a temporary file (password by
  environment, not on the command line), then KBotAdmin brings it over SFTP and deletes it; files older than 6 h are removed by a later run.
- The dump has no `CREATE DATABASE` / `USE`: it restores into the database it is given to. A database dump carries views, triggers, routines and events.
- A download goes to `<file>.part` first, so a failed one leaves an earlier file untouched.
- `KBotRibbon.ExtraRightGroups` (new, additive): the ribbon had only two groups at the right end.

## Files touched

`KBotAdmin/MainForm.Dump.vb`, `KBotAdmin/Server/SchemaDump.vb` (new), `MainForm.vb`, `MainForm.Designer.vb`, `Views/DbBrowserView.vb`,
`Views/DbBrowserView.Tree.vb`, `Core/AdminSettings.vb`, `Ssh/SftpSession.vb` (`DownloadFile`), `Server/AdminClient.vb` (`DownloadFileAsync`),
`KBotAdmin.vbproj` (1.2.0.31), `KBotAdmin/README.md`; `src/KBot.Controls/Ribbon/KBotRibbon.vb`, `KBot.Controls.vbproj` (1.86.13.0);
`PYTHON/routes/admin_cli/admin_schema_dump.py` (new), `admin_cli.py`.

## Test results

`dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 warnings, 0 errors. The Python files parse. Nothing run, nothing seen on screen.

## Unverified / deferred

- Server: `admin_schema_dump.py` (new) and `admin_cli.py` must be pushed by hand; until then the buttons answer «verb necunoscut».
- Not seen on screen: the three groups need room at the right end; on a narrow window they can cover the groups of the tab.
- The dump itself (privileges for routines / events of the server account, size of a data dump over SFTP, the 30 min limit) is untried.
