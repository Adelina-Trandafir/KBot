-- SUPERSEDED by SC01_04_02_unitate.sql (slice SC01-04). DO NOT RUN.
-- SLICE-SC01-02. Rulați în baza AVACONT a fiecărei instituții care folosește modulul.
CREATE TABLE IF NOT EXISTS NavetaCadre_Luni (
    IdSubunitate INT NOT NULL,
    Luna DATE NOT NULL,
    Versiune INT UNSIGNED NOT NULL DEFAULT 0,
    Inchisa TINYINT(1) NOT NULL DEFAULT 0,
    HotarareCA VARCHAR(200) NOT NULL DEFAULT '',
    DateJson JSON NOT NULL,
    PRIMARY KEY (IdSubunitate, Luna)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
