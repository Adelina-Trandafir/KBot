-- DO NOT RUN AGAIN after the renames AV01-21 (templates) and AV03-13 (payroll): the tables are now Sablon_* and Salarii*,
-- and this script still names the old TZ_ tables.

-- AV04-01: an operation keeps the line of the template it was made from (operator, 27.11.2026). Structure only.
--
-- RUN AS a one-time query (KBotAdmin > «Interogari unice», name AV04_01_oper_linie_sablon): AVACONT_SURSA first, then every unit
-- database ticked, BEFORE the new server files: they read and write this column.
-- Table names are not qualified on purpose. Running it a second time does no harm.
--
-- The key refuses to delete a template line that has operations. Operations made before this script keep an empty column: nothing is
-- matched by account.

ALTER TABLE `TZ_Oper`
  ADD COLUMN IF NOT EXISTS `IdSablonLinie` int(11) NULL DEFAULT NULL
    COMMENT 'TZ_SablonOperatiiLinie.IdLinie: the template line the operation was made from; NULL = made by hand, migrated or older than AV04-01'
    AFTER `IdSablon`,
  ADD INDEX IF NOT EXISTS `IX_TZ_Oper_SablonLinie` (`IdSablonLinie`);

ALTER TABLE `TZ_Oper`
  DROP FOREIGN KEY IF EXISTS `TZ_Oper__SablonLinie`;

ALTER TABLE `TZ_Oper`
  ADD CONSTRAINT `TZ_Oper__SablonLinie` FOREIGN KEY (`IdSablonLinie`) REFERENCES `TZ_SablonOperatiiLinie` (`IdLinie`)
    ON DELETE RESTRICT ON UPDATE RESTRICT;

-- Check after the run:
-- SHOW CREATE TABLE `TZ_Oper`;
