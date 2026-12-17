# SLICE-ME23-14 - Fisierul sursa, colorat ca in VS Code, pe pagina PYTHON

16.12.2026.

- Dublu-clic pe o frunza din arborele paginii PYTHON: in locul SQL-ului si al rezultatelor apare fisierul ei, doar pentru citire,
  in editorul Monaco, cu linia interogarii selectata si adusa la mijloc. Sub un fisier de folosire se deschide acel fisier, la linia
  folosirii.
- «Închide fișierul» (ribbon, grupul «Catalog SQL», apare doar cu un fisier deschis) sau un clic pe alta intrare readuce SQL-ul.
  Cat timp fisierul e deschis, «Rulează» si «Verifică SQL» sunt inactive.
- Editorul: `monaco-editor` 0.58.0 (npm, folderul `min/vs`, MIT) in `KBotAdmin/Monaco/`, copiat langa program; pagina
  `editor.html`, servita din folder sub numele `kbot-editor.local`, fara iesire din el. Tema `vs` / `vs-dark` dupa tema programului.
- Pachet nou: `Microsoft.Web.WebView2` 1.0.4402.50 (partea WPF e scoasa din referinte). Cere runtime-ul WebView2 din Windows; datele lui
  stau in `%LOCALAPPDATA%\KBotAdmin\WebView2`.

Fisiere: `KBotAdmin/Views/SourceFileView*.vb` (nou), `Monaco/` (nou), `Views/ApplicationSqlView*.vb`, `MainForm*.vb`,
`KBotAdmin.vbproj`, `.rgignore`. Build KBotAdmin: 0 erori; publicarea de proba contine `Monaco\` si `WebView2Loader.dll`.
Nerulat, nevazut.
