-- =====================================================================================
-- ONE-TIME QUERY  AV20_03_01_burse        (slice AV20-03)
--
-- DO NOT RUN AGAIN after AV20_15_01_redenumire_burse.sql: the five tables are now Burse_*, and this script would make
-- empty TZ_Burse* tables next to them.
--
-- Run it with KBotAdmin, page <Interogari unice>, TARGET <TOATE BAZELE> (AVACONT_SURSA first, then each unit; table names are
-- NOT qualified). NOT through <Sincronizeaza unitatile> (schema_sync): it runs every INDEX DROP before any INDEX CREATE, so
-- the drop of UK_TZ_OPuri_Oper fails on the units (errno 1553, the foreign key TZ_OPuri__Oper still needs it).
--
-- PLAN: docs/PLANS/PLAN_AV_BURSE.md, §4 (one order per operation), §6 (the five tables), §5.1 (the fingerprint).
--
-- WHAT IT DOES, on each database (STRUCTURE ONLY, no data is read or changed):
--   * TZ_OPuri: the unique index UK_TZ_OPuri_Oper (IdOper) becomes a plain index IX_TZ_OPuri_Oper. In the scholarship way of
--     working one payment operation carries MANY orders (one per child). The foreign key TZ_OPuri__Oper keeps an index to
--     stand on, so the plain index is made BEFORE the unique one is dropped;
--   * makes the five scholarship tables, one for one with the Access ones, no unique keys beyond the Access ids:
--       TZ_BurseLuni   (BURSE_LUNI)   month of a subunit
--       TZ_BurseBanci  (BURSE_BANCI)  bank of a subunit
--       TZ_BurseCopii  (BURSE_COPII)  one scholarship row; AmprentaRand = the fingerprint (plain index, NOT unique)
--       TZ_BurseOper   (BURSE_Oper)   child <-> operation, Tip E (evidence) / P (payment)
--       TZ_BurseOpuri  (BURSE_Opuri)  child <-> order.
--     A child with no row in TZ_BurseOper is not operated yet (replaces the Access temporary table).
--   * Foreign keys are RESTRICT. The IBAN and the CNP have NO check in the database (rule of the operator): the check is
--     made by K-BOT when a row is added.
--
-- AFTER IT: the places that read the order of a payment by the operation must stop expecting one (plan §4): they are the
-- next step, not part of this script.
-- SAFE TO RUN AGAIN: everything is IF NOT EXISTS / IF EXISTS.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them at once
-- (five new tables).
-- =====================================================================================

ALTER TABLE TZ_OPuri
  ADD INDEX IF NOT EXISTS `IX_TZ_OPuri_Oper`(`IdOper` ASC) USING BTREE;

ALTER TABLE TZ_OPuri
  DROP INDEX IF EXISTS `UK_TZ_OPuri_Oper`;

