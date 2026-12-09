# K-BOT — STATUS, familia OP01 («Ordine de plata»)

Everything recorded about each slice. The index in `../KBOT_STATUS.md` says what each slice is.

---

## OP01 — «Ordine de plata» (OP Cod Bare), după AV02-10…16

Operator, 09.12.2026: lucrările la macheta «Ordine de plată» (OP Cod Bare) au familie proprie, `OP01-nn`.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| OP01-01 | Lista ordinelor devine arbore (luni, cel mai nou primul, totaluri, «Grupează după furnizori»); câmpurile în dreapta, clasificația deasupra codurilor; tabel plătitor / beneficiar cu banca din IBAN (BIC / CoduriBIC); «Modifică» și «Șterge» pe nod, «Modifică OP» scos din ribbon (ajutor în `ordine-de-plata.md`, fără număr 0000-NN) | GATA pe cod (build 0/0), runda 2 inclusă (grila plătitor/beneficiar, filtre pe tip); NEVĂZUT pe ecran; **întâi scriptul `OP01_01_opuri_tip.sql`, apoi serverul** (nerulate) | [OP01-01](../SLICE-OP01-01-opuri-arbore-si-banca.md) |
