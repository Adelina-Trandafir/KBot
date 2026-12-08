-- Run by hand in Navicat, once. Part 1 covers every unit database (AVACONT_SURSA included).
-- Part 1 adds CodProgram, An, Proiect to TZ_Subunitati and copies them from Unitati
--         (link: Unitati.IdUnitate = TZ_Subunitati.IdUnitateAccess). Running it again copies from Unitati again.
-- Part 2 gives every sector 01 source the program 0000002510 in AVACONT_COMUN.DefaProgram.
-- The last SELECT is the report: send it back.

USE `AVACONT_COMUN`;

DROP TEMPORARY TABLE IF EXISTS tmp_subunit_report;
CREATE TEMPORARY TABLE tmp_subunit_report (
  Baza        varchar(64),
  Problema    varchar(100),
  IdUnitate   int,
  IdSubunitate int,
  Denumire    varchar(255),
  SursaSector varchar(10),
  CodProgram  varchar(255),
  Detaliu     varchar(1000)
) DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

DROP PROCEDURE IF EXISTS proc_tmp_subunit_program;

DELIMITER $$

CREATE PROCEDURE proc_tmp_subunit_program()
BEGIN
  DECLARE v_done int DEFAULT 0;
  DECLARE v_db varchar(64);
  DECLARE v_ready int DEFAULT 0;
  DECLARE cur CURSOR FOR
    SELECT TABLE_SCHEMA
      FROM information_schema.COLUMNS
     WHERE TABLE_NAME = 'Unitati' AND COLUMN_NAME = 'SursaSector'
     ORDER BY TABLE_SCHEMA;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = 1;

  OPEN cur;
  db_loop: LOOP
    SET v_done = 0;
    FETCH cur INTO v_db;
    IF v_done = 1 THEN LEAVE db_loop; END IF;

    -- A database is ready when TZ_Subunitati has the Access link and Unitati has the three source columns.
    SELECT COUNT(*) INTO v_ready
      FROM information_schema.COLUMNS
     WHERE TABLE_SCHEMA = v_db
       AND ((TABLE_NAME = 'TZ_Subunitati' AND COLUMN_NAME = 'IdUnitateAccess')
         OR (TABLE_NAME = 'Unitati' AND COLUMN_NAME IN ('CodProgram', 'An', 'Proiect')));

    IF v_ready < 4 THEN
      INSERT INTO tmp_subunit_report (Baza, Problema)
      VALUES (v_db, 'Baza sarita: schema veche (lipseste TZ_Subunitati sau o coloana)');
    ELSE
      SET @sql = CONCAT('ALTER TABLE `', v_db, '`.`TZ_Subunitati` ',
        'ADD COLUMN IF NOT EXISTS `CodProgram` varchar(10) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NULL DEFAULT NULL AFTER `SursaSector`, ',
        'ADD COLUMN IF NOT EXISTS `An` int(4) NULL DEFAULT NULL AFTER `CodProgram`, ',
        'ADD COLUMN IF NOT EXISTS `Proiect` tinyint(1) NOT NULL DEFAULT 0 AFTER `An`');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('UPDATE `', v_db, '`.`TZ_Subunitati` s JOIN `', v_db, '`.`Unitati` u ON u.IdUnitate = s.IdUnitateAccess ',
        'SET s.CodProgram = NULLIF(TRIM(u.CodProgram), ''''), s.An = u.An, s.Proiect = u.Proiect');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, Denumire, SursaSector, CodProgram, Detaliu) ',
        'SELECT ', QUOTE(v_db), ', ''Unitate fara subunitate'', u.IdUnitate, u.Detalii, u.SursaSector, u.CodProgram, ',
        'CONCAT(''an '', u.An, ''; ascunsa '', u.Ascuns, ''; capitole: '', COALESCE((SELECT GROUP_CONCAT(DISTINCT c.Capitol) FROM `', v_db, '`.`Clasificatii` c WHERE c.IdUnitate = u.IdUnitate), ''niciunul'')) ',
        'FROM `', v_db, '`.`Unitati` u WHERE NOT EXISTS (SELECT 1 FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.IdUnitateAccess = u.IdUnitate)');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, IdSubunitate, Denumire, SursaSector, CodProgram) ',
        'SELECT ', QUOTE(v_db), ', ''Subunitate fara unitate'', s.IdUnitateAccess, s.IdSubunitate, s.Denumire, s.SursaSector, s.CodProgram ',
        'FROM `', v_db, '`.`TZ_Subunitati` s LEFT JOIN `', v_db, '`.`Unitati` u ON u.IdUnitate = s.IdUnitateAccess WHERE u.IdUnitate IS NULL');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, IdSubunitate, Denumire, SursaSector, CodProgram, Detaliu) ',
        'SELECT ', QUOTE(v_db), ', ''Sursa diferita intre subunitate si unitate'', u.IdUnitate, s.IdSubunitate, s.Denumire, s.SursaSector, s.CodProgram, ',
        'CONCAT(''in Unitati: '', u.SursaSector) ',
        'FROM `', v_db, '`.`TZ_Subunitati` s JOIN `', v_db, '`.`Unitati` u ON u.IdUnitate = s.IdUnitateAccess WHERE s.SursaSector <> u.SursaSector');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

      SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, IdSubunitate, Denumire, SursaSector, CodProgram) ',
        'SELECT ', QUOTE(v_db), ', ''Program gol sau altul decat regula'', s.IdUnitateAccess, s.IdSubunitate, s.Denumire, s.SursaSector, s.CodProgram ',
        'FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.CodProgram IS NULL OR s.CodProgram <> IF(LEFT(s.SursaSector, 2) = ''01'', ''0000002510'', ''0000000000'')');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    END IF;
  END LOOP;
  CLOSE cur;
END$$

DELIMITER ;

CALL proc_tmp_subunit_program();
DROP PROCEDURE proc_tmp_subunit_program;

-- Part 2. In DefaProgram the column `Sursa` holds the sector ('01') and `Sectorul` the letter ('A').
INSERT INTO `AVACONT_COMUN`.`DefaProgram` (`ID`, `Program`, `Sursa`, `Sectorul`)
SELECT m.MaxId + ROW_NUMBER() OVER (ORDER BY d.SursaSector), '0000002510', d.Sursa, d.Sectorul
  FROM `AVACONT_COMUN`.`DefaSursaSector` d
 CROSS JOIN (SELECT COALESCE(MAX(ID), 0) AS MaxId FROM `AVACONT_COMUN`.`DefaProgram`) m
 WHERE d.Sursa = '01'
   AND NOT EXISTS (SELECT 1 FROM `AVACONT_COMUN`.`DefaProgram` p WHERE p.Sursa = d.Sursa AND p.Sectorul = d.Sectorul);

SELECT * FROM tmp_subunit_report ORDER BY Baza, Problema, IdUnitate;
