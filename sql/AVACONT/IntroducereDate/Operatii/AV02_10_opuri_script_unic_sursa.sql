-- AV02-14: ONE script for everything the orders of payment (OPuri) screen needs on AVACONT_SURSA.
-- It holds, in this order, the three table changes that are also kept as separate files:
--   1. ME01_46_opuri_fara_operatie.sql          TZ_OPuri.IdOper NULL-able (an order with no accounting operation)
--   2. AV02_14_plati_facturi_fara_plata.sql     TZ_PlatiFacturi.IdPlata NULL-able (allocations of an order with no payment operation)
--   3. ME01_56_subunitati_sursacont.sql         TZ_Subunitati.SursaCont (treasury code, e.g. 24A)
-- Run by the operator on AVACONT_SURSA only, ONCE, then schema sync (AvacontPush, tab "Sincronizare schema", SAFE) on every unit database.
-- Safe to run again. Needs AV02_02_plati_op_setari.sql. The separate AV02_15_coduri_bic.sql goes on AVACONT_COMUN (another database, so another run).
-- NOT RUN anywhere yet.

-- 1. ME01-46
ALTER TABLE `TZ_OPuri`
  MODIFY `IdOper` int(11) NULL DEFAULT NULL COMMENT 'TZ_Oper: the payment operation this order pays; NULL = an order with no accounting operation (Access OPuri.Oper empty)';

-- 2. AV02-14
ALTER TABLE `TZ_PlatiFacturi`
  MODIFY `IdPlata` int(11) NULL DEFAULT NULL COMMENT 'TZ_Oper: the payment operation; NULL = an allocation of an order that has no payment operation (the order is IdOP)';

-- 3. ME01-56
ALTER TABLE `TZ_Subunitati`
  ADD COLUMN IF NOT EXISTS `SursaCont` varchar(3) NULL DEFAULT NULL COMMENT 'Treasury code of the unit: 2-digit prefix + source letter, e.g. 24A (Access UNIT.SursaCont); NULL = unknown' AFTER `SursaSector`;

-- Check:
--   SHOW CREATE TABLE `TZ_OPuri`;          (IdOper int(11) NULL)
--   SHOW CREATE TABLE `TZ_PlatiFacturi`;   (IdPlata int(11) NULL)
--   SHOW CREATE TABLE `TZ_Subunitati`;     (SursaCont varchar(3) NULL)
