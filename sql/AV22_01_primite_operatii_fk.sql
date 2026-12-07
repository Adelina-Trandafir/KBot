-- AV22-01: foreign keys on every ID column of EF_PrimiteOperatii, plain RESTRICT (operator, 03.12.2026).
-- STRUCTURE ONLY: for KBotAdmin, page «Interogare pe SURSA» (runs on AVACONT_SURSA alone; the schema sync then carries it to the units).
-- The check of the data and the optional deletion of old links are in sql/AV22_01a_verificare_primite_operatii.sql (run it on a unit database FIRST).
--
-- WHY: a link row without its operation has no meaning (the invoice is simply not booked), so IdOperatie is NOT NULL, has no DEFAULT 0 and points at TZ_Oper.
-- IdClsf and IdUnitate point at Clasificatii and Unitati. No ON DELETE / ON UPDATE clause anywhere = RESTRICT: nothing that is pointed at can be deleted or
-- renumbered. The two older keys that still cascade are moved to RESTRICT too: TZ_Oper__Clsf (ON UPDATE CASCADE) and Clasificatii__Unitati (ON DELETE / UPDATE CASCADE).
-- EF_PrimiteOperatii.IdOperatieAccess stays as it is.
--
-- WHAT CHANGES FOR THE OTHER SCRIPTS AND TOOLS
--   * The E-Factura step of AVC.Migrator writes a link only when its operation is in TZ_Oper (it reads it by Access number + unit); a link whose operation is not there
--     stops the migration and is named. So the step "Operatii" must have run before "E-Factura".
--   * To delete migrated operations (AV02_01b) the links that came from Access (IdOperatieAccess filled) go first; the E-Factura step writes them again.
--   * A unit that has classifications or operations in use can no longer be deleted.
--   * The sync shows the two re-made keys (TZ_Oper__Clsf, Clasificatii__Unitati) as DROP + ADD, i.e. destructive: it asks for the second confirmation.

-- 1. EF_PrimiteOperatii: IdOperatie has no default any more, then the three keys.
ALTER TABLE `EF_PrimiteOperatii`
  MODIFY COLUMN `IdOperatie` int(11) NOT NULL COMMENT 'TZ_Oper.IdOper of the operation; foreign key, never 0',
  ADD CONSTRAINT `FK_EF_PrimiteOperatii_Operatie` FOREIGN KEY (`IdOperatie`) REFERENCES `TZ_Oper` (`IdOper`),
  ADD CONSTRAINT `FK_EF_PrimiteOperatii_Clsf`     FOREIGN KEY (`IdClsf`)     REFERENCES `Clasificatii` (`IDClsf`),
  ADD CONSTRAINT `FK_EF_PrimiteOperatii_Unitate`  FOREIGN KEY (`IdUnitate`)  REFERENCES `Unitati` (`IdUnitate`);

-- 2. The older keys that cascaded become plain RESTRICT (drop, then add: two statements, the same name cannot be dropped and added in one).
ALTER TABLE `TZ_Oper` DROP FOREIGN KEY `TZ_Oper__Clsf`;
ALTER TABLE `TZ_Oper` ADD CONSTRAINT `TZ_Oper__Clsf` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`);

ALTER TABLE `Clasificatii` DROP FOREIGN KEY `Clasificatii__Unitati`;
ALTER TABLE `Clasificatii` ADD CONSTRAINT `Clasificatii__Unitati` FOREIGN KEY (`IdUnitate`) REFERENCES `Unitati` (`IdUnitate`);
