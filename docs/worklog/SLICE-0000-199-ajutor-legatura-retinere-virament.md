# SLICE-0000-199 - Ajutor: legatura retinere - virament din sablonul de salarii

30.11.2026. Numar dat de operator. Felia de cod: AV04-04.

## Ce s-a schimbat

`HelpContent/contabil/nomenclatoare/sabloane.md`, sectiunea «Salarii» (etichete `AV04-04, 0000-199`): coloanele «Virament» si «Reținere»,
lista fara tastare, mutarea legaturii, refuzul, articolele cu mai multe viramente pe o retinere.

## Fisiere

- `src/KBot.App/HelpContent/contabil/nomenclatoare/sabloane.md`

## Rezultate

`tools/HelpCheck/Check-Help.ps1 -Coverage -Map`: 399 erori in tot ajutorul (mai vechi); nicio linie despre subiectul `sabloane`. Build `KBot.App`: 0 avertismente, 0 erori.

## Neverificat / lasat

- Ajutorul si fereastra nu au fost vazute pe ecran. Nicio captura noua.
