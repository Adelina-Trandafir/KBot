# Convertorul VERCON Manuale

SLICE-VM01-01. Utilitarul pregătește bazele vechi de manuale pentru importul standard în VERCON online. Rulează local, pe Windows x64, cu .NET 8 SDK și Microsoft Access sau Access Runtime x64. Pagina [VRC.Migrator](../VRC.Migrator/README.md#transferul-vc05-0205) descrie operațiile de import care urmează după conversie.

## Conversia

Din rădăcina repository-ului, rulați în PowerShell comanda de mai jos, cu câte un argument `an=cale` pentru fiecare exercițiu.

```powershell
dotnet run --project .\VERCON\VRC.Manuale\VRC.Manuale.vbproj -- '2025=C:\vercon\ISJ2025\tz.accdb'
```

Introduceți în aceeași comandă toți anii pe care îi veți importa împreună. Convertorul atribuie cheile comune ale nomenclatoarelor în cadrul unei singure conversii. Două conversii separate pot atribui aceeași cheie unor produse sau primitori diferiți, iar migratorul standard reunește cheile comune între ani.

Utilitarul copiază sursele în spațiul temporar și compară SHA-256 înainte de conversie. Folosiți fișierele de date `tz.accdb`, cu sesiunea Access închisă dacă fișierul este blocat sau se modifică. Rezultatele se scriu lângă fiecare sursă. În exemplu, `tz_2025.accdb` și `raport-conversie-2025.json` apar în `C:\vercon\ISJ2025`. Dacă există deja unul dintre fișierele rezultate, conversia se oprește înainte de scriere.

## Înregistrarea editurilor și importul

1. În **VRC.Migrator 0.3.23.0** sau mai nou, adăugați fișierele `tz_aaaa.accdb` regenerate cu convertorul actualizat, prin **+ Adaugă Baza Date…**. Alegeți baza DC, subunitatea și gestiunea **Manuale**, tip **MATERIALE**. Fluxul este **Verifică planul → Testează → Migrează**.
2. **Migrează** adaugă în `Parteneri` editurile din fișierele Manuale, inclusiv pe cele fără documente, în aceeași tranzacție cu documentele. Editurile care există deja cu același cod sunt reutilizate. Pozițiile tehnice «Stoc inițial» sunt omise la conversie.
3. Editurile apar în **Configurări → Furnizori (Parteneri)** din VERCON. Pentru a modifica manual denumirea, folosiți **K-BOT → Parteneri**. Dacă filtrul ascunde partenerii fără activitate, debifați-l. Păstrați identificatorul editurii la editarea denumirii, ca documentele să continue să indice aceeași înregistrare.

Pentru edituri, migratorul folosește sursa-sector unică din baza DC sau cea identificată prin denumirea subunității. Dacă **Testează** indică mai multe surse-sector posibile, folosiți opțiunea `--ss` la reconversie. De exemplu, adăugați `--ss 001` imediat înainte de primul argument `an=cale`, când `001` este sursa-sector dorită.

Identificatorii stabili încep cu `EDITURA` și sunt păstrați în câmpul fiscal folosit de legăturile VERCON. Sunt coduri interne. Minusul dintr-un cod ca `-1` ar fi eliminat la normalizarea făcută de migrator. Raportul conversiei păstrează lista editurilor, codurile și legăturile istorice cu loturile.

## Ce preia

- Reconstruiește produsele din clasele/conturile, denumirile și unitățile de măsură ale intrărilor, după regula transferului Access din 2022. Folosește `CodProdus` din sursă la asocierea loturilor. Fișierul generat omite coloana `ProduseP.COD`, pe care migratorul o poate semnala ca absentă și o importă ca `NULL`. Menține un singur antet pe NIR, inclusiv la documentele cu mai multe clase.
- Pregătește marcajul `S.I.` pentru recunoașterea ca stoc inițial în migrator. Data și numărul documentului rămân cele din sursă. Raportul păstrează textul vechi al referinței.
- Preia denumirile editurilor în `FurnizorV` și leagă NIR-urile obișnuite prin codul intern. Documentele de stoc inițial păstrează denumirea istorică, conform importului standard de stoc inițial.
- Păstrează cantitățile, prețurile, valorile liniilor, antetele și numerele bonurilor. Raportează diferențele dintre antetele bonurilor și sumele liniilor, soldul și legătura fiecărei ieșiri cu intrarea și editura de proveniență. Această legătură se consultă în raportul local.
- Cere o proveniență unică pentru fiecare ieșire și concordanța cu `IntrariIesiri`. Conversia se oprește dacă baza conține stornări, retururi, obiecte de inventar, alimente sau ieșiri cu proveniență neidentificabilă. Suportul acoperă formatul observat în ISJ2025.
