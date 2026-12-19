---
id: contabil.ddf.semnatura-cfpp
title: Editarea vizuală a semnăturii CFPP
part: contabil
order: 57
parent: contabil.ddf
screens: CfpSignatureForm
keywords: semnatura cfpp, stampila cfp, grafica semnaturii, aspect semnatura adobe, titular, sigiliu, numar sigiliu, macheta semnaturii, varianta, profil adobe
---
<!-- slice: PDF01-03, 0000-273 -->
Fereastra **Editare vizuală a semnăturii CFPP** se deschide din [Setări › Unitate › Semnare DDF](topic:contabil.setari), cu butonul
cu iconița unui document semnat (coloana **Machetă**) de pe rândul unui compartiment. Rândul trebuie să aibă **rolul**, **titularul**, **varianta** și **numărul sigiliului**
completate; altfel K-BOT spune ce lipsește. Aici desenezi aspectul semnăturii și îl trimiți în Adobe.

Macheta se **păstrează pe calculatorul tău, separat pentru fiecare rol, titular și variantă**: două compartimente cu aceleași
valori folosesc aceeași machetă.

**Varianta 1 — grafică integrală:** desenul poartă numele titularului din tabel. **Varianta 2 — grafică și semnătură Adobe:** în jumătatea
din dreapta a rubricii, Adobe completează numele din certificat, data și ora.

## Ce vezi în fereastră
<!-- slice: PDF01-03, 0000-273 -->

- **Desenul** (stânga, sus): click pe un element pentru proprietățile lui, tragere pentru poziționare. Rotița mouse-ului face zoom,
  tragerea fundalului deplasează desenul.
- **Banda de deasupra desenului**, fără etichete (fiecare control are tooltip): **zoom**, **raport lățime / înălțime** al rubricii (**5 / 1** sau **6,2 / 1**)
  și butonul **Centrează**, care potrivește desenul în fereastră.
- **Lista de elemente** (dreapta, sus) alege elementul al cărui proprietăți se văd dedesubt, în **Proprietăți**.
- **Explicațiile** (stânga, jos) repetă pe scurt tastele. Panourile se pot mări și micșora trăgând de separatoare.

Tastele: **săgeți** = deplasare (0,5 pt), cu **Ctrl** = deplasare fină (0,1 pt); **Shift + săgeți** = redimensionare, cu **Ctrl** = fină;
**Ctrl + Z** anulează o modificare, **Ctrl + Y** o reface.

## Meniul de la clic dreapta
<!-- slice: POP0-01, POP0-02, 0000-274 -->

Clic dreapta pe desen deschide un meniu, care arată diferit după locul unde dai clic.

- **Pe un loc gol:**
  - **«Adaugă element»** deschide alături un al doilea meniu cu **Text**, **Linie**, **Triunghi** și **Cerc**; elementul ales apare în locul unde ai dat clic.
    Submeniul se deschide cu un clic sau cu tasta **→** și se închide cu **←** sau **Esc**.
  - **«Raport semnătură»** este o listă din care alegi **5/1** sau **6,2/1**.
  - **«Zoom»** este o casetă în care scrii un număr între **25** și **3200** și apeși **Enter**; altfel K-BOT te avertizează.
- **Pe un element:** **Copiază**, **Lipește** (activ doar dacă ai copiat un element), **Duplică** și **Șterge**.

Rândul de sub mouse se luminează pe toată lățimea, iar meniul se închide cu **Esc** sau cu un clic în afara lui.

## Butoanele din ribbon
<!-- slice: PDF01-03, 0000-273 -->

Fereastra nu are butoane proprii: comenzile ei sunt în capătul din dreapta al ribbon-ului.

- **«Macheta implicită»** aduce macheta de la început pentru varianta aleasă. Rămâne pe ecran și **se păstrează numai după «Salvare»**.
- **«Config. în Adobe»** scrie grafica în profilul Adobe al semnăturii (profilul poartă numele unității și numărul sigiliului) și apoi salvează macheta.
  Dacă Adobe nu poate fi configurat singur, K-BOT arată pașii de făcut de mână în **Preferences › Signatures › Creation & Appearance**.
- **«Salvare»** păstrează macheta; e activă numai după o modificare.
