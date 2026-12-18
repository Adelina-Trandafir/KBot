# SLICE-AD21-03 — Lista extraselor încarcă toată luna aleasă

Data: 18.12.2026. Număr de felie dat de Adelina; varianta aleasă de ea: **pe server (Python)**, luna extraselor.

## Cerere

La o unitate, extrasele din decembrie 2026 erau toate în bază (2.12–17.12, 279 de încasări neasociate cu CNP), dar în fereastra de asociere se vedeau doar de la 9.12. Adelina a cerut ca fereastra să încarce **toate** încasările neasociate din luna extraselor aleasă.

## Cauza

`available()` din `routes/adechit/bank_associations.py` întorcea 150 de rânduri odată, de la cele mai noi la cele mai vechi. Primele 150 ajungeau până la mijlocul zilei de 9.12; restul se aducea numai cu butonul «Mai multe încasări». Baza era în regulă (interogarea de diagnostic: toate zilele 2–8.12 aveau CNP și nicio asociere).

## Ce s-a schimbat

- `routes/adechit/bank_associations.py`: constantele `PAGE_ROWS = 150` și `MONTH_ROWS = 2000`. `available(repo, args, whole_month=False)`: când `whole_month` este adevărat **și** s-a ales o lună (`period`), pagina este `MONTH_ROWS`; altfel rămâne `PAGE_ROWS`. `LIMIT 151` a devenit `LIMIT %s` (valoarea `page_rows + 1`), iar tăierea rândurilor și `next` folosesc `page_rows`.
- `routes/adechit/__init__.py`: ruta `/api/adechit/bank-extracts` apelează `available(..., whole_month=True)`. Previzualizarea automată (`bank_preview.py`) apelează `available` ca înainte, deci rămâne pe 150 de rânduri (are un `select` pe rând și salvează cel mult 150 odată).
- `static/js/adechit/bank-associations.js`: dacă serverul întoarce totuși `next` (luna are peste 2000 de încasări), apare avertizarea «Luna are foarte multe încasări neasociate…»; butonul «Mai multe încasări» rămâne pentru rest.
- `static/help/adechit.json`: textul despre «Mai multe încasări» a fost adus la zi, cu eticheta `AD21-03`.
- Catalogul SQL: interogarea din `available` are acum `LIMIT %s` (un parametru, tip întreg), amprentele și pozițiile celor 2 fișiere au fost recalculate (101 poziții verificate pe octeți și pe `span_sha256`, fără nepotriviri). `KBotAdmin/Json/sql_blocate.json` regenerat: fără schimbări (interogarea se citește după nume).

## Limite

- Peste 2000 de încasări într-o lună, lista se oprește la 2000, cu avertizare și buton.
- Fără o lună aleasă, lista rămâne pe pagini de 150.
- Previzualizarea automată (modul «auto») nu se schimbă.

## Verificări

Efectuat:

- Parsare AST a celor două fișiere Python; verificarea pozițiilor din catalog față de fișierele noi (101 poziții, fără nepotriviri).
- **Probat de Adelina (18.12.2026)** în aplicație, cu publicarea de debugging: luna decembrie se încarcă întreagă, fără apăsarea butonului.
- **Rulat pe baza locală `000_DEMO` (WSL), numai `SELECT`, 18.12.2026:** `available()` vechi (din `HEAD`) față de cel nou. Fără lună aleasă, răspunsul nou este identic cu cel vechi (fără filtre, cu căutare, cu dată de început și de sfârșit, cu lună). Cu luna aleasă și `whole_month`, rândurile sunt aceleași, în aceeași ordine, ca paginile vechi puse cap la cap, iar `next` este gol. Cu `MONTH_ROWS` pus temporar la 1, 2 și 3, `next` este mereu id-ul ultimului rând afișat, iar paginile puse cap la cap dau toate cele 4 încasări, în aceeași ordine. Nu s-a scris nimic în bază.

**Neverificat:** datele locale au doar 4 încasări într-o singură lună, deci limita reală de 2000 și avertizarea din fereastră nu au fost încercate pe volum mare; nu s-au rulat teste automate.

## Fișiere

`PYTHON/routes/adechit/bank_associations.py`, `PYTHON/routes/adechit/__init__.py`, `PYTHON/static/js/adechit/bank-associations.js`, `PYTHON/static/help/adechit.json`, `PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json`, `ADECHIT_STATUS.md`, `docs/worklog/state/ADECHIT_STATUS_ADE20-ADE29.md`, acest worklog.
