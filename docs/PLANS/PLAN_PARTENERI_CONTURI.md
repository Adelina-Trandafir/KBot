# Plan — `Parteneri_Conturi`: mai multe conturi pe partener

> Planul nu ține evidența progresului. **Felia: `AV19-01`** (dată de Adelina). C1–C5 și §3.1 sunt aprobate (01.12.2026), cu C3 schimbat: coloanele vechi se scot acum. Burse (`PLAN_AV_BURSE.md`) are nevoie de acest tabel înainte de pasul de salvare.

## 1. Cerința (Adelina)

- Fiecare partener are o **listă de conturi, cu băncile lor**: tabelul `Parteneri_Conturi`.
- Contul unic de pe partener se scoate.
- În `Parteneri_Angajamente_Indicatori` se pune **legătura prin cheie** către cont, în locul textului contului.
- Beneficiari burse: același CNP = **un singur partener** cu mai multe conturi.

## 2. Cum este azi

Contul unui partener stă în trei locuri:

| Loc | Legat de | Cine îl folosește |
|---|---|---|
| `Parteneri.ContIBAN` + `Banca` | rândul de partener (pe unitate) | «Parteneri», ORD, E-Factura, VERCON, operații contabile, migratoare, sincronizarea veche din Access |
| `Parteneri_Angajamente_Indicatori.ContBancar` | codul fiscal + angajament + indicator, comun tuturor unităților | «Parteneri» (coduri de angajament) |
| `Parteneri_Coduri.ContBancar` | rândul de partener + clasificație (tabel vechi) | **încă citit de operațiile contabile** (`NoteC_reguli`, `NoteC_contari_ajutatoare`), deși nu se mai scrie |

`EF_FurnizorConturi` ține conturile **unității**, nu ale partenerilor: rămâne cum e.

În copia locală `000_DEMO` (numărători):
- 528 parteneri, 313 cu cont; toate conturile sunt IBAN-uri corecte, câte unul în câmp;
- 307 coduri fiscale, din care 65 pe mai multe rânduri de partener (10 de două ori în aceeași unitate); doar 3 au conturi diferite;
- 26 de legături de indicator cu cont: **toate** contul se găsește pe un partener cu același cod fiscal;
- 48 de conturi în `Parteneri_Coduri`, toate egale cu contul partenerului lor;
- 47 parteneri `Tip = 2`, unul singur cu cont; niciun `Tip = 3`.

## 3. Hotărât

| # | Întrebare | Hotărâre |
|---|---|---|
| C1 | De cine ține un cont? | De **codul fiscal** (normalizat), comun tuturor unităților, ca legăturile de angajament. Partenerii interni și cei fără cod fiscal: de **rândul de partener**. Alternativa (mereu de rândul de partener) leagă un indicator de contul unei singure unități. |
| C2 | Care cont se propune acolo unde azi e unul singur (ORD, e-factură, plăți)? | O bifă «implicit», pusă de operator. Un singur cont = el. Mai multe și niciunul bifat = operatorul alege. |
| C3 | Când dispar coloanele vechi? | **Acum**, în `AV19-01` (partea Avacont e în teste). |
| C4 | Operațiile contabile citesc tabelul vechi `Parteneri_Coduri` | Trec pe legăturile noi (cod fiscal + indicatorul clasificației); la mai multe potriviri alege operatorul. |
| C5 | Burse: CNP-ul există deja la un partener | Se folosește acel partener (indiferent de tip), nu se face al doilea; dacă sunt mai mulți în aceeași unitate, alege operatorul. Partenerii dublați veniți din Access nu se unesc (au operații pe ei). |

Nu se schimbă: conturile scrise pe documente rămân text, cum erau la data documentului (`FX_ORD_PART`, `TZ_OPuri`, `TZ_SalariiEdusal`, rândurile de burse).

### 3.1 Hotărât: contul de partener nu ține doar de Avacont

- Un singur server deservește toate bazele (26 în `AVACONT_COMUN.Unitati`) și programele K-BOT instalate.
- Versiunile publicate folosesc contul partenerului în afara Avacont: «Genereaza ordonantarea» ia beneficiarul și contul din «Parteneri» (noutăți 1.1.5.6), editorul de ordonanțări, E-Factura, VERCON, portalul.
- Scriptul rulează pe **toate** bazele și coloanele dispar acum; serverul continuă să trimită și să primească `cont_iban` / `banca` (contul implicit, din tabelul nou), ca programele instalate să meargă neschimbate. Baza de date nu mai are coloanele vechi.

