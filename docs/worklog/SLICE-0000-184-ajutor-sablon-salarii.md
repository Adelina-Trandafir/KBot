# SLICE-0000-184 - ajutor: sablonul de salarii (refuz la salvare, debit retineri, stergere retinere)

Data: 26.11.2026, pentru AV01-19.

## Ce s-a facut
- `HelpContent/contabil/nomenclatoare/sabloane.md`, sectiunile «Salarii» si «Salvare» (eticheta AV01-19):
  debitul retinerilor urmeaza creditul schimbat si se anunta, articolul salvat apare cum e salvat, intrebarea la
  stergerea unei retineri platite de un virament, refuzul la salvare cu numele liniei. `help-version.txt` = 2026-11-26.

## Test
- `Check-Help.ps1 -Coverage` si build App: vezi randul din status.

## Neverificat / amanat
- Reperul «Ajutorul e la zi pana la» nu s-a mutat: s-a acoperit doar AV01-19.
- Capturi: niciuna noua; infatisarea ferestrei nu s-a schimbat.
