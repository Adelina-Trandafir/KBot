# Ce probezi pentru schimbarea mare (marcatorii SQL)

Pe copia locală: `tools\KBotLocal\make.ps1`, apoi `tools\KBotLocal\start.ps1`. Unitatea este `000_DEMO`.

**Cât de atent:** SQL-ul trimis la bază a fost dovedit identic cu cel vechi. Nu ai de comparat cifre. La fiecare punct ajunge:
**se deschide, se încarcă datele, o salvare reușește** (unde scrie «salvare»). Orice mesaj de eroare mă interesează.

Șabloanele sunt deja probate.

## 1. Întâi: aici s-a umblat cel mai mult

- [ ] **Operații contabile, operații diverse** - o operație nouă, salvare
- [ ] **Operații contabile, facturi și plăți** - o plată, salvare
- [ ] **Contări** - propunerea de note se încarcă
- [ ] **Notă manuală / «Modifică operație»** - deschizi o notă existentă, schimbi ceva, salvare
- [ ] **Salarii** - statul se încarcă, salvare, documentele lui
- [ ] **Editorul DDF** - un DDF existent, salvare
- [ ] **Editorul de ordonanțare** - o ordonanțare existentă, salvare
- [ ] **E-Factura, facturi primite** - lista, o factură, o asociere cu angajamentul

## 2. Apoi: schimbări mici

- [ ] **Modificare operații** - lista, apoi ștergerea unei operații de probă
- [ ] **Note de burse** - generare și «elimină»
- [ ] **Stat burse** - preluare și statul lunii
- [ ] **Dispoziții bugetare** - se deschid și se încarcă
- [ ] **Plan de conturi** - conturi, solduri pe parteneri, subunități
- [ ] **Transport cadre** - un decont, salvare; importul de tarife, dacă ai un fișier
- [ ] **OP (ordine de plată)** - lista, o salvare
- [ ] **Sumar Angajamente** - lista și versiunile
- [ ] **Rezervări și recepții** - legăturile se încarcă
- [ ] **Clasificații** - lista, o modificare, salvare; «Finantare.Org» dacă ai fișierul
- [ ] **Grupe** («Editează grupe») - salvare
- [ ] **Marcajul** pe un angajament - salvare
- [ ] **Note CAB** și **documentele PDF** ale unui angajament - se deschid
- [ ] **E-Factura, facturi emise** - lista și o factură
- [ ] **Setări** - se deschid

## 3. KBOTADMIN (copia din `tools\KBotAdminLocal`)

- [ ] **Starea serverului** - reparată; înainte se oprea cu eroare
- [ ] **Conturi și drepturi** - se încarcă
- [ ] Uneltele de întreținere pe care le folosești - doar analiza / previzualizarea

## Ce nu se poate proba local acum

| Ce | De ce |
|---|---|
| **VERCON** (pagina web), inclusiv modificarea unui storno reparată | intrarea cere un cod trimis pe e-mail |
| **ADECHIT** web și portalul părinților, înregistrarea unei unități | la fel, sau au nevoie de e-mail |
| Descărcările din **FOREXE** și prelucrarea lor | robotul e oprit în copie |
| **ANAF**: token și trimiterea e-Factura | legătura e oprită |
| Semnarea și intrarea cu certificat, e-mailurile | nu există local |
| Aplicația de **mobil** | nu are copie locală |

Pentru acestea rămâne verificarea automată (SQL identic, fișierele se încarcă) și o privire după publicare.

## La publicare

Toate fișierele de server schimbate merg **împreună**, cu `utils/sql_text.py` și catalogul SQL. Fără `utils/sql_text.py`, serverul nu pornește.
