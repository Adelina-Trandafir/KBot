# SLICE-AV03-04 - pagina «Salarii»

Data: 29.11.2026. Cerere: «hai sa facem macheta acum. fa-mi o schita ... baza pe ce e in access»; schita aprobata
(«ramane asa»), felia confirmata: «Da, AV03-04». Selectorul «Sursa/Sector» al ferestrei ramane neschimbat.
Ajutor: 0000-195. Serverul: [AV03-03](SLICE-AV03-03-server-stat.md).

## Ce s-a scris
- `KBot.Domain/Avacont/IntroducereDate/Salarii/SalariiInfo.vb`.
- `KBot.Api/Avacont/IntroducereDate/Salarii/`: `ISalariiApi.vb` (+ `SalariiConfirmareException`), `ApiClient.Salarii.vb`.
- `KBot.App/Avacont/IntroducereDate/Salarii/Views/`: `SalariiPage` (`.vb`, `.Grids.vb`, `.Calcul.vb`, `.Salvare.vb`,
  `.Ribbon.vb`, `.Designer.vb`) si `SalariiStatNouForm` (Access `LA_STAT`).
- `OperatiiSabloaneForm`: a treia pagina «Salarii»; `KbotForm.Operatii.vb`; `KBot.App.vbproj` (fisierele partiale).
- Ajutor: `contabil/nomenclatoare/operatii.md`, sectiunea «Salarii».

## Ca in schita
Capitolul il da subunitatea; «Salveaza» / «Renunta» in ribbon; coloana de iconite (`invoice` = o operatie, `check_boxes`
= mai multe, `invoice_error` = eroare); sub grila de jos ANG, platile articolului si egale / DIFERITE; rand de stare;
«Articole lasate afara»; fara butonul «?»; butoanele VA / PC / PN; R / V / N si Tab ca in Access.

## Alegeri facute in cod, de confirmat
- La parasirea unui stat incarcat (alta pagina, inchidere, alta sursa) intrebarea are «Da / Nu / Renunta», ca la celelalte
  pagini.
- «Renunta» intreaba inainte sa inchida statul.
- «2 zecimale» debifat rotunjeste sumele in fereastra (ca in Access); totalurile articolelor rotunjite dispar de sub grila
  pana la urmatoarea modificare, fiindca le calculeaza serverul.
- Explicatia unui stat existent poate avea peste 8 caractere (regula de 8 e doar in caseta de stat nou).
- Un rand cu mai multe operatii accepta tastarea; serverul refuza cu mesajul din Access.

## Verificare
- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 erori, 0 avertismente.
- `Check-Help.ps1`: nicio eroare de la aceasta felie; raman 399 de erori care nu tin de ea. Pagina nu are capturi.
- Aplicatia NU a fost pornita; fereastra nu a fost vazuta; nimic rulat pe server sau pe vreo baza.

## Neverificat / deschis
- Rutele `/api/avacont/salarii/*` trebuie puse pe server (operatorul) inainte de proba.
- Asezarea din designer (latimi, inaltimi) nevazuta; se corecteaza dupa ce o vede operatorul.
- Importul EDUSAL (AV03-05), arborele statelor si generarea operatiilor (AV03-06) nu sunt facute.
- Nimic salvat in git.
