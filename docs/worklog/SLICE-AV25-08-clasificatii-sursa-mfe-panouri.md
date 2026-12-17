# SLICE-AV25-08 - Clasificatii: sursa M/F/E, panouri redimensionabile, coloane in procente, «Deschide angajamentul»

Cererea Adelinei (16.12.2026). Slice automat (clasificatii = AVnn). Ajutor 0000-272, grila DGV0-19.

## Ce s-a schimbat

- Coloana de sursa (buget si rectificari): fara text in antet, litera M / F / E colorata din tema, eticheta de antet «Sursa Valori»;
  fara filtru si sortare (palnia ar acoperi eticheta).
- F/E se judeca fata de valorile salvate din Finantare.org (ORG_Buget + ORG_BugetCheltuiala): initialul dupa (IdClsf, an),
  rectificarea dupa (IdClsf, numarul documentului). Fara coloane noi si fara script SQL. `finantare_valori.py` (nou) calculeaza;
  `clasificatii_edit.py` trimite «fin» la citire si hotaraste sursa la salvare. Daca locul are raspunsuri diferite in mai multe
  versiuni, valoarea ramane necunoscuta (randul schimbat ramane E).
- Grila «Angajamente»: antet fix «Angajamente» (fara clasificatie si numar), eticheta pe prima coloana, coloana de optiuni cu
  «Deschide angajamentul» (inchide fereastra si selecteaza angajamentul in K-BOT).
- Arborele si grilele stau in trei `SplitContainer` (acelasi panou ca in restul aplicatiei).
- Coloanele in procente, prima e cea elastica; Trim. 1-4 si Total 18% peste tot. In grilele de buget data, sursa si stergerea au latime fixa (100 / 30 / 34), altfel suma ar trece de 100%. Coloanele cu sume nu coboara sub 88 (incape 9.999.999,99).
- Randul «Buget + rectificari» avea o coloana mai putin (sursa), deci trimestrele nu stateau sub cele de sus: adaugata.

## Pagina Venituri si eticheta pe celula

- M / F / E au eticheta si pe celula, nu doar in antet.
- Pagina «Venituri» are aceeasi asezare (panouri `SplitContainer`, procente, arborele la 30%). Nu are coloana de sursa si nici
  grila de angajamente.

## Publicare

Server: `routes/forexe/clasificatii_edit.py` si `routes/forexe/finantare_valori.py` (nou), impreuna, apoi aplicatia.

## Verificat

Build `KBot.App` 0 erori, 0 avertismente; `ast.parse` pe cele doua fisiere Python. NERULAT: nici server, nici ecran.
