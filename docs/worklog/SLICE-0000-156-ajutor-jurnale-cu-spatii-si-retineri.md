# SLICE-0000-156 - ajutor: spatiu in codul de jurnal si retineri cu debit propriu (04.12.2026)

Felia ME10-01. Numarul `0000-156` l-a dat Adelina (04.12.2026).

## Ce s-a schimbat
- `contabil/nomenclatoare/jurnale.md`: codul de jurnal admite si spatiu.
- `contabil/nomenclatoare/sabloane.md`, sectiunile «Salarii» si «Salvare»: o retinere salvata cu alt debit decat creditul articolului il pastreaza,
  se salveaza asa, iar rindul de stare spune cate; una noua cu alt debit nu se salveaza.

## Teste
- `Check-Help.ps1 -Coverage -Map`: fara erori pentru cele doua pagini dupa randurile de stare (erorile ramase sunt dinainte).

## Neverificat / ramas
- Textul nu a fost vazut in fereastra de ajutor; capturile nu au fost refacute.
