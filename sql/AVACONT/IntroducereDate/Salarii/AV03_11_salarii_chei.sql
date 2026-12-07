-- DO NOT RUN AGAIN after the renames AV01-21 (templates) and AV03-13 (payroll): the tables are now Sablon_* and Salarii*,
-- and this script still names the old TZ_ tables.

-- AV03-11: salary keys renamed and simplified; «no partner» is NULL everywhere (operator decisions, 28.11.2026). NOT RUN.
--
-- RUN AS a one-time query (KBotAdmin > «Interogari unice», name AV03_11_salarii_chei): it runs on AVACONT_SURSA and on the
-- database chosen in the tree on the left, or on all of them with «TOATE BAZELE». NOT through «Sincronizare schema» (so not
-- from «Interogare pe SURSA», which carries the structure to the units that way): a sync would drop and add the renamed
-- columns and lose what they hold. Table names are not qualified on purpose. Running it a second time does no harm.
-- The server routes, K-BOT and AVC.Migrator of slice AV03-11 need this shape; run it when they are put in place.
--
-- WHAT CHANGES
--   TZ_SablonOperatiiLinie    PartDebitMod / PartCreditMod: 'NIMIC' disappears, «no partner» = NULL (enum 'OPERATIE' / 'FIX').
--   TZ_SablonSalarii          IdArticol -> IDS; PartDebitMod / PartCreditMod dropped (IdPartX NULL = no partner).
--   TZ_SablonSalariiLinie     IdLinie -> IDL; IdArticol -> IDS; IdParinte -> IDLVA (a PC line: the VA line it pays, NULL when it pays
--                             the article); PartDebitMod / PartCreditMod dropped; Tip is in no key; the Access numbers are in no key.
--   TZ_SalariiEdusalLegatura  IdLinie -> IDL.
--   TZ_Salarii_Stat           IdArticol -> IDS.
--   TZ_Salarii_Stat_Linii     IdArticol dropped; IdLinie -> IDL; IdSalariiLinieVA -> IDLVA (one-column key to the VA line of the stat,
--                             unique: a VA line is paid by at most one PC line); Fel is in no key.
--   The database no longer checks that a stat line points at a template line of the article of its ANG row, nor that its VA line is under
--   the same ANG row: the program that writes the stat checks both.
--
-- A salary template that holds «the partner of the operation» (XXX) makes the statement «ADD CONSTRAINT CK_AV03_11_FaraXXX» fail and the
-- database is reported: salary templates have a fixed partner or none (decided 25.11.2026). Nothing is changed for those rows.


-- =====================================================================================
-- 1. Operation templates: «no partner» = NULL
-- =====================================================================================
ALTER TABLE `TZ_SablonOperatiiLinie`
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonOperatiiLinie_PartD`,
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonOperatiiLinie_PartC`;

ALTER TABLE `TZ_SablonOperatiiLinie`
  MODIFY `PartDebitMod` enum('NIMIC','OPERATIE','FIX') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  MODIFY `PartCreditMod` enum('NIMIC','OPERATIE','FIX') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL;

UPDATE `TZ_SablonOperatiiLinie` SET `PartDebitMod` = NULL, `DataModificare` = `DataModificare` WHERE `PartDebitMod` = 'NIMIC';

UPDATE `TZ_SablonOperatiiLinie` SET `PartCreditMod` = NULL, `DataModificare` = `DataModificare` WHERE `PartCreditMod` = 'NIMIC';

ALTER TABLE `TZ_SablonOperatiiLinie`
  MODIFY `PartDebitMod` enum('OPERATIE','FIX') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL
    COMMENT 'Partner on the debit side: the one of the operation (Access XXX) / a fixed one; NULL = no partner',
  MODIFY `PartCreditMod` enum('OPERATIE','FIX') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL
    COMMENT 'Partner on the credit side, as the debit';

ALTER TABLE `TZ_SablonOperatiiLinie`
  ADD CONSTRAINT `CK_TZ_SablonOperatiiLinie_PartD` CHECK ((coalesce(`PartDebitMod`, '') = 'FIX') = (`IdPartDebit` is not null)),
  ADD CONSTRAINT `CK_TZ_SablonOperatiiLinie_PartC` CHECK ((coalesce(`PartCreditMod`, '') = 'FIX') = (`IdPartCredit` is not null));


-- =====================================================================================
-- 2. Salaries: the keys that name what is renamed are removed first, and put back at the end
-- =====================================================================================
ALTER TABLE `TZ_SalariiEdusalLegatura`
  DROP FOREIGN KEY IF EXISTS `TZ_SalariiEdusalLegatura__Linie`;

ALTER TABLE `TZ_Salarii_Stat_Linii`
  DROP FOREIGN KEY IF EXISTS `TZ_Salarii_Stat_Linii__Sablon`,
  DROP FOREIGN KEY IF EXISTS `TZ_Salarii_Stat_Linii__Stat`,
  DROP FOREIGN KEY IF EXISTS `TZ_Salarii_Stat_Linii__VA`;

