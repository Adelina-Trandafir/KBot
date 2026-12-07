# PLAN ORG0 - Robotul Finantare.Org (bugetul individual F1103)

Familie nouă `ORG0`, cererea Adelinei din 04.12.2026. Primul slice: **SLICE-ORG0-01**
(numărul exact «mm» nu a fost dat; se presupune 01 pentru că familia e nouă - de confirmat).
Planul nu conține progres; progresul va sta în `state/KBOT_STATUS_ORG0.md`.

## Scop

Un robot (workflow `.wfl` pe executorul din `KBot.Forexe`) care intră pe
`https://finantare.org/accounting/#!/login`, alege sectorul, descarcă XML-ul ultimului buget
(Rectificare cu dată) și îl arată într-un arbore. Regulă fermă: **Claude nu intră pe site**;
selectoarele vin doar din HTML-ul dat de Adelina, prima rulare o face ea.

## Verificat (din jurnalele rulate de Adelina pe site, 04.12.2026)

- După alegerea sectorului pornesc 3 cereri (`checkIfClientAprobaBuget`, `getBugete?...sectorID=N`,
  `getBugetAprobat_DateList`); tabelul `table[ng-table='vm.bugetTable']` devine `ascuns`, apoi
  `vizibil (16 randuri)` la sfârșitul lui `getBugete`. Înainte de alegere tabelul e «vizibil» cu 0 rânduri.
- «Descarca XML» încarcă `views/dialogs/txtModal.html`, deschide `.txt-modal`; «Salveaza» cheamă
  `api/buget/exportaBuget?bugetId=831783&tipExportBugetDupaProgram=1` («Pe programe» = 1).
- Descărcarea: blob `text/xml` (4950 octeți), link cu `download="2026_11_02_buget"` (an_sector, luna ultimei
  rectificări în nume: 2026 / 11 / 02) - acțiunea `Download` din executor (`WaitForDownloadAsync`) o prinde.
- Rândul ales: ultimul cu data vizibilă (`span` fără `ng-hide`); «Rectificare in lucru» are data ascunsă.
- F1103 există deja în Access: tabela plată `Buget1103` (antet repetat pe fiecare rând de indicator) și
  `Buget_Individual` (`AVACONT\EXPORT_VBA\Forms\Buget_Individual_code.txt`) care o scrie în XML `f1103`.
  În MariaDB nu există echivalent (`Clasificatii_Buget` = trimestre pe clasificație, altceva).

## Deciziile Adelinei (04.12.2026)

1. Parola și e-mailul Finantare.Org se țin **pe bază de date**, în fereastra nouă «Finantare.Org» din Setări;
   **criptată, mascată în fereastră, absentă din `.wfl` și din loguri**.
2. **Sectorul vine din selecția din capbar** (Left(SS, 2)), nu din setări, nu fix.
3. Momentan XML-ul se **arată doar într-un arbore custom** (ca la rularea `.wfl`); salvarea într-un tabel
   vine după, iar cheia nu e hotărâtă încă.
4. «Pe programe» rămâne implicit.

## Părți

| Parte | Conținut | Observații |
|-------|----------|------------|
| A | Fereastra «Finantare.Org» în Setări: e-mail + parolă per bază | tabel nou cu `CreatedAt`/`UpdatedAt`, FK RESTRICT; rute pe server (de dus de mână, regula «fără deploy»); parola criptată |
| B | `finantare - Buget.wfl` (fără monitor în pagină: jurnalul de pe site a arătat că tabelul se ascunde în aceeași clipă cu alegerea sectorului) | `WaitForJS` pe «un rând al sectorului ales e pe ecran» (sectorul e în `href` la «Vizualizeaza»); login după HTML-ul dat; parola ca secret al jobului, `Fill secret="true"` |
| C | Cititor `f1103` + arbore: buget (cod_sec_bug, cod_sfin, sect) → indicator (cf_cap/scap/par, ce_titlu/art/alin) cu sumele `cb_an_0..3`, `ca_an_0` | namespace `mfp:anaf:dgti:f1103:declaratie:v1` |
| D | (mai târziu) tabel pentru datele F1103 | propunere de cheie mai jos |
| E | Jurnal `SLICE-ORG0-01-*.md`, status, ajutor (`0000-NN` cu eticheta slice) | obligatoriu la final |

## Partea D - ORG0-02 (deciziile Adelinei, 04.12.2026)

- Istoricul în tabele MariaDB: `ORG_Buget` (cheie: `bugetId` de pe site; unitatea = baza de date),
  `ORG_BugetCheltuiala`, `ORG_BugetVenit`.
- Liniile se leagă de nomenclator **doar prin cheie**: `IdClsf` (`Clasificatii`), `IdClsfV`
  (`Clasificatii_Venituri`, linia cu economicul 00.00.00). FK RESTRICT, NOT NULL; versiunea cu o linie
  fără o singură clasificație nu se salvează.
- Doar versiunile cu dată; prima dată toate, apoi doar cele noi; o versiune păstrată nu se rescrie.
- Sectorul nu mai vine din capbar (decizia 2 de mai sus este înlocuită): robotul alege 02; fișierul
  cuprinde toate sursele.

## De clarificat înainte de cod

- Unde se țin setările per bază (după modelul paginilor din `KBot.App\Setari\Views` și `AppSettings`) și cum
  ajunge parola decriptată la robot fără să apară în loguri.
- Cum citește robotul selecția din capbar (SS → sector).
- Unde se salvează XML-ul descărcat (`Surse\Finantare.Org` e doar proba).
