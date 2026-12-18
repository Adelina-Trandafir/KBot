# SLICE-ME01-64 - `$ssh`: catalogul SQL se verifica si se inregistreaza singur

18.12.2026. Publicarea se oprea cu «Fisierele urmatoare nu sunt inregistrate complet» pentru `admin_query.py`: catalogul SQL avea amprenta veche.
Catalogul nu se «rescaneaza» din KBOTADMIN; il actualizeaza agentul (`docs/rules/SQL_APLICATII_CATALOG.md`).

- `tools/Check-SqlCatalog.ps1 -Files @(...)`: aceeasi verificare ca `ApplicationSqlCatalogPublication.CheckBatch`; cod 1 + lista fisierelor, sau `CATALOG IN LOT: da/nu`.
- Skillul `ssh`: ruleaza scriptul inainte de inregistrare; la cod 1 opreste lotul si actualizeaza catalogul; la «da» adauga catalogul ca ultim fisier, in acelasi slice.
- Nerulat pe un lot real de inregistrare; catalogul de acum (admin_query.py) NU a fost actualizat in acest slice.
