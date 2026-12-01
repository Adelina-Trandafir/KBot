# SLICE-AV03-12 - pagina «Salarii»: bara orizontala VA / PC / PN

Data: 30.11.2026. Cerere: «selectorii de tip (PC.PN,VA) sa devina un navlist orizontal deasupra DGV-ului de jos, sub
cel cu ANG», captionuri «Retineri» = VA, «Plata Card» = PC, «Numerar» = PN, cu iconitele operatorului din
`Surse/ICONS`; schita aprobata; felia confirmata: «Da, AV03-12». Ajutor: 0000-196.

## Ce s-a schimbat
- `SalariiPage.Designer.vb`: cele trei butoane verticale si tabelele lor (`tlyLinii`, `btnVa`, `btnPc`, `btnPn`) au
  iesit; randul dintre grile tine `navFel` (`KBotNavList` orizontal, cheile VA / PC / PN, captionuri «Rețineri»,
  «Plată Card», «Numerar») si in dreapta numele articolului. Grila de jos ocupa toata latimea.
- `SalariiPage.vb`, `SalariiPage.Grids.vb`: bara in locul butoanelor (alegere, activare, tema). Tastele R / V / N si
  Tab, calculul si salvarea nu se schimba.
- `Resources/retineri.png`, `card.png`, `numerar.png` + `My Project/Resources.resx` / `Resources.Designer.vb`.
- Explicatia de pe butoane («tasta R» etc.) e acum un singur indiciu pe bara (controlul nu are indicii pe element).
- Ajutor: `contabil/nomenclatoare/operatii.md`, sectiunea «Salarii».

## Totalul grilei de jos
Cerut dupa bara («Da, schimba»): subsolul scrie «Total Rețineri», «Total Plată Card», «Suma Numerar»; sumele se
socotesc ca inainte.

## Neschimbat
Mesajele serverului si randul de sub grila de jos (ANG, platile articolului).

## Verificare
- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, 0 avertismente.
- Aplicatia NU a fost pornita; bara nu a fost vazuta pe ecran.

## Neverificat / deschis
- Latimea barei (560 la 144 dpi) si marimea iconitelor: de vazut pe ecran.
- Arborele statelor si operatiile contabile (schita din 30.11.2026) nu sunt facute.
- Nimic salvat in git.
