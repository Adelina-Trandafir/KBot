# SLICE-DGV0-20 — grila: alt editor pe o singură celulă și text pe mai multe rânduri

Cerut de operator (17.12.2026), pentru fereastra de parametri din KBOTADMIN ([ME23-15](SLICE-ME23-15-fereastra-de-parametri-in-grila.md)).

## Ce s-a schimbat și de ce

- `KBotDataRow.SetCellKind(colKey, tip, tipValoare)`: celula unui rând se editează și se desenează ca listă, text sau dată,
  altfel decât coloana ei. Are efect doar în coloane Text sau Combo. Până acum tipul era numai pe coloană.
- `KBotDataColumn.WrapText`: textul din celule se rupe pe mai multe rânduri, centrat pe verticală.
- Partial nou `DataView/KBotDataView.CellKinds.vb`. `KBot.Controls` 1.86.23.0.

Unde nu se folosesc, grila se poartă ca înainte.

## Verificare

`KBot.Controls`, `KBot.App` și `KBotAdmin` compilează cu 0 erori. În copia locală KBOTADMIN: lista, textul scris în listă și
calendarul s-au deschis pe rânduri diferite ale aceleiași coloane. Grilele din programul K-BOT **nu au fost văzute pe ecran**.
