-- =====================================================================================
-- ONE-TIME QUERY  SC01_04_02_unitate        (slice SC01-04)
--
-- Run it ONCE with KBotAdmin, page <Interogari unice>, TARGET <TOATE BAZELE> (table names are NOT qualified).
-- AFTER SC01_04_01_catalog_comun.sql.
--
-- WHAT IT DOES, on each database:
--   * drops NavetaCadre_Luni of SC01-02 (the month as one JSON text; the operator confirmed it holds no data);
--   * makes NavetaCadre_Luni (month of a subunit), NavetaCadre_Pontaj (one person of the month),
--     NavetaCadre_Deconturi (one document of that person) and the three links of a settlement:
--     NavetaCadre_Operatii (TZ_Oper), NavetaCadre_OPuri (TZ_OPuri), NavetaCadre_Extrase (FX_Extrase).
--     A settlement that has a row in one of the three can no longer be changed.
-- Money is kept in bani (whole numbers). Foreign keys are plain (RESTRICT).
-- A second run stops at the first line (the new NavetaCadre_Pontaj points at NavetaCadre_Luni): nothing is lost.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them (six tables).
-- =====================================================================================

DROP TABLE IF EXISTS NavetaCadre_Luni;

CREATE TABLE IF NOT EXISTS NavetaCadre_Luni (
  `IdLuna` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL,
  `Luna` date NOT NULL COMMENT 'First day of the month',
  `Versiune` int(11) NOT NULL DEFAULT 0,
  `Inchisa` tinyint(1) NOT NULL DEFAULT 0,
  `HotarareCA` varchar(200) NULL DEFAULT NULL COMMENT 'Board decision written when the month is closed',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLuna`),
  UNIQUE KEY `UK_NavetaCadre_Luni` (`IdSubunitate`, `Luna`),
  CONSTRAINT `NavetaCadre_Luni__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS NavetaCadre_Pontaj (
  `IdPontaj` int(11) NOT NULL AUTO_INCREMENT,
  `IdLuna` int(11) NOT NULL,
  `IdOm` int(11) NOT NULL COMMENT 'Persoane.IdOm',
  `ZileProgram` tinyint(4) NOT NULL,
  `ZilePrezente` tinyint(4) NOT NULL,
  `ZileConcediu` tinyint(4) NOT NULL,
  `ZileSuspendate` tinyint(4) NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdPontaj`),
  UNIQUE KEY `UK_NavetaCadre_Pontaj` (`IdLuna`, `IdOm`),
  KEY `IX_NavetaCadre_Pontaj_Om` (`IdOm`),
  CONSTRAINT `NavetaCadre_Pontaj__Luna` FOREIGN KEY (`IdLuna`) REFERENCES `NavetaCadre_Luni` (`IdLuna`),
  CONSTRAINT `NavetaCadre_Pontaj__Persoana` FOREIGN KEY (`IdOm`) REFERENCES `Persoane` (`IdOm`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS NavetaCadre_Deconturi (
  `IdDecont` int(11) NOT NULL AUTO_INCREMENT,
  `IdPontaj` int(11) NOT NULL,
  `Fel` varchar(20) NOT NULL COMMENT 'abonament, auto, bilet, tren, tren-alternativ',
  `Perioada` char(1) NULL DEFAULT NULL COMMENT 'Subscriptions only: L = monthly, S = weekly',
  `Ruta` varchar(250) NOT NULL,
  `Document` varchar(200) NOT NULL,
  `Zile` tinyint(4) NOT NULL,
  `ZileBaza` tinyint(4) NULL DEFAULT NULL COMMENT 'NULL for daily tickets',
  `DocumentBani` int(11) NOT NULL,
  `ReferintaBani` int(11) NULL DEFAULT NULL,
  `MotivBilet` varchar(20) NULL DEFAULT NULL,
  `AutoEligibil` tinyint(1) NOT NULL DEFAULT 0,
  `DocumentReferinta` varchar(200) NULL DEFAULT NULL,
  `Revizie` int(11) NULL DEFAULT NULL COMMENT 'This and the columns up to TarifSursa: the catalogue tariff; all NULL when typed by hand',
  `Grupa` smallint(5) unsigned NULL DEFAULT NULL,
  `CodTraseu` varchar(32) NULL DEFAULT NULL,
  `Produs` varchar(35) NULL DEFAULT NULL,
  `StatiePlecareNr` smallint(6) NULL DEFAULT NULL,
  `StatieSosireNr` smallint(6) NULL DEFAULT NULL,
  `StatiePlecare` varchar(255) NULL DEFAULT NULL,
  `StatieSosire` varchar(255) NULL DEFAULT NULL,
  `IdMatrice` char(64) NULL DEFAULT NULL,
  `TarifBani` int(11) NULL DEFAULT NULL,
  `TarifZile` tinyint(4) NULL DEFAULT NULL,
  `TarifPdf` varchar(500) NULL DEFAULT NULL,
  `TarifPagina` smallint(6) NULL DEFAULT NULL,
  `TarifSursa` varchar(500) NULL DEFAULT NULL,
  `BazaBani` int(11) NOT NULL,
  `SumaBani` int(11) NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdDecont`),
  KEY `IX_NavetaCadre_Deconturi_Pontaj` (`IdPontaj`),
  KEY `IX_NavetaCadre_Deconturi_Matrice` (`IdMatrice`),
  CONSTRAINT `NavetaCadre_Deconturi__Pontaj` FOREIGN KEY (`IdPontaj`) REFERENCES `NavetaCadre_Pontaj` (`IdPontaj`),
  CONSTRAINT `NavetaCadre_Deconturi__Matrice` FOREIGN KEY (`IdMatrice`) REFERENCES `AVACONT_COMUN`.`NAVETA_MATRICE` (`ID`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS NavetaCadre_Operatii (
  `IdDecontOper` int(11) NOT NULL AUTO_INCREMENT,
  `IdDecont` int(11) NOT NULL,
  `IdOper` int(11) NOT NULL COMMENT 'TZ_Oper',
  `Tip` char(1) NOT NULL COMMENT 'E = evidence, P = payment',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdDecontOper`),
  KEY `IX_NavetaCadre_Operatii_Decont` (`IdDecont`),
  KEY `IX_NavetaCadre_Operatii_Oper` (`IdOper`),
  CONSTRAINT `NavetaCadre_Operatii__Decont` FOREIGN KEY (`IdDecont`) REFERENCES `NavetaCadre_Deconturi` (`IdDecont`),
  CONSTRAINT `NavetaCadre_Operatii__Oper` FOREIGN KEY (`IdOper`) REFERENCES `TZ_Oper` (`IdOper`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS NavetaCadre_OPuri (
  `IdDecontOp` int(11) NOT NULL AUTO_INCREMENT,
  `IdDecont` int(11) NOT NULL,
  `IdOP` int(11) NOT NULL COMMENT 'TZ_OPuri',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdDecontOp`),
  KEY `IX_NavetaCadre_OPuri_Decont` (`IdDecont`),
  KEY `IX_NavetaCadre_OPuri_OP` (`IdOP`),
  CONSTRAINT `NavetaCadre_OPuri__Decont` FOREIGN KEY (`IdDecont`) REFERENCES `NavetaCadre_Deconturi` (`IdDecont`),
  CONSTRAINT `NavetaCadre_OPuri__OP` FOREIGN KEY (`IdOP`) REFERENCES `TZ_OPuri` (`IdOP`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS NavetaCadre_Extrase (
  `IdDecontExtras` int(11) NOT NULL AUTO_INCREMENT,
  `IdDecont` int(11) NOT NULL,
  `IDFXE` int(11) NOT NULL COMMENT 'FX_Extrase',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdDecontExtras`),
  KEY `IX_NavetaCadre_Extrase_Decont` (`IdDecont`),
  KEY `IX_NavetaCadre_Extrase_Extras` (`IDFXE`),
  CONSTRAINT `NavetaCadre_Extrase__Decont` FOREIGN KEY (`IdDecont`) REFERENCES `NavetaCadre_Deconturi` (`IdDecont`),
  CONSTRAINT `NavetaCadre_Extrase__Extras` FOREIGN KEY (`IDFXE`) REFERENCES `FX_Extrase` (`IDFXE`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;
