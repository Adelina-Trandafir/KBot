# SLICE-VM01-02 — Editurile din VERCON Manuale în Parteneri

27.11.2026. La cererea Adelinei, convertorul adaugă identificatori stabili pentru edituri și pregătește un script de date pentru `Parteneri`. Identificatorii încep cu `EDITURA` și au un sufix de 20 de cifre. VRC normalizează un cod negativ prin eliminarea semnului, iar sufixul ales rămâne în afara lungimii acceptate pentru CUI la ANAF.

Scriptul include editurile din tot nomenclatorul, inclusiv pe cele fără mișcări, și omite pozițiile tehnice «Stoc inițial». Operatorul alege `IdUnitate` din baza DC. Codul apare și în `Furnizori.CF` din baza Access generată, astfel încât VRC.Migrator să refolosească legătura standard la importul NIR-urilor obișnuite. Editarea manuală a denumirii se face în K-BOT → Parteneri.

Fișiere proprii — `ManualePublishers.vb`, `ManualeConversion.vb`, `ConversionReport.vb`, `Program.vb` și README din [VRC.Manuale](../../VERCON/VRC.Manuale/README.md), plus acest jurnal. Scriptul se generează la conversie și se execută de operator. Revizia a rămas locală.

Compilat în Release cu 0 erori și 0 avertismente. Conversia și scriptul pentru Parteneri rămân nerulate.
