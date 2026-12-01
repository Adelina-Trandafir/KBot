# SLICE-0000-188 - Ajutor: listele, clasificatia si bifa CM din sablonul de salarii

27.11.2026. Numar dat de operator. Felia de cod: AV04-03.

## Ce s-a schimbat

`HelpContent/contabil/nomenclatoare/sabloane.md`, sectiunea «Salarii» (etichete `AV04-03, 0000-188`):

- fereastra «Clasificatia articolului», deschisa de «+» pe capitol;
- tabelul «Angajamente» fara coloana clasificatiei;
- lista conturilor (arbore pe clase, cautare dupa simbol sau denumire) si lista partenerilor (cod si denumire), cu
  denumirea la mouse pe casuta;
- a doua bifa «CM» e refuzata cu mesaj; articolele care au deja mai multe raman asa.

## Fisiere

- `src/KBot.App/HelpContent/contabil/nomenclatoare/sabloane.md`

## Rezultate

`tools/HelpCheck/Check-Help.ps1`: nicio observatie despre acest subiect (verificarea are observatii mai vechi la alte
subiecte).

## Neverificat / lasat

- Ajutorul si fereastra nu au fost vazute pe ecran. Nicio captura noua.
