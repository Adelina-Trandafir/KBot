-- =====================================================================================
-- ONE-TIME QUERY  0131_01_tip_salarii        (slice 0131-01)
--
-- Gives the type «Salarii» (IdTip = 1) to the angajamente that carry the old «Salarii» flag.
-- NOT run by hand. KBotAdmin, page «Interogari unice», name `0131_01_tip_salarii`, on every unit.
--
-- AFTER the structure: 0131_01_comun_tip_angajament.sql and 0131_01_sursa_idtip.sql (+ sync of the units).
--
-- The old flag lived in two places, on the angajament and on its document of fundamentare: either one counts.
-- Only rows with no type are touched, so it is SAFE TO RUN AGAIN. The old columns are not changed.
-- =====================================================================================

UPDATE FX_Angajamente a
   SET a.IdTip = 1
 WHERE a.IdTip IS NULL
   AND (a.Salarii = 1
        OR EXISTS (SELECT 1 FROM FX_DDF d WHERE d.CodAngajament = a.CodAngajament AND d.Salarii = 1));
