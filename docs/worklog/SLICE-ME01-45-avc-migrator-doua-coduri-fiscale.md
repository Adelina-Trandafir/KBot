# SLICE-ME01-45 - AVC.Migrator: doua coduri fiscale (sursa si tinta)

Data: 28.11.2026. Cerere: «NU exista baza de date reala pentru 000_DEMO. Preiau datele din baza de date a unei alte scoli» -
codul fiscal de pe formular trebuie sa poata fi altul decat cel din date. Reguli:
[PLAN_AV_MIGRARE_DATE.md](../PLANS/PLAN_AV_MIGRARE_DATE.md); utilizare: [README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Cauza

Un singur cod facea doua lucruri: alegea mesajele de e-factura din Access si era codul unitatii in tinta. Cu codul din
`000_DEMO` pe formular nu se potrivea niciun mesaj, deci nicio factura nu se aducea (vezi ME01-44).

## Ce s-a facut

- `AvcUnitCodes.vb` (nou): codul sursa din `UNIT.CUI` al unitatilor bifate (citit la «Citește»), perechea sursa / tinta,
  «ce cod se scrie» (pastreaza «RO»).
- `AvcRunner`: verificarea se opreste fara ambele coduri si le afiseaza; scrierea refuza; antetul jurnalului SQL le are pe ambele.
- E-Factura: `EfImportOptions.UnitCui` = codul sursa; `TargetUnitCui` (nou, in `KBot.Migrator`) se scrie in
  `EF_Mesaje.CuiUnitate` al mesajelor noi. Gol = ca inainte (KBot.Migrator neschimbat in comportament). FileVersion 1.25.0.0.
- Parteneri (pasul «Parteneri», partenerii din sabloane, cei adaugati de State / Operatii / Plati): codul sursa se scrie ca
  tinta; legarea dupa cod fiscal ignora ambele coduri; la comparare, codul tinta deja scris nu este diferenta.
- Textul explicativ al casetei «Cod fiscal».

## Test

- `dotnet build` pentru `AVC.Migrator.vbproj` si `KBot.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat.

## Neverificat / amanat

- De probat: «Citește», apoi «Verifică» pe `000_DEMO` cu codul bazei pe formular.
- `Unitati_Date`: scrisa din fisierul unitatii numai cand randul lipseste, deci cu codul sursa (pe `000_DEMO` exista deja).
- Alte coduri fiscale egale cu codul sursa din afara celor doua coloane nu se rescriu.
- Randurile deja migrate cu codul sursa raman cum sunt.
