-- AV19-05, file 2 of 3: the beneficiaries of a supplier's invoices (Parteneri_Beneficiari). Plan: docs/PLANS/PLAN_FURNIZORI.md (H28-H31).
-- STRUCTURE ONLY, ONLY on AVACONT_SURSA (KBotAdmin, <Interogare pe SURSA>), AFTER AV19_02_01_comun.sql, then the schema
-- sync of the structure to the unit databases (no destructive changes). Safe to run twice (IF NOT EXISTS).
--
-- Parteneri_Beneficiari: the supplier that issues the invoices (IdFurnizorEmitent) and a supplier that receives the payment
-- (IdFurnizorBeneficiar), for one unit database: the case of a garnishment, where the invoices are paid to another code. Valid for the
-- whole database (every subunit), each pair once. The angajament is not kept here. A supplier that has a row here cannot be deleted
-- (RESTRICT).

CREATE TABLE IF NOT EXISTS `AVACONT_SURSA`.`Parteneri_Beneficiari` (
  `IdLegBen` int(11) NOT NULL AUTO_INCREMENT,
  `IdFurnizorEmitent` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, issues the invoices',
  `IdFurnizorBeneficiar` int(11) NOT NULL COMMENT 'AV19-05: AVACONT_COMUN.Furnizori, receives the payment',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`IdLegBen`) USING BTREE,
  UNIQUE INDEX `UQ_Parteneri_Beneficiari_Pereche`(`IdFurnizorEmitent` ASC, `IdFurnizorBeneficiar` ASC) USING BTREE,
  INDEX `IX_Parteneri_Beneficiari_Beneficiar`(`IdFurnizorBeneficiar` ASC) USING BTREE,
  CONSTRAINT `Parteneri_Beneficiari__Emitent` FOREIGN KEY (`IdFurnizorEmitent`) REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `Parteneri_Beneficiari__Beneficiar` FOREIGN KEY (`IdFurnizorBeneficiar`) REFERENCES `AVACONT_COMUN`.`Furnizori` (`IdFurnizor`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;

-- To take it back on one database (before any row is written):
-- DROP TABLE `AVACONT_SURSA`.`Parteneri_Beneficiari`;
