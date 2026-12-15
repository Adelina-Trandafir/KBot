---
id: contabil.ddf.rezervare
title: Adaugă rezervare, Definitivează, Derulează
part: contabil
order: 40
parent: contabil.ddf
keywords: adauga rezervare, definitiveaza, deruleaza, genereaza pdf final, revizie noua, indicatori existenti
open: view:rezervari
---
<!-- slice: 0081-02, 0078-06, 0000-30, 0114-15, 0000-91, RBB0-01, 0000-268 -->
Butonul din ribbon, din grupul **«Rezervări»** (în dreapta, cât vederea Rezervări e pe ecran), deschide acțiunile documentului
de fundamentare pentru angajamentul selectat. Meniul arată **o singură** acțiune, cea potrivită
stării angajamentului, iar butonul poartă numele ei (Definitivează / Derulează / Generează PDF final; pentru «Adaugă rezervare» este butonul **«Adăugare»** din grupul EDITARE). Butonul **se vede doar** când în arbore nu mai e nicio rezervare cu «+» (o rezervare
de adus din FOREXE în K-BOT); până apeși «+» pe ele, butonul lipsește.

<!-- capture: rezervari-meniu-ddf | caption: Meniul DDF de pe butonul din ribbon al vederii Rezervări | goto: view:rezervari | prepare: Selectați un angajament «În derulare» și apăsați butonul din ribbon, din grupul «Rezervări». | redo: 2026-10-17 21:00 | why: 0114-15: meniul documentului se deschide din butonul din ribbon; 0114-06/14: ribbonul are in dreapta grupul machetei (langa «Inchide») si grupul vederii; meniul din subsolul listei are doua randuri; E-Factura sta sub Extrase in bara vederilor; 0114-05: arborii nu mai au iconita de descarcare a extraselor (cea cu cardul din lista angajamentelor a plecat; descarcarea e butonul din ribbon) -->

| Angajamentul | Ultima revizie | Meniul oferă |
|--------------|----------------|--------------|
| nou, trimis, **Inițial** | revizia 0, «Trimis în FOREXE — în lucru» | **Definitivează** |
| nou, trimis, **În definitivare** | revizia 0, «Trimis în FOREXE — în lucru» | **Derulează** |
| nou, trimis, **În derulare** | revizia 0, «Trimis în FOREXE — în lucru» | **Generează PDF final** |
| **În derulare** | ultima revizie are PDF final | **Adaugă rezervare** |
| oricare | o revizie încă nefinalizată | nimic — termin-o întâi din vederea «Fundamentare» |
| anulat / reziliat / suspendat | — | nimic |

## Adaugă rezervare
<!-- slice: 0081-02, 0081-12, 0114-27, 0000-121, 0133-03, 0000-240 -->

Pornește o **revizie nouă** a documentului. La **revizia 0** a unui angajament descărcat din FOREXE, programul din antet
pornește după sursa indicatorilor lui (sector 01: 0000002510, altfel 0000000000), nu după subunitatea aleasă în fereastră.
Alegi:

1. **Adaugă revizie goală** — Secțiunea A pornește goală;
2. **Folosește indicatorii existenți** — Secțiunea A pornește cu câte un rând pentru fiecare
   indicator al angajamentului, cu valoarea 0. Completezi doar rândurile care se schimbă;
   cele rămase cu 0 se scot la salvare.

Apoi urmezi drumul obișnuit: salvare, semnare A, trimitere, semnare B.

## Definitivează și Derulează
<!-- slice: 0081-03, 0081-04, 0078-06 -->

Există **doar pentru un angajament nou**, creat în K-BOT, cât timp revizia lui 0 e «în lucru».
Fiecare pas se face în FOREXE de robot, iar capturile lui intră în documentul reviziei 0.
Abia după **Derulează** apare **Generează PDF final**, care închide revizia 0: pune Secțiunea B în
documentul semnat pe A (nu face un document nou), iar tu semnezi B.

> K-BOT nu definitivează și nu derulează angajamente pe care nu le-a creat el.
