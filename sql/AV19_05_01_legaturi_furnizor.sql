-- =====================================================================================
-- ONE-TIME QUERY  AV19_05_01_legaturi_furnizor        (slice AV19-05)
--
-- NOT run by hand: KBotAdmin, page <Interogari unice>, name `AV19_05_01_legaturi_furnizor`, <Vezi (nu executa)> and
-- then <Executa>. THE TARGET is the database chosen in the tree on the left: one database or <TOATE BAZELE>. The server
-- runs it on AVACONT_SURSA first, then on the target, each in its own database (table names are NOT qualified).
--
-- BEFORE it: sql/AV19_02_01_comun.sql (AVACONT_COMUN.Furnizori) and the «Pregatire furnizori» step of AVC.Migrator on
-- the database (every link needs its supplier). Run it TOGETHER with the publish of the AV19-05 server: the server
-- published before does not know the column.
--
-- WHAT IT DOES: the link of a supplier with an angajament (Parteneri_Angajamente) belongs to the supplier of
-- AVACONT_COMUN.Furnizori (IdFurnizor, found by the fiscal code, leading zeros ignored), not to a fiscal code text any
-- more. CodFiscal stays as a column, without the unique key: unique is (IdFurnizor, CodAng).
--
-- WHEN IT STOPS: the error <Duplicate entry '...'> names a link without a supplier (the code is not in Furnizori:
-- run «Pregatire furnizori», or delete the link with «Curatare parteneri») or, at the end, two links that are the same
-- supplier and the same angajament written with another fiscal code. Nothing is changed in the second case; in the
-- first case only the new column and the supplier of the links found so far are written (safe to run again).
-- =====================================================================================

ALTER TABLE Parteneri_Angajamente
  ADD COLUMN IF NOT EXISTS `IdFurnizor` int(11) NULL DEFAULT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, the supplier the link belongs to' AFTER `IdLegAng`;

UPDATE Parteneri_Angajamente L
  JOIN AVACONT_COMUN.Furnizori F
    ON L.CodFiscal REGEXP '^[0-9]+$' AND F.CodFiscal = TRIM(LEADING '0' FROM L.CodFiscal)
   SET L.IdFurnizor = F.IdFurnizor
 WHERE L.IdFurnizor IS NULL;

DROP TEMPORARY TABLE IF EXISTS av19_stop;

CREATE TEMPORARY TABLE av19_stop (Motiv varchar(180) NOT NULL PRIMARY KEY) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;

-- Each bad row is inserted twice, so the first one raises <Duplicate entry> with its description.
INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Legatura fara furnizor: IdLegAng ', L.IdLegAng, ', cod fiscal ', L.CodFiscal, ', angajament ', L.CodAng), 180)
  FROM Parteneri_Angajamente L
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 WHERE L.IdFurnizor IS NULL
 ORDER BY L.IdLegAng, d.n;

INSERT INTO av19_stop (Motiv)
SELECT LEFT(CONCAT('Aceeasi legatura de doua ori: furnizor ', x.IdFurnizor, ', angajament ', x.CodAng), 180)
  FROM (SELECT IdFurnizor, CodAng FROM Parteneri_Angajamente GROUP BY IdFurnizor, CodAng HAVING COUNT(*) > 1) x
 CROSS JOIN (SELECT 1 AS n UNION ALL SELECT 2) d
 ORDER BY x.IdFurnizor, x.CodAng, d.n;

DROP TEMPORARY TABLE av19_stop;

ALTER TABLE Parteneri_Angajamente
  MODIFY COLUMN `IdFurnizor` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, the supplier the link belongs to',
  DROP INDEX IF EXISTS `UQ_Parteneri_Angajamente_CodFiscal_CodAng`,
  ADD UNIQUE INDEX IF NOT EXISTS `UQ_Parteneri_Angajamente_IdFurnizor_CodAng`(`IdFurnizor` ASC, `CodAng` ASC) USING BTREE,
  ADD INDEX IF NOT EXISTS `IX_Parteneri_Angajamente_CodFiscal`(`CodFiscal` ASC) USING BTREE;

-- A supplier that has links in a unit cannot be deleted (RESTRICT).
ALTER TABLE Parteneri_Angajamente
  ADD CONSTRAINT `Parteneri_Angajamente__Furnizori` FOREIGN KEY IF NOT EXISTS (`IdFurnizor`)
  REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE;
