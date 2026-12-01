# SLICE-VM01-01 — Convertor VERCON Manuale

27.11.2026. Proiect local separat în [VERCON/VRC.Manuale](../../VERCON/VRC.Manuale/README.md), aprobat pentru clientul care folosește baza veche de manuale cu `CodProdus`. Refolosește cititorul Access, conversiile numerice și schema-sursă din VRC.Migrator prin referințe de compilare. Transferul MariaDB rămâne în VRC.Migrator.

Conversia produce fișiere anuale `tz_aaaa.accdb` și `raport-conversie-aaaa.json` lângă fiecare sursă, fără suprascriere. Păstrează un antet pe document, convertește marcajul `S.I.` pentru stoc inițial și copiază denumirea editurii. Raportul reține traseul ieșirilor, diferențele la bonuri și soldul. Legătura cu editura identificată prin lot se păstrează în raportul local.

Fișiere proprii în `VERCON/VRC.Manuale` — proiectul VB, `Program.vb`, `AccessFiles.vb`, `ManualeRows.vb`, `ManualeConversion.vb`, `ConversionReport.vb` și README. Acest jurnal documentează slice-ul.

Compilat local în Release, cu 0 erori și 0 avertismente, după corectarea conflictului dintre numele variabilei locale și funcția `Amount` în VB. Conversia, importul și publicarea rămân nerulate. Înregistrarea așteaptă proba și confirmarea explicită.

La cererea Adelinei, fișierele generate omit `ProduseP.COD`, iar raportul omite `CodProdus`. Codul vechi rămâne utilizat la asocierea loturilor în conversie.
