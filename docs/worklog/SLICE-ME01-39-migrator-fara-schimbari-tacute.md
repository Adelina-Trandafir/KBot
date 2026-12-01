# SLICE-ME01-39 - AVC.Migrator: sablonul de salarii fara schimbari tacute; articolul 10.03.06

Data: 26.11.2026. Deciziile operatorului din aceeasi zi (planul `PLAN_AV03_SALARII.md`, sectiunea «Migrarea»).

## Ce s-a facut si de ce
- Pasul sablonului nu mai schimba nimic din Access. Articolul e lasat pe dinafara intreg si numit (la verificare si in
  consola la scriere) cand: o retinere are alt debit decat creditul articolului (inainte: inlocuit); doua linii de acelasi
  fel sunt bifate CM (inainte: a doua debifata); mai multe articole au acelasi capitol, clasificatie si explicatie
  (inainte: scris doar primul); un virament plateste o retinere care nu se aduce (inainte: scris fara legatura).
- Articolul 10.03.06 (fisier nou `AvcSal100306.vb`):
  - date de state in Access (`Salarii`, `SalariiVA`, `SalariiPC`, `SalariiPN`, `SalariiED`) -> blocaj in pasul sablonului;
  - operatii de salarii (`Fel` ANG / VA / PC / PN cu `IDX` al liniilor lui) -> blocaj in pasul operatiilor;
  - doar sablon -> atentionare; se aduc articolul si liniile VA / PC cu debit = creditul articolului, celelalte sunt
    numite una cate una.
- O coloana lipsa in tabelele verificate opreste citirea (verificarea nu trece fara sa se fi uitat).

## Fisiere
- NOU `src/AVC.Migrator/Configurari/SablonSalarii/AvcSal100306.vb`
- `src/AVC.Migrator/Configurari/SablonSalarii/AvcSablonSalariiStep.vb`
- `src/AVC.Migrator/IntroducereDate/Operatii/AvcOperatiiStep.vb`

## Test
- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat.

## Neverificat / amanat
- Netestat pe date. Pe `baza2026.accdb` (citit separat): articolul 10.03.06 are doar sablon, deci se asteapta atentionarea.
- Sabloanele deja migrate au debitul schimbat de pasul vechi: se corecteaza prin golire si migrare din nou.
- Randurile ascunse si liniile unor articole ascunse nu se aduc (ascunsele sunt numarate la verificare).
- Nimic salvat in git.