ALTER TABLE `TZ_Salarii_Stat`
  DROP FOREIGN KEY IF EXISTS `TZ_Salarii_Stat__Articol`;

ALTER TABLE `TZ_SablonSalariiLinie`
  DROP FOREIGN KEY IF EXISTS `TZ_SablonSalariiLinie__Articol`,
  DROP FOREIGN KEY IF EXISTS `TZ_SablonSalariiLinie__Parinte`,
  DROP FOREIGN KEY IF EXISTS `TZ_SablonSalariiLinie__VA`;


-- =====================================================================================
-- 3. The salary template
-- =====================================================================================
ALTER TABLE `TZ_SablonSalarii`
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonSalarii_PartD`,
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonSalarii_PartC`,
  DROP CONSTRAINT IF EXISTS `CK_AV03_11_FaraXXX`;

ALTER TABLE `TZ_SablonSalarii`
  ADD COLUMN IF NOT EXISTS `PartDebitMod` varchar(10) NULL DEFAULT NULL,
  ADD COLUMN IF NOT EXISTS `PartCreditMod` varchar(10) NULL DEFAULT NULL;

ALTER TABLE `TZ_SablonSalarii`
  ADD CONSTRAINT `CK_AV03_11_FaraXXX` CHECK (coalesce(`PartDebitMod`, '') <> 'OPERATIE' AND coalesce(`PartCreditMod`, '') <> 'OPERATIE');

ALTER TABLE `TZ_SablonSalarii`
  DROP CONSTRAINT IF EXISTS `CK_AV03_11_FaraXXX`;

ALTER TABLE `TZ_SablonSalarii`
  DROP COLUMN IF EXISTS `PartDebitMod`,
  DROP COLUMN IF EXISTS `PartCreditMod`,
  CHANGE COLUMN IF EXISTS `IdArticol` `IDS` int(11) NOT NULL AUTO_INCREMENT,
  MODIFY `IdPartDebit` int(11) NULL DEFAULT NULL COMMENT 'The fixed partner; NULL = no partner',
  MODIFY `IdPartCredit` int(11) NULL DEFAULT NULL COMMENT 'The fixed partner; NULL = no partner';

ALTER TABLE `TZ_SablonSalariiLinie`
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonSalariiLinie_PartD`,
  DROP CONSTRAINT IF EXISTS `CK_TZ_SablonSalariiLinie_PartC`,
  DROP CONSTRAINT IF EXISTS `CK_AV03_11_FaraXXX`;

ALTER TABLE `TZ_SablonSalariiLinie`
  ADD COLUMN IF NOT EXISTS `PartDebitMod` varchar(10) NULL DEFAULT NULL,
  ADD COLUMN IF NOT EXISTS `PartCreditMod` varchar(10) NULL DEFAULT NULL;

ALTER TABLE `TZ_SablonSalariiLinie`
  ADD CONSTRAINT `CK_AV03_11_FaraXXX` CHECK (coalesce(`PartDebitMod`, '') <> 'OPERATIE' AND coalesce(`PartCreditMod`, '') <> 'OPERATIE');

ALTER TABLE `TZ_SablonSalariiLinie`
  DROP CONSTRAINT IF EXISTS `CK_AV03_11_FaraXXX`;

ALTER TABLE `TZ_SablonSalariiLinie`
  DROP INDEX IF EXISTS `UK_TZ_SablonSalariiLinie_ArticolTip`,
  DROP INDEX IF EXISTS `UK_TZ_SablonSalariiLinie_Access`,
  DROP INDEX IF EXISTS `IX_TZ_SablonSalariiLinie_Articol`,
  DROP INDEX IF EXISTS `IX_TZ_SablonSalariiLinie_Parinte`,
  DROP INDEX IF EXISTS `IX_TZ_SablonSalariiLinie_VA`;

ALTER TABLE `TZ_SablonSalariiLinie`
  DROP COLUMN IF EXISTS `PartDebitMod`,
  DROP COLUMN IF EXISTS `PartCreditMod`,
  CHANGE COLUMN IF EXISTS `IdLinie` `IDL` int(11) NOT NULL AUTO_INCREMENT,
  CHANGE COLUMN IF EXISTS `IdArticol` `IDS` int(11) NOT NULL COMMENT 'TZ_SablonSalarii: the article of the line',
  CHANGE COLUMN IF EXISTS `IdParinte` `IDLVA` int(11) NULL DEFAULT NULL COMMENT 'PC (VIRAMENT) only: the VA line it pays (Access IDVAA); NULL = it pays the article',
  MODIFY `IdPartDebit` int(11) NULL DEFAULT NULL COMMENT 'The fixed partner; NULL = no partner',
  MODIFY `IdPartCredit` int(11) NULL DEFAULT NULL COMMENT 'The fixed partner; NULL = no partner';

ALTER TABLE `TZ_SablonSalariiLinie`
  ADD INDEX IF NOT EXISTS `IX_TZ_SablonSalariiLinie_Articol` (`IDS`, `Ordine`),
  ADD INDEX IF NOT EXISTS `IX_TZ_SablonSalariiLinie_VA` (`IDLVA`);

ALTER TABLE `TZ_SalariiEdusalLegatura`
  CHANGE COLUMN IF EXISTS `IdLinie` `IDL` int(11) NOT NULL COMMENT 'TZ_SablonSalariiLinie: the template line the file line goes to';


-- =====================================================================================
-- 4. The pay roll
-- =====================================================================================
ALTER TABLE `TZ_Salarii_Stat`
  DROP INDEX IF EXISTS `UK_TZ_Salarii_Stat_PtLinii`,
  CHANGE COLUMN IF EXISTS `IdArticol` `IDS` int(11) NOT NULL COMMENT 'TZ_SablonSalarii: the template article';

ALTER TABLE `TZ_Salarii_Stat_Linii`
  DROP CONSTRAINT IF EXISTS `CK_TZ_Salarii_Stat_Linii_VA`;

ALTER TABLE `TZ_Salarii_Stat_Linii`
  DROP INDEX IF EXISTS `UK_TZ_Salarii_Stat_Linii_Access`,
  DROP INDEX IF EXISTS `UK_TZ_Salarii_Stat_Linii_PtVA`,
  DROP INDEX IF EXISTS `UK_TZ_Salarii_Stat_Linii_VA`,
  DROP INDEX IF EXISTS `IX_TZ_Salarii_Stat_Linii_Stat`,
  DROP INDEX IF EXISTS `IX_TZ_Salarii_Stat_Linii_Sablon`,
  DROP INDEX IF EXISTS `IX_TZ_Salarii_Stat_Linii_VA`;

ALTER TABLE `TZ_Salarii_Stat_Linii`
  DROP COLUMN IF EXISTS `IdArticol`,
  CHANGE COLUMN IF EXISTS `IdLinie` `IDL` int(11) NOT NULL COMMENT 'TZ_SablonSalariiLinie: the template line',
  CHANGE COLUMN IF EXISTS `IdSalariiLinieVA` `IDLVA` int(11) NULL DEFAULT NULL COMMENT 'Only on a PC line that pays a VA line: IdSalariiLinie of that line (Access SalariiPC.IDVAA)';

ALTER TABLE `TZ_Salarii_Stat_Linii`
  ADD INDEX IF NOT EXISTS `IX_TZ_Salarii_Stat_Linii_Stat` (`IdSalarii`),
  ADD INDEX IF NOT EXISTS `IX_TZ_Salarii_Stat_Linii_Sablon` (`IDL`),
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_Salarii_Stat_Linii_VA` (`IDLVA`);


