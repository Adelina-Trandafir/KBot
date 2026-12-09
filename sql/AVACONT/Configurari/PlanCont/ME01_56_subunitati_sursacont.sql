-- ME01-56: the treasury code of the unit (Access UNIT.SursaCont, e.g. 24A = account prefix 24 + source A) on the subunit.
-- The IBAN of the payer of an order of payment is built from it (RO00TREZ + SursaCont + chapter + subchapter + article + alineat, padded with X to 24,
-- check digits by the ISO 13616 rule: the Access function CreeazaIBAN). Filled by AVC.Migrator (step «Clasificatii si programul subunitatii») from UNIT.SursaCont
-- where the subunit has none; never changed when it is there.
-- Run by the operator on AVACONT_SURSA only, then schema sync to every unit database (same procedure as AV02_02). NOT RUN anywhere yet. Safe to run again.

ALTER TABLE `TZ_Subunitati`
  ADD COLUMN IF NOT EXISTS `SursaCont` varchar(3) NULL DEFAULT NULL COMMENT 'Treasury code of the unit: 2-digit prefix + source letter, e.g. 24A (Access UNIT.SursaCont); NULL = unknown' AFTER `SursaSector`;

-- Check: SHOW CREATE TABLE `TZ_Subunitati`;   (SursaCont varchar(3) NULL)
-- Then: AvacontPush, tab «Sincronizare schema», SAFE, on every unit database (000_DEMO ...).
