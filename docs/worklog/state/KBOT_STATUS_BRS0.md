# BRS0 — Statul lunar de burse

## Registry
| Sub-slice | Ce | Stare |
|---|---|---|
| [BRS0-01](../SLICE-BRS0-01-stat-burse-structura.md) | Verificarea planului SC01-13 și [structura tabelelor](../../PLANS/PLAN_BRS0_STAT_BURSE_TABELE.md) | aprobată |
| [BRS0-02](../SLICE-BRS0-02-stat-burse-implementare.md) | Implementarea: scripturi, server, fereastră, import, preluare, export. Ajutor 0000-260 | compilat, nerulat; SQL nerulat, server nepublicat |
| [BRS0-03](../SLICE-BRS0-03-stat-burse-editii-valori.md) | Valorile ca ediții cu istoric (planul SC01-13 §5.1), «Nomenclatoare». Ajutor 0000-261 | compilat, nerulat |
| [BRS0-04](../SLICE-BRS0-04-stat-burse-deschidere-fereastra.md) | Fereastra «Stat burse» cădea la deschidere (`SplitterDistance`); reparat la cele patru ferestre cu despărțitor | compilat, nerulat |
| [BRS0-05](../SLICE-BRS0-05-stat-burse-ribbon-si-grila.md) | Anul școlar din anul de date, butoanele în ribbon, vacanțele și clasele în «Nomenclatoare», grila beneficiarilor, «Reîncarcă» în arbore. Ajutor 0000-262 | compilat, nerulat |
| [BRS0-06](../SLICE-BRS0-06-stat-burse-ordinea-claselor.md) | Clasele din «Beneficiari» în ordinea nivelului (cu DGV0-18). Ajutor 0000-263 | compilat, nerulat |
| [BRS0-07](../SLICE-BRS0-07-stat-burse-zile-lucratoare-cu-sarbatori.md) | Zilele lucratoare ale lunii includ sarbatorile legale; se scad doar zilele din vacantele elevului; lista sarbatorilor nu mai e necesara calculului (jurnal scris dupa fapt, 19.12.2026) | comis 18.12.2026, nerulat |
| [BRS0-08](../SLICE-BRS0-08-kbotadmin-memento-calendar-scolar.md) | KBotAdmin: in august, o data pe zi, mesajul «Este momentul sa cautati calendarul pentru anul scolar» (jurnal scris dupa fapt, 19.12.2026) | comis 18.12.2026, nevazut pe ecran |

## Decizii (operator, 14.12.2026)
- O ediție nouă a valorilor o publică numai Adelina (script); aplicația doar le arată.

## Decizii (operator, 12.12.2026)
- Lista inițială de elevi se salvează dintr-un prim import; un beneficiar poate avea mai mulți copii.
- Lucrează secretarul; contabilul are și el voie.
- Suma se rotunjește la leu pe fiecare lună. Zilele lucrătoare includ sărbătorile legale; se scad doar zilele din vacanțele elevului (BRS0-07, a înlocuit regula din 12.12.2026).
- Pagina «Burse» (AV20-09 … AV20-14) și zilele libere (SC01-12) sunt testate.

## Open threads
- De făcut de operator, în ordine: `BRS0_01_00` pe `AVACONT_COMUN` cu SELECT pentru serviciu, apoi `BRS0_01_01` (TOATE BAZELE) + «Triggere», apoi publicarea serverului și a aplicației.
- De verificat regulile alese la implementare (planul BRS0, §6).
- Neprogramat: rectificarea după preluarea în «Burse».
- 700 lei (mame minore) e introdus după planul Adelinei; textul legii nu a putut fi citit la sursă.
- Machetele de stat / centralizator / numerar sunt o primă propunere.
