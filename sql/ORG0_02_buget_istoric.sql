-- Slice ORG0-02: the history of the budget versions downloaded from finantare.org (F1103).
--
-- Run on SURSA (admin app: «Interogare pe SURSA» > «Vezi» > «Ruleaza pe SURSA»), then «Sincronizeaza unitatile».
-- STRUCTURE ONLY (no data statements), so the sync can carry it to the units. No «USE»: the text runs on the
-- database the tool points it at. Safe to run twice: IF NOT EXISTS.
--
-- One ORG_Buget row per version of finantare.org, recognised by the site's own budget number (IdBugetFinantare).
-- A version is written ONCE, whole, and never rewritten: the robot only brings the versions that are not here yet.
--
-- A line links to the nomenclator ONLY by key, never by code text:
--   ORG_BugetCheltuiala.IdClsf  -> Clasificatii.IDClsf          (expense line)
--   ORG_BugetVenit.IdClsfV      -> Clasificatii_Venituri.IdClsfV (revenue line: economic code 00.00.00 in the file)
-- Two tables so that each key is NOT NULL and a real foreign key (plain RESTRICT). A version with a line that has no
-- classification is not saved at all; the server names the missing lines.
--
-- CodProgBug / Sect are the two attributes of the file's budget block that the classification does not carry.
-- An amount the file does not give stays NULL (it did not say 0).
-- Collation as the rest of the database: utf8mb3 / utf8mb3_general_ci. CreatedAt/UpdatedAt as every new table.

CREATE TABLE IF NOT EXISTS `ORG_Buget` (
  `IdOrgBuget`        INT(11)      NOT NULL AUTO_INCREMENT,
  `IdBugetFinantare`  INT(11)      NOT NULL COMMENT 'Numarul bugetului pe finantare.org',
  `Denumire`          VARCHAR(255) NOT NULL COMMENT 'Denumirea versiunii, ca pe site',
  `DataText`          VARCHAR(50)  NOT NULL COMMENT 'Data versiunii, textul exact de pe site',
  `An`                INT(4)       NOT NULL COMMENT 'Atributul an din F1103',
  `LunaR`             VARCHAR(10)  NOT NULL DEFAULT '',
  `TipBug`            VARCHAR(10)  NOT NULL DEFAULT '',
  `AnApr`             VARCHAR(10)  NOT NULL DEFAULT '',
  `DRec`              VARCHAR(10)  NOT NULL DEFAULT '',
  `SumaControl`       VARCHAR(50)  NOT NULL DEFAULT '',
  `NumeIp`            VARCHAR(255) NOT NULL DEFAULT '',
  `CuiIp`             VARCHAR(30)  NOT NULL DEFAULT '',
  `Special`           VARCHAR(10)  NOT NULL DEFAULT '',
  `OrdTert`           VARCHAR(10)  NOT NULL DEFAULT '',
  `CreatedAt`         DATETIME     NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt`         DATETIME     NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdOrgBuget`),
  UNIQUE KEY `UK_ORG_Buget_Finantare` (`IdBugetFinantare`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS `ORG_BugetCheltuiala` (
  `IdLinie`      INT(11)       NOT NULL AUTO_INCREMENT,
  `IdOrgBuget`   INT(11)       NOT NULL,
  `IdClsf`       INT(11)       NOT NULL,
  `CodProgBug`   VARCHAR(20)   NOT NULL DEFAULT '',
  `Sect`         VARCHAR(5)    NOT NULL DEFAULT '',
  `CbAn0`        DECIMAL(18,2) NULL,
  `CbAn1`        DECIMAL(18,2) NULL,
  `CbAn2`        DECIMAL(18,2) NULL,
  `CbAn3`        DECIMAL(18,2) NULL,
  `CbAnUlt`      DECIMAL(18,2) NULL,
  `CaAn0`        DECIMAL(18,2) NULL,
  `LimitaCaAn0`  DECIMAL(18,2) NULL,
  `CreatedAt`    DATETIME      NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt`    DATETIME      NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLinie`),
  KEY `IX_ORG_BugetCheltuiala_Buget` (`IdOrgBuget`),
  KEY `IX_ORG_BugetCheltuiala_Clsf` (`IdClsf`),
  CONSTRAINT `ORG_BugetCheltuiala__Buget` FOREIGN KEY (`IdOrgBuget`) REFERENCES `ORG_Buget` (`IdOrgBuget`),
  CONSTRAINT `ORG_BugetCheltuiala__Clasificatii` FOREIGN KEY (`IdClsf`) REFERENCES `Clasificatii` (`IDClsf`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

CREATE TABLE IF NOT EXISTS `ORG_BugetVenit` (
  `IdLinie`      INT(11)          NOT NULL AUTO_INCREMENT,
  `IdOrgBuget`   INT(11)          NOT NULL,
  `IdClsfV`      INT(11) UNSIGNED NOT NULL,
  `CodProgBug`   VARCHAR(20)      NOT NULL DEFAULT '',
  `Sect`         VARCHAR(5)       NOT NULL DEFAULT '',
  `CbAn0`        DECIMAL(18,2)    NULL,
  `CbAn1`        DECIMAL(18,2)    NULL,
  `CbAn2`        DECIMAL(18,2)    NULL,
  `CbAn3`        DECIMAL(18,2)    NULL,
  `CbAnUlt`      DECIMAL(18,2)    NULL,
  `CaAn0`        DECIMAL(18,2)    NULL,
  `LimitaCaAn0`  DECIMAL(18,2)    NULL,
  `CreatedAt`    DATETIME         NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt`    DATETIME         NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLinie`),
  KEY `IX_ORG_BugetVenit_Buget` (`IdOrgBuget`),
  KEY `IX_ORG_BugetVenit_ClsfV` (`IdClsfV`),
  CONSTRAINT `ORG_BugetVenit__Buget` FOREIGN KEY (`IdOrgBuget`) REFERENCES `ORG_Buget` (`IdOrgBuget`),
  CONSTRAINT `ORG_BugetVenit__ClasificatiiVenituri` FOREIGN KEY (`IdClsfV`) REFERENCES `Clasificatii_Venituri` (`IdClsfV`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;
