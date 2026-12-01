# SLICE-AV01-19 - sablonul de salarii nu schimba nimic fara sa spuna

Data: 26.11.2026. Decizia operatorului: «EXCLUS ASA CEVA» (serverul inlocuia debitul unei retineri); salvarea refuza si
numeste linia.

## Ce s-a facut si de ce
- Server (`sablon_salarii.py`, `_verifica_legaturi`): debitul (cont + partener) al unei retineri diferit de creditul
  articolului -> salvarea e refuzata cu numele liniei (inainte: inlocuit fara mesaj). Un virament care arata spre o
  retinere ce nu mai e in articol -> refuz cu numele liniei (inainte: legatura stearsa fara mesaj).
- Fereastra: un articol salvat se arata exact cum e salvat (inainte rescria debitul retinerilor la fiecare afisare, deci
  refuzul nu ar fi aparut niciodata). Cand operatorul schimba creditul articolului, debitul retinerilor il urmeaza si
  randul de stare spune la cate randuri. Stergerea unei retineri platite de un virament intreaba (Da: legatura se scoate;
  Nu: nimic).

## Fisiere
- `PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py`
- `src/KBot.App/Avacont/Configurari/SablonSalarii/Views/SablonSalariiView.vb`
- NOU `.../Views/SablonSalariiView.Retentions.vb`; `src/KBot.App/KBot.App.vbproj`
- Ajutor: `SLICE-0000-184-ajutor-sablon-salarii.md`

## Test
- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, 0 avertismente.
- Server: doar verificare de sintaxa (Python). Nimic rulat.

## Neverificat / amanat
- Serverul nu e publicat (il publica operatorul).
- Netestat in aplicatie.
- Observat, necorectat: in fereastra, partenerii se arata dupa cod; doi parteneri cu acelasi cod (unitati Access
  diferite) nu pot fi aratati amandoi, iar la salvarea articolului al doilea ar disparea de pe linie fara mesaj.
- Nimic salvat in git.
