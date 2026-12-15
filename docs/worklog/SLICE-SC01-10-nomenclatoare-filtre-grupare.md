# SLICE-SC01-10 — Transport cadre, «Nomenclatoare»: filtre, grupare pe plecare, antet pe doua randuri

Cererea operatorului, 11.12.2026, pagina «Rute și tarife» (`NavetaTarifeView`). Numai afisare: nimic in SQL sau pe server.

## Grila de sus (trasee)
- Coloana noua «Plecare» (prima): numele traseului pana la prima cratima, cu sau fara spatii («Baicoi-Plopeni-Slanic» intra la «Baicoi»).
- Grupare pe «Plecare», grupele stranse; `EnableGrouping`, deci operatorul o poate scoate din meniul coloanei.
- Filtru pe toate coloanele; «Traseu» umple latimea ramasa.

## Grila de jos (tarife)
- Coloane noi «Plecare Oraș» si «Plecare Zonă», din «Plecare», despartite la prima cratima.
- Doua niveluri de grupare (oras, apoi zona), stranse; se pot scoate din meniu.
- Filtru pe «Plecare Oraș», «Plecare Zonă», «Plecare», «Sosire».
- Antet pe doua randuri (`HeaderGroup`): «Lunar» si «Săptămânal», fiecare cu «L–V», «L–S», «L–D».

## Stare
Build 0/0, nerulat. Ajutor: [0000-257](SLICE-0000-257-ajutor-nomenclatoare-grupare.md).
