-- =====================================================================================
-- ONE-TIME QUERY  SC01_13_01_persoane_oras        (slice SC01-13)
--
-- Run it ONCE with KBotAdmin, page <Interogari unice>, TARGET <TOATE BAZELE> (table names are NOT qualified).
-- BEFORE publishing the server of SC01-13 (the month of «Transport cadre» now reads Persoane.Oras).
--
-- WHAT IT DOES, on each database: adds Persoane.Oras, the city of the identity card, apart from the address.
-- The column is optional (NULL for the people already there). A second run changes nothing.
-- AFTER IT: on the databases that have the journal triggers, open KBotAdmin <Triggere> and apply the one of Persoane,
-- so the new column is journaled too.
-- =====================================================================================

ALTER TABLE Persoane
  ADD COLUMN IF NOT EXISTS `Oras` varchar(100) NULL DEFAULT NULL COMMENT 'City of the identity card (SC01-13)' AFTER `Adresa`;