CREATE TABLE IF NOT EXISTS TZ_BurseLuni (
  `IdLuna` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL COMMENT 'TZ_Subunitati: the subunit the month belongs to',
  `An` smallint(6) NOT NULL,
  `Luna` tinyint(4) NOT NULL COMMENT '1..12',
  `Total` decimal(18, 2) NULL DEFAULT NULL COMMENT 'Access BURSE_LUNI.Total (empty in Access data)',
  `IdLunaAccess` int(11) NULL DEFAULT NULL COMMENT 'Access BURSE_LUNI.IdLuna; NULL = made in K-BOT',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLuna`) USING BTREE,
  UNIQUE INDEX `UK_TZ_BurseLuni_Access`(`IdSubunitate` ASC, `IdLunaAccess` ASC) USING BTREE,
  INDEX `IX_TZ_BurseLuni_Luna`(`IdSubunitate` ASC, `An` ASC, `Luna` ASC) USING BTREE,
  CONSTRAINT `TZ_BurseLuni__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS TZ_BurseBanci (
  `IdBanca` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL COMMENT 'TZ_Subunitati: the subunit the bank belongs to',
  `Banca` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'Name of the bank, as written (one sheet of the Excel file = one bank)',
  `BIC` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Access BURSE_BANCI.BBIC',
  `IdPartener` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener of the bank (Access CodPartener); NULL = none chosen',
  `Conventie` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Way A of the plan: one order on the account of the bank',
  `NrOPME` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Access NrOPME (empty in Access data); OPME is not ported yet',
  `DataDoc` date NULL DEFAULT NULL,
  `Total` decimal(18, 2) NULL DEFAULT NULL,
  `IdBancaAccess` int(11) NULL DEFAULT NULL COMMENT 'Access BURSE_BANCI.IdBanca; NULL = made in K-BOT',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdBanca`) USING BTREE,
  UNIQUE INDEX `UK_TZ_BurseBanci_Access`(`IdSubunitate` ASC, `IdBancaAccess` ASC) USING BTREE,
  INDEX `IX_TZ_BurseBanci_Partener`(`IdPartener` ASC) USING BTREE,
  CONSTRAINT `TZ_BurseBanci__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_BurseBanci__Partener` FOREIGN KEY (`IdPartener`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS TZ_BurseCopii (
  `IdBursa` int(11) NOT NULL AUTO_INCREMENT,
  `IdLuna` int(11) NOT NULL COMMENT 'TZ_BurseLuni',
  `IdBanca` int(11) NOT NULL COMMENT 'TZ_BurseBanci',
  `IdPartener` int(11) NULL DEFAULT NULL COMMENT 'Parteneri.IdPartener of the holder (Access CodPartener, empty in Access data); NULL = not known yet',
  `NrCrt` int(11) NULL DEFAULT NULL,
  `NumeCopil` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '' COMMENT 'As written in the file (diacritics stay)',
  `NumeTitular` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '',
  `ContIBAN` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '' COMMENT 'NO check in the database; K-BOT checks the length when a row is added',
  `CNP` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '' COMMENT 'NO check in the database; K-BOT checks it with the CNP rule when a row is added',
  `Suma` decimal(18, 2) NOT NULL DEFAULT 0.00,
  `Explicatie` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '' COMMENT 'The kind of scholarship, free text',
  `AmprentaRand` char(64) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Fingerprint of CNP + child + IBAN + sum + explanation (plan 5.1); NOT unique: identical rows are allowed',
  `IdBursaAccess` int(11) NULL DEFAULT NULL COMMENT 'Access BURSE_COPII.IdBursa; NULL = made in K-BOT',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdBursa`) USING BTREE,
  UNIQUE INDEX `UK_TZ_BurseCopii_Access`(`IdLuna` ASC, `IdBursaAccess` ASC) USING BTREE,
  INDEX `IX_TZ_BurseCopii_Banca`(`IdBanca` ASC, `IdLuna` ASC) USING BTREE,
  INDEX `IX_TZ_BurseCopii_Partener`(`IdPartener` ASC) USING BTREE,
  INDEX `IX_TZ_BurseCopii_Amprenta`(`IdLuna` ASC, `AmprentaRand` ASC) USING BTREE,
  CONSTRAINT `TZ_BurseCopii__Luna` FOREIGN KEY (`IdLuna`) REFERENCES `TZ_BurseLuni` (`IdLuna`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_BurseCopii__Banca` FOREIGN KEY (`IdBanca`) REFERENCES `TZ_BurseBanci` (`IdBanca`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_BurseCopii__Partener` FOREIGN KEY (`IdPartener`) REFERENCES `Parteneri` (`IdPartener`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS TZ_BurseOper (
  `IdBursaOper` int(11) NOT NULL AUTO_INCREMENT,
  `IdBursa` int(11) NOT NULL COMMENT 'TZ_BurseCopii',
  `IdOper` int(11) NOT NULL COMMENT 'TZ_Oper: the operation of this child',
  `Tip` char(1) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'E = evidence, P = payment (Access BURSE_Oper.Tip)',
  `IdBursaOperAccess` int(11) NULL DEFAULT NULL COMMENT 'Access BURSE_Oper.ID; NULL = made in K-BOT',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdBursaOper`) USING BTREE,
  INDEX `IX_TZ_BurseOper_Bursa`(`IdBursa` ASC, `Tip` ASC) USING BTREE,
  INDEX `IX_TZ_BurseOper_Oper`(`IdOper` ASC) USING BTREE,
  CONSTRAINT `TZ_BurseOper__Bursa` FOREIGN KEY (`IdBursa`) REFERENCES `TZ_BurseCopii` (`IdBursa`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_BurseOper__Oper` FOREIGN KEY (`IdOper`) REFERENCES `TZ_Oper` (`IdOper`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS TZ_BurseOpuri (
  `IdBursaOp` int(11) NOT NULL AUTO_INCREMENT,
  `IdBursa` int(11) NOT NULL COMMENT 'TZ_BurseCopii',
  `IdOP` int(11) NOT NULL COMMENT 'TZ_OPuri: the order of this child',
  `IdBursaOpAccess` int(11) NULL DEFAULT NULL COMMENT 'Access BURSE_Opuri.ID; NULL = made in K-BOT',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdBursaOp`) USING BTREE,
  INDEX `IX_TZ_BurseOpuri_Bursa`(`IdBursa` ASC) USING BTREE,
  INDEX `IX_TZ_BurseOpuri_OP`(`IdOP` ASC) USING BTREE,
  CONSTRAINT `TZ_BurseOpuri__Bursa` FOREIGN KEY (`IdBursa`) REFERENCES `TZ_BurseCopii` (`IdBursa`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `TZ_BurseOpuri__OP` FOREIGN KEY (`IdOP`) REFERENCES `TZ_OPuri` (`IdOP`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;
