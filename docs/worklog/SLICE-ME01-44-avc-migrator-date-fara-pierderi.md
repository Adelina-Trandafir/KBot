# SLICE-ME01-44 - AVC.Migrator: pasii de date fara pierderi si fara valori inventate

Data: 27.11.2026. Cerere: «hai sa rezolvam si cele [State de salarii, Operatii, Plati, E-Factura], fara sa pierdem sau sa
inventam date». Plan si reguli: [PLAN_AV_MIGRARE_DATE.md](../PLANS/PLAN_AV_MIGRARE_DATE.md); pe pasi:
[README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Hotarari ale operatorului

- `PlatiFacturi.OP`, `IDOP`, `ValoareOP`, `CodP` trebuie sa ajunga.
- Orice rand care s-ar pierde blocheaza (si cele «care nu au cum sa existe», avand chei in Access), inclusiv o unitate fara un
  tabel obligatoriu si scrierea care nu mai poate lega o operatie.
- Partener: mutarea pe altul dupa codul fiscal ramane, numai cu cod fiscal, cu avertisment (nu se face «numai unitate + cod»).
- «Clasificatie luata de la alta unitate: nu exista». Data notei pusa ca data de creare: ramane. `Oper.Simpla`: nu mai e necesara.

## Ce s-a facut si de ce

- `AvcRefusals.vb` (nou): refuzurile (motiv, randuri) si citirea unei sume fara completare si fara rotunjire.
- Operatii: `AvcOperatiiChecks.vb` (nou) prinde randurile la care planul nu ajungea (linii / operatii / note orfane, randuri
  fara numar, unitate fara tabel); linie fara suma exacta = operatia refuzata; nota lipsa sau fara data = refuz (inainte cadea
  abia la scriere); `Write` arunca eroare daca ramane ceva refuzat (inainte doar salariile).
- Plati: omisiunile (atentionari) au devenit refuzuri; refuz nou pentru operatia care are deja alt ordin in tinta (inainte
  sarita fara mesaj); sumele si numerele obligatorii nu mai devin 0; partenerul ordinului si al alocarii prin regulile comune
  (inainte legatura ramanea goala); planul mutat in `AvcPlatiStep.Plan.vb`.
- Coloane noi `TZ_PlatiFacturi`: `NrOP`, `IdOPAccess`, `ValoareOP`, `IdPartener`
  (`sql/AVACONT/IntroducereDate/Operatii/ME01_44_plati_coloane_access.sql`).
- Clasificatii (operatii, state): rezerva «singura cu acel numar din toata baza» inlocuita cu unitatea-parinte
  (`TZ_Subunitati.IdSubunitateParinte` si subunitatile planificate).
- Parteneri: codul fiscal al unitatii (formular) si partenerii `Tip` 2 nu mai leaga; mutare ceruta fara «Cod fiscal» = blocaj.
- `AvcRunner.Run`: `STRICT_ALL_TABLES` la inceputul tranzactiei (`AvcSql.UseStrictMode`).
- State de salarii: neschimbate in afara de cele de mai sus.
- Intrebarea operatorului «cum stie K-BOT ce operatie e a carei facturi, daca pierdem IDEFT; trebuie facut si EFT_O»: legatura
  vine deja din `EFT_O` (pasul «E-Factura», toate cele 8 coloane) in `EF_PrimiteOperatii`. Adaugat `AvcEftLinks.vb`: verificarea
  blocheaza legaturile care s-ar pierde (factura lor nu se aduce, fara unitate / operatie / suma) si orice
  `Oper.IDEFT` care nu vine prin `EFT_O`. Motorul `EfImporter` (KBot.Migrator) neschimbat.

## Test

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj --no-incremental`: 0 erori, 0 avertismente. Nimic rulat, nicio baza atinsa,
  scriptul SQL nerulat.

## Neverificat / amanat

- De probat pe `000_DEMO`, dupa script: datele deja migrate se golesc intai (o repetare nu completeaza coloanele noi).
- Prima verificare (28.11.2026): notele fara documente (LOCAL 812; ISJ 387, 629, goale in Access) raman doar atentionare.
  Legaturile factura - operatie blocate la unitatea LOCAL, vazute in copii (`ef_2026.accdb` fara parola, dat de operator, si
  dumpul `000_DEMO`): `Oper` se opreste la operatia 393 (02.06.2026), iar fisierul de facturi are legaturi pana la operatia 688
  (29.09.2026) - fisiere din momente diferite. Cele 70 de legaturi pe operatii existente se potrivesc exact cu `Oper.IDEFT`.
  Toate cele 378 de facturi din fisier sunt in `000_DEMO` (acelasi `id_sol`, numar si `IdPrimita`), tinta nu are legaturi, iar
  clasificatiile legaturilor exista: cu «Cod fiscal» = `cui_unit` din fisier (2842919) regulile motorului pastreaza legaturile
  (citit in cod). Alt cod fiscal pe formular lasa pe dinafara toate mesajele si da exact cele trei liste.
- Confirmat de operator (28.11.2026): pe formular era alt cod, scris intentionat (`000_DEMO` nu are date proprii, se preiau ale
  altei scoli). Cu codul din fisiere (2842919) raman numai cele 70 de legaturi spre operatiile 394-688, absente din `Oper`.
- Hotarat dupa aceea (28.11.2026): o legatura care se aduce, dar arata o operatie absenta din `Oper`, este doar atentionare
  (scrisa fara operatie contabila, cu `IdOperatieAccess`). Compilat, nerulat.
- Doua coduri fiscale (sursa din fisierul unitatii, tinta din formular): [ME01-45](SLICE-ME01-45-avc-migrator-doua-coduri-fiscale.md).
- Unitatea 77 (02E) nu are fisier (operator): nu trebuie sa blocheze. Cele 211 legaturi ale ei nu intra in verificari; motorul le
  aduce fara operatie. Ar bloca numai o clasificatie a lor lipsa din `Clasificatii` (azi toate 9 exista).
- Textele «magazinul de facturi» din AVC.Migrator au devenit «fisierul de facturi primite».
- Coloane Access care nu ajung, hotarate in sesiuni anterioare: `Oper.IDSS`, `IDC`, `IdBursa`, `IDEFT` (verificat contra `EFT_O`), `OP`, `IdSalarii` (se
  foloseste `Documente.IDSalarii`), `Documente.NRNIR`, `SalariiED.Forma`, `Clsf`; plata EDUSAL fara linie PC nu pastreaza `IDD`,
  `IDVA`, `IDPC`; luna / forma de pe randul ANG cand difera de antet.
- E-Factura: motorul (`EfImporter`) citit doar partial.
- Coloanele noi de la plati nu sunt completate de ferestrele K-BOT la platile noi.
