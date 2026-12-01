# SLICE-VM01-03 — Importul editurilor odată cu Manuale

27.11.2026. La cererea Adelinei, înregistrarea editurilor se face la **Migrează**, în aceeași tranzacție MariaDB cu documentele. Convertorul scrie markerul Manuale în Access și pregătește nomenclatorul local. VRC.Migrator 0.3.23.0 refolosește `VrcPartnerStore` pentru fișierele marcate, cu codurile interne și denumirile din `Furnizori`. Raportul listează editurile preluate. Scriptul SQL separat din VM01-02 este retras din flux.

Sursa-sector se alege din markerul opțional `--ss`, din sectorul unic al bazei sau prin denumirea exactă a subunității. O asociere ambiguă oprește migrarea. Tabela `Parteneri` trebuie să fie InnoDB pentru rollback împreună cu documentele.

Fișiere proprii în VRC.Manuale — proiectul VB, `Program.vb`, `ManualeConversion.vb`, `ManualePublishers.vb` și README. Fișiere proprii în VRC.Migrator — proiectul VB, `VrcManualeSource.vb`, `VrcManualePartnerImport.vb`, `VrcPartnerStore.vb`, `VrcRunner.vb`, `VrcRun.vb`, `VrcWriter.vb`, `VrcMigratorForm.vb` și README. Acest jurnal documentează revizia.

Ambele proiecte au fost compilate în Release, fiecare cu 0 erori și 0 avertismente. Conversia și transferul rămân nerulate pentru această revizie.
