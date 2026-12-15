-- =====================================================================================
-- ONE-TIME QUERY  SC01_12_01_zile_libere_comun        (slice SC01-12)
--
-- Target: AVACONT_COMUN only (the table name is qualified). NOT for <Interogare pe SURSA> and NOT for <TOATE BAZELE>.
-- Run it ONCE, BEFORE publishing the server of this slice.
--
-- WHAT IT DOES: makes the table of legal holidays, filled by «Descarca zile libere» (Transport cadre, Nomenclatoare).
-- AFTER IT: the service account needs SELECT, INSERT, UPDATE and DELETE on AVACONT_COMUN.ZileLibere.
-- =====================================================================================

CREATE TABLE AVACONT_COMUN.ZileLibere (
  `Data` date NOT NULL,
  `Denumire` varchar(255) NOT NULL,
  `CreatedAt` datetime NULL DEFAULT current_timestamp(),
  `UpdatedAt` datetime NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`Data`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb3 COLLATE = utf8mb3_general_ci;
