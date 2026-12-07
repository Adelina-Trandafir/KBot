-- =====================================================================================
-- AV02-01b / AV01-18 -- DELETES WHAT AVC.Migrator WROTE for the operations and the templates, so the migration can be run again from a clean state.
-- RUN THIS ON THE DATABASE THE MIGRATOR WROTE TO (e.g. `000_DEMO`; select it first). NOT on `AVACONT_SURSA`: that one holds no data.
-- It covers the same templates as AV01_18b (that script is not needed as well).
--
-- WHAT GOES
--   operations   TZ_Debit, TZ_Credit, TZ_Oper (rows with IdOperatieAccess), TZ_Documente (rows with IdDocumentAccess, once no operation is left under them),
--                TZ_NoteC (rows with UN = NULL = not made in K-BOT, once no document is left under them)
--   templates    Sablon_OperatiiLinie + Sablon_Operatii and Sablon_SalariiLinie + Sablon_Salarii: ALL rows, except an operation template that an
--                operation still points at (TZ_Oper.IdSablon, RESTRICT); those stay and the last check shows how many.
-- WHAT STAYS    everything made in K-BOT (notes, documents and operations with their own numbers), journals, chart of accounts, partners, classifications, subunits.
--
-- The deletion runs in ONE transaction; no statement here can stop on a key (each one leaves out what is still pointed at).
--
-- THE LINKS OF THE INVOICES (EF_PrimiteOperatii.IdOperatie): since AV22-01 it is a foreign key to TZ_Oper (RESTRICT), so an operation that a link points at cannot be deleted.
-- Step 2a therefore deletes FIRST the links that came from Access (IdOperatieAccess filled); the step «E-Factura» of the migrator writes them again, with the new operation
-- numbers, after the step «Operatii». Links made in K-BOT (IdOperatieAccess NULL) are never touched, and an operation they point at stays.
-- =====================================================================================

-- 0. What is there now (read only).
SELECT (SELECT COUNT(*) FROM `TZ_NoteC`)                                         AS Note,
       (SELECT COUNT(*) FROM `TZ_NoteC` WHERE `UN` IS NULL)                      AS NoteMigrate,
       (SELECT COUNT(*) FROM `TZ_Documente`)                                     AS Documente,
       (SELECT COUNT(*) FROM `TZ_Documente` WHERE `IdDocumentAccess` IS NOT NULL) AS DocumenteMigrate,
       (SELECT COUNT(*) FROM `TZ_Oper`)                                          AS Operatii,
       (SELECT COUNT(*) FROM `TZ_Oper` WHERE `IdOperatieAccess` IS NOT NULL)     AS OperatiiMigrate,
       (SELECT COUNT(*) FROM `TZ_Oper` WHERE `IdSablon` IS NOT NULL)             AS OperatiiCuSablon,
       (SELECT COUNT(*) FROM `Sablon_Operatii`)                                AS SabloaneOperatii,
       (SELECT COUNT(*) FROM `Sablon_Salarii`)                                 AS SabloaneSalarii;

-- 2. The deletion, all or nothing.
START TRANSACTION;

-- 2a. The links of the invoices that came from Access go first (the foreign key from EF_PrimiteOperatii to TZ_Oper). Leave this line out on a database without the table.
DELETE FROM `EF_PrimiteOperatii` WHERE `IdOperatieAccess` IS NOT NULL;

DELETE FROM `TZ_Debit`  WHERE `IdOper` IN (SELECT `IdOper` FROM `TZ_Oper` WHERE `IdOperatieAccess` IS NOT NULL);
DELETE FROM `TZ_Credit` WHERE `IdOper` IN (SELECT `IdOper` FROM `TZ_Oper` WHERE `IdOperatieAccess` IS NOT NULL);
DELETE FROM `TZ_Oper`   WHERE `IdOperatieAccess` IS NOT NULL;
DELETE FROM `TZ_Documente` WHERE `IdDocumentAccess` IS NOT NULL AND `IdDocument` NOT IN (SELECT `IdDocument` FROM `TZ_Oper`);
DELETE FROM `TZ_NoteC`  WHERE `UN` IS NULL AND `IdNota` NOT IN (SELECT `IdNota` FROM `TZ_Documente`);

-- The operation templates an operation still points at stay; everything else goes (lines first).
DELETE FROM `Sablon_OperatiiLinie` WHERE `IdSablon` NOT IN (SELECT `IdSablon` FROM `TZ_Oper` WHERE `IdSablon` IS NOT NULL);
DELETE FROM `Sablon_Operatii`      WHERE `IdSablon` NOT IN (SELECT `IdSablon` FROM `TZ_Oper` WHERE `IdSablon` IS NOT NULL);
DELETE FROM `Sablon_SalariiLinie`;
DELETE FROM `Sablon_Salarii`;

COMMIT;

-- 3. The numbers start again (MariaDB keeps a number above the highest row that is left, so this is safe when K-BOT rows remain).
ALTER TABLE `TZ_Credit`  AUTO_INCREMENT = 1;
ALTER TABLE `TZ_Debit`   AUTO_INCREMENT = 1;
ALTER TABLE `TZ_Oper`    AUTO_INCREMENT = 1;
ALTER TABLE `TZ_Documente` AUTO_INCREMENT = 1;
ALTER TABLE `TZ_NoteC`   AUTO_INCREMENT = 1;
ALTER TABLE `Sablon_OperatiiLinie` AUTO_INCREMENT = 1;
ALTER TABLE `Sablon_Operatii`      AUTO_INCREMENT = 1;
ALTER TABLE `Sablon_SalariiLinie`  AUTO_INCREMENT = 1;
ALTER TABLE `Sablon_Salarii`       AUTO_INCREMENT = 1;

-- 4. What is left (read only). On a database with no K-BOT rows every figure is 0.
SELECT (SELECT COUNT(*) FROM `TZ_NoteC`)           AS Note,
       (SELECT COUNT(*) FROM `TZ_Documente`)       AS Documente,
       (SELECT COUNT(*) FROM `TZ_Oper`)            AS Operatii,
       (SELECT COUNT(*) FROM `TZ_Debit`)           AS Debit,
       (SELECT COUNT(*) FROM `TZ_Credit`)          AS Credit,
       (SELECT COUNT(*) FROM `Sablon_Operatii`)  AS SabloaneOperatii,
       (SELECT COUNT(*) FROM `Sablon_Salarii`)   AS SabloaneSalarii;
