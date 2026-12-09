-- OP01-01: the kind of beneficiary of an order of payment (TZ_OPuri.Tip), for the filters of the tree of «Ordine de plata».
-- STRUCTURE ONLY (one ADD COLUMN, no UPDATE): run by the operator on AVACONT_SURSA, then schema sync (AvacontPush, tab "Sincronizare schema", SAFE) on every unit database.
-- Safe to run again. NOT RUN anywhere yet. Deploy the server (opuri.py, NoteC_opuri.py, NoteC_plati.py, NoteC_burse.py) AFTER this script.
--   NULL = not stored (the orders that already exist): the server tells the kind by logic (B when the order sits in Burse_Opuri, else F)
--   F = suppliers (written by every order made in «Ordine de plata», «Facturi si plati» and the e-invoice payments)
--   B = scholarships (written by the scholarship flow)
--   S = salaries, T = transport (written by their flows when those make orders; nothing writes them yet)

ALTER TABLE `TZ_OPuri`
  ADD COLUMN IF NOT EXISTS `Tip` char(1) NULL DEFAULT NULL COMMENT 'Kind of beneficiary: F suppliers, B scholarships, S salaries, T transport; NULL = not stored (old orders), the server derives it' AFTER `Auto`;

-- Check:
--   SHOW CREATE TABLE `TZ_OPuri`;      (Tip char(1) NULL)
