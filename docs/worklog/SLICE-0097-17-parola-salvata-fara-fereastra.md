# SLICE-0097-17 - cu parola salvata, fereastra de conectare nu mai apare in timpul lucrului

Cererea operatorului, 08.12.2026. Slice dat de operator.

## Ce s-a schimbat si de ce

- **Inainte:** bifa «Tine minte parola» doar completa fereastra la pornire. In timpul lucrului, fereastra principala se
  reconecta singura numai in intervalul din Setari; lista directorului si fereastra restransa aratau mereu fereastra.
- **Acum:** cu parola salvata (bifa afisata, pereche salvata pe aceeasi adresa cu cea conectata), toate cele trei ferestre
  se reconecteaza singure, oricand. Fara parola salvata si la intrarea cu token, regulile vechi raman.
- Fereastra mai apare daca serverul refuza parola (sau reconectarea nu reuseste).
- Reconectarea sta intr-un singur loc: `Auth/SilentRelogin.vb` (mutata din `KbotForm`).
- `DeSemnatRestransForm` primeste `IAuthApi`; editia de semnare din zona de notificare (`KBot.Tray`) foloseste aceleasi
  ferestre, deci regula se aplica si acolo.
- La pornire nu s-a schimbat nimic: fereastra apare cu campurile completate.

## Fisiere atinse

- `src/KBot.App/Auth/SilentRelogin.vb` (nou), `KBotForm/KbotForm.vb`, `Director/{DirectorForm,DeSemnatRestransForm}.vb`,
  `Setari/Views/SetariAutentificareView.Designer.vb` (text de ajutor pe bifa).
- `src/KBot.Tray/SignerWindows.vb`, `KBot.Tray.vbproj` (FileVersion 1.0.1.0).
- Ajutor (0000-227): `contabil/autentificare.md`, `contabil/setari.md`, `director/unitati.md`.

## Rezultate

- `dotnet build src/KBot.Tray` (compileaza si `KBot.App`): 0 avertismente, 0 erori.
- Teste: nerulate, necerute.

## Neverificat / amanat

- Nimic rulat in aplicatie si nimic vazut pe ecran.
- Neinregistrat pentru publicare (dupa proba). Nimic comis.
