# SLICE-AV03-10 - migrarea statelor de salarii (AVC.Migrator)

Data: 26.11.2026. Cerere: «Da, incepe AV03-10». Planul: `docs/PLANS/PLAN_AV03_SALARII.md`, sectiunea «Migrarea».

## Ce s-a facut si de ce
- Pas nou «State de salarii», intre «Sabloane de salarii» si «Operatii»: `SalariiH`, `Salarii`, `SalariiVA`, `SalariiPC`,
  `SalariiPN`, `SalariiED` -> `TZ_Salarii`, `TZ_Salarii_Stat`, `TZ_Salarii_Stat_Linii`, `TZ_SalariiEdusal`.
- Pasul sablonului spune ce randuri de sablon aduce (si, la scriere, cheile lor); statele se leaga numai prin ele.
- Pasul «Operatii» scrie `TZ_Documente.IdSalariiH`, `TZ_Oper.IdSalarii` / `IdSalariiLinie`, cautate dupa
  (unitate, `Documente.IDSalarii`, `Fel`, `Oper.IDX`). Fara cheie, randul nu se migreaza si migrarea se opreste.
  Operatii de salarii migrate mai devreme fara chei: atentionare (o repetare nu le modifica).
- Nimic inventat: valorile vin din randul de stat Access; golul ramane gol; `CreatedAt` = `DTQ` (gol la `SalariiED`,
  care nu are `DTQ`). Exceptie de sursa: `EsteCM` si `Ordine` vin din randul de sablon Access.
- Partile comune cu «Operatii» au fisier propriu, ca ambii pasi sa rezolve la fel: referintele din tinta
  (`AvcOperatiiLookups.vb`), partenerii (`AvcPartnerChanges.vb`), inserarea (`AvcSql.InsertRow`).

## Fisiere (`src/AVC.Migrator/`)
- NOI: `IntroducereDate/StateSalarii/` (`AvcPayrollKeys.vb`, `AvcStatSet.vb`, `AvcStatPlan.vb`, `AvcStatPlanner.vb`,
  `AvcStatSalariiStep.vb`), `IntroducereDate/AvcPartnerChanges.vb`, `IntroducereDate/Operatii/AvcOperatiiLookups.vb`
- `AvcCatalog.vb`, `AvcContext.vb`, `AvcRunner.vb`, `AvcSql.vb`, `AvcStep.vb`, `README.md`,
  `Configurari/SablonSalarii/AvcSablonSalariiStep.vb`, `IntroducereDate/Operatii/AvcOperatiiStep.vb`,
  `IntroducereDate/Operatii/AvcOperatiiPlan.vb`

## Test
- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj --no-incremental`: 0 erori, 0 avertismente.
- **Inchidere (29.11.2026, operator):** migrarea salariilor rulata si inchisa; datele par sa fi ajuns corect.
- Date verificate prin interogari pe copii (sterse apoi) ale `Surse/RawExport/baza2026_ISJ.accdb` si `..._LOCAL.accdb`:
  ISJ: 10 state, 51 ANG, 170 VA, 214 PC, 24 PN, 99 plati EDUSAL; 417 operatii de salarii, toate cu rand de stat; nicio
  linie fara ANG, fara sablon, cu alta clasificatie sau cu cont / partener lipsa in Access; asteptate doar atentionarile
  pentru 4 plati fara linie PC (statul 272), 2 sume ANG goale si 10.03.06 (doar sablon).
  LOCAL: niciun stat, nicio operatie de salarii; 10.03.06 doar sablon.

## Neverificat / amanat
- Lucrat peste schimbarile ME01-40 - ME01-42 facute in aceeasi zi in alta sesiune.

## Corectura dupa prima rulare (26.11.2026)
- «Migreaza» s-a oprit (rollback): statele 268 si 270, ANG «Salarii de baza», fara rand de sablon, desi «Verifica» trecuse.
- Cauza: pasul sablonului cauta articolul existent cu `=` in baza, iar `utf8mb3_general_ci` nu tine cont de diacritice:
  «Salarii de baza» (IDS 23) era socotit acelasi cu «Salarii de bază» (IDS 1), scris cu un pas inainte, si sarit.
- Corectat in `AvcSablonSalariiStep.vb`: articolele existente se citesc o data, inainte de scriere, si se compara in
  program (subunitate, clasificatie, explicatie fara diferenta de litere mari / mici, CU diacritice), la fel la
  verificare si la scriere. Build 0/0; nerulat.
- Deschis: `AvcSablonOperatiiStep.vb` are aceeasi cautare cu `=` (neschimbata).
