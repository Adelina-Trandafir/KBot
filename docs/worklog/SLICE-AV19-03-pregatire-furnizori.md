# SLICE-AV19-03 — verificarea codului fiscal si pasul «Pregatire furnizori» (01.12.2026)

Plan: [`docs/PLANS/PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md), §4, §6.1, §11.

## Ce s-a facut si de ce

- Buton nou in `AVC.Migrator`, «Pregătire furnizori», separat de migrare (H4): citeste, arata ce va face, cere confirmarea,
  scrie, arata raportul («Raport HTML»).
- **O rulare = DC-ul ales** (Adelina, 01.12.2026; scris in plan §6.1): `Parteneri` din baza aleasa + fisierele Access ale
  unitatilor bifate; `IdFurnizor` se pune numai in baza aleasa. `Parteneri_Anaf` se citeste din toate bazele din
  `AVACONT_COMUN.Unitati`, ca sa castige sincronizarea cea mai recenta (H18).
- `AvcTaxCode` = `VER_CF` din Access cu diferentele H17. Codul se tine fara «RO», spatii si zerouri in fata.
- Candidati: numai `Tip` 1, fara codul unitatii (sursa din `UNIT.CUI`, «Cod fiscal» din formular si cel inregistrat al
  bazei). La sincronizarile altor baze: fara `Tip` 2 / 3 si fara codul propriu al bazei respective.
- ANAF: cate 100, la 1,1 s; `RaspunsAnaf` = intrarea din «found», cum a venit. Nu se salveaza: negasit, fara denumire,
  denumire sau adresa peste 255 de caractere (nu se taie). Un HTTP 404 la o cerere trece codurile ei ca negasite si se
  continua (v9 raspunde asa pentru unele coduri inexistente); raportul spune de cate ori.
- Tranzactii separate (datele de pe server, fiecare cerere ANAF, legaturile). La o oprire (ANAF, server, «Opreste») lotul
  in curs se anuleaza, restul ramane, legaturile nu se mai pun; rularea urmatoare continua. Jurnalul SQL se incheie cu
  «COMMIT» pentru loturile confirmate si scrie daca pasul s-a oprit.
- Un rand din `Furnizori` aflat deja acolo nu se schimba; un `IdFurnizor` deja pus ramane.

## Fisiere atinse

- Noi: `src/AVC.Migrator/Furnizori/` (`AvcTaxCode.vb`, `AvcAnaf.vb`, `AvcSupplierData.vb`, `AvcSupplierPrep.vb`,
  `AvcSupplierPrep.Write.vb`, `AvcSupplierReport.vb`), `Views/AvcMigratorForm.Suppliers.vb`.
- Schimbate: `Views/AvcMigratorForm.vb`, `.Units.vb`, `.Designer.vb`, `Views/AvcReportHtml.vb` (titlurile sectiunilor se pot
  schimba), `AVC.Migrator.vbproj`, `README.md`, `docs/PLANS/PLAN_FURNIZORI.md` (§6.1).

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 avertismente, 0 erori.
- Rulat si verificat de operator (01.12.2026): «pare ca a mers». Niciun test scris sau rulat.
- Fara ajutor (unealta nu are ajutor in K-BOT).

## Ramas

- «La migrare, un rând nou din `Parteneri` primește `IdFurnizor`» (§6.1) intra in `AV19-04`, odata cu schimbarea pasilor
  care scriu parteneri.
