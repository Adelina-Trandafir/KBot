-- =====================================================================================
-- ONE-TIME QUERY  AV20_15_01_redenumire_burse        (slice AV20-15)
--
-- Run it with KBotAdmin, page <Interogari unice>, TARGET <TOATE BAZELE> (AVACONT_SURSA first, then each unit; table names are
-- NOT qualified). NOT through <Sincronizeaza unitatile> (schema_sync): the sync compares structures and cannot know this is a
-- rename, so the rows would not follow.
--
-- WHAT IT DOES, on each database: renames the five scholarship tables, so that KBotAdmin shows them as their own group.
--       TZ_BurseLuni   ->  Burse_Luni
--       TZ_BurseBanci  ->  Burse_Banci
--       TZ_BurseCopii  ->  Burse_Copii
--       TZ_BurseOper   ->  Burse_Oper
--       TZ_BurseOpuri  ->  Burse_Opuri
--   The rows, the indexes and the foreign keys stay with their table. The NAMES of the indexes and of the foreign keys keep
--   the old text (UK_TZ_BurseLuni_Access, TZ_BurseOper__Oper, ...): only the tables are renamed.
--
-- PUBLISH TOGETHER with the server files of the slice: the old names stop working the moment this runs, and the new files do
-- not work before it. That also covers deleting any operation or payment (NoteC_scriere.py, NoteC_plati.py).
-- SAFE TO RUN AGAIN: a table already renamed is skipped (IF EXISTS). If BOTH the old and the new name exist on a database,
-- the statement fails there and nothing is overwritten.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply them again.
-- =====================================================================================

RENAME TABLE IF EXISTS
  TZ_BurseLuni  TO Burse_Luni,
  TZ_BurseBanci TO Burse_Banci,
  TZ_BurseCopii TO Burse_Copii,
  TZ_BurseOper  TO Burse_Oper,
  TZ_BurseOpuri TO Burse_Opuri;
