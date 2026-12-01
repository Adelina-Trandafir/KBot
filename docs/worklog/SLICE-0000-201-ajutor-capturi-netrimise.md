# SLICE-0000-201 - Ajutor: capturile FOREXE netrimise se sterg automat

01.12.2026. Felia de cod: [0106-02](SLICE-0106-02-capturi-netrimise-sterse-automat.md).

## Ce s-a schimbat

- `HelpContent/contabil/forexe/index.md`: sectiunea noua «Capturile de ecran din FOREXE»; eticheta `0106-02, 0000-201`.
- `help-version.txt` este deja 2026-12-01.

## Fisiere

- `src/KBot.App/HelpContent/contabil/forexe/index.md`

## Rezultate

`tools/HelpCheck/Check-Help.ps1`: nicio problema la `0106-02` / `0000-201`; in `contabil/forexe/index.md` raman doua
mai vechi (etichetele `0000-30`, `0000-31`).

## Neverificat / lasat

- Ajutorul nu a fost vazut pe ecran. Nicio captura noua.