-- =====================================================================================
-- 5. The keys, back
-- =====================================================================================
ALTER TABLE `TZ_SablonSalariiLinie`
  ADD CONSTRAINT `TZ_SablonSalariiLinie__Articol` FOREIGN KEY (`IDS`) REFERENCES `TZ_SablonSalarii` (`IDS`) ON DELETE CASCADE ON UPDATE RESTRICT,
  ADD CONSTRAINT `TZ_SablonSalariiLinie__VA` FOREIGN KEY (`IDLVA`) REFERENCES `TZ_SablonSalariiLinie` (`IDL`) ON DELETE SET NULL ON UPDATE RESTRICT;

ALTER TABLE `TZ_SalariiEdusalLegatura`
  ADD CONSTRAINT `TZ_SalariiEdusalLegatura__Linie` FOREIGN KEY (`IDL`) REFERENCES `TZ_SablonSalariiLinie` (`IDL`) ON DELETE RESTRICT ON UPDATE CASCADE;

ALTER TABLE `TZ_Salarii_Stat`
  ADD CONSTRAINT `TZ_Salarii_Stat__Articol` FOREIGN KEY (`IDS`) REFERENCES `TZ_SablonSalarii` (`IDS`) ON DELETE RESTRICT ON UPDATE RESTRICT;

ALTER TABLE `TZ_Salarii_Stat_Linii`
  ADD CONSTRAINT `TZ_Salarii_Stat_Linii__Stat` FOREIGN KEY (`IdSalarii`) REFERENCES `TZ_Salarii_Stat` (`IdSalarii`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT `TZ_Salarii_Stat_Linii__Sablon` FOREIGN KEY (`IDL`) REFERENCES `TZ_SablonSalariiLinie` (`IDL`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT `TZ_Salarii_Stat_Linii__VA` FOREIGN KEY (`IDLVA`) REFERENCES `TZ_Salarii_Stat_Linii` (`IdSalariiLinie`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT `CK_TZ_Salarii_Stat_Linii_VA` CHECK (`IDLVA` is null or `Fel` = 'VIRAMENT');


-- Check after the run:
-- SHOW CREATE TABLE `TZ_SablonOperatiiLinie`;
-- SHOW CREATE TABLE `TZ_SablonSalarii`;
-- SHOW CREATE TABLE `TZ_SablonSalariiLinie`;
-- SHOW CREATE TABLE `TZ_SalariiEdusalLegatura`;
-- SHOW CREATE TABLE `TZ_Salarii_Stat`;
-- SHOW CREATE TABLE `TZ_Salarii_Stat_Linii`;
