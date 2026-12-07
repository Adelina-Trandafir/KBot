# SLICE-AV20-13 - «Partener asociat» al bancii de burse (03.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §5.6. Dupa [AV20-12](SLICE-AV20-12-burse-pagina-arbore.md). Cerere: Adelina, 03.12.2026: combo-ul cu partenerul bancii dispare din pagina; la hover pe banca din arbore, iconita din dreapta
deschide un meniu, prima optiune «Partener asociat» deschide o fereastra pentru editarea / crearea asocierii bancii cu un partener.

## Ce s-a facut

- **Fereastra** `BurseBancaPartenerForm` (`.vb` + `.Designer.vb`, `KBotThemedForm`): banca (doar de citit), lista de parteneri ai unitatii (editabila, cu cautare), butoanele «Renunta» (stanga), «Fara partener» si «Salveaza» (dreapta).
- **Server**: `POST /api/avacont/burse/banca-partener` (`burse_salvare.py`): scrie `TZ_BurseBanci.IdPartener` (sau gol), intr-o tranzactie; partenerul trebuie sa fie vizibil in unitatea sursei si anului.
  Alte asocieri de banca cu partener nu exista (importul nu mai alege partener).
- **Client**: `IBurseApi.SetBurseBancaPartenerAsync`; meniul bancii din arbore (`CustomPopup`) deschide fereastra, apoi pagina citeste din nou si ramane pe aceeasi banca.
- **Folosirea**: la modurile A si B salvarea cere partenerul asociat; fara el, mesajul trimite la meniul bancii. Contul ordinului (modul A) este contul «implicit» al partenerului; daca are mai multe si niciunul implicit, mesajul trimite la «Parteneri».

## Verificare

Build 0/0, `py_compile`. **NERULAT, NEVAZUT PE ECRAN.**

## Ramas

Ajutor: in sectiunea `Burse` (0000-206).
