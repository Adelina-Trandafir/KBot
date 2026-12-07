# SLICE-SC01-04 — Transport cadre: tabelele

## Ce s-a schimbat și de ce
- Luna nu mai e un text JSON: `NavetaCadre_Luni`, `_Pontaj`, `_Deconturi` plus legăturile `_Operatii` (`TZ_Oper`), `_OPuri` (`TZ_OPuri`), `_Extrase` (`FX_Extrase`). Operator, 07.12.2026: datele se vor lega de ordine de plată și de extrase.
- `utf8mb3`, `CreatedAt` / `UpdatedAt`, chei străine simple. Tabelele de tarife din `AVACONT_COMUN` refăcute la fel.
- Operatorul a confirmat: scripturile SC01-02 au fost rulate, fără date introduse, deci scripturile noi șterg și refac.

## Fișiere
- `sql/AVACONT/IntroducereDate/TransportCadre/SC01_04_01_catalog_comun.sql`, `SC01_04_02_unitate.sql`
- cele două `SC01_02_*.sql` marcate «DO NOT RUN»

## Ordinea de rulare
1. `SC01_04_01` pe `AVACONT_COMUN` (nu prin «Interogare pe SURSA»).
2. Cele două fișiere `Seed\` (octombrie, apoi noiembrie).
3. `SC01_04_02` din KBotAdmin «Interogări unice», «TOATE BAZELE».
4. «Triggere» pe bazele care au jurnalul.

## Teste
Niciunul: nimic rulat pe server.

## Neverificat
- Cheia străină spre `AVACONT_COMUN.NAVETA_MATRICE` și rularea pe unitățile care n-au `Persoane` / `TZ_Subunitati` / `FX_Extrase`.
- Legăturile spre operații, OP și extrase nu le scrie încă nimic din K-BOT.
