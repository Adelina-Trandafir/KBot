# SLICE-ME11-01 — KBotAdmin: comanda «Rezervări pornite de la 0» (07.12.2026)

## Ce s-a schimbat și de ce

După SLICE-0092-03 trebuia căutat același defect în toate bazele. Comanda nouă, în grupa FOREXE, listează
rezervările cu valoare anterioară 0 deși indicatorul avea deja o rezervare cu valoare: anteriorul corect,
mărirea scrisă și cea corectă, revizia legată. Doar citire; merge pe o bază sau pe <TOATE BAZELE>.

## Fișiere atinse

- `PYTHON/routes/admin_cli/rezervari_de_la_zero.py` — nou, interogarea.
- `PYTHON/routes/admin_cli/admin_cli.py` — comanda în listă.
- `KBotAdmin/Views/CommandsView.Names.vb` — grupa FOREXE și textul «la ce să vă așteptați».
- `KBotAdmin/KBotAdmin.vbproj` — FileVersion 1.2.0.24.

Interogarea e aceeași cu `sql/0092_03_cauta_rezervari_pornite_de_la_zero.sql`.

## Verificare

Build KBotAdmin 0 avertismente / 0 erori; sintaxa celor două fișiere Python. Nerulat pe server, nevăzut pe ecran.

## Neverificat / rămas

- Fișierele Python le urcă operatorul; până atunci comanda nu apare în listă.
- Nu există buton de reparare; corecția datelor nu a fost cerută.
- Fără ajutor (KBotAdmin nu e în ajutorul aplicației). Fără commit/push.
