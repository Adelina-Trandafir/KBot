# SLICE-0000-203 — Ajutor: furnizorul partenerului si beneficiarii platii (01.12.2026, felia AV19-05)

## Ce s-a schimbat si de ce

Fereastra «Parteneri» are sub campuri o linie cu furnizorul si o lista de vederi (Conturi, Coduri angajament, Solduri
initiale, Beneficiari); sincronizarea ANAF scrie la furnizor si merge pe coduri de 2-10 cifre; butonul «Preia date din
Access» a disparut; ordonantarea are lista «Plătit către».

## Fisiere atinse

`src/KBot.App/HelpContent/contabil/nomenclatoare/parteneri.md` (sectiune noua «Beneficiarii platii», linia furnizorului,
lista de vederi, 2-10 cifre, scrierea la furnizor). Etichete `AV19-05, 0000-203`.

## Verificare

`tools\HelpCheck\Check-Help.ps1` (static): fara erori pentru `parteneri.md`. Textul nu a fost vazut pe ecran.

## Ramas

- Capturile `parteneri` si `parteneri-anaf` de refacut.
- Turul `tours/tur-parteneri.md` si tutorialul `tutorials/parteneri.md`: pasii «Codurile de angajament» si «Soldurile
  initiale» arata un tabel dintr-o vedere ascunsa; trebuie sa aleaga mai intai vederea din lista de sub campuri.
- `contabil/vederi/ord-editor.md`: lista «Plătit către» de pe pagina beneficiarilor nu e descrisa; `contabil/efactura/index.md`:
  alegerea partenerului in «Contari» (furnizor fara cod in unitate).
