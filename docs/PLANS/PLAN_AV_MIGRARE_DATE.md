# PLAN - AVC.Migrator: pasii de date, fara pierderi si fara valori inventate (SLICE-ME01-44)

Hotarat de operator la 27.11.2026. Pasii: **State de salarii**, **Operatii**, **Plati**, **E-Factura**.

## Regula

Fiecare rand Access ajunge scris, apare ca «exista deja» sau **opreste migrarea** si este numit. Nicio suma nu se completeaza
cu 0 si nu se rotunjeste.

## Ce opreste migrarea

| Pas | Cazul |
|---|---|
| Operatii, Plati | o unitate bifata nu are un tabel obligatoriu (`NoteC`, `Documente`, `Oper`, `Debit`, `Credit`; `PlatiFacturi`, `OPuri`) |
| Operatii, Plati | rand fara numarul de identificare |
| Operatii | linie de debit / credit fara operatie; operatie cu document inexistent; document cu nota inexistenta; nota cu documente dar fara data; numar de nota repetat |
| Operatii | linie fara suma ori cu a treia zecimala |
| Operatii | la scriere, orice rand care nu se mai poate lega |
| Plati | ordin fara operatie de plata, numar sau data; operatia lui nu este in `TZ_Oper`; al doilea ordin pe aceeasi operatie (in Access sau fata de unul din tinta); ordin cu OPME inexistent |
| Plati | alocare fara operatie de plata; operatia de plata sau de evidentiere nu este in `TZ_Oper` |
| Plati | suma sau numar obligatoriu gol ori care nu se poate citi (`Valoare`; `TOTAL`, `NrOPME`, `NrRec`; `ValoarePlata`, `ValoareFactura`, `Platit`, `Diferenta`) |

Raman atentionari: o nota contabila fara niciun document (nu se migreaza; hotarat de operator la 28.11.2026) si o alocare fara ordin sau cu mai multe ordine pe aceeasi operatie de plata (Access nu are o legatura
sigura); numerele `OP` si `IDOP` ale alocarii ajung totusi in tinta.

## Coloane care trebuie sa ajunga

`PlatiFacturi.OP`, `IDOP`, `ValoareOP`, `CodP` -> `TZ_PlatiFacturi.NrOP`, `IdOPAccess`, `ValoareOP`, `IdPartener`
(script `sql/AVACONT/IntroducereDate/Operatii/ME01_44_plati_coloane_access.sql`). Golul ramane gol, 0 ramane 0.

## Legatura operatie - e-factura primita

Vine din `EFT_O` (toate coloanele ei), in `EF_PrimiteOperatii`: `IdOperatie` = operatia noua, `IdOperatieAccess` = numarul din Access.
`Oper.IDEFT` nu se copiaza ca o coloana (tine o singura factura; `EFT_O` le tine pe toate). Verificarea pasului «E-Factura» opreste
migrarea cand: o legatura a unei unitati bifate nu se aduce (factura ei ramane pe dinafara), nu are numar de operatie sau nu are
suma; o legatura fara unitate poarta numarul unei operatii a unei unitati bifate; un `Oper.IDEFT` nu se regaseste intre legaturile
care vin. O legatura care se aduce, dar arata o operatie care nu este in `Oper`, este doar atentionare (hotarat de operator la
28.11.2026): se scrie fara operatie contabila, cu numarul din Access, si se leaga cand operatia este migrata.

Ramase pe dinafara: `Oper.Simpla` (operator: nu mai e necesara), `AngajamentLegal` / `DataAngLeg` (regula FOREXE),
`PlatiFacturi.IDEFT` (nefolosita in Access, SLICE-ME01-42).

## Parteneri si clasificatii

- Partenerul se cauta dupa unitate + cod. Lipsa dupa cod, dar are cod fiscal: trece pe partenerul unitatii cu acel cod
  fiscal, cu avertisment (mai multi = blocaj). Codul fiscal al unitatii (sursa si tinta) si partenerii interni (`Tip` 2) nu leaga nimic.
  Altfel partenerul din Access se adauga asa cum e. Aceleasi reguli pentru ordine si alocari.
- Clasificatia se cauta la unitate, apoi la unitatea-parinte (`TZ_Subunitati.IdSubunitateParinte`). Altfel blocaj.

## Doua coduri fiscale (SLICE-ME01-45)

Hotarat de operator la 28.11.2026: `000_DEMO` nu are date proprii, se muta in ea fisierele altei unitati.

| | Regula |
|---|---|
| Codul sursa | din fisierele unitatilor bifate (`UNIT.CUI`); lipsa sau coduri diferite = blocaj |
| Codul tinta | «Cod fiscal» de pe formular, obligatoriu |
| La citire | mesajele de e-factura si partenerii cu codul unitatii se recunosc dupa codul sursa |
| La scriere | `EF_Mesaje.CuiUnitate` al mesajelor noi si `CodFiscal` al partenerilor adaugati cu codul sursa primesc codul tinta |
| Neschimbate | celelalte coduri fiscale, XML-ul, randurile existente; totul cand cele doua coduri sunt egale |
| Verificare | ambele coduri si numarul randurilor care primesc alt cod |

## Toate migrarile

Tranzactia de scriere ruleaza in modul strict al serverului (`STRICT_ALL_TABLES`): un text prea lung este refuzat, nu taiat.
