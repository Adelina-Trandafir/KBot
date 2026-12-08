# K-BOT — STATUS, slice family EXT0 (extrase de cont)

Familie nouă, dată de operator la 08.12.2026. Numerotare EXT0-01, EXT0-02, … **Next free: EXT0-02.** Plan: [PLAN_EXTRASE_PDF.md](../../PLANS/PLAN_EXTRASE_PDF.md).

## Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| EXT0-01 | **PDF-ul original al extrasului:** urcă pe server după import (doar extrasele scrise atunci); «Deschide extrasul» / «Tipărește extrasul» din click dreapta, în vedere și în fereastră | CONFIRMAT de Adelina (08.12.2026), înregistrat pentru publicare; nimic comis | [EXT0-01](../SLICE-EXT0-01-pdf-extras-server.md) | Server: `sql/EXT0_01_fx_extrase_pdf.sql` + rutele din `PYTHON/routes/forexe/`. `extrase.py` cere întâi `sql/AV24_01_unitati_proiect.sql`. Ajutor 0000-228. |

## Current focus

- **EXT0-01 (08.12.2026).** Publicarea / finalizarea din KBOTADMIN.

## Open threads

- Un PDF care nu urcă la import nu mai este reîncercat automat.
- **Ajutor de actualizat:** nimic (0000-228).
