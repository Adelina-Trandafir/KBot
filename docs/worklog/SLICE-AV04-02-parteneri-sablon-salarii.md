# SLICE-AV04-02 - partenerii in fereastra «Sabloane salarii»

27.11.2026. Slice dat de operator. **ÎNCHIS funcțional. Adelina a confirmat proba în aplicație și publicarea pe server la 28.11.2026.**

## Problema

Dupa migrare, multe celule de partener apareau goale. Verificat de operator in baza: legaturile din
`TZ_SablonSalariiLinie` sunt corecte (articolele unitatii 75 au parteneri ai unitatii 75, cele ale unitatii 76 ai unitatii 76).
Codul de partener e unic doar pe unitate (`001`..`012` la 75, 76, 77). Fereastra tinea un singur `IdPartener` pentru fiecare
cod, asa ca partenerii altor unitati nu se gaseau. O salvare a articolului ar fi trimis celula goala ca «fara partener».

Migratorul nu se schimba, nu se migreaza din nou.

## Ce face acum

- Serverul trimite fiecare partener cu `idunitate` si `sursasector` (din `Unitati`), iar fiecare subunitate cu `idunitate`
  (`TZ_Subunitati.IdUnitateAccess`).
- Fereastra pastreaza toti partenerii. O linie salvata se afiseaza dupa `IdPartener`, oricare ar fi unitatea lui.
- Lista unei celule = partenerii unitatilor de pe sursa capitolului; daca sunt mai multe unitati si unitatea capitolului e
  printre ele, doar ai ei. Codul pe care celula il are deja ramane in lista.
- O celula al carei cod nu s-a schimbat isi pastreaza `IdPartener`. Debitul retinerii care urmeaza creditul articolului ia
  si partenerul lui (acelasi `IdPartener`).
- Un cod tastat care nu e pe sursa capitolului, sau care e acolo de mai multe ori (capitol facut de mana, mai multe unitati
  pe sursa), e refuzat cu mesaj in randul de stare. Nu se alege niciodata unul dintre ele.

## Fisiere

- `PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py`
- `src/KBot.Domain/Avacont/Configurari/SablonSalarii/SablonSalariiInfo.vb`,
  `src/KBot.Domain/Avacont/Configurari/SablonOperatii/SablonOperatiiInfo.vb` (`SablonPartenerInfo`)
- `src/KBot.Api/Avacont/Configurari/SablonSalarii/ApiClient.SablonSalarii.vb`,
  `src/KBot.Api/Avacont/Configurari/SablonOperatii/ApiClient.SablonOperatii.vb` (campurile de pe fir)
- `src/KBot.App/Avacont/Configurari/SablonSalarii/Views/SablonSalariiView.Partners.vb` (nou), `SablonSalariiView.vb`,
  `SablonSalariiView.Retentions.vb`; `src/KBot.App/KBot.App.vbproj`
- Ajutor (0000-186): `HelpContent/contabil/nomenclatoare/sabloane.md`

## Rezultate

`dotnet build src/KBot.App/KBot.App.vbproj -c Debug`: 0 avertismente, 0 erori.

## Observații

- Cu serverul vechi fereastra noua nu primeste unitatea si
  sursa partenerilor: liniile salvate se vad, dar listele sunt goale si un cod nou e refuzat.
- `Unitati.An` nu filtreaza lista (nu s-a cerut): daca pe o sursa sunt unitati din mai multi ani, un capitol facut de mana
  va refuza codurile repetate.
- «Sabloane operatii» (`SablonOperatiiView`): doi parteneri cu acelasi cod si aceeasi denumire se confunda la salvare.
  Neatins in aceasta felie.
- Observat, neatins: «Sterge» pe alt articol decat cel deschis (`DeleteArticle`) reface lista fara sa citeasca intai
  tabelele articolului deschis, deci ce s-a scris in el de la ultima trecere se pierde.
