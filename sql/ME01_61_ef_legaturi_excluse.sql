-- SLICE-ME01-61: the e-invoice links that the operator left out of the migration.
-- To run by hand on AVACONT_SURSA, then propagate with the schema sync to the unit databases (the table lives next to EF_PrimiteOperatii).
--
-- One accounting evidence operation may be linked in Access (EFT_O) to several received e-invoices. K-BOT keeps ONE link per evidence
-- operation. In the AVC.Migrator window «Legaturi e-factura» the operator chooses the invoice that stays; every other EFT_O row of that
-- operation is recorded here. The e-invoice step then leaves those rows out (EF_PrimiteOperatii does not get them) and says so in the report.
-- Access is never changed. A row here is a decision of the operator: removing it brings the link back at the next migration.
CREATE TABLE IF NOT EXISTS `EF_PrimiteOperatiiExcluse` (
  `IdOperatiePrimita` int(11) NOT NULL COMMENT 'Access EFT_O.IDEFTO, the same key EF_PrimiteOperatii.IdOperatiePrimita would have had',
  `IdUnitate` int(11) NOT NULL COMMENT 'Unitati.IdUnitate of the unit the operation belongs to',
  `IdOperatieAccess` int(11) NOT NULL COMMENT 'Access Oper.IdOperatie of the evidence operation (not a foreign key: the operation is not migrated yet when the choice is made)',
  `IdPrimitaAccess` int(11) NOT NULL COMMENT 'Access EFT.IDEFT of the invoice left out (not a foreign key: the invoice may be migrated later)',
  `Descriere` varchar(1000) NOT NULL COMMENT 'The sentence the operator read when choosing: invoice, supplier, amount, operation',
  `Operator` varchar(255) DEFAULT NULL COMMENT 'Windows user that made the choice',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp() COMMENT 'When the choice was made',
  `UpdatedAt` datetime DEFAULT NULL ON UPDATE current_timestamp() COMMENT 'When the choice was last changed (NULL = not changed since it was made)',
  PRIMARY KEY (`IdOperatiePrimita`),
  KEY `IX_EF_PrimiteOperatiiExcluse_Unitate` (`IdUnitate`, `IdOperatieAccess`),
  CONSTRAINT `FK_EF_PrimiteOperatiiExcluse_Unitate` FOREIGN KEY (`IdUnitate`) REFERENCES `Unitati` (`IdUnitate`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci ROW_FORMAT=DYNAMIC;
