# SLICE-SC01-05 — Transport cadre: serverul și regulile

## Ce s-a schimbat și de ce
- Salvare pe loc: `UPDATE` pe cheia rândului, `INSERT` doar pentru rând nou, `DELETE` doar pentru rând scos.
- Reguli (operator, 07.12.2026):
  - pe om și lună, un singur abonament lunar **sau** decont cu autoturismul, în toate subunitățile; abonamentele săptămânale pot fi mai multe;
  - un decont legat de operații contabile, OP sau extras nu se modifică și nu se șterge, iar pontajul persoanei rămâne;
  - autoturism cu abonament săptămânal din catalog: baza = zilele produsului (5 / 6 / 7).
- Mesajele de refuz numesc persoana și documentul.
- `POST /persoane`: persoană nouă, CNP verificat (`utils/persoane.cnp_of`), CNP existent refuzat (numele nu se suprascrie). Căutarea întoarce și CNP-ul.

## Fișiere
`PYTHON/routes/avacont/introducere_date/transport_cadre/`: `decont.py`, `storage.py` (nou), `routes.py`.

## Teste
Doar verificare de sintaxă.

## Neverificat
Nimic rulat cu baza de date. Persoana adăugată aici nu devine și partener (necesar probabil la ordinul de plată).
