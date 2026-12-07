# SLICE-ME01-49 - KBotAdmin, «Tabele»: subgrupe in FOREXE si bold pe ce se deschide in grila

Data: 07.12.2026. Cerere: in FOREXE inca un nivel de grupare pentru DDF, ORD, Extrase, Indicatori, NoteCAB, Receptii si
Rezervari; cu bold orice element din arbore care la clic arata date in grila (si grupele care sunt tabele reale).

## Ce s-a facut

- Arborele paginii are acum trei niveluri in FOREXE. Fiecare dintre cele sapte familii este un rand sub FOREXE, cu
  tabelele ei dedesubt. Tabelul cu numele familiei (`FX_DDF`, `FX_ORD`, ...) este chiar randul: clicul il deschide.
- `FX_RezervariMotiv` si `FX_Rezervarii_IMG` intra la Rezervari, desi nu au «_» dupa numele familiei.
- Sub o familie se afiseaza numele fara inceputul ei (`REV_SA`); cele doua de mai sus apar fara `FX_`.
- O familie care are intr-o baza doar tabelul propriu ramane rand simplu; una fara tabelul propriu e doar grupa.
- Bold pe orice rand care deschide un tabel sau o vizualizare, la orice nivel (si PARTENERI, CLASIFICATII etc. cand au
  tabel propriu). Grupele fara tabel si randurile din `_Interogari` raman cum erau.
- Codul arborelui a trecut din `DbBrowserView.vb` in `DbBrowserView.Tree.vb` (inregistrat in `.vbproj` ca `Code`).
- `KBotAdmin` FileVersion 1.2.0.23.

## Fisiere

- `KBotAdmin/Views/DbBrowserView.Tree.vb` (nou), `KBotAdmin/Views/DbBrowserView.vb`, `KBotAdmin/KBotAdmin.vbproj`

## Test

- `dotnet build KBotAdmin\KBotAdmin.vbproj`: 0 erori, 0 avertismente.
- INCHIS de operator (07.12.2026).

## De stiut / ramas

- Familiile sunt o lista in cod (`Families`): o familie noua se adauga acolo.
- Bold-ul cuprinde tot randul, deci si cifra din dreapta.
- Fara ajutor: KBotAdmin nu are ajutor (nu ajunge la clienti).
