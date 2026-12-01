# SLICE-0106-02 - Capturile FOREXE netrimise se sterg automat

01.12.2026. Cererea operatorului: «elimina mesajul asta. se vor sterge automat». Numar ales de asistent, la cererea
operatorului («alege tu slice-ul»). Ajutor: [0000-201](SLICE-0000-201-ajutor-capturi-netrimise.md).

## Ce s-a schimbat si de ce

- Intrebarea «Capturi FOREXE» («... NU au ajuns pe server ... Le stergeti de pe acest calculator?») a disparut.
- `CaptureFlow.AskToDelete` a devenit `DeleteNotSent`: sterge direct capturile pe care intrebarea le lista, indiferent
  de motiv (fara numar, fisier gol, server fara cheie, eroare la trimitere). Fiecare se scrie in jurnalul capturilor
  cu motivul.
- Raman, ca inainte: capturile de rezervari ale unei sesiuni inca deschise si captura «inainte» de azi, fara numar.
- Avertismentul «captura(i) nu s-au putut sterge» ramane (apare doar daca stergerea esueaza).
- `PictureLabel` sters (folosit doar de intrebare). Catalogul de mesaje: intrarea intrebarii scoasa.

## Fisiere

- `src/KBot.App/KBotForm/Robot/CaptureFlow.vb`
- `src/KBot.App/Config/mesaje_catalog.json`

## Rezultate

`dotnet build src/KBot.App/KBot.App.vbproj`: 0 avertismente, 0 erori. Niciun test rulat.

## Neverificat / lasat

- Nerulat in aplicatie.
- O eroare temporara (retea, server oprit) sterge si ea captura; nu mai exista reincercare pentru ea.
- `CaptureFlow.SayNotSent` (cand trimiterea nici nu se incearca) nu s-a schimbat: capturile raman pe disc.
