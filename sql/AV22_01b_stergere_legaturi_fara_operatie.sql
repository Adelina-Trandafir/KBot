-- AV22-01b: deletes the links of the received invoices (EF_PrimiteOperatii, the old EFT_O) that have NO operation in TZ_Oper (operator, 03.12.2026).
-- For KBotAdmin, page «Interogari unice», with «TOATE BAZELE» chosen in the tree on the left (it runs on AVACONT_SURSA first, then on every unit).
-- Do «Vezi (nu executa)» first. Each database answers «OK (N randuri)»: N = the links deleted there. A database without TZ_Oper or EF_PrimiteOperatii
-- ends with «ESUAT» (nothing deleted there, not marked as run) and the others go on.
-- Use a NAME that was never used for another text (the first version of this file, name AV22_01b..., deleted nothing and is marked as run everywhere).
--
-- WHEN A LINK HAS ITS OPERATION (it stays), by exact keys, no guessing:
--   * a link that came from Access (IdOperatieAccess filled): IdOperatie is the IdOper of a TZ_Oper row that carries the SAME Access number (IdOperatieAccess);
--   * a link made in K-BOT (IdOperatieAccess empty): IdOperatie is the IdOper of an operation made in K-BOT (TZ_Oper.UN filled; the migrator leaves UN empty).
-- EVERYTHING ELSE GOES: IdOperatie = 0, an IdOper that does not exist, and the OLD COPIES written before sql/00EF_66. Those have IdOperatieAccess empty and hold in
-- IdOperatie the number Access gave the operation (checked 03.12.2026 on one database: 381 rows, all like that). Matching them on IdOper alone would be wrong: on a
-- database that has operations such a number can equal the IdOper of ANOTHER operation by chance, and the link would stay pointing at it.
-- Nothing is lost for good: the step «E-Factura» of AVC.Migrator rewrites the links of Access on every run (after the step «Operatii»).
-- Look first, in your SQL client, at sql/AV22_01a_verificare_primite_operatii.sql (part 1c: how many links this would delete in a database).
-- Run it BEFORE sql/AV22_01_primite_operatii_fk.sql reaches the units, so the new keys find no row without its operation.
DELETE e
  FROM `EF_PrimiteOperatii` e
  LEFT JOIN `TZ_Oper` o ON o.`IdOper` = e.`IdOperatie`
   AND ((e.`IdOperatieAccess` IS NOT NULL AND o.`IdOperatieAccess` = e.`IdOperatieAccess`)
     OR (e.`IdOperatieAccess` IS NULL AND o.`UN` IS NOT NULL))
 WHERE o.`IdOper` IS NULL;
