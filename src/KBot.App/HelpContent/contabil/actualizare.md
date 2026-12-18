---
id: contabil.actualizare
title: Actualizarea K-BOT
part: contabil
order: 90
parent: contabil
screens: UpdateProgressForm, SetariInfoView.btnActualizari, IstoricVersiuniPage, SetariIstoricView
keywords: actualizare, versiune noua, update, cauta actualizari, descarcare, repornire, istoric versiuni, ce s-a schimbat, noutati, versiuni anterioare
---
<!-- slice: 0067 -->
K-BOT se actualizează singur, de pe serverul K-BOT.

## La pornire
<!-- slice: 0067 -->

La fiecare pornire, înainte de conectare, K-BOT întreabă serverul dacă există o versiune mai nouă.

- **Nu există** — pornește ca de obicei, fără niciun mesaj.
- **Există o versiune nouă** — K-BOT îți arată versiunea ta, versiunea nouă, ce aduce și cât are
  de descărcat. **«Da»** o descarcă, închide K-BOT, îl actualizează și îl pornește din nou.
  **«Nu»** = mai târziu; lucrezi mai departe pe versiunea de acum.
- **Versiunea ta nu mai poate fi folosită** (actualizare obligatorie) — **OK** actualizează;
  **Anulare** închide K-BOT, fiindcă fără actualizare nu poate continua.

Dacă serverul nu răspunde (fără internet, de exemplu), K-BOT pornește oricum; verificarea se face
la pornirea următoare.

## Oricând: «Caută actualizări»
<!-- slice: 0067, 0072, 0067-03 -->

În **Setări › Informații**, butonul **«Caută actualizări»** face aceeași verificare pe loc și
spune de fiecare dată rezultatul, inclusiv «Aveți ultima versiune».

Când ai deja ultima versiune, K-BOT te întreabă dacă vrei totuși să descarci din nou pachetul de
pe server și să actualizezi cu el. **«Da»** îl descarcă, închide K-BOT, îl actualizează și îl
pornește din nou; **«Nu»** nu schimbă nimic. Merită când ți s-a spus că pachetul a fost corectat
fără ca numărul versiunii să se schimbe. Întrebarea apare doar de aici, niciodată la pornire.

## Descărcarea
<!-- slice: 0067, 0067-01 -->

Cât se descarcă, fereastra **«Actualizare K-BOT»** arată progresul.

<!-- capture: actualizare | caption: Fereastra «Actualizare K-BOT» în timpul descărcării | prepare: Apare doar când există o versiune nouă; fotografiați-o la prima actualizare. -->

- **«Renunță»** oprește descărcarea. Actualizarea se poate relua oricând.
- După descărcare, K-BOT se închide, programul de actualizare pune fișierele noi și K-BOT pornește
  din nou. Jurnalele tale și setările rămân neatinse.

Dacă apare «Lipsește ... din folderul aplicației», instalează o dată versiunea nouă din pachetul
de instalare; de acolo încolo actualizările se fac singure.

## Ce a adus fiecare versiune: «Istoric versiuni»
<!-- slice: 0118, 0115, 0067-02, TTRN-01 -->

Ce s-a schimbat în fiecare versiune de K-BOT, de la cea mai nouă, vezi în macheta **«Istoric versiuni»**: din ribbon,
**Configurări › Configurare › «Istoric versiuni»**. Se deschide ca pagină a ferestrei principale; o închizi cu
«Închide» din ribbon sau cu Esc. (Înainte era o pagină din Setări.) Ultimele trei versiuni se văd și pe pagina
[«Acasă»](topic:contabil.acasa), în cardul «Ce este nou», care se desface singur după fiecare actualizare.
Schimbările fiecărei versiuni sunt grupate sub trei titluri: **ADECHIT**, **VERCON** și **KBOT**; aceleași titluri apar și în fereastra care anunță o versiune nouă.

Macheta e un arbore: fiecare versiune și fiecare grup are în față un mic triunghi. Se vede doar ultima versiune desfăcută;
pe celelalte le desfaci cu clic pe triunghi sau cu dublu clic pe linia lor. Cu **clic dreapta pe spațiul gol** apare un
meniu: **«Restrânge la Titlu»**, **«Restrânge la Subtitlu»**, **«Restrânge tot»**, apoi **«Desfă la Titlu»**,
**«Desfă la Subtitlu»**, **«Desfă tot»**. Titlul e linia versiunii, subtitlul e grupul (ADECHIT, VERCON, KBOT).
Textul se poate selecta cu mouse-ul, și **Ctrl+C** copiază doar textul ales, simplu; **Ctrl+Shift+C** îl copiază cu
indentarea (câte două spații pe nivel). Se copiază numai ce se vede, nu și liniile strânse.
Același arbore îl vezi în cardul «Ce este nou» de pe «Acasă», în «Ce e nou?» din ajutor și în fereastra care anunță o versiune
nouă (acolo toate versiunile vin desfăcute).

<!-- capture: istoric-versiuni | caption: Macheta «Istoric versiuni» | prepare: Din ribbon, Configurări › Configurare › «Istoric versiuni». -->
