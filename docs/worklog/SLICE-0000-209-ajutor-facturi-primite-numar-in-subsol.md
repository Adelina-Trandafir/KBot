# SLICE-0000-209 - Ajutor: numarul de facturi din subsolul arborelui «Facturi primite»

06.12.2026, felia de functionalitate 0093-08.

## Ce s-a schimbat si de ce

- `HelpContent/contabil/efactura/index.md`, sectiunea «E-Factura Cumparare: Facturi primite»: o linie noua spune ca in stanga subsolului arborelui scrie cate facturi are arborele acum (de pilda «169 de facturi»), cand se schimba (filtre din meniul antetului, grupare, arhivare, recitirea listei) si ca, cat cautarea din antet restrange arborele, numarul arata cate facturi au ramas (revine la golirea cautarii sau la inchiderea benzii).
- `contabil/efactura/index.md`, paragraful cu optiunile arborelui (macheta "Facturi primite"): a patra optiune «Afisare facturi fara receptii»; "o singura alegere din trei" a devenit "din patru"; eticheta de felii a sectiunii: `0093-08, 0000-209`.
- Eticheta de felii a sectiunii: adaugate `0093-08` si `0000-209`.

## Fisiere

- `src/KBot.App/HelpContent/contabil/efactura/index.md`

## Verificare / amanat

- `tools\HelpCheck\Check-Help.ps1` nerulat in aceasta felie.
- Captura `efactura-cumparare` ramane de refacut: subsolul arborelui are acum numarul in stanga (de adaugat in randul `why:` la urmatoarea trecere).
- Nevazut pe ecran.
