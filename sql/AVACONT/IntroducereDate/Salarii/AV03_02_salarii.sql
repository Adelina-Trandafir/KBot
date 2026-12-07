-- DO NOT RUN AGAIN after the renames AV01-21 (templates) and AV03-13 (payroll): the tables are now Sablon_* and Salarii*,
-- and this script still names the old TZ_ tables.

-- =====================================================================================
-- Slice AV03-02 -- the tables of the monthly pay roll (stage 3, salaries). NOT RUN anywhere in this shape.
-- DO NOT RUN after AV03_11_salarii_chei.sql: section 1 would build the old columns and keys again.
-- RUN ON THE SERVER AS root (Navicat / mysql / KBotAdmin): sections 1 and 3 change `AVACONT_SURSA`, section 2 changes `AVACONT_COMUN` (shared by all
-- units). Then «Sincronizare schema» on every unit database.
-- ONE script: run it whole, as many times as needed. Section 1 first removes what an earlier run created on `AVACONT_SURSA` (run only there so far,
-- operator 26.11.2026); every removal is IF EXISTS. `AVACONT_SURSA` holds structure only, so no data can be lost.
--
-- Access: SalariiH (header), Salarii (ANG), SalariiVA / SalariiPC / SalariiPN (the lines under an ANG row), SalariiED (payment lines from Edusal),
-- Documente.IDSalarii and Oper.IDX (the operation -> pay-roll row link). Reading sheet: docs/access-map/avacont/salarii-state-lunare.md;
-- plan: docs/PLANS/PLAN_AV03_SALARII.md.
--
--   TZ_Salarii              the header: month, year, form, explanation, decimals (Access SalariiH)
--   TZ_Salarii_Stat         one ANG row per article of the template; it holds IdClsf        (Access Salarii)
--   TZ_Salarii_Stat_Linii   the VA / PC / PN lines under one ANG row                        (Access SalariiVA / SalariiPC / SalariiPN)
--
-- Rules written into the keys (operator, 25-26.11.2026: NOTHING reaches the database without a key check, FK / PK):
--  * Every value that names something else is a foreign key: subunit, form (functional classification), classification, template article and line,
--    account of the chart (composed, per subunit), partner, pay-roll row, operation. Matching at import time may use text or amounts; what is SAVED is keys.
--  * A line cannot exist without its ANG row; its template line belongs to the article of that ANG row and has the same kind; a PC line can only point at a
--    line of the same ANG row. (That the pointed line is a VA line is checked by the server.)
--  * The classification of a line is the one of its ANG row: lines have no IdClsf.
--  * NOTHING IS INVENTED (operator, 26.11.2026): data columns have no default, an empty Access value stays empty, no row is made up to satisfy a
--    key. Old Edusal payments with no PC line are kept unlinked (they hold only their pay roll); a payment imported in K-BOT must have its PC line.
--  * Nothing is deleted by cascade: every foreign key is RESTRICT (accounting data). The server deletes in order, inside one transaction (PC lines before
--    the VA lines they point at).
--  * A pay-roll row COPIES accounts, partners and text from the template when the stat is loaded: a later change of the template does not change a saved stat.
--    The row still points at its template article / line (FK), so a template row used by a saved stat cannot be deleted (promised in AV01-15).
--  * Access ids are kept only in the columns ending in «Access» (where a migrated row came from; AV03-10). Ids of different Access files
--    collide, so they are unique only together with the unit / the pay roll and are never primary keys.
--  * Every new table has CreatedAt (migrated rows: the Access DTQ) and UpdatedAt (set by MariaDB on every change).
-- Left out on purpose: SalariiH.CodAngajament (salary commitments = FX_Angajamente.Salarii, decided 25.11.2026),
-- SalariiH.AA (no use found in the Access salary forms and queries), SalariiH.IDDF / IDREV, Salarii.CodIndicator / AreDDF / IdAngajament, SalariiPC.AreORD /
-- IdPlataC, SalariiPN.IdPlataN, SalariiVA.IdRetinere (FOREXE links of Access; DDF and ORD of the stat are AV03-08 / AV03-09, not decided yet), the Access work
-- tables (TmpSalariiX, tmp_CSAV, tmpEDUSAL_*: kept in memory).
-- Safe to run again. utf8mb3 / utf8mb3_general_ci (house
-- rule). Order matters (foreign keys): top to bottom.
-- =====================================================================================


