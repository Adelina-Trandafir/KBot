# PYTHON (Flask API + web apps) - rules

Apply on top of the root `CLAUDE.md`. (Written without diacritics, RULE 0.)

## REGULA 00 - config.py NU ESTE ATINS NICIODATA

ORICE schimbare posibila a `config.py` PE SERVER este STRICT INTERZISA: nicio trimitere, copiere, suprascriere, editare sau stergere, prin niciun script. `PYTHON/config.py` de pe acest PC este un MOCK; cel real exista doar pe server. Acelasi lucru pentru alte fisiere cu secrete (`*.env`, `admin_settings.json`, chei). `tools/Push-Changed.ps1` le exclude in cod (trei verificari) si nu are comutator care sa ridice regula. O setare care cere `config.py` (de ex. `TEST_MODE`) o pune operatorul, de mana, pe server.

## CRITICAL - every element in HTML has an id (operator, 18.12.2026)

- Every element a page shows, written in an `.html` file or created from JavaScript, carries an `id`. Form fields (`input`, `textarea`, `select`) also carry a `name`. Chrome reports a field without them in DevTools > Issues ("A form field element should have an id or name attribute").
- A `<label for=...>` points at an id that exists in the page at load time. If the field is built later by JS, set `for` from the JS at the same moment as the id.
- Shared controls (`TextBox`, `CheckBox`, `DatePicker`) generate an id and a name when the screen gives none; a screen still gives its own readable id (`kchat-name`, `ade-working-days-year`).
- Done in the same task as any new or edited page or control: open DevTools > Issues on the page and leave it at zero.

## Database cursors - ALWAYS dictionary=True (operator, 17.12.2026)

- Every query written or edited from now on in `PYTHON/` runs on `cursor(dictionary=True)` and reads its columns BY NAME (`row["Clsf"]`, never `row[1]`, never `a, b = row`). A computed column gets an `AS` name.
- Watch out when changing an existing cursor: unpacking a dictionary row gives the column NAMES without any error. Change every read of that cursor together with it, including helpers that receive it.
- If `dictionary=True` cannot be used for ANY reason (a shared helper or caller that expects positions, a driver without it, a response that must stay a list, ...): **STOP and ask the operator for instructions.** Never fall back to positional reading on your own.
- Old positional code that a task does not touch stays as it is: no mass migration (operator's decision, 17.12.2026). It is fenced off instead: KBOTADMIN shows such queries with a padlock and does not edit them (SLICE-ME23-18). Never put a new or edited query on that list.

## Writing a query (operator, 18.12.2026)

- Every computed column gets `AS Name` (`COUNT(*) AS Nr`, `COALESCE(x, 0) AS Total`). The key in code is the label exactly as written in the SELECT.
- Two columns of one SELECT never share a name, in any letter case (`P.Denumire` and `D.DENUMIRE`: alias one of them), or one of them is lost in the dictionary row.
- One statement = one string literal or one named constant, with `%s` markers only (only `%s` is substituted: write `%`, never `%%`). Variable parts go through `utils/sql_text` (`sql_marks(n)`, `lock_sql`), so the catalog can anchor the text and KBOTADMIN can write it back.
- In the SAME task: update the SQL catalog (`catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json`, rules in `docs/rules/SQL_APLICATII_CATALOG.md`) and regenerate the list of queries read by position: `PYTHON\.venv\Scripts\python.exe tools\SqlLocked\generate.py` (from the repository root).
- Before registering the files, run the old and the new code on the LOCAL base only (WSL, `000_DEMO`) with the same requests: same answers, same table changes, every write rolled back. Never on the real server.

## CSS / code structure

- CSS is written in separate `.css` files, apart from HTML, JavaScript and Python. No `<style>` blocks, no stylesheet strings in JS, no `style` attributes for styling. Dynamic values a control needs (sizes, positioning, CSS variables) go through the control's API.
- Each application has one entry stylesheet with ordered imports, and CSS modules by responsibility: structure/context/navigation, pages or document families, nomenclatures, reports/preview, and responsive adaptations. Do not pile every page into a single CSS file.
- CSS of shared controls stays next to their components. App-specific adaptations go in that app's CSS, with selectors limited to that app.
- When splitting an existing stylesheet, keep the cascade order, selectors, values, media queries and relative URL resolution. Do not mix the reorganization with visual changes nobody asked for.
- No own code module (Python, JS, CSS, HTML) should exceed about 1000 lines. When one gets close, split it by responsibility, with explicit interfaces. Do not compress code or move lines around arbitrarily to hide an overrun. Third-party libraries and generated files are not rewritten for this limit.
- VERCON progress is recorded in `../implementare_vercon_v2.md` after every page/slice, with the files changed, the real state, and the limits of the verification.
