# SLICE-CAB0-09 - stergerea unei note de corectie nesemnate

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026): o nota salvata sa poata fi stearsa, ca la ordonantari si DDF, si operatiunile sa
revina la «de facut», DOAR daca nota nu e semnata.

- Clic dreapta in arborele «Note corectie»: «Sterge nota»; pe o luna «Sterge TOATE notele lunii» (doar fara nicio nota
  semnata). Nota semnata: fara meniu. Directorul nu are meniul.
- Semnata = `FX_NoteCAB.Semnatura` completata SAU o copie semnata ramasa pe calculator, neincarcata.
- Server: `DELETE /api/forexe/note-cab/<idnc>`, 409 la nota semnata. Un singur DELETE pe antet; cascadele iau
  corectiile, PDF-ul, recipisa, jurnalul de semnaturi. Operatiunile redevin necorelate singure (NOT EXISTS pe corectii).
- Nota trimisa in CAB dar nesemnata se poate sterge; intrebarea avertizeaza ca nu se retrage din FOREXE.
- Se sterg si copiile locale ale PDF-ului (numele contine doar numar si an; numarul se poate refolosi).
- Fara fereastra dupa stergere (ca la ORD): doar jurnalul operatorului.

## Fisiere

- `PYTHON/routes/forexe/note_cab.py`
- `src/KBot.Api`: `ICabNotesApi.vb`, `ApiClient.CabNotes.vb`, `KBot.Api.vbproj` (1.0.39.0)
- `src/KBot.App`: `KBotForm/Views/NoteCabView.vb`, `NoteCabView.Delete.vb` (nou), `Views/NoteCab/CabNoteFiles.vb`,
  `Operations/KbotForm.CabNotes.vb`, `Navigation/KbotForm.Views.vb`, `KBot.App.vbproj`
- Ajutor: `HelpContent/contabil/notecab.md` (0000-234)

## Teste

Fara teste. `dotnet build src/KBot.App`: 0 erori, 0 avertismente. `note_cab.py`: doar verificare de sintaxa.

## Neverificat sau amanat

- Nerulat: nici fereastra, nici ruta de stergere. Serverul nu e publicat.
