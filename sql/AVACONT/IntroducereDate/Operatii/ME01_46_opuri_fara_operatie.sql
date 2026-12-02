-- ME01-46: an order of payment may have no accounting operation (Access OPuri.Oper empty): TZ_OPuri.IdOper becomes NULL-able.
-- Run by the operator on AVACONT_SURSA only, then schema sync to every unit database (same procedure as AV02_02). NOT RUN anywhere yet.
-- Safe to run again. Needs AV02_02_plati_op_setari.sql (and AV20_03_01_burse.sql, which made the index on IdOper a plain one).
-- The foreign key TZ_OPuri__Oper stays: a value is checked, NULL is allowed. Nothing else changes; existing rows keep their IdOper.
-- Read the code that joins TZ_OPuri by IdOper before the K-BOT windows meet such an order (an INNER JOIN through IdOper hides it).

ALTER TABLE `TZ_OPuri`
  MODIFY `IdOper` int(11) NULL DEFAULT NULL COMMENT 'TZ_Oper: the payment operation this order pays; NULL = an order with no accounting operation (Access OPuri.Oper empty)';

-- Check: SHOW CREATE TABLE `TZ_OPuri`;   (IdOper int(11) NULL)
-- Then: AvacontPush, tab «Sincronizare schema», SAFE, on every unit database (000_DEMO ...).