-- =====================================================================================
-- SECTION 1 -- on `AVACONT_SURSA`
-- =====================================================================================

-- Removal of what an earlier run of this script created on AVACONT_SURSA (any shape), so that this run builds exactly what is below. Order matters
-- (foreign keys). TZ_SalariiEdusalLegatura and AVACONT_COMUN.TZ_SalariiCuvinteCheie did not change: they stay.
ALTER TABLE `AVACONT_SURSA`.`TZ_Oper`
  DROP CONSTRAINT IF EXISTS `CK_TZ_Oper_Salarii`,
  DROP CONSTRAINT IF EXISTS `CK_TZ_Oper_SalariiLinie`;
ALTER TABLE `AVACONT_SURSA`.`TZ_Oper`
  DROP FOREIGN KEY IF EXISTS `TZ_Oper__SalariiRand`,
  DROP FOREIGN KEY IF EXISTS `TZ_Oper__Salarii`,
  DROP FOREIGN KEY IF EXISTS `TZ_Oper__SalariiLinie`;
ALTER TABLE `AVACONT_SURSA`.`TZ_Oper`
  DROP INDEX IF EXISTS `IX_TZ_Oper_SalariiRand`,
  DROP INDEX IF EXISTS `IX_TZ_Oper_Salarii`,
  DROP INDEX IF EXISTS `IX_TZ_Oper_SalariiLinie`,
  DROP COLUMN IF EXISTS `IdSalariiRand`,
  DROP COLUMN IF EXISTS `IdSalarii`,
  DROP COLUMN IF EXISTS `IdSalariiLinie`;

ALTER TABLE `AVACONT_SURSA`.`TZ_Documente`
  DROP FOREIGN KEY IF EXISTS `TZ_Documente__Stat`,
  DROP FOREIGN KEY IF EXISTS `TZ_Documente__SalariiH`;
ALTER TABLE `AVACONT_SURSA`.`TZ_Documente`
  DROP INDEX IF EXISTS `IX_TZ_Documente_Stat`,
  DROP INDEX IF EXISTS `IX_TZ_Documente_SalariiH`,
  DROP COLUMN IF EXISTS `IdStat`,
  DROP COLUMN IF EXISTS `IdSalariiH`;

DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_SalariiEdusal`;
DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_Salarii_Stat_Linii`;
DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_Salarii_Stat`;
DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_Salarii`;
DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_SalariiStatRand`;
DROP TABLE IF EXISTS `AVACONT_SURSA`.`TZ_SalariiStat`;

-- Needed by the key of the stat lines: a template line together with its article and its kind.
ALTER TABLE `AVACONT_SURSA`.`TZ_SablonSalariiLinie`
  ADD UNIQUE INDEX IF NOT EXISTS `UK_TZ_SablonSalariiLinie_ArticolTip`(`IdLinie` ASC, `IdArticol` ASC, `Tip` ASC) USING BTREE;

-- The header: one pay roll of one month, for one subunit and one form. Access SalariiH.
CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_Salarii` (
  `IdSalariiH` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL COMMENT 'TZ_Subunitati: the subunit decides the chapter (Access SalariiH.Cap)',
  `ClsfF` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'The form = functional classification chapter + subchapter, e.g. 650402 (AVACONT_COMUN.DefaClsfF; Access SalariiH.Forma 04.02 + the chapter)',
  `An` smallint(6) NOT NULL COMMENT 'Year of the pay roll (Access LunaAn, the part after /)',
  `Luna` tinyint(4) NOT NULL COMMENT 'Month 1..12 (Access LunaAn, the part before /)',
  `Explicatie` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Extra explanation of the pay roll (Access SalariiH.Explicatie)',
  `Zecimale` tinyint(4) NOT NULL COMMENT '0 or 2: decimals of the amounts of THIS pay roll, chosen when it is made (Access SalariiH.Zec2)',
  `UN` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Who made it (e-mail); NULL = migrated from Access',
  `IdUnitateAccess` int(11) NULL DEFAULT NULL COMMENT 'Access unit (cale.accdb > cai) the pay roll was migrated from; NULL = made in K-BOT',
  `IdSalariiAccess` int(11) NULL DEFAULT NULL COMMENT 'Access SalariiH.IdSalarii; NULL = made in K-BOT. TZ_Documente.IdSalariiAccess of the migrated documents points here',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdSalariiH`) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Access`(`IdUnitateAccess` ASC, `IdSalariiAccess` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Luna`(`IdSubunitate` ASC, `ClsfF` ASC, `An` ASC, `Luna` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_ClsfF`(`ClsfF` ASC) USING BTREE,
  CONSTRAINT `TZ_Salarii__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii__ClsfF` FOREIGN KEY (`ClsfF`) REFERENCES `AVACONT_COMUN`.`DefaClsfF` (`ClsfF`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `CK_TZ_Salarii_Luna` CHECK (`Luna` between 1 and 12),
  CONSTRAINT `CK_TZ_Salarii_Zecimale` CHECK (`Zecimale` in (0, 2))
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- ANG: one row per template article used in the pay roll, with its classification. Access Salarii.
CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_Salarii_Stat` (
  `IdSalarii` int(11) NOT NULL AUTO_INCREMENT,
  `IdSalariiH` int(11) NOT NULL COMMENT 'TZ_Salarii: the pay roll',
  `IdArticol` int(11) NOT NULL COMMENT 'TZ_SablonSalarii: the template article',
  `IdClsf` int(11) NOT NULL COMMENT 'Clasificatii.IDClsf (chapter of the subunit + form + article of the template); it is also the classification of the lines under this row',
  `Explicatie` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Copied from the template when the stat is loaded',
  `IdContDebit` int(11) NOT NULL COMMENT 'TZ_PlanCont.IdCont: the composed account (template base account + chapter, form, article), copied when the stat is loaded',
  `IdPartDebit` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener; NULL = no partner (salary rows: a fixed partner or none, decided 25.11.2026)',
  `IdContCredit` int(11) NOT NULL COMMENT 'TZ_PlanCont.IdCont, as the debit',
  `IdPartCredit` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener; NULL = no partner',
  `Suma` decimal(18,2) NULL DEFAULT NULL COMMENT 'Amount of the row in the stat (Access Valoare); the only value the operator types. Empty only on a migrated row that is empty in Access',
  `IdxAccess` int(11) NULL DEFAULT NULL COMMENT 'Access Salarii.IDS (= Oper.IDX of the Access ANG operations); NULL = made in K-BOT',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdSalarii`) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_Articol`(`IdSalariiH` ASC, `IdArticol` ASC) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_Access`(`IdSalariiH` ASC, `IdxAccess` ASC) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_PtLinii`(`IdSalarii` ASC, `IdArticol` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Sablon`(`IdArticol` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Clsf`(`IdClsf` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_ContD`(`IdContDebit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_ContC`(`IdContCredit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_PartD`(`IdPartDebit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_PartC`(`IdPartCredit` ASC) USING BTREE,
  CONSTRAINT `CK_TZ_Salarii_Stat_Suma` CHECK (`Suma` is not null or `IdxAccess` is not null),
  CONSTRAINT `TZ_Salarii_Stat__Salarii` FOREIGN KEY (`IdSalariiH`) REFERENCES `TZ_Salarii` (`IdSalariiH`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat__Articol` FOREIGN KEY (`IdArticol`) REFERENCES `TZ_SablonSalarii` (`IdArticol`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Salarii_Stat__Clsf` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat__ContD` FOREIGN KEY (`IdContDebit`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat__ContC` FOREIGN KEY (`IdContCredit`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat__PartD` FOREIGN KEY (`IdPartDebit`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat__PartC` FOREIGN KEY (`IdPartCredit`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- VA / PC / PN: the lines under an ANG row. Access SalariiVA / SalariiPC / SalariiPN. No classification: it is the one of the ANG row.
-- Fel has the same values as TZ_SablonSalariiLinie.Tip (RETINERE = VA, VIRAMENT = PC, NUMERAR = PN), so that one key checks article and kind.
CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_Salarii_Stat_Linii` (
  `IdSalariiLinie` int(11) NOT NULL AUTO_INCREMENT,
  `IdSalarii` int(11) NOT NULL COMMENT 'TZ_Salarii_Stat: the ANG row of the line',
  `IdArticol` int(11) NOT NULL COMMENT 'The article of the ANG row; kept only as part of the two keys below',
  `IdLinie` int(11) NOT NULL COMMENT 'TZ_SablonSalariiLinie: the template line',
  `Fel` enum('RETINERE','VIRAMENT','NUMERAR') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'RETINERE = VA, VIRAMENT = PC, NUMERAR = PN',
  `IdSalariiLinieVA` int(11) NULL DEFAULT NULL COMMENT 'Only on a PC line that pays a VA line: that line, under the same ANG row (Access SalariiPC.IDVAA)',
  `Explicatie` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Copied from the template when the stat is loaded',
  `IdContDebit` int(11) NOT NULL COMMENT 'TZ_PlanCont.IdCont: the composed account (template base account + chapter, form, article), copied when the stat is loaded',
  `IdPartDebit` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener; NULL = no partner (salary rows: a fixed partner or none, decided 25.11.2026)',
  `IdContCredit` int(11) NOT NULL COMMENT 'TZ_PlanCont.IdCont, as the debit',
  `IdPartCredit` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener; NULL = no partner',
  `EsteCM` tinyint(1) NOT NULL COMMENT 'Medical leave (423), copied from the template line: left out of the VA total, nothing else differs (operator 25.11.2026)',
  `Suma` decimal(18,2) NOT NULL COMMENT 'Amount of the line in the stat (Access Valoare); the only value the operator types',
  `Ordine` smallint(6) NOT NULL COMMENT 'Position inside the ANG row and kind (from the template)',
  `IdxAccess` int(11) NULL DEFAULT NULL COMMENT 'Access template id of the line: IDVA / IDPC / IDPN (= Oper.IDX of the Access operations); NULL = made in K-BOT',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdSalariiLinie`) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_Linii_Sablon`(`IdSalarii` ASC, `IdLinie` ASC) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_Linii_Access`(`IdSalarii` ASC, `Fel` ASC, `IdxAccess` ASC) USING BTREE,
  UNIQUE INDEX `UK_TZ_Salarii_Stat_Linii_PtVA`(`IdSalariiLinie` ASC, `IdSalarii` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_Stat`(`IdSalarii` ASC, `IdArticol` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_Sablon`(`IdLinie` ASC, `IdArticol` ASC, `Fel` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_VA`(`IdSalariiLinieVA` ASC, `IdSalarii` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_ContD`(`IdContDebit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_ContC`(`IdContCredit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_PartD`(`IdPartDebit` ASC) USING BTREE,
  INDEX `IX_TZ_Salarii_Stat_Linii_PartC`(`IdPartCredit` ASC) USING BTREE,
  CONSTRAINT `TZ_Salarii_Stat_Linii__Stat` FOREIGN KEY (`IdSalarii`, `IdArticol`) REFERENCES `TZ_Salarii_Stat` (`IdSalarii`, `IdArticol`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Salarii_Stat_Linii__Sablon` FOREIGN KEY (`IdLinie`, `IdArticol`, `Fel`) REFERENCES `TZ_SablonSalariiLinie` (`IdLinie`, `IdArticol`, `Tip`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Salarii_Stat_Linii__VA` FOREIGN KEY (`IdSalariiLinieVA`, `IdSalarii`) REFERENCES `TZ_Salarii_Stat_Linii` (`IdSalariiLinie`, `IdSalarii`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Salarii_Stat_Linii__ContD` FOREIGN KEY (`IdContDebit`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat_Linii__ContC` FOREIGN KEY (`IdContCredit`) REFERENCES `TZ_PlanCont` (`IdCont`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat_Linii__PartD` FOREIGN KEY (`IdPartDebit`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_Salarii_Stat_Linii__PartC` FOREIGN KEY (`IdPartCredit`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `CK_TZ_Salarii_Stat_Linii_VA` CHECK (`IdSalariiLinieVA` is null or `Fel` = 'VIRAMENT')
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- A payment line of the Edusal file (one order of payment of the F1129 / Anexa 3), kept with the stat. Access SalariiED.
-- Each line is tied to the PC line of the stat it pays (the pay roll is reached through that line). Access has old payments with no such line: they keep only
-- the key of their pay roll (IdSalariiH). Exactly one of the two keys is filled; without a PC line only a migrated row is accepted. Kept for the later check against the bank statements (Extrase), decided 25.11.2026.
CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_SalariiEdusal` (
  `IdEdusal` int(11) NOT NULL AUTO_INCREMENT,
  `IdSalariiLinie` int(11) NULL DEFAULT NULL COMMENT 'TZ_Salarii_Stat_Linii: the PC line this payment belongs to (Access SalariiED.IDPC / IDD); the server checks that it is a PC line. Empty only on an old Access payment',
  `IdSalariiH` int(11) NULL DEFAULT NULL COMMENT 'TZ_Salarii: filled only when there is no PC line (old Access payment): the pay roll of the payment (Access SalariiED.IdSalarii)',
  `IdClsf` int(11) NOT NULL COMMENT 'Clasificatii.IDClsf found by the payer IBAN (Clasificatii.ClsfSal)',
  `NrOP` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Number of the order of payment in the file (F1129 nr_op)',
  `DataOP` date NULL DEFAULT NULL COMMENT 'Date in the file; not used by the stat (the date is set when the operations are generated)',
  `IbanPlatitor` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'F1129 iban_platitor (Access ContP)',
  `CuiBeneficiar` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'F1129 cui_beneficiar (Access CUIB)',
  `DenBeneficiar` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'F1129 den_beneficiar (Access DenB)',
  `IbanBeneficiar` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'F1129 iban_beneficiar (Access ContB)',
  `Suma` decimal(18,2) NOT NULL COMMENT 'F1129 suma_op',
  `Explicatie` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'F1129 explicatii',
  `IdUnitateAccess` int(11) NULL DEFAULT NULL COMMENT 'Access unit the line was migrated from; NULL = imported in K-BOT',
  `IdEdusalAccess` int(11) NULL DEFAULT NULL COMMENT 'Access SalariiED id; NULL = imported in K-BOT',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdEdusal`) USING BTREE,
  UNIQUE INDEX `UK_TZ_SalariiEdusal_Access`(`IdUnitateAccess` ASC, `IdEdusalAccess` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusal_Linie`(`IdSalariiLinie` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusal_SalariiH`(`IdSalariiH` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusal_Clsf`(`IdClsf` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusal_Beneficiar`(`IbanBeneficiar` ASC) USING BTREE,
  CONSTRAINT `TZ_SalariiEdusal__Linie` FOREIGN KEY (`IdSalariiLinie`) REFERENCES `TZ_Salarii_Stat_Linii` (`IdSalariiLinie`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_SalariiEdusal__SalariiH` FOREIGN KEY (`IdSalariiH`) REFERENCES `TZ_Salarii` (`IdSalariiH`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `CK_TZ_SalariiEdusal_UnaSingura` CHECK ((`IdSalariiLinie` is null) <> (`IdSalariiH` is null)),
  CONSTRAINT `CK_TZ_SalariiEdusal_FaraLinie` CHECK (`IdSalariiLinie` is not null or `IdEdusalAccess` is not null),
  CONSTRAINT `TZ_SalariiEdusal__Clsf` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- The links the operator made between a line of the Edusal file and a line of the salary template, remembered so the next month comes filled in
-- (decided 25.11.2026; Access forgot them every month). The file line is recognised at import by classification + text + beneficiary IBAN (matching is
-- allowed there); the link itself is saved with keys: subunit, classification, template line.
CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`TZ_SalariiEdusalLegatura` (
  `IdLegatura` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL,
  `IdClsf` int(11) NOT NULL COMMENT 'Clasificatii.IDClsf of the file line',
  `Explicatie` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Text of the file line, as in the file (for the match at import)',
  `IbanBeneficiar` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Beneficiary IBAN of the file line (for the match at import)',
  `IdLinie` int(11) NOT NULL COMMENT 'TZ_SablonSalariiLinie: the template line the file line goes to',
  `UN` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Who made the link (e-mail)',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdLegatura`) USING BTREE,
  UNIQUE INDEX `UK_TZ_SalariiEdusalLegatura`(`IdSubunitate` ASC, `IdClsf` ASC, `Explicatie` ASC, `IbanBeneficiar` ASC, `IdLinie` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusalLegatura_Clsf`(`IdClsf` ASC) USING BTREE,
  INDEX `IX_TZ_SalariiEdusalLegatura_Linie`(`IdLinie` ASC) USING BTREE,
  CONSTRAINT `TZ_SalariiEdusalLegatura__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_SalariiEdusalLegatura__Clsf` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_SalariiEdusalLegatura__Linie` FOREIGN KEY (`IdLinie`) REFERENCES `TZ_SablonSalariiLinie` (`IdLinie`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- The salary document points at its pay roll (Access Documente.IDSalarii). NULL = not a salary document.
ALTER TABLE `AVACONT_SURSA`.`TZ_Documente`
  ADD COLUMN IF NOT EXISTS `IdSalariiH` int(11) NULL DEFAULT NULL COMMENT 'TZ_Salarii: the pay roll of a salary document (Fel ANG / VA / PC / PN); NULL = not a salary document' AFTER `Fel`,
  ADD INDEX IF NOT EXISTS `IX_TZ_Documente_SalariiH`(`IdSalariiH` ASC) USING BTREE;

-- Every salary operation points at the row it comes from (Access Oper.IDX + Documente.IDSalarii + Fel): an ANG operation at TZ_Salarii_Stat, a VA / PC / PN
-- operation at TZ_Salarii_Stat_Linii. «Already booked» of a row = the sum of the operations with its key. Both NULL = not a salary operation. The salary
-- operations already migrated from Access stay NULL until AV03-10 links them through IdxAccess; after that, the server never writes a salary operation
-- without its key.
ALTER TABLE `AVACONT_SURSA`.`TZ_Oper`
  ADD COLUMN IF NOT EXISTS `IdSalarii` int(11) NULL DEFAULT NULL COMMENT 'TZ_Salarii_Stat: the ANG row of an ANG operation; NULL otherwise' AFTER `Fel`,
  ADD COLUMN IF NOT EXISTS `IdSalariiLinie` int(11) NULL DEFAULT NULL COMMENT 'TZ_Salarii_Stat_Linii: the line of a VA / PC / PN operation; NULL otherwise' AFTER `IdSalarii`,
  ADD INDEX IF NOT EXISTS `IX_TZ_Oper_Salarii`(`IdSalarii` ASC) USING BTREE,
  ADD INDEX IF NOT EXISTS `IX_TZ_Oper_SalariiLinie`(`IdSalariiLinie` ASC) USING BTREE;

-- =====================================================================================
-- SECTION 2 -- on `AVACONT_COMUN` (shared by all units)
-- =====================================================================================

-- The words that give the kind of an Edusal file line (decided 25.11.2026: the same for all units, editable by the user).
-- Access mdl_Import_EDUSAL wrote them in the code: «card pentru luna» (card payment), «numerar pentru luna» (cash payment), and a line of 10.01 WITHOUT «Plat»
-- is a retinere. The fixed rules on the classification stay in the server code (outside 10.01 = payment; 10.03.08 = also a retinere).
-- Access compared without case (Option Compare Database); the server does the same.
CREATE TABLE IF NOT EXISTS `AVACONT_COMUN`.`TZ_SalariiCuvinteCheie` (
  `IdCuvant` int(11) NOT NULL AUTO_INCREMENT,
  `Cuvant` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'The word or words looked for in the text of the line',
  `Fel` enum('CARD','NUMERAR','RETINERE') CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'The kind of line the word gives',
  `Contine` tinyint(1) NOT NULL DEFAULT 1 COMMENT '1 = the line is of this kind when the text CONTAINS the word; 0 = when it does NOT contain it (the Access rule for retineri)',
  `UN` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Who changed it last (e-mail); NULL = the Access value',
  `CreatedAt` datetime NULL DEFAULT current_timestamp() COMMENT 'When the row was created',
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdCuvant`) USING BTREE,
  UNIQUE INDEX `UK_TZ_SalariiCuvinteCheie`(`Fel` ASC, `Cuvant` ASC) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- The three Access words (mdl_Import_EDUSAL, ImportCentralizatorEdusal). Running again adds nothing (unique key).
INSERT IGNORE INTO `AVACONT_COMUN`.`TZ_SalariiCuvinteCheie` (`Cuvant`, `Fel`, `Contine`) VALUES
  ('card pentru luna', 'CARD', 1),
  ('numerar pentru luna', 'NUMERAR', 1),
  ('Plat', 'RETINERE', 0);


-- =====================================================================================
-- SECTION 3 -- on `AVACONT_SURSA`, last on purpose (still before «Sincronizare schema»)
-- =====================================================================================

-- The keys of the new columns, and the rule that an operation fills only the one that matches its Fel. ADD CONSTRAINT has no IF NOT EXISTS in every
-- MariaDB version (same note as AV01_11); section 1 drops these keys first, so a new run adds them again without an error.
ALTER TABLE `AVACONT_SURSA`.`TZ_Documente`
  ADD CONSTRAINT `TZ_Documente__SalariiH` FOREIGN KEY (`IdSalariiH`) REFERENCES `TZ_Salarii` (`IdSalariiH`) ON DELETE RESTRICT ON UPDATE CASCADE;
ALTER TABLE `AVACONT_SURSA`.`TZ_Oper`
  ADD CONSTRAINT `TZ_Oper__Salarii` FOREIGN KEY (`IdSalarii`) REFERENCES `TZ_Salarii_Stat` (`IdSalarii`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT `TZ_Oper__SalariiLinie` FOREIGN KEY (`IdSalariiLinie`) REFERENCES `TZ_Salarii_Stat_Linii` (`IdSalariiLinie`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT `CK_TZ_Oper_Salarii` CHECK (`IdSalarii` is null or coalesce(`Fel`, '') = 'ANG'),
  ADD CONSTRAINT `CK_TZ_Oper_SalariiLinie` CHECK (`IdSalariiLinie` is null or coalesce(`Fel`, '') in ('VA', 'PC', 'PN'));


-- Check after the run:
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Salarii`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Salarii_Stat`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Salarii_Stat_Linii`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_SalariiEdusal`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_SalariiEdusalLegatura`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Documente`;
-- SHOW CREATE TABLE `AVACONT_SURSA`.`TZ_Oper`;
-- SELECT * FROM `AVACONT_COMUN`.`TZ_SalariiCuvinteCheie`;
