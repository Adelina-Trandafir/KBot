-- =====================================================================================
-- Slice EXT0-01 -- the ORIGINAL PDF of a bank statement (the signed SNM file) kept in the unit database,
-- so that any computer can open and print it.
--
--   FX_Extrase_PDF  one row per statement file (FX_Extrase_F): the bytes exactly as FOREXE sent them.
--                   The signature is computed over these bytes: the file is never rewritten.
--
-- Written by: PUT /api/forexe/extrase/pdf/<idexf>, right after the import, ONLY for the statements that
-- import has just written. Statements imported before this table exists stay without a row.
-- Read by: GET /api/forexe/extrase/pdf/<idexf> and GET /api/forexe/extrase/lista (the Sha256 only).
--
-- The column names NumeFisier / Dimensiune / Sha256 / Continut / DataModif are the ones of FX_ORD_PDF,
-- because the same server code writes and reads both (routes/forexe/pdf.py).
--
-- «Interogare pe SURSA» in KBotAdmin (structure only). Safe to run twice (IF NOT EXISTS). Until it is
-- applied the upload answers with the name of this file; the import itself works as before.
-- =====================================================================================

CREATE TABLE IF NOT EXISTS `FX_Extrase_PDF` (
  `IDEXPDF`    int(11)      NOT NULL AUTO_INCREMENT,
  `IDEXF`      int(11)      NOT NULL,
  `NumeFisier` varchar(255) NOT NULL,
  `Dimensiune` int(11)      NOT NULL,
  `Sha256`     char(64)     NOT NULL,
  `Continut`   mediumblob   NOT NULL,
  `DataModif`  datetime     NULL DEFAULT NULL,
  `CreatedAt`  datetime     NULL DEFAULT current_timestamp(),
  `UpdatedAt`  datetime     NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`IDEXPDF`) USING BTREE,
  UNIQUE INDEX `UQ_FX_Extrase_PDF_IDEXF` (`IDEXF` ASC) USING BTREE,
  CONSTRAINT `FK_FX_Extrase_PDF_F` FOREIGN KEY (`IDEXF`) REFERENCES `FX_Extrase_F` (`IDEXF`)
) ENGINE = InnoDB CHARACTER SET = utf8mb3 COLLATE = utf8mb3_general_ci ROW_FORMAT = Dynamic;
