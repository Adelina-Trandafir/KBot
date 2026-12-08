# SLICE-CAB0-04 - nota CAB: nimic nesemnat pe server, incarcare dupa prima salvare

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026), dupa o semnare pierduta si un document refuzat de Adobe.

- La salvarea notei PDF-ul se face doar pe calculator; nu mai pleaca pe server (comportament vechi din 0088).
- La nota CAB, `PdfSigningSession` nu mai cere Ctrl+S si nu mai asteapta: fisierul salvat de semnare se incarca imediat.
  DDF si ORD raman cum erau.
- Dupa incarcare documentul ramane pe ecran, pentru a doua semnatura.

## Fisiere

`KBot.App`: `Documents/Signing/PdfSigningSession.vb`, `KBotForm/Views/NoteCabView.vb`, `KBotForm/Views/NoteCab/CabNoteForm.Save.vb`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`): fara erori.

## Neverificat sau amanat

- Incarcarea imediata nevazuta mergand.
- Mesajul Adobe este cel de drepturi extinse pierdute («This document enabled extended features...»). Apare si fara salvarea de
  dupa semnatura, deci aceea nu e cauza. Suspect, de probat: `CabNotePdf` rescrie tot XFA-ul (7 pachete -> 1 flux, cu
  sablon cu tot), nu doar datele.
- Prima proba cu CAB0-04 (nota 2): dupa fereastra «Signing» fisierul nu a mai fost scris, deci nu s-a incarcat nimic.
- Pastrarea unei copii cand documentul se inchide inainte de incarcare: propusa, neaprobata.
- PDF-urile nesemnate deja ajunse pe server raman pana le sterge operatorul.
