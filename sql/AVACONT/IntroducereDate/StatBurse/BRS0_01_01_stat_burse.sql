-- =====================================================================================
-- ONE-TIME QUERY  BRS0_01_01_stat_burse        (slice BRS0-02)
--
-- Run it with KBotAdmin, page <Interogari unice>, TARGET <TOATE BAZELE> (AVACONT_SURSA first, then each unit; table names are
-- NOT qualified). BEFORE it, on the same database: AV20_01_01_persoane (Persoane) and AV20_15_01_redenumire_burse (Burse_*),
-- and BRS0_01_00_valori_comun on AVACONT_COMUN (the rows of a statement point at an edition of the values).
--
-- PLAN: docs/PLANS/PLAN_BRS0_STAT_BURSE_TABELE.md, section 4.
--
-- WHAT IT DOES: makes the nine tables of the monthly scholarship statement (prefix BurseStat_, NOT Burse_: «Golire date
-- contabile» empties everything that starts with Burse_). STRUCTURE ONLY, no data.
--
-- SAFE TO RUN AGAIN: every table is IF NOT EXISTS.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them at once (new tables).
-- =====================================================================================

CREATE TABLE IF NOT EXISTS BurseStat_Elevi (
  `IdElev` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL,
  `Nume` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `IdOm` int(11) NULL DEFAULT NULL COMMENT 'Persoane: the CNP of the pupil, when known',
  `IdOmTitular` int(11) NULL DEFAULT NULL COMMENT 'Persoane: who is paid; one person may stand for several pupils',
  `IdCont` int(11) NULL DEFAULT NULL COMMENT 'Parteneri_Conturi: the account of the holder used for this pupil',
  `IdBanca` int(11) NULL DEFAULT NULL COMMENT 'Burse_Banci: the bank of the statement (the sheet of the Excel file)',
  `Plata` char(1) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'V = transfer, N = cash, NULL = not set',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdElev`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_Elevi_Om`(`IdSubunitate` ASC, `IdOm` ASC) USING BTREE,
  INDEX `IX_BurseStat_Elevi_Om`(`IdOm` ASC) USING BTREE,
  INDEX `IX_BurseStat_Elevi_Titular`(`IdOmTitular` ASC) USING BTREE,
  INDEX `IX_BurseStat_Elevi_Cont`(`IdCont` ASC) USING BTREE,
  INDEX `IX_BurseStat_Elevi_Banca`(`IdBanca` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Elevi__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`),
  CONSTRAINT `BurseStat_Elevi__Om` FOREIGN KEY (`IdOm`) REFERENCES `Persoane` (`IdOm`),
  CONSTRAINT `BurseStat_Elevi__Titular` FOREIGN KEY (`IdOmTitular`) REFERENCES `Persoane` (`IdOm`),
  CONSTRAINT `BurseStat_Elevi__Cont` FOREIGN KEY (`IdCont`) REFERENCES `Parteneri_Conturi` (`IdCont`),
  CONSTRAINT `BurseStat_Elevi__Banca` FOREIGN KEY (`IdBanca`) REFERENCES `Burse_Banci` (`IdBanca`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Clase (
  `IdClasa` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL,
  `AnScolar` smallint(6) NOT NULL COMMENT 'The year the school year starts in',
  `Nivel` tinyint(4) NOT NULL COMMENT '0 = preparatory class, 1..13',
  `Litera` varchar(20) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL DEFAULT '' COMMENT 'As written: B, iv',
  `DataSfarsitCursuri` date NULL DEFAULT NULL COMMENT 'Terminal classes only',
  `DataRezultateExamen` date NULL DEFAULT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdClasa`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_Clase`(`IdSubunitate` ASC, `AnScolar` ASC, `Nivel` ASC, `Litera` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Clase__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Inscrieri (
  `IdInscriere` int(11) NOT NULL AUTO_INCREMENT,
  `IdElev` int(11) NOT NULL,
  `IdClasa` int(11) NOT NULL,
  `DeLa` date NULL DEFAULT NULL COMMENT 'NULL = from the start of the school year',
  `PanaLa` date NULL DEFAULT NULL COMMENT 'NULL = still enrolled',
  `FaraSocialaVara` tinyint(1) NULL DEFAULT NULL COMMENT '1 = no social scholarship in the summer, 0 = receives, NULL = not confirmed',
  `PrezentExamen` tinyint(1) NULL DEFAULT NULL COMMENT 'Terminal pupils: 1 = sat (or medically excused), 0 = did not, NULL = not confirmed',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdInscriere`) USING BTREE,
  INDEX `IX_BurseStat_Inscrieri_Elev`(`IdElev` ASC) USING BTREE,
  INDEX `IX_BurseStat_Inscrieri_Clasa`(`IdClasa` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Inscrieri__Elev` FOREIGN KEY (`IdElev`) REFERENCES `BurseStat_Elevi` (`IdElev`),
  CONSTRAINT `BurseStat_Inscrieri__Clasa` FOREIGN KEY (`IdClasa`) REFERENCES `BurseStat_Clase` (`IdClasa`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Drepturi (
  `IdDrept` int(11) NOT NULL AUTO_INCREMENT,
  `IdElev` int(11) NOT NULL,
  `AnScolar` smallint(6) NOT NULL,
  `Tip` char(2) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'ME, SO, TE, MM',
  `Criteriu` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `DeLa` date NULL DEFAULT NULL COMMENT 'First day of a month; NULL = from the start of the school year',
  `PanaLa` date NULL DEFAULT NULL COMMENT 'Last day of a month; NULL = to the end of the school year',
  `SumaSupliment` decimal(18, 2) NULL DEFAULT NULL COMMENT 'NULL = the base right (national amount); a value = a supplement',
  `SursaSupliment` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `ActNumar` varchar(50) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `ActData` date NULL DEFAULT NULL,
  `MotivIncetare` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdDrept`) USING BTREE,
  INDEX `IX_BurseStat_Drepturi_Elev`(`IdElev` ASC, `AnScolar` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Drepturi__Elev` FOREIGN KEY (`IdElev`) REFERENCES `BurseStat_Elevi` (`IdElev`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_TipuriText (
  `IdTipText` int(11) NOT NULL AUTO_INCREMENT,
  `Text` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'As found in the files',
  `Tip` char(2) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `Criteriu` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdTipText`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_TipuriText`(`Text` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Vacante (
  `IdVacanta` int(11) NOT NULL AUTO_INCREMENT,
  `AnScolar` smallint(6) NOT NULL,
  `Denumire` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `DeLa` date NOT NULL,
  `PanaLa` date NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdVacanta`) USING BTREE,
  INDEX `IX_BurseStat_Vacante_An`(`AnScolar` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Absente (
  `IdAbsenta` int(11) NOT NULL AUTO_INCREMENT,
  `IdElev` int(11) NOT NULL,
  `An` smallint(6) NOT NULL,
  `Luna` tinyint(4) NOT NULL,
  `NrNemotivate` smallint(6) NOT NULL COMMENT 'No row = not confirmed; 0 = confirmed zero',
  `Decizie` char(1) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'S = suspended, R = restored',
  `ActDecizie` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdAbsenta`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_Absente`(`IdElev` ASC, `An` ASC, `Luna` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Absente__Elev` FOREIGN KEY (`IdElev`) REFERENCES `BurseStat_Elevi` (`IdElev`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Luni (
  `IdStat` int(11) NOT NULL AUTO_INCREMENT,
  `IdSubunitate` int(11) NOT NULL,
  `An` smallint(6) NOT NULL COMMENT 'Month of the right, not of the payment',
  `Luna` tinyint(4) NOT NULL,
  `Revizie` smallint(6) NOT NULL,
  `Stare` char(1) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL COMMENT 'L = in work, C = calculated, V = validated',
  `ValidatDe` varchar(100) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `ValidatLa` datetime NULL DEFAULT NULL,
  `Motiv` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL COMMENT 'Why a new revision was made',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdStat`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_Luni`(`IdSubunitate` ASC, `An` ASC, `Luna` ASC, `Revizie` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Luni__Subunitate` FOREIGN KEY (`IdSubunitate`) REFERENCES `TZ_Subunitati` (`IdSubunitate`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

CREATE TABLE IF NOT EXISTS BurseStat_Randuri (
  `IdRand` int(11) NOT NULL AUTO_INCREMENT,
  `IdStat` int(11) NOT NULL,
  `IdElev` int(11) NOT NULL,
  `IdDrept` int(11) NOT NULL,
  `IdClasa` int(11) NULL DEFAULT NULL,
  `IdEditie` int(11) NULL DEFAULT NULL COMMENT 'AVACONT_COMUN.BURSE_EDITII: the values used',
  `Cuantum` decimal(18, 2) NOT NULL,
  `NZL` tinyint(4) NULL DEFAULT NULL COMMENT 'Working days of the month',
  `NZV` tinyint(4) NULL DEFAULT NULL COMMENT 'Working days of the month that are vacation',
  `Suma` decimal(18, 2) NULL DEFAULT NULL COMMENT 'NULL = the position is blocked',
  `Motiv` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `IdRandInitial` int(11) NULL DEFAULT NULL COMMENT 'Rectification: the row corrected',
  `NumeElev` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `NumeTitular` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `CNPTitular` varchar(13) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `IBAN` varchar(34) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `Plata` char(1) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL,
  `IdBursa` int(11) NULL DEFAULT NULL COMMENT 'Burse_Copii: the accounting row made when the statement was taken over',
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdRand`) USING BTREE,
  UNIQUE INDEX `UK_BurseStat_Randuri_Bursa`(`IdBursa` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Stat`(`IdStat` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Elev`(`IdElev` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Drept`(`IdDrept` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Clasa`(`IdClasa` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Editie`(`IdEditie` ASC) USING BTREE,
  INDEX `IX_BurseStat_Randuri_Initial`(`IdRandInitial` ASC) USING BTREE,
  CONSTRAINT `BurseStat_Randuri__Stat` FOREIGN KEY (`IdStat`) REFERENCES `BurseStat_Luni` (`IdStat`),
  CONSTRAINT `BurseStat_Randuri__Elev` FOREIGN KEY (`IdElev`) REFERENCES `BurseStat_Elevi` (`IdElev`),
  CONSTRAINT `BurseStat_Randuri__Drept` FOREIGN KEY (`IdDrept`) REFERENCES `BurseStat_Drepturi` (`IdDrept`),
  CONSTRAINT `BurseStat_Randuri__Clasa` FOREIGN KEY (`IdClasa`) REFERENCES `BurseStat_Clase` (`IdClasa`),
  CONSTRAINT `BurseStat_Randuri__Editie` FOREIGN KEY (`IdEditie`) REFERENCES `AVACONT_COMUN`.`BURSE_EDITII` (`IdEditie`),
  CONSTRAINT `BurseStat_Randuri__Initial` FOREIGN KEY (`IdRandInitial`) REFERENCES `BurseStat_Randuri` (`IdRand`),
  CONSTRAINT `BurseStat_Randuri__Bursa` FOREIGN KEY (`IdBursa`) REFERENCES `Burse_Copii` (`IdBursa`)
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;
