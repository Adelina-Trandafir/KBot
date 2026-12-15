# SLICE-EXT0-03 - o singura vedere de extrase, in shell si in fereastra

Cererea operatorului, 10.12.2026 («unește-le»), dupa EXT0-02. Familia EXT0, automata.

## Ce s-a schimbat si de ce

- Inainte: `ExtraseView` (shell) si `ExtraseForm` (fereastra «Extrase de cont») aveau fiecare propria incarcare, propriile
  texte goale, propria legare a meniului PDF; EXT0-02 a legat citirea PDF-ului doar in vedere.
- Acum: **`ExtraseView` este singura vedere**. Proprietatea `Mode` (`ExtrasePanelMode`: Angajament / Toate) o pune
  gazda: shell-ul o foloseste in `Angajament` (filtrata pe angajamentul din arbore, `SetContext`), fereastra in `Toate`
  (`Reincarca()` aduce toate extrasele; `SetContext` e ignorat).
- `ExtraseView` are constructor fara argumente (pentru designerul ferestrei) si `Initialize(api, reauth)`; cel cu argumente
  ramane pentru shell. Garda de raspuns depasit e acum un jeton (`_loadToken`), nu codul angajamentului.
- Fereastra a pastrat doar cadrul: «Inchide», Escape, linia de stare (evenimentul `StatusChanged` al vederii),
  `IPutAway` (spre vedere) si tema cadrului. Cursorul de asteptare la incarcare ramane doar in `Toate`.
- Ca urmare, filele «Vizualizare» / «Documente» si PDF-ul extrasului merg si in fereastra, fara cod in plus.
- Controlul din `ExtraseForm.Designer.vb` se numeste tot `panel` (acum de tip `ExtraseView`), ca tinta tutorialului
  `fereastra-extrase` (`ExtraseForm.panel`) sa ramana valabila; `lblEmpty` al ferestrei a plecat (il are vederea).

## Fisiere atinse

- `src/KBot.App/KBotForm/Views/ExtraseView.vb`, `src/KBot.App/Views/Comune/ExtraseForm.vb`, `ExtraseForm.Designer.vb`.
- Ajutor 0000-252: `contabil/vederi/extrase.md`.

## Rezultate

- `dotnet build src/KBot.App` (folder de iesire separat, aplicatia rula): 0 avertismente, 0 erori.
- `Check-Help.ps1`: nicio eroare noua legata de extrase (erorile existente sunt ale altor sectiuni).
- Nerulat in aplicatie; teste nerulate (nu s-au cerut).

## Neverificat / amanat

- Neprobat pe ecran: incarcarea ferestrei (toate extrasele, linia de stare, cursorul), filele si PDF-ul in fereastra
  (control PDF intr-o pagina a ferestrei principale), tintele tutorialului `fereastra-extrase` cu vederea imbricata,
  punerea deoparte a ferestrei (`AvacontMain` cheama `IPutAway` pe pagina curenta).
- `ExtrasePanel.vb` contine si modificarile altui task (KM01-01, ordinea arborelui). Nimic comis.
