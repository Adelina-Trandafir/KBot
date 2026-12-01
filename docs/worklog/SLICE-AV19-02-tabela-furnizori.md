# SLICE-AV19-02 — `Furnizori` in `AVACONT_COMUN` si `Parteneri.IdFurnizor` (01.12.2026)

Plan: [`docs/PLANS/PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md), pasul 1 (§5, §11). Felia data de operator: `AV19-mm`,
cate un numar pentru fiecare pas.

## Ce s-a facut si de ce

- `AVACONT_COMUN.Furnizori`: un furnizor o singura data pentru toate institutiile, `CodFiscal` unic (doi utilizatori
  care salveaza deodata primesc acelasi rand, H11).
- `Furnizori.RaspunsAnaf` (H33): raspunsul ANAF al codului, JSON (serviciul `PlatitorTvaRest/v9` nu da XML), folosit cat
  are sub o luna. Scriptul adauga coloana si pe o tabela creata de varianta dinainte. Salvarea si citirea: `AV19-03`
  (migrator) si `AV19-05` (server); azi `routes/inregistrare/anaf.lookup` pastreaza numai cateva campuri.
- `Parteneri.IdFurnizor` (gol = fara furnizor), cheie straina `RESTRICT` catre tabela comuna (H5).
- `GRANT SELECT, REFERENCES` pentru `kbot_provizionare`: crearea unei unitati noi copiaza cheile straine ale sablonului
  si este refuzata daca contul nu are drept pe tabela referita (`provizionare_drepturi.check_references`).
- Numai adaugiri: serverul care ruleaza acum nu foloseste nici tabela, nici coloana. `Parteneri_Conturi` si
  `Parteneri_Angajamente` se schimba in `AV19-04` / `AV19-05`.

## Ordinea de rulare (o face operatorul)

1. `sql/AV19_02_01_comun.sql`, de mana (Navicat), ca root, pe `AVACONT_COMUN`.
2. `sql/AV19_02_02_sursa.sql`, KBotAdmin «Interogare pe SURSA».
3. «Sincronizare» (fara modificari distructive): intai `000_DEMO`; toate bazele inainte de pasii care cer coloana.

## Fisiere atinse

`sql/AV19_02_01_comun.sql`, `sql/AV19_02_02_sursa.sql` (noi); `docs/PLANS/PLAN_FURNIZORI.md`.

## Verificare

- Scripturile nu au fost rulate pe nicio baza.
- Nu s-a schimbat cod .NET sau Python; fara schimbari vizibile, deci fara ajutor.

## Ramas de verificat

- Dreptul de scriere al contului serverului pe `AVACONT_COMUN.Furnizori` (contul din `config.py` nu se citeste de aici):
  necesar de la `AV19-05`; la fel pentru `AVC.Migrator`, in `AV19-03`.
