# SLICE-AV20-10 - scoaterea burselor din operatii si integrarea cu stergerile (03.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §1.3, D9, D10, §9 pasul 4. Dupa [AV20-09](SLICE-AV20-09-burse-salvare.md). Felia data de Adelina, 03.12.2026.

## Ce s-a facut

- **Server** (`operatii/NoteC_burse_elimina.py`, ruta `POST /api/avacont/burse/elimina` in `burse/burse_salvare.py`): `elimina_burse` scoate bursele alese din operatii, **pe loc** (id-urile operatiilor raman), intr-o tranzactie.
  Bursele raman in luna, **neoperate**.
  - nu mai ramane nimic pe plata -> se sterg plata (ordinele, alocarile, operatia) si, cand nici pe ea nu mai ramane nimic, evidentierea; documentul si nota ramase goale se curata;
  - raman burse pe plata -> se sterg ordinele celor scosi (un ordin comun, modul A, doar pierde suma lor), debitul si creditul operatiei de plata scad cu suma scoasa, alocarile urmeaza; **evidentierea scade la fel**;
  - modul C: fiecare bursa are operatiile ei, deci scoaterea ei nu atinge operatiile celorlalte (greseala 6 din plan, reparata).
  - refuzat fara sa scrie nimic: perioada inchisa, ordonantare, ordin intr-un OPME sau confirmat de extras.
- **Integrarea cu stergerile existente**: `NoteC.sterge_operatie` sterge si `TZ_BurseOper` al operatiei; `NoteC.sterge_plata` sterge si `TZ_BurseOpuri` al ordinului. O evidentiere platita ramane nesterabila (regula «PlatiPeEvidenta»), deci evidentierea se sterge
  dupa plata (D10); plata cu mai multe ordine ramane refuzata din «Modificare operatii» (AV20-04) si se scoate de pe pagina «Burse».
- **Client**: `IBurseApi.ScoateBurseAsync`, `BursePage.Elimina.vb`, butonul **«Elimina debifatii»** in ribbon (`operatii_burse_elimina`, `OperatiiRibbon.KeyEliminaBurse`, `AvacontMain.Designer.vb`). Pe o banca operata bursele apar bifate;
  se debifeaza cele de scos; butonul e activ cand exista burse OPERATE debifate.

## Fisiere atinse

Noi: `NoteC_burse_elimina.py`, `BursePage.Elimina.vb`. Modificate: `NoteC_scriere.py`, `NoteC_plati.py`, `NoteC.py`, `burse_salvare.py`, `IBurseApi.vb`, `ApiClient.BurseSalvare.vb`, `OperatiiRibbon.vb`, `AvacontMain.vb`, `AvacontMain.Designer.vb`, `KBot.App.vbproj`.

## Verificare

`dotnet build src/KBot.App`: 0 erori, 0 avertismente; `py_compile` pe serverul atins. **NERULAT, NEVAZUT PE ECRAN** (nicio eliminare reala).

## Ramas / de stiut

- **Hotarare luata de mine**: la scoaterea unor burse dintr-o plata, **si evidentierea scade** cu suma lor (altfel evidentierea ar ramane mai mare decat plata). Daca preferi ca evidentierea sa ramana neschimbata, spune-mi.
- Butonul sterge din ribbon; nu exista buton de stergere pe randuri (regula proiectului).
