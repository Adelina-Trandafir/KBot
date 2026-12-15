# SLICE-AV02-17 — «Modificare operatii»: butoanele din ribbon grupate (11.12.2026)

## Ce s-a schimbat si de ce
Cererea operatorului, pentru fereastra «Modificare operatii»:
- cele doua stergeri («Sterge operatia», «Sterge documentul») sunt UN buton **«Sterge»** cu meniu (acelasi tipar ca «Importa Stat» din «Burse»: `CustomPopup` sub cursor);
- cele doua exporturi Excel («lista» / «tot anul») sunt UN buton **«Export Excel»** cu meniu, iconita noua `excel_export.png`;
- **«Modifica operatie»** este ultimul buton al grupului, langa «Iesire», iconita noua `modifica_operatii.png`.

Cheile `modificare_operatii_excel_tot`, `modificare_operatii_sterge_doc` dispar din ribbon; `modificare_operatii_excel` si `modificare_operatii_sterge` raman, acum cu meniu.
Randurile meniurilor au chei private in `ModificareOperatiiForm.Ribbon.vb`. Starea butoanelor neschimbata (Excel: lista are randuri; Sterge: o operatie aleasa).

## Fisiere
`AvacontMain.Designer.vb` (doua butoane scoase, ordinea, iconite), `AvacontMain.vb` (cheile), `ModificareOperatiiForm.Ribbon.vb` (meniurile),
`My Project/Resources.resx` + `Resources.Designer.vb` + `Resources/excel_export.png`, `Resources/modifica_operatii.png` (copiate din `Surse/ICONS`),
ajutor `HelpContent/contabil/nomenclatoare/modificare-operatii.md` (0000-256).

## Verificare
`dotnet build src/KBot.App` — 0 erori de compilare; build-ul complet a esuat doar la copierea DLL-urilor (K-BOT rulat / Visual Studio le tine blocate). Nimic rulat, nimic vazut pe ecran.

## Neverificat
Pozitia butonului «Modifica operatie» langa «Iesire», meniurile sub cursor, iconitele pe ecran; `Check-Help.ps1` nerulat; `help-version.txt` nemodificat.
