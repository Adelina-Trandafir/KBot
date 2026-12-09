-- AV02-14: an invoice allocation may belong to an order of payment that has NO payment operation (Access PlatiFacturi.IdPlata empty:
-- the form OPuri adds an order without operation and ticks the invoices it pays). TZ_PlatiFacturi.IdPlata becomes NULL-able.
-- Run by the operator on AVACONT_SURSA only, then schema sync to every unit database (same procedure as AV02_02 / ME01_46). NOT RUN anywhere yet.
-- Safe to run again. Needs AV02_02_plati_op_setari.sql. The foreign key TZ_PlatiFacturi__Plata stays: a value is checked, NULL is allowed.
-- Nothing else changes; existing rows keep their IdPlata. Every reader that joins TZ_Oper through IdPlata (INNER JOIN) simply does not see
-- these rows, which is right: they are not allocations of a payment. The rest-to-pay of an invoice sums Platit by IdEvidentiere and does see them.

ALTER TABLE `TZ_PlatiFacturi`
  MODIFY `IdPlata` int(11) NULL DEFAULT NULL COMMENT 'TZ_Oper: the payment operation; NULL = an allocation of an order that has no payment operation (the order is IdOP)';

-- Check: SHOW CREATE TABLE `TZ_PlatiFacturi`;   (IdPlata int(11) NULL)
-- Then: AvacontPush, tab «Sincronizare schema», SAFE, on every unit database (000_DEMO ...).
