# K-BOT — STATUS, slices 0130–0139

Everything recorded about each slice. The index in `../KBOT_STATUS.md` says what each slice is.

---

## Slice 0130 — Borduri liniștite în Classic și Modern

Operator, 08.11.2026: în Classic și Modern chenarul exterior al controalelor = ActiveBorder (dacă nu e fixat de operator); separatoarele de antet / subsol din DGV și arbore = ActiveBorder în Classic, albastrul actual în Modern; marginile interioare ale DGV (celule, antete) = InactiveBorder; bara de navigare: linia de subsol = ActiveBorder în Classic, albastrul actual în Modern; Dark nu se schimbă.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0130-01 | Regula în `ThemeScheme.OuterBorder` / `InnerLine`, aplicată controalelor, grilelor, arborilor și listei de navigare; pinurile manuale scoase din designere | GATA pe cod (build 0 erori); nevăzut pe ecran; fără ajutor (vezi «Ajutor de actualizat») | [0130-01](../SLICE-0130-01-borduri-linistite-classic-modern.md) |

### Open threads — 0130

- Nevăzut pe ecran în nicio temă. Revizie 08.11.2026: culorile inversate față de prima variantă (InactiveBorder #F4F7FC e mai deschis decât ActiveBorder #B4B4B4); liniile interioare ale grilelor folosesc acum `ThemeScheme.SoftBorder` #D2D2D2 (InactiveBorder era prea deschis).
- Butoanele (`KBotButton`, `ModernRenderer`) și `KBotCheckBox` nu au fost atinse (au lucrare proprie în 0028-10).
- `FileVersion` neridicat; nimic în `NOUTATI.md`; nu s-a atins niciun fișier care ajunge pe server.

---

## Slice 0131 — Tipul angajamentului

Operator, 07.12.2026: angajamentele de salarii, burse, alocații CES, transport elevi și transport cadre se deosebesc de cele
per furnizor. O coloană `FX_Angajamente.IdTip` (NULL = per furnizor), fără tabel de legături. Vechile coloane `Salarii` rămân,
nefolosite; bifa iese din program. Înlocuiește, pentru AVACONT Salarii, decizia din 25.11.2026 («angajamente de salarii =
FX_Angajamente.Salarii»): acum `IdTip = 1`. Plan: [PLAN_0131](../../PLANS/PLAN_0131_TIP_ANGAJAMENT.md).

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0131-01 | SQL: nomenclator, coloană, mutarea salariilor | GATA (scripturi), nerulate | [0131-01](../SLICE-0131-01-tip-angajament-sql.md) |
| 0131-02 | Server: editor DDF, citire DDF, arbore, lista tipurilor | GATA pe cod, nepublicat | [0131-02](../SLICE-0131-02-tip-angajament-server.md) |
| 0131-03 | Client: «Tip» în antetul editorului DDF | GATA pe cod (build 0/0), neprobat | [0131-03](../SLICE-0131-03-tip-angajament-client.md) |
| 0131-04 | Clic dreapta în arbore: lista tipurilor, salvare pe loc | GATA pe cod (build 0/0), neprobat | [0131-04](../SLICE-0131-04-tip-angajament-din-arbore.md) |
| 0131-05 | Testele nu mai așteaptă bifa «Salarii» | GATA (`KBot.Api.Tests` 0/0), teste nerulate | [0131-05](../SLICE-0131-05-teste-fara-salarii.md) |

### Open threads — 0131

- Ce face fiecare tip (recepții, ordonanțări, OP-uri): nefăcut.

---

## Slice 0132 — Nume de fișiere și foldere fără diacritice

Operator, 08.12.2026: niciun fișier sau folder salvat de K-BOT nu are diacritice; litera cu semn devine litera simplă.
Funcția comună: `KBot.Domain/AsciiNames.vb`; orice cod nou care face un nume de fișier trece prin ea.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0132-01 | Foldere pe partener, zona de lucru, ferestrele «Salvează», descărcări, fișiere interne | GATA, probat de operator (08.12.2026) | [0132-01](../SLICE-0132-01-nume-fara-diacritice.md) |

### Open threads — 0132

- Pagina gri la documentul semnat de la un partener cu «Ş»: dispărută (probat 08.12.2026).
- Folderele vechi cu diacritice rămân pe disc.

---

## Slice 0133 — Subunitatea decide sursa și programul

Operator, 08.12.2026: în K-BOT selectorul de sursă e înlocuit peste tot de cel de subunitate; sursa și programul vin din
subunitate, dintr-un singur loc în VB (`KBot.Common/SubunitChoice.vb`) și unul în Python (`utils/current_source.py`).
Proiectele rămân în lista de sus. Plan: [PLAN_SUBUNITATE_SURSA](../../PLANS/PLAN_SUBUNITATE_SURSA.md).

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0133-01 | Selectorul de subunitate în locul celui de sursă; serverul trimite programul; unitatea nouă primește subunitate. Ajutor 0000-239 | GATA pe cod (build 0/0), server nepublicat, neprobat | [0133-01](../SLICE-0133-01-subunitatea-inlocuieste-sursa.md) |
| 0133-02 | Robotul nu alege sursa la lista de angajamente; cele trei fișiere de teste reparate | GATA pe cod, neprobat | [0133-02](../SLICE-0133-02-robotul-nu-alege-sursa.md) |
| 0133-03 | Orice sursă din sectorul 01 are programul 0000002510 | GATA pe cod, server nepublicat, neprobat | [0133-03](../SLICE-0133-03-orice-sursa-01.md) |
| 0133-04 | Subunitățile de proiect pot avea capitolul altei subunități | GATA pe cod, server nepublicat | [0133-04](../SLICE-0133-04-capitolul-proiectelor.md) |
| 0133-05 | `TZ_Subunitati` înlocuiește tabela `Unitati` (server; migratorul = ME01-55); scripturile 3 și 4 | GATA pe cod; server nepublicat, scripturi nerulate | [0133-05](../SLICE-0133-05-unitati-inlocuite-de-subunitati.md) |

### Open threads — 0133

- Ordinea: server publicat, scriptul 3, probă, scriptul 4, apoi «Triggere» și comparația de schemă din KBotAdmin.
- Interogările schimbate nu au rulat pe nicio bază.

---

## Slice 0134 — Numerele documentelor oficiale, o singură funcție

Operator, 10.12.2026: orice export către documente ANAF / Trezorerie rotunjește la 2 zecimale și respectă separatorii documentului; formatarea e într-un SINGUR loc, după tipul documentului (`KBot.Common/DocNumbers.vb`). Pornit de la DDF-ul AAB3B: din revizia 12 coloana 7 rămânea goală, din cauza valorilor cu coadă de zecimale (`76363.73000000001`).

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0134-01 | `DocNumbers.Text(valoare, DocNumberKind)` pentru DDF, ORD, OP (PDF) și NOTAFD; funcțiile proprii ale celor trei scriitori șterse | GATA pe cod (build 0/0); neprobat în Adobe; testele vechi de DDF așteaptă textul vechi | [0134-01](../SLICE-0134-01-numere-documente-o-singura-functie.md) |

### Open threads — 0134

- Regenerat DDF-ul AAB3B (revizia 12 și următoarele) și verificată coloana 7.
- `DdfXmlBuilderTests` încă așteaptă «918446» / «-50.5»; de actualizat la cererea Adelinei.
- Valorile salvate în `FX_DDF_REV_SA/SB` păstrează coada; nu s-au atins.
- Alte exporturi (Excel, partea Python) nevăzute.

## Slice 0135 — Tooltip web din ANAF, text 10,5 pt

Operator, 18.12.2026: tooltipul din aplicațiile web (VERCON, ADECHIT, portal, inventar) părea nepotrivit și fontul era prea mic; se folosește componenta din `ANAF/UI/components/tooltip`.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| 0135-01 | Card ANAF (coloană cu pictogramă, culori din variabilele aplicațiilor, dark), `renderContent`, text implicit 10,5 pt, accentul «Albastru aplicație» | GATA pe cod; văzut pe pagină de probă; neprobat în aplicații | [0135-01](../SLICE-0135-01-tooltip-web-din-anaf.md) |

### Open threads — 0135

- Probă în VERCON / ADECHIT / portal după publicare (face operatorul).
- Browserele cu setări salvate păstrează mărimea veche până la «Implicit».
