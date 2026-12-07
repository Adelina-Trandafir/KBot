-- DO NOT RUN AGAIN after the renames AV01-21 (templates) and AV03-13 (payroll): the tables are now Sablon_* and Salarii*,
-- and this script still names the old TZ_ tables.

-- AV04-01: keys for «Migreaza v2» of AVC.Migrator (operator decisions, 26.11.2026). Structure only.
--
-- RUN AS a one-time query (KBotAdmin > «Interogari unice», name AV04_01_chei_migrare_v2): AVACONT_SURSA first, then every unit
-- database ticked. Do NOT rely on «Sincronizare schema» for this one: moving the primary key of TZ_Jurnale needs the order below.
-- Table names are not qualified on purpose. Running it a second time does no harm.
-- A database whose TZ_Jurnale holds the same code twice, or whose TZ_PlanCont holds the same symbol twice, refuses the new key and
-- is reported by the runner; empty the accounting data there first («Golire date contabile»).

-- 1. Accounts: SimbolCont is the ONLY unique key. IdSubunitate stays as a plain column (the subunit of the file that brought the account).
ALTER TABLE `TZ_PlanCont`
  ADD INDEX IF NOT EXISTS `IX_TZ_PlanCont_Subunitate` (`IdSubunitate`);

ALTER TABLE `TZ_PlanCont`
  DROP INDEX IF EXISTS `UK_TZ_PlanCont_Simbol`,
  ADD UNIQUE INDEX `UK_TZ_PlanCont_Simbol` (`SimbolCont`);

-- 2. Journals: the code is the primary key. IdJurnal stays unique (TZ_Oper and TZ_SablonOperatii point at it).
--    SursaSector becomes optional: journals brought by «Migreaza v2» have none.
ALTER TABLE `TZ_Jurnale`
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_Jurnale_Id` (`IdJurnal`),
  ADD INDEX IF NOT EXISTS `IX_TZ_Jurnale_SS` (`SursaSector`);

ALTER TABLE `TZ_Jurnale`
  DROP INDEX IF EXISTS `UK_TZ_Jurnale_SS_Cod`,
  DROP PRIMARY KEY,
  ADD PRIMARY KEY (`Cod`);

SET FOREIGN_KEY_CHECKS = 0;

ALTER TABLE `TZ_Jurnale`
  MODIFY `SursaSector` varchar(3) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL
    COMMENT 'Old column: sector + source of the journal; empty = the journal has none (AV04-01)';

SET FOREIGN_KEY_CHECKS = 1;

-- 3. Operation templates keep their Access keys (DefaNoteA.IDA, DefaNote.ID); two lines of the same form are allowed.
ALTER TABLE `TZ_SablonOperatii`
  ADD COLUMN IF NOT EXISTS `IdUnitateAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access unit (cale.accdb > cai) the template was migrated from; NULL = made in K-BOT' AFTER `Cheie`,
  ADD COLUMN IF NOT EXISTS `IdSablonAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access DefaNoteA.IDA; NULL = made in K-BOT' AFTER `IdUnitateAccess`,
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_SablonOperatii_Access` (`IdUnitateAccess`, `IdSablonAccess`);

ALTER TABLE `TZ_SablonOperatiiLinie`
  ADD COLUMN IF NOT EXISTS `IdLinieAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access DefaNote.ID; NULL = made in K-BOT' AFTER `Chelt`,
  ADD INDEX IF NOT EXISTS `IX_TZ_SablonOperatiiLinie_Sablon` (`IdSablon`, `Forma`),
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_SablonOperatiiLinie_Access` (`IdSablon`, `IdLinieAccess`);

ALTER TABLE `TZ_SablonOperatiiLinie`
  DROP INDEX IF EXISTS `UK_TZ_SablonOperatiiLinie_Forma`;

-- 4. Salary templates keep their Access keys (DefaSalarii.IDS; DefaSalariiVA.IDVA / DefaSalariiPC.IDPC / DefaSalariiPN.IDPN).
ALTER TABLE `TZ_SablonSalarii`
  ADD COLUMN IF NOT EXISTS `IdUnitateAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access unit (cale.accdb > cai) the article was migrated from; NULL = made in K-BOT' AFTER `IdPartCredit`,
  ADD COLUMN IF NOT EXISTS `IdArticolAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access DefaSalarii.IDS; NULL = made in K-BOT' AFTER `IdUnitateAccess`,
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_SablonSalarii_Access` (`IdUnitateAccess`, `IdArticolAccess`);

ALTER TABLE `TZ_SablonSalariiLinie`
  ADD COLUMN IF NOT EXISTS `IdLinieAccess` int(11) NULL DEFAULT NULL
    COMMENT 'Access IDVA / IDPC / IDPN, by Tip; NULL = made in K-BOT' AFTER `EsteCM`,
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_SablonSalariiLinie_Access` (`IdArticol`, `Tip`, `IdLinieAccess`);
