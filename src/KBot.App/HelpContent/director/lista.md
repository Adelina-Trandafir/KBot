---
id: director.lista
title: Documente de semnat
part: director
order: 15
parent: director
screens: DirectorForm.lstDocumente, DirectorForm.lblTitlu, DirectorForm.btnReincarca
keywords: lista, documente de semnat, reincarca, unitate, angajament, revizie, total
---
<!-- slice: 0081-06, DIR1-02, 0000-141, 0114-31, DIR1-05, CAB0-08, 0000-233 -->
Butonul **«Documente de semnat»** din panglică (ultimul din fila **Aplicație CAB**; **apare doar când ai documente care așteaptă semnătura ta**) deschide o fereastră cu **toate** documentele care așteaptă semnătura ta, **din toate unitățile
unde ești director** — fundamentări, ordonanțări și note de corecție CAB — fără să cauți angajament cu
angajament. Titlul spune câte sunt: «Aveți 3 documente de semnat» sau «Nu aveți documente de
semnat».

O fundamentare sau o ordonanțare apare **abia când a ajuns la semnătura ta**, nu mai devreme. O
notă de corecție apare **de cum e salvată**, pentru că tu o semnezi primul.

<!-- capture: director-lista | caption: Lista documentelor de semnat | prepare: Conectați-vă ca director pe o unitate care are cel puțin un document semnat A și B, apăsați «Documente de semnat» și faceți poza pe calculatorul directorului. -->

| Coloană | Ce arată |
|---------|----------|
| **Unitate** | unitatea documentului; cele ale unității curente sunt primele |
| **Tip** | **DDF**, **ORD** sau **Notă CAB** |
| **Angajament** | codul angajamentului |
| **Obiect** | obiectul fundamentării; la nota de corecție, explicația de pe primul rând |
| **Nr.** | numărul reviziei, al ordonanțării sau al notei |
| **Data** | data documentului |
| **Total** | valoarea totală, în lei |

**Un clic pe un rând deschide documentul în dreapta ferestrei**, direct pe pagina cu PDF-ul, gata de
semnat (pagina «Vizualizare» e alături), fără arbore. La o notă de corecție nesemnată, K-BOT face
documentul chiar atunci; durează puțin. Vezi [Semnarea ca director](topic:director.semnare).

## Mesajul de lângă ceas
<!-- slice: TRAY-01, 0000-142, TRAY-03, 0000-231, DIR1-05, CAB0-08, 0000-233 -->

O iconiță mică din zona de notificări (lângă ceas) verifică **din 10 în 10 minute** dacă ai documente de
semnat, chiar dacă K-BOT nu e deschis. Dacă ai, apare deasupra ceasului un mesaj cu lista lor: pe fiecare rând
vezi felul documentului, angajamentul, numărul, valoarea, data, unitatea și obiectul.

Ca s-o ai, la instalarea K-BOT bifează **«Iconița de lângă ceas cu documentele de semnat (pentru director)»**.
Apare prima dată după ce te conectezi în K-BOT.

- **Un clic pe un rând** deschide fereastra de semnare, cu documentul acela deja deschis. Fereastra are
  documentele din toate unitățile tale.
- **Un clic pe mesaj, în afara rândurilor,** deschide aceeași fereastră, fără niciun document ales.
- Mesajul dispare singur după câteva zeci de secunde, la **Esc** sau când dai clic în altă parte.
- **Clic pe iconiță** arată din nou lista; **clic dreapta** deschide meniul: «Documente de semnat», «Verifică acum»,
  «Autentificare...», «Pornește cu Windows» și, ultimul, **«Închide»**.

Iconița pornește odată cu Windows și rămâne acolo până o închizi din meniu. Ca să poată verifica, are nevoie de
e-mailul și parola ta, în două feluri: fie te-ai conectat în K-BOT, în această sesiune Windows, cu **«Ține minte
parola»** bifat, fie i le dai chiar iconiței — o fereastră mică de autentificare se deschide la prima verificare (sau din
meniu, **«Autentificare...»**). Parola dată iconiței este ținută doar cât rulează ea, criptat, și nu se scrie pe disc;
la următoarea pornire a Windows te întreabă din nou. Dacă parola e greșită, fereastra revine cu mesajul serverului.

## Mai multe unități
<!-- slice: DIR1-02, DIR1-05, 0000-141, 0000-233 -->

Nu trebuie să alegi unitatea: lista le cuprinde pe toate. Un clic pe un document din altă unitate trece
singur pe ea (durează o clipă, numele din subsol se schimbă), iar la «Închide» revii pe unitatea de
unde ai deschis lista. Vezi [Mai multe unități](topic:director.unitati).

## «Reîncarcă lista» și «Închide»
<!-- slice: 0081-06 -->

Lista **nu se actualizează singură** după ce semnezi. Apasă **«Reîncarcă lista»**: documentele
semnate dispar, iar cele ajunse între timp la tine apar. **«Închide»** te întoarce la fereastra
principală.

## Când lista nu se încarcă
<!-- slice: 0081-06, DIR1-05, CAB0-08, 0000-233, ORD0-01, 0000-238 -->

- **«Lista unității nu a putut fi citită acum.»** după titlu — încearcă din nou mai târziu cu
  «Reîncarcă lista»; dacă mesajul rămâne, anunță administratorul K-BOT.
- **Un mesaj de eroare în locul titlului** — lista întreagă n-a putut fi citită (de exemplu, nu
  există legătură cu serverul). Verifică internetul și apasă «Reîncarcă lista».
- **Un document pe care îl aștepți nu apare** — probabil nu are încă semnăturile dinaintea ta (A și B
  la fundamentare; 1, 2 și CFP propriu, puse din K-BOT, la ordonanțare). Întreabă contabilul unității.
