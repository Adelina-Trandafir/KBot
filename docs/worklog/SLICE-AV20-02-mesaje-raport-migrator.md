# SLICE-AV20-02 — doua mesaje mai clare si derularea in raportul HTML al `AVC.Migrator` (02.12.2026)

Cerut de Adelina dupa proba AV20-01 (felia data de ea). Nu tine de persoane.

## Ce s-a facut

- **Sabloanele de operatii lasate pe dinafara** (`AvcSablonOperatiiStep`): in loc de «felul «» nu este evidentiere (E) sau plata (P), cum cere
  o operatie cu clasificatie», mesajul spune unde e problema si ce contine coloana: «in Access («DefaNoteA») sablonul are tipul «M» (operatie
  cu clasificatie), dar coloana «Fel» este goala / are «X»; ea trebuie sa fie E (evidentiere) sau P (plata). Completati-o in Access».
- **Partenerii care exista deja, cu alte date** (`AvcParteneriStep.Differences`): «ascuns: in K-BOT «1», in Access «0»» devine «in K-BOT
  partenerul este ascuns, in Access este vizibil»; o valoare goala se scrie «necompletat», nu «». Gol si 0 la «ascuns» inseamna amandoua
  «vizibil», deci nu mai sunt o diferenta (inainte un rand cu K-BOT «0» si Access gol aparea ca diferit; nimic nu se scrie pentru niciunul).
- **Raportul HTML** (`AvcReportHtml`): rotita deasupra unei casete de detalii care se deruleaza misca numai caseta, si cand caseta a ajuns sus
  sau jos; pagina nu se mai misca. Fereastra raportului este `WebBrowser` (IE11), care nu cunoaste `overscroll-behavior`: un script ES5 pe
  evenimentul `wheel`; `overscroll-behavior: contain` ramane in CSS pentru raportul deschis in alt browser.

## Fisiere atinse

`src/AVC.Migrator/Configurari/SablonOperatii/AvcSablonOperatiiStep.vb`, `src/AVC.Migrator/Configurari/Parteneri/AvcParteneriStep.vb`,
`src/AVC.Migrator/Views/AvcReportHtml.vb`.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj` (Debug): 0 avertismente, 0 erori.
- `_AvcMigrator\AVC.Migrator.exe` NU a fost refacut: rula in momentul compilarii. Se reface cu `.\publish-avc-migrator.ps1 -Sign No` dupa inchidere.
- Nevazut pe ecran; niciun test.

## Ramas

- Nimic altceva cerut. Diferentele «cod fiscal 21015411 / 2842919» (ME01-45) si «ascuns» (interogarea 0122_08) raman cum sunt (Adelina,
  02.12.2026: partenerii ascunsi nu se fac vizibili).
