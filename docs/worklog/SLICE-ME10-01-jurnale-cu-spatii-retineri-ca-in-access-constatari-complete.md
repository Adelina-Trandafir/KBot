# SLICE-ME10-01 - jurnale cu spatii, retineri ca in Access, constatari complete

Data: 04.12.2026. Pornire: `jurnalele_alti_utilizatori/avc_constatari_20261204_153205.txt` (unitati LOCAL / ISJ / VEN / Proiect), migrare oprita.

## Cauze gasite in jurnal si in cod
- Codul de jurnal «J St» (unitatea Proiect) era refuzat, iar pasul «Jurnale» iesea din verificare inainte sa tina minte vreun cod: toate cele 3549
  operatii apareau fara jurnal (3483) sau fara rand de stat (66), apoi 1320 alocari si 1274 ordine de plata fara operatie.
- 11 randuri ANG de stat (ISJ) fara sablon, cu 59 de linii sub ele (cele 70 + 59 + 24 din jurnal sunt aceleasi randuri). Cauza probabila: articolul ISJ
  10.01.30 lasat pe dinafara pentru trei retineri cu debit 421 desi creditul articolului e 423. Jurnalul vechi nu spunea articolul, deci nu e dovedit.

## Ce s-a schimbat (deciziile operatorului din 04.12.2026)
- Codul de jurnal admite spatii (migrator, fereastra «Jurnale», server). Se scrie cu majuscule, ca pana acum. Un cod gresit da o singura blocare;
  verificarea merge mai departe si pasii urmatori vad toate codurile.
- O retinere cu alt debit decat creditul articolului se aduce exact ca in Access (nu mai scoate articolul). Serverul accepta la salvare numai
  diferenta deja salvata, cu acelasi debit; una noua e refuzata. Fereastra «Sabloane de salarii» nu mai copiaza creditul in retinerile salvate cu debit
  propriu cand operatorul schimba creditul; rindul de stare spune cate si-au pastrat debitul.
- Constatarile numesc, pe fiecare rand de stat refuzat, articolul (IDS, clasificatie, denumire), numarul randului de sablon si motivul pentru care
  sablonul lipseste (lasat pe dinafara si de ce / ascuns / inexistent / articol deja in baza fara rand); linia PC spune ce s-a intamplat cu VA-ul ei.
- Nu mai exista «... si inca N» in constatarile AVC.Migrator: se scriu toate randurile (si in E-Factura, unde limita era 25 pe fel).
- Ajutor: 0000-156.

## Fisiere
- `src/AVC.Migrator`: `Configurari/Jurnale/AvcJurnaleStep.vb`; `Configurari/SablonSalarii/AvcSablonSalariiStep.vb`, NOU `AvcSablonSalariiStep.Notes.vb`,
  `AvcSablonSalariiSet.vb` (catalogul tuturor randurilor de sablon), `AvcSal100306.vb`; `IntroducereDate/StateSalarii/AvcStatPlanner.vb`,
  `AvcStatSalariiStep.vb`; `AvcContext.vb`, `AvcRunner.vb`; limitele scoase si din `AvcOperatiiStep.vb`, `AvcRefusals.vb`, `AvcPartnerChanges.vb`,
  `AvcBurseDateStep.vb`, `AvcFacturaPrimita.vb`, `AvcPlanContSet.vb`, `Core/EFactura/EfModels.vb`, `EfImporter.vb`, `EfReceptionLinker.vb`.
- `src/KBot.App/Avacont/Configurari/`: `Jurnale/Views/JurnaleForm.vb`, `SablonSalarii/Views/SablonSalariiView.vb`, `SablonSalariiView.Retentions.vb`.
- `PYTHON/routes/avacont/configurari/`: `jurnale/jurnale.py`, `sablon_salarii/sablon_salarii.py`.
- `src/KBot.App/HelpContent/contabil/nomenclatoare/`: `jurnale.md`, `sabloane.md`.

## Teste
- `dotnet build` AVC.Migrator si KBot.App: 0 erori, 0 avertismente. Cele doua fisiere Python: doar verificare de sintaxa.
- Nimic rulat pe date, nimic vazut pe ecran, niciun test.

## Neverificat / ramas
- Fisierele Python trebuie urcate pe server de operator; pana atunci serverul refuza spatiul in cod si salvarea unui articol cu retinere cu debit propriu.
- Ca 10.01.30 explica cele 11 randuri ANG se vede abia in constatarile urmatoarei verificari (cu citire noua din Access).
- O citire salvata (`.avccitire`) facuta inainte de felie se incarca, dar nu are catalogul de sablon: motivul apare ca «nu se stie»; se reciteste din Access.
- Bazele migrate inainte de 26.11.2026 au debitul retinerilor inlocuit de pasul vechi: golire si migrare din nou.
- Raman ca inainte: 10.03.06 (doar partea normala; la ISJ articolul cade pentru viramentele CCI), articolele cu alt capitol decat subunitatea,
  articolele fara conturi sau fara virament.
