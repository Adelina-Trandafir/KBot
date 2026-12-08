# SLICE-MB01-10 — Lista documentelor semnabile în KBOT Mobil

## Tipuri de documente

| Document | Cod | Situație |
| --- | --- | --- |
| Balanță | F1102 | Planificat. |
| Buget | F1113 | Planificat. |
| Document de fundamentare | DDF | Flux de semnare existent. Documentele în așteptare apar deja în KBOT Mobil. |
| Nota de corecție CAB | NC (F1135) | Flux de semnare existent. Semnatarii sunt Director, apoi Contabil. Notele în așteptare apar în KBOT Mobil (MB01-14). |
| Ordin de plată multiplu electronic | OPME | Planificat. La S1 semnează Directorul, apoi la S2 semnează Contabilul. |
| Ordonanțare | ORD | Flux de semnare existent. În KBOT Mobil o vede numai Directorul, când așteaptă aprobarea (MB01-16). |

## Câmpuri de semnătură identificate în XDP

| Document | Câmp în XDP | Semnatar indicat de formular sau rol KBOT confirmat |
| --- | --- | --- |
| DDF | `SignatureField1` | Compartimentul de specialitate, secțiunea A. |
| DDF | `SignatureField11`–`16` | Alte avize, secțiunea A. |
| DDF | `SignatureField2` | Persoana nominalizată pentru sistemul de control al angajamentelor, secțiunea B. |
| DDF | `SignatureField21`–`26` | Verificat/Avizat, secțiunea B. |
| DDF | `SignatureField3` | Ordonatorul de credite. |
| ORD | `SignatureField1` | Compartimentul de specialitate. |
| ORD | `SignatureField2` | Persoana nominalizată pentru sistemul de control al angajamentelor. |
| ORD | `SignatureField3` | Control financiar preventiv propriu, obligatoriu. |
| ORD | `SignatureField4` | Control financiar preventiv delegat, opțional. |
| ORD | `SignatureField5` | Ordonatorul de credite. |
| Nota de corecție CAB | `SignatureField1` (S1, stânga) | Director. Formularul afișează „Semnatura 1”. |
| Nota de corecție CAB | `SignatureField2` (S2, dreapta) | Contabil. Formularul afișează „Semnatura 2”. |

Surse pentru câmpuri. [DDF](../../Surse/doc_fund_xdp_full.xml#L2697) · [ORD](../../Surse/ord_xdp_full.xml#L1815) · [Nota de corecție CAB](../../Surse/NotaCab.xml#L4620)

În Nota CAB, după validare semnează Directorul la S1. După semnătura Directorului, Contabilul semnează la S2. În varianta ORD „Etapa 3” apar și câte șase poziții pentru „Alte Avize” și „Verificat/Avizat”. [Activarea S1](../../Surse/NotaCab.xml#L4593) · [Activarea S2](../../Surse/NotaCab.xml#L4707) · [Avizele variantei ORD](../../Surse/ETAPE%20ORDONANTARE/Etapa3_fullXDP.xml#L2340)

Fluxul DDF stabilește deja semnatarul secțiunii A după compartiment, secțiunea B pentru Contabil și semnătura Ordonator pentru Director. În ORD, KBOT înregistrează câmpurile 1 și 2 sub `AB`, iar câmpurile 3 și 4 sub `CD`. Pentru identificarea semnăturilor individuale, jurnalul PDF păstrează și numele câmpului, acolo unde este disponibil. Ordinea și minimul semnăturilor unei ordonanțări sunt: compartimentul de specialitate (`SignatureField1`), persoana nominalizată cu acces CAB / Forexebug (`SignatureField2`), CFP propriu (`SignatureField3`), apoi aprobarea ordonatorului sau a persoanei delegate (`SignatureField5`). CFP delegat (`SignatureField4`) nu face parte din minim. [Fluxul DDF](../../PYTHON/routes/forexe/ddf_flux_core.py#L5) · [Clasificarea câmpurilor ORD](../../src/KBot.Xfa/AdobeUtils.vb#L412) · [Jurnalul semnăturilor](../../sql/0079_fx_pdf_semnaturi.sql#L26)

## Adaptarea propusă

Definițiile serverului pentru DDF, ORD și NC conțin deja identificatorul tipului și rolurile de semnare. KBOT desktop folosește aceleași trei familii în fluxul comun de semnare PDF. [Definițiile PDF de pe server](../../PYTHON/routes/forexe/pdf.py#L112) · [Familiile folosite de KBOT desktop](../../src/KBot.App/Documents/Signing/PendingPdfUploads.vb#L12)

Propun un singur loc în care se întreține catalogul de tipuri, prin adaptarea acestor definiții. Pentru fiecare tip, KBOT Mobil va folosi codul stabil și denumirea din catalog, împreună cu funcția care găsește documentele de semnat pentru rolul utilizatorului în fiecare DC. DDF păstrează cititorul existent. Nota CAB urmează succesiunea Director, apoi Contabil. ORD intră în listă numai la Director, după semnăturile 1, 2 și 3. [Lista DDF din KBOT Mobil](../../PYTHON/KbotMobil/documents.py#L17)

Lista și notificările vor folosi aceeași selecție. Identitatea unei atribuiri va include DC-ul, tipul, documentul sau revizia și etapa de semnare. Astfel, două documente din tipuri diferite pot avea același ID numeric fără să fie confundate. Adaptarea va păstra starea DDF deja memorată de abonamente. [Starea urmărită pentru notificări](../../PYTHON/KbotMobil/push.py#L57)