## 4. Tabelul

`Parteneri_Conturi` (în `AVACONT_SURSA`, apoi sincronizare de schemă):

| Coloană | Rol |
|---|---|
| `IdCont` | cheia |
| `CodFiscal` | codul normalizat, sau NULL |
| `IdPartener` | rândul de partener, sau NULL; cheie străină |
| `IBAN` | `varchar(34)`, majuscule, fără spații, verificat de server |
| `Banca` | dedusă din IBAN (`AVACONT_COMUN.BIC`) când lipsește |
| `Implicit` | bifa din C2 |
| `CreatedAt`, `UpdatedAt` | regula tabelelor noi |

- Exact una dintre `CodFiscal` și `IdPartener` este completată.
- Un IBAN apare o singură dată la același titular. Același IBAN poate fi la titulari diferiți.
- `Parteneri_Angajamente_Indicatori.IdCont` (NULL = fără cont), cheie străină `RESTRICT`: un cont folosit nu se poate șterge, serverul numește legătura.
- `utf8mb3_general_ci`.

## 5. Mutarea datelor (script de sine stătător, se poate rula de mai multe ori)

1. Fiecare `Parteneri.ContIBAN` devine un cont al titularului (C1); același IBAN la același titular intră o dată.
2. Fiecare `ContBancar` de indicator se caută la titular după IBAN exact; dacă lipsește, se adaugă; legătura primește `IdCont`.
3. Titular cu un singur cont: «implicit». Cu mai multe: niciunul (alege operatorul).
4. Numărătorile se citesc cu `sql/AV19_01_verificari.sql` (o interogare unică arată doar rândurile atinse). Orice valoare care nu e IBAN este numită și oprește pasul; nu se corectează și nu se sare.

## 6. Locurile de schimbat

| Zonă | Fișiere |
|---|---|
| «Parteneri» | `ParteneriForm`: în locul câmpurilor «cont» / «bancă», un tabel de conturi (IBAN, bancă, implicit); în codurile de angajament, contul devine listă din conturile partenerului. Server: `parteneri_edit.py`, `partner_links.py`; `ApiClient.Nomenclatoare`, `Nomenclatoare.vb` |
| ORD | `ord_edit.py`, `OrdBeneficiariPage`, `OrdEditForm` |
| E-Factura | `primite_parteneri.py`, rutele de contare și Vercon, `AlegePartenerForm`, `FacturiCumparareContarePage` |
| Operații contabile | `NoteC_reguli.py`, `NoteC_contari_*`, `facturi_plati.py`, `FacturiPlatiPage` |
| VERCON | `vercon/partners.py`, `supplier_lookup.py`, `supplier_create.py`, `utils/vercon_suppliers.py`, `static/js/vercon/partners.js` |
| Portal | `static/js/portal/parteneri.js`, `columns.js` |
| Sincronizarea veche din Access | `routes/parteneri.py`, `forexe/parteneri_access.py`: scriu în tabelul nou |
| Migratoare | `KBot.Migrator` (`TableMaps`, `TransferRunner`, `PartnerLinkSet`, `Verifier`), `AVC.Migrator` (`AvcParteneriStep`, `AvcPartnerEnsure`) |

Lista vine din căutarea numelor de coloane; fiecare fișier se citește înainte de schimbare.

## 7. Ordinea

1. Scriptul: tabelul, coloana `IdCont`, mutarea datelor.
2. «Parteneri» (cu alegerile «Parteneri interni» și «Beneficiari burse», `PLAN_AV_BURSE.md` §5.2) + serverul ei + migratoarele.
3. ORD, E-Factura, operații contabile, VERCON, portal.
4. Scriptul de scoatere a coloanelor vechi (`Parteneri.ContIBAN`, `Parteneri.Banca`, `Parteneri_Angajamente_Indicatori.ContBancar`), separat, rulat după publicarea serverului.
5. Ajutor (`0000-NN`).
6. Apoi, în felia burselor: pasul de salvare.

## 8. De verificat

- Numărătorile din §2 pe celelalte baze (aici doar `000_DEMO`).
- Dacă sincronizarea veche din Access (`routes/parteneri.py`) mai este folosită.
