# SLICE-AV03-01 - fisa de citire si planul etapei 3 (salarii)

Data: 24-25.11.2026. Felie doar de documentare: niciun cod, nicio rulare de program K-BOT, niciun DDL.
Felia aleasa de operator (`/slice AVnn-mm` -> AV09 liber, dar AV03 e rezervat salariilor in `KBOT_STATUS_AV.md`;
operatorul a ales AV03-01).

## Ce s-a facut si de ce
Analiza formularelor Access de salarii, cerute de operator, in contextul portarii AVACONT (etapa 3), plus deciziile
operatorului date in aceeasi conversatie:
- `Salarii2015` (introducerea statului), `tmpSalarii` / `tmpSalariiS0..S2`, `LA_STAT`;
- `Salarii2019` + `SalariiSavDoc2019` (arborele statelor si generarea operatiilor contabile), `tmp_CSAV_Sal_nou`,
  interogarile tinute ca date in `~SQL` (ID 20001-20008), `Popup_Salarii_2024`, `GenDDF2026`;
- `Salarii2026` + `mdl_Import_EDUSAL` (importul Edusal XLS / CSV / XML F1129 si asocierea cu sablonul).

## Fisiere create / modificate
- NOU `docs/access-map/avacont/salarii-state-lunare.md` - fisa de citire (fluxuri, reguli A1-A13 cu deciziile, mecanisme
  de aruncat, defecte C1-C11, intrebari D1-D7).
- NOU `docs/PLANS/PLAN_AV03_SALARII.md` - planul etapei 3 (date propuse, sub-felii AV03-02..09).
- `docs/access-map/avacont/README.md` - randul fisei noi.
- `docs/worklog/state/KBOT_STATUS_AV.md` - randul AV03-01, Open threads, «Next free».
- `docs/worklog/KBOT_STATUS.md` - linia familiei AV din index.

## Verificari (fiecare citita intr-un fisier numit)
- Sursa: `Surse/RawExport` (06.10.2026). Comparat cu `AVACONT/EXPORT_VBA/Forms/Salarii2015_code.txt`: diferente doar
  de tema (ThemeManager / Gradient), logica identica.
- `~SQL` NU e in `baza2026.accdb` (acela tine doar tabele): e in fisierul de program `C:\AVACONT\Avacont.accdb`.
  Ambele citite pe COPII in scratchpad (ACE.OLEDB.16.0, `Mode=Read`), originalele neatinse; copiile sterse la final.
- Pe date (`baza2026.accdb`): `DefaSalariiPN` are 3 randuri pe articol (7700000 -> 5810101 -> 5310101 -> 421/423);
  `SalariiH` 10 state (IdSalarii maxim 277); `SalariiED` 99 de randuri.
- `SalariiED` nu e citit de nicio interogare / formular / modul / raport din export (grep), doar scris de `Salarii_SAV_CARD`.
- `GenOrd2026` nu exista in export (grep pe `Modules` si `Forms`).
- `Clasificatii.ClsfSal` exista in MariaDB (coloana generata, `MariaDB_Schema/000_DEMO.sql`).

## Decizii ale operatorului (24-25.11.2026) - detaliile in fisa, sectiunea A
Doi pasi separati (stat, apoi operatii); fara butonul «?»; importul Edusal critic, toate trei formatele, XML principal;
in grila statului doar suma e editabila; articol fara randuri de detaliu = mesaj de eroare; partener doar fix sau
niciunul (`XXX` doar la operatii diverse); tabelele de lucru in memorie; arborele nostru; CUI verificat la import
(la XML deja refacut de operator in Access); clasificatie negasita = oprire cu mesaj; orice eroare afisata; cuvinte
cheie editabile; legaturile Edusal tinute minte; `SalariiED` pastrat (urmeaza legarea cu Extrasele); angajamente de
salarii = unul sau mai multe `FX_Angajamente` legate prin `FX_Indicatori`; revizia DDF si ordonantarea pe card din
stat sunt OBLIGATORII.

## Runda 2 (25.11.2026)
- Numerarul are MEREU trei randuri (decis). Defectul C7 rescris: verificarea Access "exact 2 randuri" din `Salarii2026.Actualizeaza_Numarer` e gresita; in K-BOT devine "exact 3".
- D1 rezolvata: statul este pagina «Salarii» in fereastra `OperatiiSabloane`.

- Regula operatorului: nimic dedus sau presupus in fisa. Scoase din fisa si plan marcajele PRESUPUS; C6 citit pana la capat in `LA_STAT`; propunerile care legau dupa text (explicatia liniei Edusal, potrivirea cu Extrasele dupa valori) inlocuite cu intrebarile D8 si D9; legatura operatie -> rand de stat = cheie straina.

## Runda 3 (25.11.2026)
- Precizarea operatorului: potrivirea la import / verificare poate fi dupa text sau valori; ce se SALVEAZA in baza trece
  doar prin chei (FK / PK). Propunerile pentru legaturile Edusal si pentru Extrase repuse in plan, cu salvare prin FK; D8 si
  D9 rezolvate.
- «XXX» nu exista in sablonul de salarii din Access: nimic de corectat in sablonul K-BOT.

## Runda 4 (25.11.2026)
- D2: angajamentele de salarii se marcheaza pe subunitate, cu bifa «Angajament Salarii» in ribbon-ul ferestrei principale
  (ca asocierea partenerilor), in coloana existenta `FX_Angajamente.Salarii` - fara tabel nou.
- D5: CM se deosebeste doar prin excluderea din totalul retinerilor. D6: cuvintele cheie Edusal comune, in `AVACONT_COMUN`.
  D7: statele din Access se aduc. D3, D4: amanate.
- Planul: sub-feliile renumerotate (AV03-07 bifa, AV03-08 DDF, AV03-09 ordonantare, AV03-10 migrare).

## Test
Nimic de testat: felie de documentare.

## Neverificat / amanat
- D3 (revizia DDF din stat) si D4 (ordonantarea pe card) sunt AMANATE: operatorul nu a hotarat inca felul.
- C6 si C7 sunt citite in cod (si C7 pe date); nimic din Access nu a fost rulat.
- Fara ajutor `0000-NN`: nimic schimbat vizibil operatorului.
- Nimic salvat in git (regula operatorului: fara scrieri git).
