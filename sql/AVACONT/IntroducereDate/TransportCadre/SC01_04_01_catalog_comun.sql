-- =====================================================================================
-- ONE-TIME QUERY  SC01_04_01_catalog_comun        (slice SC01-04)
--
-- Target: AVACONT_COMUN only (every table name is qualified). NOT for <Interogare pe SURSA> and NOT for <TOATE BAZELE>.
-- Run it ONCE, BEFORE SC01_04_02_unitate.sql (the unit tables point at NAVETA_MATRICE).
--
-- WHAT IT DOES: drops the four tariff tables made by SC01_02_01 (utf8mb4) and makes them again in utf8mb3_general_ci with
-- CreatedAt / UpdatedAt. The tables hold only the published county tariffs, so nothing typed by a user is lost.
-- AFTER IT: load the two tariff files again, in this order:
--   Seed\SC01_02_Prahova_2026-10_r1.sql, then Seed\SC01_02_Prahova_2026-11_r1.sql
-- =====================================================================================

DROP TABLE IF EXISTS AVACONT_COMUN.NAVETA_TRASEE;
DROP TABLE IF EXISTS AVACONT_COMUN.NAVETA_PUBLICATII;
DROP TABLE IF EXISTS AVACONT_COMUN.NAVETA_MATRICE;
DROP TABLE IF EXISTS AVACONT_COMUN.NAVETA_STATII;

CREATE TABLE AVACONT_COMUN.NAVETA_STATII (
  `ID` char(64) NOT NULL,
  `STATII_JSON` longtext NOT NULL CHECK (JSON_VALID(`STATII_JSON`)),
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`ID`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE AVACONT_COMUN.NAVETA_MATRICE (
  `ID` char(64) NOT NULL,
  `ID_BAZA` char(64) NULL DEFAULT NULL,
  `VALORI_JSON` longtext NOT NULL CHECK (JSON_VALID(`VALORI_JSON`)),
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`ID`),
  CONSTRAINT `NAVETA_MATRICE__BAZA` FOREIGN KEY (`ID_BAZA`) REFERENCES AVACONT_COMUN.NAVETA_MATRICE (`ID`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE AVACONT_COMUN.NAVETA_PUBLICATII (
  `JUDET` tinyint(3) unsigned NOT NULL,
  `LUNA` date NOT NULL,
  `REVIZIE` int(10) unsigned NOT NULL,
  `SURSA` varchar(500) NOT NULL,
  `CONTINUT_SHA256` char(64) NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`JUDET`, `LUNA`, `REVIZIE`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

CREATE TABLE AVACONT_COMUN.NAVETA_TRASEE (
  `JUDET` tinyint(3) unsigned NOT NULL,
  `LUNA` date NOT NULL,
  `REVIZIE` int(10) unsigned NOT NULL,
  `GRUPA` smallint(5) unsigned NOT NULL,
  `COD_TRASEU` varchar(32) NOT NULL,
  `DENUMIRE` varchar(300) NOT NULL,
  `ID_STATII` char(64) NOT NULL,
  `PRODUSE_JSON` longtext NOT NULL CHECK (JSON_VALID(`PRODUSE_JSON`)),
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`JUDET`, `LUNA`, `REVIZIE`, `GRUPA`, `COD_TRASEU`),
  CONSTRAINT `NAVETA_TRASEE__PUBLICATIE` FOREIGN KEY (`JUDET`, `LUNA`, `REVIZIE`)
    REFERENCES AVACONT_COMUN.NAVETA_PUBLICATII (`JUDET`, `LUNA`, `REVIZIE`),
  CONSTRAINT `NAVETA_TRASEE__STATII` FOREIGN KEY (`ID_STATII`) REFERENCES AVACONT_COMUN.NAVETA_STATII (`ID`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;
