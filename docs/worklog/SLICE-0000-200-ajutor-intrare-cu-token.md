# SLICE-0000-200 - Ajutor: intrarea in K-BOT cu tokenul ANAF

01.12.2026. Numar confirmat de operator. Felia de cod: [0097-13](SLICE-0097-13-intrare-cu-token.md).

## Ce s-a schimbat

- `HelpContent/contabil/autentificare.md`: sectiunea noua «Intrarea cu tokenul ANAF» (pasi, token activ, ce inseamna
  refuzurile, tray-ul ramane cu parola); la «Când expiră sesiunea» reconectarea si cu tokenul. Cuvinte de cautare noi.
- `HelpContent/contabil/setari.md`, «Pagina «Autentificare»»: «Tokenul meu» (parola, cod, «Înrolează tokenul»,
  «Dezactivează», legatura cu portalul). Cuvinte de cautare noi.
- Tot in «Intrarea cu tokenul ANAF»: «certificatul nu apare în listă» (selectorul arata doar certificatele disponibile).
- Etichete `0097-13, 0000-200`; capturile `conectare-fereastra` si `setari-autentificare` marcate `redo`;
  `help-version.txt` 2026-12-01.

## Fisiere

- `src/KBot.App/HelpContent/contabil/autentificare.md`
- `src/KBot.App/HelpContent/contabil/setari.md`
- `src/KBot.App/HelpContent/help-version.txt`

## Rezultate

`tools/HelpCheck/Check-Help.ps1`: erori mai vechi in ajutor; nicio linie despre `autentificare`, `0097-13` sau
`0000-200`. `dotnet build KBot.sln`: 0 avertismente, 0 erori.

## Neverificat / lasat

- Ajutorul si ferestrele nu au fost vazute pe ecran. Doua capturi de refacut.
