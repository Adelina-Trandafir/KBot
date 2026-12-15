-- =====================================================================================
-- Slice DISP-01 -- the tables of the budget credit orders (dispozitii bugetare). NOT RUN anywhere yet.
-- Run on AVACONT_SURSA only («Interogare pe SURSA»), then schema sync on every unit database. Structure only, no data.
--
-- Access: Disp2020_H (the order), Disp2020_S (the total of one title), Disp2020_T (the amounts per classification).
-- Plan: docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md (sections 3 and 4, differences approved 14.12.2026).
--
--   TZ_Disp_Capitol    the order: number, date, chapter, sector + source (Access Disp2020_H)
--   TZ_Disp_Titlu      one row per title of the order; it holds the link to the bank statement line (Access Disp2020_S)
--   TZ_Disp_Articol    the amounts per classification under one title (Access Disp2020_T)
--
-- Rules:
--  * Column names are the Access ones. New columns: IdSubunitate, IdDispAccess, IDFXE, UN, CreatedAt, UpdatedAt.
--  * Every foreign key is RESTRICT. The server deletes in order, inside one transaction (Articol, Titlu, Capitol).
--  * No unique key on the number or on the title of an order: the server refuses a repeated number (same subunit and year) and a repeated title.
--  * IDFXE is unique: one statement line pays one title. NULL = not linked.
--  * CreatedAt of a migrated row = the Access DTQ.
-- Safe to run again. Order matters (foreign keys): top to bottom.
-- =====================================================================================

CREATE TABLE IF NOT EXISTS `TZ_Disp_Capitol` (
  `IdDisp` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL COMMENT 'TZ_Subunitati',
  `IdDispAccess` int(11) NULL DEFAULT NULL COMMENT 'Access Disp2020_H.IdDisp; NULL = made in K-BOT. Repeats between Access files',
  `Numar` varchar(255) NOT NULL,
  `Data` date NOT NULL,
  `Cap` varchar(5) NOT NULL COMMENT 'Budget chapter',
  `CCB` varchar(3) NOT NULL COMMENT 'Account of budget credits = sector + source',
  `UN` varchar(255) NULL DEFAULT NULL COMMENT 'Who made it (e-mail); NULL = migrated from Access',
  `CreatedAt` datetime DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IdDisp`) USING BTREE,
  KEY `IX_TZ_Disp_Capitol_Subunitate` (`IdSubunitate`) USING BTREE,
  KEY `IX_TZ_Disp_Capitol_Numar` (`Numar`) USING BTREE,
  KEY `IX_TZ_Disp_Capitol_Data` (`Data`) USING BTREE,
  CONSTRAINT `TZ_Disp_Capitol__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci ROW_FORMAT=DYNAMIC;

CREATE TABLE IF NOT EXISTS `TZ_Disp_Titlu` (
  `IDDispTitlu` int(11) NOT NULL AUTO_INCREMENT,
  `IDDisp` int(11) NOT NULL COMMENT 'TZ_Disp_Capitol',
  `Titlu` varchar(2) NOT NULL COMMENT 'AVACONT_COMUN.DefaTitlu',
  `Suma` decimal(18,2) NOT NULL COMMENT 'Sum of its classification rows; negative = credit withdrawal',
  `Explicatie` varchar(255) NULL DEFAULT NULL,
  `IDFXE` int(11) NULL DEFAULT NULL COMMENT 'FX_Extrase: the statement line of this title; NULL = not linked',
  `CreatedAt` datetime DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IDDispTitlu`) USING BTREE,
  UNIQUE KEY `UK_TZ_Disp_Titlu_Extras` (`IDFXE`) USING BTREE,
  KEY `IX_TZ_Disp_Titlu_Disp` (`IDDisp`) USING BTREE,
  KEY `IX_TZ_Disp_Titlu_Titlu` (`Titlu`) USING BTREE,
  CONSTRAINT `TZ_Disp_Titlu__Capitol` FOREIGN KEY (`IDDisp`) REFERENCES `TZ_Disp_Capitol` (`IdDisp`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Disp_Titlu__DefaTitlu` FOREIGN KEY (`Titlu`) REFERENCES `AVACONT_COMUN`.`DefaTitlu` (`Titlu`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Disp_Titlu__Extras` FOREIGN KEY (`IDFXE`) REFERENCES `FX_Extrase` (`IDFXE`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci ROW_FORMAT=DYNAMIC;

CREATE TABLE IF NOT EXISTS `TZ_Disp_Articol` (
  `IDDispSub` int(11) NOT NULL AUTO_INCREMENT,
  `IdDispTitlu` int(11) NOT NULL COMMENT 'TZ_Disp_Titlu',
  `IdClsf` int(11) NOT NULL COMMENT 'Clasificatii.IDClsf',
  `Clsf` varchar(255) NULL DEFAULT NULL,
  `Valoare` decimal(18,2) NOT NULL,
  `Explicatie` varchar(255) NULL DEFAULT NULL,
  `CreatedAt` datetime DEFAULT current_timestamp() COMMENT 'When the row was created (migrated rows: the Access DTQ)',
  `UpdatedAt` datetime DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the row was last changed (NULL = not changed since it was created)',
  PRIMARY KEY (`IDDispSub`) USING BTREE,
  KEY `IX_TZ_Disp_Articol_Titlu` (`IdDispTitlu`) USING BTREE,
  KEY `IX_TZ_Disp_Articol_Clsf` (`IdClsf`) USING BTREE,
  CONSTRAINT `TZ_Disp_Articol__Titlu` FOREIGN KEY (`IdDispTitlu`) REFERENCES `TZ_Disp_Titlu` (`IDDispTitlu`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `TZ_Disp_Articol__Clasificatii` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci ROW_FORMAT=DYNAMIC;

-- Check:
--   SHOW CREATE TABLE `TZ_Disp_Capitol`;
--   SHOW CREATE TABLE `TZ_Disp_Titlu`;
--   SHOW CREATE TABLE `TZ_Disp_Articol`;
