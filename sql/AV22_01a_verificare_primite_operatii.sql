-- AV22-01a: the check BEFORE the foreign keys of sql/AV22_01_primite_operatii_fk.sql reach a unit database. READ ONLY: it deletes nothing (the deletion is sql/AV22_01b_...).
-- Run it in your own SQL client, on the unit database that has operations (KBotAdmin runs a query but does not show its rows).
-- It holds SEVERAL separate SELECTs (1, 1c, 2): many clients show only the last result or only the selected text, so run each one on its own (select it, then execute).
-- Each number must be 0, otherwise the sync cannot create that key in this unit: it reports the key as postponed and names the rows.

-- 1. Rows that would stop a key.
SELECT 'IdOperatie = 0 (old copy, written before the operations)' AS Ce, COUNT(*) AS Randuri FROM `EF_PrimiteOperatii` WHERE `IdOperatie` = 0
UNION ALL
SELECT 'IdOperatie not in TZ_Oper', COUNT(*) FROM `EF_PrimiteOperatii` e LEFT JOIN `TZ_Oper` o ON o.`IdOper` = e.`IdOperatie` WHERE e.`IdOperatie` <> 0 AND o.`IdOper` IS NULL
UNION ALL
SELECT 'IdClsf not in Clasificatii', COUNT(*) FROM `EF_PrimiteOperatii` e LEFT JOIN `Clasificatii` c ON c.`IDClsf` = e.`IdClsf` WHERE e.`IdClsf` IS NOT NULL AND c.`IDClsf` IS NULL
UNION ALL
SELECT 'IdUnitate not in Unitati', COUNT(*) FROM `EF_PrimiteOperatii` e LEFT JOIN `Unitati` u ON u.`IdUnitate` = e.`IdUnitate` WHERE e.`IdUnitate` IS NOT NULL AND u.`IdUnitate` IS NULL
UNION ALL
SELECT 'TZ_Oper.IdClsf not in Clasificatii', COUNT(*) FROM `TZ_Oper` o LEFT JOIN `Clasificatii` c ON c.`IDClsf` = o.`IdClsf` WHERE o.`IdClsf` IS NOT NULL AND c.`IDClsf` IS NULL
UNION ALL
SELECT 'Clasificatii.IdUnitate not in Unitati', COUNT(*) FROM `Clasificatii` c LEFT JOIN `Unitati` u ON u.`IdUnitate` = c.`IdUnitate` WHERE c.`IdUnitate` IS NOT NULL AND u.`IdUnitate` IS NULL;

-- 1c. What sql/AV22_01b_stergere_legaturi_fara_operatie.sql would delete in this database: the links WITHOUT their operation, by the same exact keys.
-- Grouped, so you see the cases: FaraNrAccess = 1 is an old copy or a K-BOT link; ExistaIdOper = 1 with FaraNrAccess = 1 is an old Access number that equals an IdOper
-- by chance (or a link to a migrated operation) and goes too.
SELECT (e.`IdOperatieAccess` IS NULL) AS FaraNrAccess, (e.`IdOperatie` = 0) AS OperatieZero, (x.`IdOper` IS NOT NULL) AS ExistaIdOper, COUNT(*) AS Randuri
  FROM `EF_PrimiteOperatii` e
  LEFT JOIN `TZ_Oper` o ON o.`IdOper` = e.`IdOperatie`
   AND ((e.`IdOperatieAccess` IS NOT NULL AND o.`IdOperatieAccess` = e.`IdOperatieAccess`)
     OR (e.`IdOperatieAccess` IS NULL AND o.`UN` IS NOT NULL))
  LEFT JOIN `TZ_Oper` x ON x.`IdOper` = e.`IdOperatie`
 WHERE o.`IdOper` IS NULL
 GROUP BY 1, 2, 3;

-- 2. AFTER the sync: the keys as they are now.
SELECT `TABLE_NAME`, `CONSTRAINT_NAME`, `REFERENCED_TABLE_NAME`, `UPDATE_RULE`, `DELETE_RULE`
  FROM `information_schema`.`REFERENTIAL_CONSTRAINTS`
 WHERE `CONSTRAINT_SCHEMA` = DATABASE()
   AND `CONSTRAINT_NAME` IN ('FK_EF_PrimiteOperatii_Operatie', 'FK_EF_PrimiteOperatii_Clsf', 'FK_EF_PrimiteOperatii_Unitate', 'TZ_Oper__Clsf', 'Clasificatii__Unitati');
