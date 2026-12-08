-- Run by hand in Navicat, after the first script. Creates the missing subunits from Unitati in every unit database.
-- The chapter is the first one of the unit's classifications; a unit with no classification is listed in the report.
-- The denomination becomes unique together with the source (same name on two sources is allowed), the chapter may repeat.
-- Safe to run again: a unit that already has a subunit is left alone.

USE `AVACONT_COMUN`;

DROP TEMPORARY TABLE IF EXISTS tmp_subunit_report;
CREATE TEMPORARY TABLE tmp_subunit_report (
  Baza        varchar(64),
  Problema    varchar(100),
  IdUnitate   int,
  Denumire    varchar(255),
  SursaSector varchar(10),
  Detaliu     varchar(1000)
) DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;

DROP PROCEDURE IF EXISTS proc_tmp_subunit_create;

DELIMITER $$

CREATE PROCEDURE proc_tmp_subunit_create()
BEGIN
  DECLARE v_done int DEFAULT 0;
  DECLARE v_db varchar(64);
  DECLARE cur CURSOR FOR
    SELECT TABLE_SCHEMA
      FROM information_schema.COLUMNS
     WHERE TABLE_NAME = 'TZ_Subunitati' AND COLUMN_NAME = 'CodProgram'
     ORDER BY TABLE_SCHEMA;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = 1;

  OPEN cur;
  db_loop: LOOP
    SET v_done = 0;
    FETCH cur INTO v_db;
    IF v_done = 1 THEN LEAVE db_loop; END IF;

    SET @sql = CONCAT('CREATE UNIQUE INDEX IF NOT EXISTS `UK_TZ_Subunitati_Denumire_Sursa` ON `', v_db, '`.`TZ_Subunitati` (`Denumire`, `SursaSector`)');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

    SET @sql = CONCAT('ALTER TABLE `', v_db, '`.`TZ_Subunitati` ',
      'DROP INDEX IF EXISTS `UK_TZ_Subunitati_Denumire`, ',
      'DROP INDEX IF EXISTS `UK_TZ_Subunitati_Capitol`, ',
      'ADD INDEX IF NOT EXISTS `IX_TZ_Subunitati_Capitol` (`Capitol`)');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

    SET @sql = CONCAT('INSERT INTO `', v_db, '`.`TZ_Subunitati` ',
      '(`Denumire`, `Capitol`, `SursaSector`, `CodProgram`, `An`, `Proiect`, `Implicita`, `Activ`, `IdUnitateAccess`) ',
      'SELECT u.Detalii, c.Capitol, u.SursaSector, NULLIF(TRIM(u.CodProgram), ''''), u.An, u.Proiect, 0, IF(u.Ascuns = 0, 1, 0), u.IdUnitate ',
      'FROM `', v_db, '`.`Unitati` u ',
      'JOIN (SELECT IdUnitate, MIN(Capitol) AS Capitol FROM `', v_db, '`.`Clasificatii` GROUP BY IdUnitate) c ',
      'ON c.IdUnitate = u.IdUnitate ',
      'WHERE NOT EXISTS (SELECT 1 FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.IdUnitateAccess = u.IdUnitate) ',
      'ORDER BY u.IdUnitate');
    PREPARE st FROM @sql; EXECUTE st;
    SET @created = ROW_COUNT();
    DEALLOCATE PREPARE st;

    -- Exactly one default subunit per database: the one with the lowest unit number, only when none is marked yet.
    SET @sql = CONCAT('SELECT COUNT(*) INTO @has_default FROM `', v_db, '`.`TZ_Subunitati` WHERE Implicita = 1');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    IF @has_default = 0 THEN
      SET @sql = CONCAT('UPDATE `', v_db, '`.`TZ_Subunitati` SET Implicita = 1 ORDER BY IdUnitateAccess LIMIT 1');
      PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
    END IF;

    IF @created > 0 THEN
      INSERT INTO tmp_subunit_report (Baza, Problema, Detaliu) VALUES (v_db, 'Subunitati create', @created);
    END IF;

    SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, Denumire, SursaSector) ',
      'SELECT ', QUOTE(v_db), ', ''NECREATA: nu are nicio clasificatie'', u.IdUnitate, u.Detalii, u.SursaSector ',
      'FROM `', v_db, '`.`Unitati` u WHERE NOT EXISTS (SELECT 1 FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.IdUnitateAccess = u.IdUnitate)');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;

    SET @sql = CONCAT('INSERT INTO tmp_subunit_report (Baza, Problema, IdUnitate, Denumire, SursaSector) ',
      'SELECT ', QUOTE(v_db), ', ''Marcata proiect'', s.IdUnitateAccess, s.Denumire, s.SursaSector ',
      'FROM `', v_db, '`.`TZ_Subunitati` s WHERE s.Proiect = 1');
    PREPARE st FROM @sql; EXECUTE st; DEALLOCATE PREPARE st;
  END LOOP;
  CLOSE cur;
END$$

DELIMITER ;

CALL proc_tmp_subunit_create();
DROP PROCEDURE proc_tmp_subunit_create;

SELECT * FROM tmp_subunit_report ORDER BY Baza, Problema, IdUnitate;
