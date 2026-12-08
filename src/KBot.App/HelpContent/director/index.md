---
id: director
title: K-BOT pentru director
part: director
order: 0
screens: AvacontMain, KbotForm, KbotForm.navViews, KbotForm.tree, DirectorForm, KBotHelpPopup
keywords: director, ordonator, semnare, documente, fereastra directorului, fundamentare, ordonantare, note de corectie
---
<!-- slice: DIR1-01, 0000-141, 0081-06, DIR1-05, CAB0-08, 0000-233 -->
Când te conectezi cu rolul **Director**, K-BOT se deschide direct pe **lista angajamentelor** unității
tale. Vezi doar partea FOREXE a aplicației și, din ea, doar trei feluri de documente:

- **Fundamentare** — documentul de fundamentare (DDF);
- **Ordonanțare** — ordonanțările de plată (ORD);
- **Note corecție** — notele de corecție CAB.

Fundamentările și ordonanțările apar **abia când au ajuns la semnătura ta**; tu nu le generezi. Notele
de corecție apar de cum sunt salvate, pentru că tu le semnezi primul.

Nimic altceva nu apare: nici rezervările, nici recepțiile, plățile sau extrasele, nici facturile.
Când va fi nevoie și de altceva, se adaugă aici.

<!-- capture: director-fereastra | caption: Fereastra directorului, cu un angajament ales | prepare: Conectați-vă cu un utilizator care are rolul «Director», alegeți din listă un angajament care are document de fundamentare și faceți poza pe calculatorul directorului. -->

## Unde se află semnătura ta în drumul documentului
<!-- slice: 0081, 0081-06 -->

Documentul de fundamentare (DDF) îl pregătește contabilul. El îl semnează (A), îl trimite în
FOREXE, apoi îl semnează din nou, pe varianta finală, împreună cu a doua semnătură (B). Abia atunci
documentul ajunge la tine. **Semnătura ta e ultima**: după ea documentul e **«Aprobat»**.

| Starea documentului | Ce înseamnă pentru tine |
|---------------------|-------------------------|
| **Semnat A și B — la director** | așteaptă semnătura ta |
| **Aprobat** | l-ai semnat |

Documentele în orice altă stare sunt încă la contabil.

## Fereastra, pe scurt
<!-- slice: DIR1-01, 0000-141, 0114-31 -->

- **Sus** — panglica, cu cinci butoane: «Lista angajamentelor», «Documente de semnat» (doar când ai documente de semnat),
  «Configurare K-BOT», «Istoric versiuni» și «Închide». Vezi
  [Documente de semnat](topic:director.lista).
- **Stânga** — lista angajamentelor. Alegi unul și văd documentele lui. Vezi
  [Angajamentele și documentele lor](topic:director.documente).
- **Lângă listă** — barra cu cele trei feluri de documente. Apar doar cele pe care angajamentul ales
  le are.
- **Dreapta** — documentul ales. Vezi [Semnarea ca director](topic:director.semnare).
- **Bara de titlu** — vezi mereu toate sursele și subunitățile, așa că nu ai de ales nici sursa, nici
  subunitatea. Acolo e unitatea pe care lucrezi; dacă ai rolul de director în mai multe unități, o
  poți schimba de aici. Vezi [Mai multe unități](topic:director.unitati).

Cu rolul de director **citești și semnezi**. Nu poți modifica documente și nu poți lucra cu FOREXE:
la orice încercare K-BOT răspunde «Cu rolul «Director» documentele se citesc și se semnează.
Modificările și lucrul cu FOREXE se fac din K-BOT-ul contabilului.»

## «Configurare K-BOT» la director
<!-- slice: DIR1-04, 0000-230 -->

Din panglică, «Configurare K-BOT» deschide setările, doar cu ce îți trebuie:

- în stânga: **Informații**, **Aplicație**, **Unitate**;
- în pagina «Aplicație», filele **Generale** și **KBOT**; la «Generale» sunt doar setările ferestrei
  principale.

> Tasta **F1** deschide acest ajutor. Butonul **?** din bara de titlu deschide un meniu mic: o
> căsuță în care scrii o întrebare cu cuvintele tale, pagina ecranului și turul ghidat al
> ferestrei. Sub rezultate poți da o notă de la 1 la 5 stele. Întrebările și notele se trimit fără
> numele tău, ca să putem îmbunătăți ajutorul: nu scrie în căsuță nume sau alte date personale.
