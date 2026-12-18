# SLICE-TTRN-02 — KBotTextTree si in «Acasa», in fereastra de actualizare si in «Ce e nou?»

Cerut de operator (18.12.2026), dupa TTRN-01. **Inchis 18.12.2026, dupa ce Adelina l-a vazut pe ecran.**

## Starea finala

- `KBotTextTreeKind.Plain`: o linie simpla (titlul ofertei, intrebarea de la sfarsit), cu fontul continutului, fara punct si fara triunghi, fara parinte.
- `ReleaseNotesText.FillTree(tree, blocks, onlyFirstOpen)` face din paragrafe randuri (Title -> Header, Heading -> Title, Group -> Subtitle, Bullet -> Content, Plain -> Plain; Gap nu intra). `FillTree(tree, count)` (istoricul) il apeleaza cu «doar prima versiune deschisa». `Fill` pentru RichTextBox nu mai exista.
- **«Acasa»** (`AcasaPage`): cardul «Ce este nou» foloseste arborele; nu mai exista filtrul de clicuri / focus. Semnatura de reumplere tine doar textul, ca sa nu se strânga ce a desfacut operatorul.
- **`UpdateOfferForm`**: oferta de actualizare are toate versiunile desfacute; «Ce e nou?» (fara intrebare) doar ultima.
- Ajutor: `contabil/acasa.md`, `contabil/actualizare.md` (eticheta `TTRN-02`).

## Verificare

`dotnet build`: 0 erori, 0 avertismente. Aspectul: **vazut pe ecran de Adelina, arata bine.**

## Nefacut / ramas

- Capturile `acasa` si `istoric-versiuni` din ajutor sunt vechi.
- `FileVersion` din `KBot.App` nebumpat.
