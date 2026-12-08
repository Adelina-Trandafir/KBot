# SLICE-CAB0-06 - un singur buton «Salveaza» in «Operatiuni necorelate»

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026): un singur buton, care salveaza DOAR ce e bifat; nimic bifat = buton inactiv.

- «Salveaza» inlocuieste «Salveaza tot» si «Salveaza randul» (CAB0-03). Bifa ramane automata (rand complet).
- Randurile bifate se salveaza toate sau niciunul, cate o nota pe numar, si ies din tabel; fereastra se inchide cand nu
  mai ramane niciunul.
- Un rand nebifat cu numarul unei note care se salveaza: daca e pe alt angajament, nu se salveaza nimic; altfel
  operatorul e intrebat si randul primeste urmatorul numar liber.

## Fisiere

`KBot.App/KBotForm/Views/NoteCab`: `CabNoteForm.vb`, `CabNoteForm.Save.vb`, `CabNoteForm.Designer.vb`, `CabNoteForm.resx`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): fara erori.

## Neverificat sau amanat

- Fereastra neincercata de operator.
