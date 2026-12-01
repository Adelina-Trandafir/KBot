# SLICE-0000-198 — Ajutor: fereastra popup mărită (30.11.2026)

## Ce s-a schimbat si de ce
Felia [0113-05](SLICE-0113-fereastra-principala-machete-pagini.md#slice-0113-05). `contabil/fereastra.md`, «Pagini și
ferestre»: paragraf nou «Fereastra mărită» (bara ferestrei dispare, titlul trece în bara K-BOT, ce răspunde și ce stă
stins, listele din bară, «Restaurează»); cuvinte de căutare noi. `contabil/ribbon.md`, «Butoanele din dreapta»: butonul
«Restaurează». Etichete `0113-05, 0000-198`. `help-version.txt` = `2026-11-30`.

## Fisiere
`src/KBot.App/HelpContent/contabil/fereastra.md`, `contabil/ribbon.md`, `help-version.txt`

## Teste / verificare
`Check-Help.ps1 -Coverage`: raportează erori mai vechi; niciuna despre etichetele `0113-05` / `0000-198`.
Felia 0113-05 probată de operator pe ecran (30.11.2026): «merge corect». Închis.

## Neverificat / amanat
- Textul urmează codul; pagina de ajutor n-a fost citită pe ecran. Fără captură nouă.
- Nu s-a atins fraza veche despre poziția la deschidere a ferestrei (felia 0113-03, rămasă de actualizat).
