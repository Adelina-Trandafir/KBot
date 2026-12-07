# SLICE-SC01-06 — Transport cadre: ferestrele

## Ce s-a schimbat și de ce
- Toate ferestrele în `.Designer.vb`; fereastra principală e popup cu maximizare.
- Fără bare informative (operator, 07.12.2026): doar avertismente și erori prin `KBotMessage`. Totalul stă în subsolul tabelului, hotărârea CA în eticheta lunii închise.
- Ștergere prin coloana din tabel; «Renunță» în stânga, confirmarea în dreapta.
- O eroare de rețea nu mai golește fereastra: datele de pe ecran se schimbă doar după un răspuns reușit.
- Pontaj schimbat cu deconturi: întrebare Da / Nu cu sumele vechi și noi.
- Fișa decontului: câmpul «Abonament» (Lunar / Săptămânal). Luna închisă: fișele se deschid pentru citire, cu toate coloanele în tabel.
- Ribbon, dreapta: «Persoană nouă».
- Concediul și suspendarea nu mai vin completate cu 0.

## Fișiere
- `src/KBot.App/Avacont/IntroducereDate/TransportCadre/`: `NavetaCadreForm{,.Rows,.Ribbon,.Designer}.vb`, `Naveta{Presence,Expense,Tariff,Approval,Person}Form{,.Designer}.vb`, `NavetaUi.vb`; scoase `NavetaCadreForm.Layout.vb`, `NavetaDialogs.vb`, `NavetaExpenseDialog.vb`, `NavetaTariffDialog.vb`
- `AvacontMain.vb`, `AvacontMain.Designer.vb`, `KBot.App.vbproj`
- `src/KBot.Domain/.../NavetaCadre.vb`, `src/KBot.Api/.../ApiClient.NavetaCadre.vb`
- ajutor: [0000-217](SLICE-0000-217-ajutor-transport-cadre.md)

## Teste
`KBot.App` compilat (`-t:Compile`): 0 erori, 0 avertismente.

## Neverificat
Aspectul și comportamentul ferestrelor: aplicația nu a fost pornită. `FileVersion` neschimbat (îl întreabă `push-update`).
