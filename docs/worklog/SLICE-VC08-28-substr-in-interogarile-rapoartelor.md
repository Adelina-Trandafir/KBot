# SLICE-VC08-28 — Orice funcție SQL în sursele rapoartelor

16.12.2026

O sursă de raport care folosea `SUBSTR` (sau `TRIM`, `LENGTH`, `DATE_FORMAT`...) era respinsă cu «Funcție SQL nepermisă». La cererea Adelinei («doar eu folosesc kbotadmin»), lista funcțiilor permise a fost scoasă: orice funcție trece. Definițiile se salvează numai prin comenzile de admin. Trec deci și `LOAD_FILE` (citește fișiere de pe server, dacă userul bazei are dreptul FILE), `SLEEP`, `BENCHMARK`, `GET_LOCK`, iar raportul rulează la orice utilizator care îl generează.

- `EXTRACT(... FROM ...)`, `TRIM(... FROM ...)`, `SUBSTRING(... FROM ...)`: acel `FROM` nu mai e citit ca tabel. Un subselect pus acolo este verificat ca oricare altul.
- `INSERT(` și `REPLACE(` (funcții de text) trec; cuvintele fără paranteză rămân refuzate.
- Rămân: numai `SELECT`, numai tabelele permise prin `{{TABLE:...}}`, fără `;`, comentarii sau cuvinte de modificare (`FOR` inclusiv, deci forma `SUBSTRING(x FROM 1 FOR 2)` nu trece; cu virgulă trece).

Fișiere modificate

- `PYTHON/routes/vercon/report_query.py`
- `VERCON/VERCON_STATUS.md`
- `implementare_vercon_v2.md`
- Acest worklog

Verificare: nimic rulat. `report_query.py` trebuie copiat de mână pe server.

Editorul sursei (pagina «Rapoarte VERCON» din KBotAdmin) este `KBotSqlBox`, același ca în celelalte pagini; lista lui de funcții colorate (SLICE-ME23-09) a fost completată.
