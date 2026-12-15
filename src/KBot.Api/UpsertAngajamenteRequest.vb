Option Strict On
Imports System.Collections.Generic

' DTO-uri de wire pentru POST /api/forexe/angajamente/upsert.
' Numele proprietăților SUNT contractul JSON (JsonSerializer cu
' PropertyNamingPolicy=Nothing serializează as-is): db_name / rows / Cod /
' Descriere / Stare — trebuie să corespundă exact cheilor citite de ruta Python.
Public NotInheritable Class UpsertAngajamenteRequest
    Public Property db_name As String
    ' Felia 0057. False = upsert-ul dintotdeauna (inserare + reimprospatarea
    ' Descriere/Stare la duplicat). True = ruta lasa in pace codurile care exista deja
    ' si insereaza numai ce lipseste, apoi raspunde cu `inserate` / `existente`.
    ' Se serializeaza mereu, si cand e False: ruta trateaza cheia absenta ca False,
    ' deci corpul spune acelasi lucru fie ca o trimite fie ca nu, iar un corp complet
    ' se citeste mai usor intr-un jurnal de retea.
    Public Property doar_noi As Boolean
    Public Property rows As New List(Of AngajamentRow)()
End Class

Public NotInheritable Class AngajamentRow
    Public Property Cod As String
    Public Property Descriere As String
    Public Property Stare As String
End Class

' The 200 body of the `doar_noi` upsert (slice 0057). `inserate` / `existente` are exact:
' the route reads the existing codes inside the same transaction, so it can count them,
' unlike `rowcount`, which under ON DUPLICATE KEY counts 1 per insert and 2 per update and
' cannot be taken apart again. The flat upsert answers with `rowcount` instead and never
' with these two, so they stay Integer with a natural 0 default.
Public NotInheritable Class UpsertAngajamenteResponse
    Public Property status As String
    Public Property received As Integer
    Public Property candidates As Integer
    Public Property inserate As Integer
    Public Property existente As Integer
End Class

' Wire DTO for GET /api/forexe/angajamente (list view). Property names match the
' JSON keys the route returns (db_name / count / rows).
Public NotInheritable Class GetAngajamenteResponse
    Public Property db_name As String
    Public Property count As Integer
    Public Property rows As New List(Of GetAngajamenteRow)()
End Class

' Wire DTO for ONE row of GET /api/forexe/angajamente. Kept separate from
' AngajamentRow so the upsert keeps sending ONLY Cod/Descriere/Stare (its wire
' contract) — this DTO adds the read-only list fields. Property names ARE the JSON
' keys (JsonSerializer PropertyNamingPolicy=Nothing): Cod / Descriere / Stare /
' IDDF / Surse / Incarcat / Preluat / Ascuns / DataCreare. Surse is null
' for orphan angajamente.
'
' Salarii was dropped (deprecated; the new system does not use it). The route no
' longer returns the key. Both directions stay safe during a staggered rollout:
' System.Text.Json ignores an unknown key from an older server, and a missing key
' simply leaves the property unset — so client and server need not deploy together.
Public NotInheritable Class GetAngajamenteRow
    Public Property Cod As String
    Public Property Descriere As String
    Public Property Stare As String
    Public Property IDDF As Integer?
    Public Property Surse As String
    Public Property Incarcat As Boolean
    Public Property Preluat As Boolean
    Public Property Ascuns As Boolean
    Public Property DataCreare As Date?
End Class

' Wire DTO for GET /api/forexe/tree (MainForm tree, slice 0008). Same envelope as
' the list route (db_name / count / rows).
Public NotInheritable Class GetTreeResponse
    Public Property db_name As String
    Public Property count As Integer
    Public Property rows As New List(Of GetTreeRow)()
End Class

' Wire DTO for ONE row of GET /api/forexe/tree. Property names ARE the JSON keys
' (JsonSerializer PropertyNamingPolicy=Nothing) — they must match routes/forexe/
' tree.py exactly. Slice 0131: IdTip / TipAngajament replaced Salarii. Note AreOrd here vs AreORD on the POCO — the JSON key wins on the
' wire; ApiClient maps it across.
Public NotInheritable Class GetTreeRow
    Public Property CodAngajament As String
    Public Property IDDF As Long?
    Public Property Descriere As String
    Public Property Stare As String
    Public Property DataCreare As Date?
    ' Slice 0777: FX_Istoric «Angajament nou.» DataFX, time part included.
    Public Property DataAngajamentNou As Date?
    ' Slice 0100: FX_Angajamente.DataActualizare, null when no download was saved yet.
    Public Property DataActualizare As Date?
    Public Property DataDefinitivare As Date?
    Public Property Incarcat As Boolean
    Public Property Preluat As Boolean
    Public Property IdTip As Integer?
    Public Property TipAngajament As String
    Public Property Ascuns As Boolean
    Public Property Surse As String
    Public Property AreIndicatori As Boolean
    Public Property AreIstoric As Boolean
    Public Property AreRevizii As Boolean
    Public Property AreRezervari As Boolean
    Public Property AreReceptii As Boolean
    Public Property ArePlati As Boolean
    Public Property AreDDF As Boolean
    Public Property ArePartener As Boolean
    Public Property AreOrd As Boolean
    Public Property AreExtrase As Boolean
    ' Slice 0097: a CAB correction note (FX_NoteCAB_Corectii) corrects an operation on it.
    Public Property AreNoteCab As Boolean
    ' Slice 00EF-22: the DDF of the angajament has received e-invoices.
    Public Property ArePrimite As Boolean
    ' Slice 0101: receptions whose chain does not close, «yyyy-MM-dd~total~suma» joined with «|»; null = none.
    Public Property LantNeinchis As String
    ' Broken reservation chain, «yyyy-MM-dd~indicator~anterioara~asteptata» joined with «|»; null = none.
    Public Property RezervariGresite As String
    ' Slice 0114-26: reservations linked to a revision that does not cover them,
    ' «yyyy-MM-dd~indicator~idrev~valoare~yyyy-MM-dd(revizie)» joined with «|»; null = none.
    Public Property LegaturiGresite As String
    ' Slice 0114-27: «actual~asteptat~surse», null = the DDF's program is right.
    Public Property ProgramGresit As String
    ' Slice 0122-10: «yyyy-MM-dd~indicator~rezervat~receptionat» joined with «|», null = the receptions add up to the reservations.
    Public Property ReceptiiNepotrivite As String
    ' Slice 0008-02: FX_Angajamente.Alias (null = none).
    <Text.Json.Serialization.JsonPropertyName("Alias")>
    Public Property AliasAng As String
End Class

' Wire DTOs for GET /api/forexe/sumar (vederea Sumar, slice 0011).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing), so unlike the
' tree route — whose Python side emits PascalCase — these are snake_case verbatim,
' matching routes/forexe/sumar.py exactly. ApiClient maps them onto the SumarInfo
' POCOs so the snake_case stops at the wire boundary.
Public NotInheritable Class GetSumarResponse
    ' Null când angajamentul nu are indicatori — un caz legitim, nu o eroare.
    Public Property header As GetSumarHeader
    Public Property rows As New List(Of GetSumarRow)()
End Class

Public NotInheritable Class GetSumarHeader
    Public Property cod_angajament As String
    Public Property data_fx As Date?
    Public Property data_creare As Date?
    Public Property data_definitivare As Date?
    Public Property descriere As String
    Public Property stare As String
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
End Class

Public NotInheritable Class GetSumarRow
    Public Property clsf As String
    Public Property cod_indicator As String
    Public Property partener As String
    Public Property credit_bug As Double
    Public Property total_rezervari As Double
    Public Property total_receptii As Double
    Public Property total_plati As Double
    Public Property total_revizii As Double
    Public Property total_ordonantari As Double
End Class

' Wire DTOs for GET /api/forexe/rezervari (vederea Rezervari, slice 0014).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/rezervari.py exactly. ApiClient maps them onto the RezervareRow
' POCOs so the snake_case stops at the wire boundary. No header block: unlike Sumar,
' Rezervari is a flat list of rows (the client shapes tree + grid from it).
Public NotInheritable Class GetRezervariResponse
    Public Property rows As New List(Of GetRezervareRow)()
End Class

Public NotInheritable Class GetRezervareRow
    Public Property idrz As Integer
    Public Property cod_indicator As String
    Public Property clsf As String
    Public Property denumire As String
    Public Property data_rezervare As Date?
    Public Property r_credit_bug As Double
    Public Property r_initiala As Double
    Public Property r_valoare As Double
    Public Property r_definitiva As Double
    Public Property e_initiala As Boolean
    Public Property e_marire As Boolean
    Public Property e_micsorare As Boolean
    Public Property are_ddf As Boolean
End Class

' Wire DTOs for GET /api/forexe/receptii (vederea Recepții, slice 0015).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/receptii.py exactly. ApiClient maps them onto the Receptii POCOs
' so the snake_case stops at the wire boundary. The envelope carries BOTH arrays
' (receptii + plati) in one response, so the client half is a single call.
Public NotInheritable Class GetReceptiiResponse
    Public Property cod As String
    Public Property receptii As New List(Of GetReceptieRow)()
    Public Property plati As New List(Of GetReceptiePlata)()
End Class

' One raw FX_Receptii line, with its antet (H) and receptie (R) parents. nrcrt_* and idr
' are nullable: NrCrt can be missing on an indicator/header, and idr is null for an antet
' with no lines (LEFT JOIN branch).
Public NotInheritable Class GetReceptieRow
    ' Nullable since slice 0062: an antet with H.IDRR NULL (unplaced snapshot) comes with
    ' idrr null. The domain model reads it as 0 = «no receptie», as AsociereInfo does.
    Public Property idrr As Integer?
    Public Property nrcrt_r As Integer?
    Public Property data_r As Date?
    Public Property suma_antet As Double
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
    ' F28: receptie reconstituita (F26), si daca gruparea ei a putut fi VERIFICATA sau nu.
    Public Property reconstituit As Boolean
    Public Property reconstituit_nesigur As Boolean
    ' Slice 0065: the receptie's own description (R.Descriere), for the tooltip of its node.
    Public Property descriere_r As String
    Public Property idrh As Integer?
    Public Property nrcrt_h As Integer?
    Public Property data_h As Date?
    Public Property total As Double
    Public Property difh As Double
    Public Property sters_h As Boolean
    ' Slice 0065: F21 deletion row -- the last snapshot of a deleted receptie, no lines.
    Public Property este_stergere As Boolean
    Public Property descriere_h As String
    Public Property idr As Integer?
    Public Property id_clsf As Integer
    Public Property cod_indicator As String
    Public Property clsf As String
    Public Property denumire As String
    Public Property nrcrt_ind As Integer?
    Public Property valoare As Double
    Public Property dif As Double
    ' Rank among the receptions of the same date in FOREXE (sliceless, 30.09.2026). Null
    ' until the first download after the column was added.
    Public Property rang_zi_r As Integer?
    ' The day the reception was deleted (seen in FOREXE, or its «Stergere receptie» row); null = live.
    Public Property data_stergere_r As Date?
End Class

Public NotInheritable Class GetReceptiePlata
    Public Property data_plata As Date?
    Public Property suma As Double
End Class

' Wire DTOs for POST /api/forexe/receptii/refacere (slice 0062). Property names ARE the
' JSON keys (ASCII on both sides of the wire).
Public NotInheritable Class PostReceptiiRefacereRequest
    Public Property cod As String
    Public Property aplica As Boolean
End Class

Public NotInheritable Class PostReceptiiRefacereResponse
    Public Property cod As String
    Public Property aplicat As Boolean
    Public Property antete_lipsa As Integer
    Public Property linii_lipsa As Integer
    Public Property linii_orfane As Integer
    Public Property antete_scrise As Integer
    Public Property linii_scrise As Integer
    Public Property linii_relegate As Integer
    Public Property linii_fara_antet As Integer
    Public Property linii_sarite As Integer
    Public Property receptii_recalculate As New List(Of Integer)()
    Public Property avertismente As New List(Of String)()
End Class

' Wire DTOs for POST /api/forexe/rezervari/reanaliza. Property names ARE the JSON keys.
Public NotInheritable Class PostRezervariReanalizaRequest
    Public Property cod As String
    Public Property aplica As Boolean
End Class

Public NotInheritable Class PostRezervariReanalizaDetaliu
    Public Property data As String
    Public Property indicator As String
    Public Property valoare_veche As Double
    Public Property valoare_noua As Double
    Public Property anterioara_veche As Double
    Public Property anterioara_noua As Double
End Class

Public NotInheritable Class PostRezervariReanalizaResponse
    Public Property cod As String
    Public Property aplicat As Boolean
    Public Property randuri_istoric As Integer
    Public Property istoric_de_corectat As Integer
    Public Property istoric_corectat As Integer
    Public Property rezervari_de_corectat As Integer
    Public Property rezervari_corectate As Integer
    Public Property tip_schimbat As Integer
    Public Property detalii As New List(Of PostRezervariReanalizaDetaliu)()
    Public Property avertismente As New List(Of String)()
End Class

' Wire DTOs for GET /api/forexe/plati (vederea Plăți, slice 0017).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/plati.py exactly. ApiClient maps them onto the Plati POCOs (with the
' flat extras fields folded into a nested ExtrasBancar) so the snake_case stops at the wire.
Public NotInheritable Class GetPlatiResponse
    Public Property cod As String
    Public Property plati As New List(Of GetPlataRow)()
End Class

' One raw FX_Plati record, with its bank statement (FX_Extrase) fields carried FLAT. idfxe is
' nullable: null means the payment has no statement (LEFT JOIN branch) -> Extras stays Nothing.
Public NotInheritable Class GetPlataRow
    Public Property id_plata_fx As Integer
    Public Property id_clsf As Integer
    Public Property cod_ai As String
    Public Property cod_indicator As String
    Public Property nr_op As String
    Public Property data_plata As Date?
    Public Property suma As Double
    Public Property tip As String
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
    Public Property referinta_trezor As String
    Public Property clsf As String
    Public Property denumire As String
    Public Property clsf_plata As String
    Public Property are_ord As Boolean
    Public Property idfxe As Integer?
    Public Property data_banca As Date?
    Public Property data_doc As String
    Public Property nr_doc_extras As String
    Public Property referinta As String
    Public Property platitor_nume As String
    Public Property platitor_cui As String
    Public Property platitor_iban As String
    Public Property suma_debit As Double
    Public Property suma_credit As Double
    Public Property explicatii As String
End Class

' Wire DTOs for GET /api/forexe/ddf (vederea DDF, slice 0020).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/ddf.py exactly. ApiClient maps them onto the DDF POCOs so the
' snake_case stops at the wire. Three arrays, one round trip: the client filters locally.
Public NotInheritable Class GetDdfResponse
    Public Property cod As String
    ' ARRAY, not an object: FX_DDF's PK is composite (IDDF, CUAL) and nothing enforces one
    ' header per CodAngajament. The view picks explicitly and logs when there is more than one.
    Public Property antet As New List(Of GetDdfAntetRow)()
    Public Property revizii As New List(Of GetDdfRevizieRow)()
    Public Property linii As New List(Of GetDdfLinieRow)()
    ' Empty unless the caller passed pentru_generare=1 (slice 05).
    Public Property sectiuneb As New List(Of GetDdfSectiuneBRow)()
    Public Property atasamente As New List(Of GetDdfAtasamentRow)()
End Class

Public NotInheritable Class GetDdfAntetRow
    Public Property iddf As Integer
    Public Property cod_angajament As String
    Public Property cual As Integer
    Public Property obiect_ddf As String
    Public Property comp As String
    Public Property program As String
    Public Property data_creare As Date?
    Public Property data_def As Date?
    Public Property stare As String
    Public Property part_ang As Boolean
    Public Property cod_fiscal As String
    Public Property nume_partener As String
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
    ' Slice 0081-02: FX_DDF.Manual -- the document was created in K-BOT.
    Public Property manual As Boolean
End Class

' One FX_DDF_REV record. total_revizie is the server-side SUM(ValCur) over section A —
' NOT Access's `SA.ValCur AS TotalRevizie` (a single line wearing a total's name).
Public NotInheritable Class GetDdfRevizieRow
    Public Property idrev As Integer
    Public Property iddf As Integer
    Public Property numar_rev As Integer
    Public Property data_rev As Date?
    Public Property desc_scurta As String
    Public Property desc_lunga As String
    Public Property tip As String
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
    Public Property semnatura As String
    ' Slice 0081-01: FX_DDF_REV.StareTrimitere (0 when the column is absent) and whether any
    ' FX_Rezervari row points at the revision.
    Public Property stare_trimitere As Integer
    Public Property are_rezervari As Boolean
    Public Property total_revizie As Double
    ' Slice 0041 — the SIGNED PDF held on the server (FX_DDF_PDF). Non-null pdf_sha256 MEANS
    ' "a signed PDF exists"; it doubles as the local cache validator (If-None-Match on the
    ' bytes route). All three are null when there is no row.
    Public Property pdf_sha256 As String
    Public Property pdf_dimensiune As Integer?
    Public Property pdf_data_modif As Date?
    ' Slice 0099: how many times the revision was printed (PDF row + document row of sql/0099).
    Public Property print_count As Integer
    ' Slice 0124: the role that signs next (FX_DDF_REV.DeSemnat); null = the revision is not in the K-BOT flow.
    Public Property de_semnat As String
End Class

' One FX_DDF_REV_SA record. parametrii_fund/ss are carried but not displayed (decision 4) —
' the slice-05 XML builder writes parametrii_fund into Cell4 and ss into Cell3/codSSI.
Public NotInheritable Class GetDdfLinieRow
    Public Property id_sec_a As Integer
    Public Property idrev As Integer
    Public Property id_clsf As Integer
    Public Property clsf As String
    Public Property ss As String
    Public Property element_fund As String
    Public Property parametrii_fund As String
    Public Property val_prec As Double
    Public Property val_cur As Double
    Public Property val_tot As Double
End Class

' One FX_DDF_REV_SB record (section B) — generation-only. Cell7 is deliberately absent (the
' XML builder skips it). Values are doubles; the builder Int()-truncates them.
Public NotInheritable Class GetDdfSectiuneBRow
    Public Property id_sec_b As Integer
    Public Property idrev As Integer
    Public Property cod_angajament As String
    Public Property cod_indicator As String
    Public Property cod_ssi As String
    Public Property ca_anterior As Double
    Public Property inf1 As Double
    Public Property cb_anterior As Double
    Public Property inf2 As Double
End Class

' One FX_DDF_REV_ATT record — generation-only. date_fisier is already base64.
Public NotInheritable Class GetDdfAtasamentRow
    Public Property id_rev_att As Integer
    Public Property idrev As Integer
    Public Property cale_fisier As String
    Public Property prt_scr As Boolean
    Public Property date_fisier As String
End Class

' Wire DTOs for GET /api/forexe/istoric (vederea Istoric, slice 0022).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/istoric.py exactly. ApiClient maps them onto the Istoric POCOs so the
' snake_case stops at the wire. Two arrays, one round trip: the client filters locally.
Public NotInheritable Class GetIstoricResponse
    Public Property cod As String
    Public Property randuri As New List(Of GetIstoricRandRow)()
    Public Property clasificatii As New List(Of GetIstoricClasificatieRow)()
    ' Slice 0108: FX_Angajamente.CreditInitialLa is not NULL (the initial credit was already read).
    ' Nullable so an older server (no field) reads as «unknown».
    Public Property credit_initial_citit As Boolean?
End Class

' One raw FX_Istoric record. data_fx carries a TIME component (§2.3) — it deserializes to a
' Date (DateTime) with the hours intact, NOT truncated to the day like the DDF revision date.
' idrev is nullable: many istoric rows have no revision.
Public NotInheritable Class GetIstoricRandRow
    Public Property id As Integer
    Public Property data_fx As Date?
    Public Property clsf As String
    Public Property id_clsf As Integer
    Public Property tip_rand As String
    Public Property cod_indicator As String
    Public Property cod_ai As String
    Public Property descriere As String
    Public Property observatii As String
    Public Property val_rezervare_i As Double
    Public Property val_rezervare_d As Double
    Public Property val_rezervare_ant As Double
    Public Property val_rezervare_dif As Double
    Public Property val_ang_leg As Double
    Public Property val_receptie As Double
    Public Property val_plata As Double
    Public Property id_trezor As String
    Public Property doc As String
    Public Property idrev As Integer?
End Class

' One classification-hierarchy entry. Since slice 0080-01 id_clsf is the MariaDB key
' (= Clasificatii.IDClsf), matching FX_Istoric.IdClsf -- the same direction as DDF.
Public NotInheritable Class GetIstoricClasificatieRow
    Public Property id_clsf As Integer
    Public Property clsf As String
    Public Property capitol As String
    Public Property subcapitol As String
    Public Property articol As String
    Public Property alineat As String
    Public Property den_subcapitol As String
    Public Property den_articol As String
    Public Property den_alineat As String
End Class

' Wire DTOs for GET /api/forexe/ord (vederea ORD, slice 0033).
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — snake_case verbatim,
' matching routes/forexe/ord.py exactly. ApiClient maps them onto the ORD POCOs so the
' snake_case stops at the wire. Two arrays, one round trip: the client builds the tree from
' `ordonantari` and filters `linii` by the selected idordp — no second request.
Public NotInheritable Class GetOrdResponse
    Public Property cod As String
    Public Property ordonantari As New List(Of GetOrdHeaderRow)()
    Public Property linii As New List(Of GetOrdLinieRow)()
End Class

' One FX_ORD record. idordp is the MariaDB key (the «...P» column — the non-P name is the
' preserved Access id). total_ord is a server-side scalar SUM(Valoare) over FX_ORD_TBL, so
' several beneficiaries can never inflate it.
Public NotInheritable Class GetOrdHeaderRow
    Public Property idordp As Integer
    Public Property nr_ord As Integer
    Public Property data_ord As Date?
    Public Property total_ord As Double
    ' The RECORDED FX_ORD.CalePDF, when that column still exists in MariaDB — Nothing
    ' otherwise. A signal that a PDF was once produced (and how it was named), NEVER the
    ' path to open: the client computes the local path and probes its own disk.
    Public Property pdf As String
    ' From FX_DDF through FX_ORD.IDDF — they compose the PDF folder (normalized partner
    ' name vs «GENERAL»), the rule mdl_FX_ORD_PDF applies. Not displayed.
    Public Property part_ang As Boolean
    Public Property nume_partener As String
    Public Property incarcat As Boolean
    Public Property preluat As Boolean
    ' Slice 0041 — the SIGNED PDF held on the server (FX_ORD_PDF). Distinct from `pdf` above,
    ' which is the legacy Access CalePDF string. Null when there is no row.
    Public Property pdf_sha256 As String
    Public Property pdf_dimensiune As Integer?
    Public Property pdf_data_modif As Date?
    ' Slice 0078 -- FX_ORD.Semnatura: signer roles, e.g. "AB,Ordonator". Null/empty = unsigned.
    Public Property semnatura As String
    ' Slice 0099: how many times the ordonantare was printed (PDF row + document row of sql/0099).
    Public Property print_count As Integer
End Class

' One FX_ORD_TBL record. The list stays FLAT (the server does not group), but every line
' carries its own beneficiary (FX_ORD_PART through idordpartp) plus the documents and the
' DDF object the page's footer shows. idordp ties the line to its tree node. clsf/descriere
' come from Clasificatii — the route tries the documented direct FK first and falls back to
' the 0011-03-verified FX_Indicatori path.
Public NotInheritable Class GetOrdLinieRow
    Public Property idordtblp As Integer
    Public Property idordp As Integer
    Public Property idordpartp As Integer
    Public Property clsf As String
    Public Property descriere As String
    Public Property total_receptii As Double
    Public Property plati_ant As Double
    Public Property valoare As Double
    Public Property ramas As Double
    ' FX_ORD_PART: the beneficiary of this line. Empty when the line has no PART parent.
    Public Property den_bene As String
    Public Property cod_fiscal As String
    Public Property cont_iban As String
    ' FX_ORD_DOC, GROUP_CONCAT-ed server side; FX_DDF.ObiectDDF through FX_ORD.IDDF.
    Public Property doc_just As String
    Public Property obiect_ddf As String
End Class

' ── POST /api/forexe/prelucrare (ingestia FOREXE, felia 0048) ─────────────────────────
' Property names ARE the JSON keys (PropertyNamingPolicy=Nothing) — lower case verbatim,
' matching routes/forexe/prelucrare.py exactly. ApiClient maps them onto the Prelucrare
' POCOs in KBot.Domain so the wire spelling stops at the boundary.
'
' `alegeri` is the only field that is ever RE-SENT: the first attempt leaves it empty, and
' if the server answers 409 (a classification matching several units) the client asks the
' operator and posts THE SAME payload again with the answers attached. That is why the
' request DTO carries the whole result rather than a token — the server keeps no state
' between the two attempts, so there is nothing to resume.
Public NotInheritable Class PostPrelucrareRequest
    Public Property cod As String
    Public Property workflow As String
    Public Property moment As Date
    Public Property scalari As New Dictionary(Of String, String)()
    ' Celula e `CelulaTabel`, nu `String` (decizia D-N, 26.08.2026): o coloana imbricata
    ' -- `ListaReceptii.Detaliu`, `TabelIndicatori.BugetIndicator` -- pleaca pe fir ca un
    ' ARRAY JSON adevarat, nu ca un sir care contine JSON. `CelulaTabelJsonConverter` scrie
    ' forma direct, fara plic si fara discriminator: forma JSON E discriminatorul.
    Public Property tabele As Text.Json.Nodes.JsonObject = New Text.Json.Nodes.JsonObject()
    Public Property alegeri As New List(Of PostPrelucrareAlegere)()
    ' Felia 0048-03. `mod` = "propunere" | "salvare"; celelalte doua se trimit DOAR la
    ' salvare si raman Nothing altfel. `mod` e cuvant rezervat in VB, de-asta parantezele
    ' patrate — numele proprietatii ramane exact cheia JSON pe care o citeste serverul.
    Public Property [mod] As String
    Public Property amprenta As String
    Public Property decizii As List(Of PostPrelucrareDecizie)
End Class

' One answer. `retine` is the tick box: True asks the server to remember this pair in
' FX_Alegeri_Unitate and stop asking. A different (ss, clsfe) pair is still asked.
Public NotInheritable Class PostPrelucrareAlegere
    Public Property ss As String
    Public Property clsfe As String
    Public Property id_unitate As Integer
    Public Property retine As Boolean
    ' 08.10.2026: True = «register this classification in Clasificatii» (the operator answered
    ' Da to the CLASIFICATIE_LIPSA question). Nothing otherwise, so the key is not sent.
    Public Property inregistreaza As Boolean?
End Class

' The 200 body. `are` is the port of FX_Angajament_Are; while steps 3-8 are unported it
' carries only the Indicatori flag, so a missing key means "the step did not run" rather
' than "the step ran and found nothing".
'
' `scrise` IS NOT FLAT. Every step reports a row count, but step 4c (aplica_decizii)
' reports `asocieri` as an OBJECT -- {asociat, ignorat, stergere, reconstituit} -- so a
' Dictionary(Of String, Integer) blew up on the save phase with "Cannot get the value of
' a token type 'StartObject' as a number". JsonElement takes both shapes; ApiClient
' flattens the nested one into "asocieri.asociat" and friends. Only THIS response is
' mixed: the propunere body drops `asocieri` (it is set after the rollback point) and
' /api/forexe/asociere counts stay flat, so those two keep Integer.
Public NotInheritable Class PostPrelucrareResponse
    Public Property cod As String
    Public Property are As New Dictionary(Of String, Boolean)()
    Public Property scrise As New Dictionary(Of String, Text.Json.JsonElement)()
    Public Property avertismente As New List(Of String)()
End Class

' The 409 body (reason = ALEGERE_UNITATE). NOT an error: nothing was written, and the
' server is asking a question only a person can answer.
Public NotInheritable Class PostPrelucrareChoiceBody
    Public Property [error] As String
    Public Property reason As String
    Public Property cod As String
    Public Property alegeri_necesare As New List(Of PostPrelucrareAlegereNecesara)()
    ' reason = CLASIFICATIE_LIPSA: classifications in no unit's nomenclator (same shape, no units).
    Public Property clasificatii_lipsa As New List(Of PostPrelucrareAlegereNecesara)()
End Class

Public NotInheritable Class PostPrelucrareAlegereNecesara
    Public Property ss As String
    Public Property clsfe As String
    Public Property clsf As String
    Public Property cod_indicator As String
    Public Property indicatori As New List(Of String)()
    Public Property unitati As New List(Of PostPrelucrareUnitate)()
End Class

Public NotInheritable Class PostPrelucrareUnitate
    Public Property id_unitate As Integer
    Public Property detalii As String
    Public Property sursa_sector As String
    Public Property cod_program As String
End Class

' ── Felia 0048-03: contractul in DOUA FAZE ───────────────────────────────────────────
' Aceleasi reguli de ortografie ca mai sus: numele proprietatilor SUNT cheile JSON, litera
' mica verbatim, potrivite cu routes/forexe/prelucrare.py si prelucrare_asociere.py.
'
' `mod` alege faza. LIPSA lui inseamna «propunere» la server — faza care NU scrie. Clientul
' il trimite oricum explicit, ca sa nu depinda de un implicit al celeilalte laturi.
Public NotInheritable Class PostPrelucrareDecizie
    ' ANCORA: exact una dintre `rand_istoric` (F24, indicele randului in TabelIstoric) si
    ' `idh` (F34, FX_Istoric.ID cand randul nu e in descarcare). Amandoua nulabile: cea
    ' nepusa iese null, iar serverul citeste null ca ABSENTA -- un 0 ar fi randul zero.
    Public Property rand_istoric As Integer?
    Public Property idh As Integer?
    ' The third anchor (01.10.2026): FX_Receptii_H.IDRH of a snapshot written before this
    ' download -- a correction. Exactly one of the three is sent.
    Public Property idrh As Integer?
    Public Property data_h As String
    Public Property actiune As String
    ' Nullable: serverul cere EXACT una dintre `idrr` si `receptie_noua` pentru asociat si
    ' stergere, si NICIUNA pentru ignorat. Un Integer nenulabil ar trimite 0, iar 0 ar fi
    ' citit ca «receptia zero», nu ca «niciuna».
    Public Property idrr As Integer?
    ' A treia tinta, si singura care poate numi o recepție NASCUTA de rularea curenta:
    ' indicele randului ei in `ListaReceptii`. `IDRR`-ul dat in faza de propunere nu
    ' supravietuieste derularii inapoi (contorul AUTO_INCREMENT nu se deruleaza cu
    ' tranzactia), deci nu are voie sa fie numele purtat de decizie. Nullable din acelasi
    ' motiv ca `idrr` — indicele ZERO e un rand adevarat, deci santinela trebuie sa fie
    ' absenta, nu o valoare.
    Public Property rand_receptie As Integer?
    Public Property receptie_noua As String
    ' Slice 0111: the value corrected in the download window; absent (null) when not corrected.
    Public Property corectie As PostPrelucrareCorectie
End Class

Public NotInheritable Class PostPrelucrareCorectie
    Public Property total As Double
    Public Property motiv As String
    Public Property linii As New List(Of PostPrelucrareCorectieLinie)()
End Class

Public NotInheritable Class PostPrelucrareCorectieLinie
    Public Property cod_indicator As String
    Public Property valoare As Double
End Class

' Corpul de 200 al fazei «propunere».
Public NotInheritable Class PostPropunereResponse
    Public Property cod As String
    Public Property faza As String
    Public Property amprenta As String
    Public Property receptii As New List(Of PostPropunereReceptie)()
    Public Property instantanee As New List(Of PostPropunereInstantaneu)()
    ' CONTEXTUL (felia 0056): restul instantaneelor angajamentului si platile lui. Aceleasi
    ' DTO-uri ca ale editorului de oricand, fiindca serverul le trimite in aceeasi forma —
    ' o a doua copie ar aluneca fata de prima fara sa se vada.
    Public Property instantanee_asezate As New List(Of GetAsociereInstantaneu)()
    Public Property plati As New List(Of GetAsocierePlata)()
    Public Property are As New Dictionary(Of String, Boolean)()
    Public Property scrise As New Dictionary(Of String, Integer)()
    Public Property avertismente As New List(Of String)()
    ' Slice 0091: receptions whose Detaliu arrived cut.
    Public Property receptii_incomplete As New List(Of PostReceptieIncompleta)()
End Class

Public NotInheritable Class PostReceptieIncompleta
    ' dd.MM.yyyy
    Public Property data_r As String
    Public Property suma As Double
    Public Property motiv As String
End Class

Public NotInheritable Class PostPropunereReceptie
    Public Property idrr As Integer
    Public Property data_r As String
    Public Property suma_antet As Double
    Public Property descriere As String
    Public Property sters As Boolean
    Public Property reconstituit As Boolean
    ' F28 — al treilea steag, distinct de celelalte doua. Serverul il trimite din
    ' `citeste_receptii`, folosit de amandoua rutele.
    Public Property reconstituit_nesigur As Boolean
    ' Indicele randului in `ListaReceptii`, si NUMAI pentru recepțiile nascute de rularea
    ' curenta; null pentru toate celelalte, si null pe toata linia in raspunsul editorului
    ' de oricand (acolo nu exista sarcina utila si fiecare IDRR e deja real).
    Public Property rand_receptie As Integer?
    ' Slice 0091: this run's Detaliu for it arrived cut (only on the ingest route).
    Public Property detaliu_incomplet As Boolean
    Public Property rhr As New List(Of PostPropunereLinieR)()
End Class

Public NotInheritable Class PostPropunereLinieR
    Public Property cod_indicator As String
    Public Property cod_ai As String
    Public Property cod_ssi As String
    Public Property credit_bugetar As Double
    Public Property valoare As Double
    Public Property valoare_n As Double
End Class

Public NotInheritable Class PostPropunereInstantaneu
    ' Ancora (F24 / F34): `rand_istoric` cand randul de istoric e in sarcina utila, altfel
    ' null si atunci numele e `idh`. Se trimit inapoi exact asa, in decizie.
    Public Property rand_istoric As Integer?
    Public Property idh As Integer?
    ' IDRH-ul propunerii: unic in tabloul de fata, NU un nume care supravietuieste derularii
    ' inapoi. Devine cheia dictionarelor formularului si nimic altceva.
    Public Property idrh As Integer?
    Public Property data_h As String
    Public Property descriere As String
    Public Property total As Double
    Public Property stergere As Boolean
    ' Nullable: serverul trimite null cand trecerea automata nu a avut raspuns. Zero ar fi
    ' o receptie, null e o tacere.
    Public Property sugestie_idrr As Integer?
    Public Property sugestie_automata As Boolean
    Public Property linii As New List(Of PostPropunereLinieI)()
End Class

Public NotInheritable Class PostPropunereLinieI
    Public Property cod_indicator As String
    Public Property cod_ai As String
    Public Property cod_ssi As String
    Public Property id_clsf As Integer?
    Public Property valoare As Double
    ' Slice 0111: only the anytime editor's read sends them (a proposal's lines do not).
    Public Property idr As Integer
    Public Property valoare_orig As Double?
End Class

' ══════════════════════════════════════════════════════════════════════════════════════
' Felia 0048-04 — editorul de asociere R <-> H, disponibil ORICAND.
' Pereche: routes/forexe/asociere.py. Ancora e `idrh`, cheia reala din baza, NU un indice
' de rand: aici nu exista sarcina utila si nu se deruleaza nimic inapoi.
' ══════════════════════════════════════════════════════════════════════════════════════

' Corpul de 200 al lui GET /api/forexe/asociere.
Public NotInheritable Class GetAsociereResponse
    Public Property cod As String
    Public Property amprenta As String
    ' Recepțiile au aceeasi forma ca in propunere — acelasi `citeste_receptii` pe server —
    ' deci se refolosesc DTO-urile de acolo in loc sa se scrie o a doua copie care ar
    ' aluneca fata de prima fara sa se vada.
    Public Property receptii As New List(Of PostPropunereReceptie)()
    Public Property instantanee As New List(Of GetAsociereInstantaneu)()
    Public Property plati As New List(Of GetAsocierePlata)()
End Class

Public NotInheritable Class GetAsociereInstantaneu
    Public Property idrh As Integer
    ' Serverul trimite 0 pentru «neasezat» (nu null): aici zero NU poate fi o receptie,
    ' fiindca `FX_Receptii_R.IDRR` e cheie primara Access si incepe de la 1.
    Public Property idrr As Integer
    Public Property idh As Integer
    Public Property data_h As String
    Public Property descriere As String
    Public Property total As Double
    Public Property tip_receptie As String
    Public Property stergere As Boolean
    Public Property ignorat As Boolean
    Public Property blocat As Boolean
    Public Property motive As New List(Of String)()
    Public Property linii As New List(Of PostPropunereLinieI)()
    ' Slice 0111: what FOREXE said, and who corrected the working value, when and why.
    ' Nullable: null until the server has filled the original.
    Public Property total_orig As Double?
    Public Property corectat_de As String
    Public Property corectat_la As String
    Public Property corectat_motiv As String
End Class

Public NotInheritable Class GetAsocierePlata
    Public Property data_plata As String
    Public Property suma As Double
    Public Property nr_op As String
End Class

' Corpul lui POST /api/forexe/asociere.
Public NotInheritable Class PostAsociereRequest
    Public Property cod As String
    Public Property amprenta As String
    Public Property comenzi As New List(Of PostAsociereComanda)()
End Class

Public NotInheritable Class PostAsociereComanda
    Public Property idrh As Integer
    Public Property actiune As String
    ' Nullable, din acelasi motiv ca la decizii: serverul cere EXACT una dintre `idrr` si
    ' `receptie_noua` pentru asociat/stergere si NICIUNA pentru desprins/ignorat. Un
    ' Integer nenulabil ar trimite 0, iar 0 ar fi citit ca o tinta, nu ca o tacere.
    Public Property idrr As Integer?
    Public Property receptie_noua As String
End Class

' Corpul lui POST /api/forexe/asociere/corectie (slice 0111).
Public NotInheritable Class PostAsociereCorectieRequest
    Public Property cod As String
    Public Property idrh As Integer
    Public Property total_vechi As Double
    Public Property total As Double
    Public Property motiv As String
    Public Property linii As New List(Of PostAsociereCorectieLinie)()
End Class

Public NotInheritable Class PostAsociereCorectieLinie
    Public Property idr As Integer
    Public Property valoare_veche As Double
    Public Property valoare As Double
End Class

' Corpul de 200 al lui POST /api/forexe/asociere.
Public NotInheritable Class PostAsociereResponse
    Public Property cod As String
    Public Property amprenta As String
    Public Property scrise As New Dictionary(Of String, Integer)()
    Public Property avertismente As New List(Of String)()
End Class

' Wire DTOs for the SNM statements (slice 0057). Property names ARE the JSON keys
' (PropertyNamingPolicy = Nothing), and the four request ones are the SAME four the
' Access robot pushed over the pipe -- PdfFisier / DataFisier / XmlContent -- plus the
' local path, which only the file table records. Renaming any of them breaks the import.
Public NotInheritable Class ImportExtraseRequest
    Public Property extrase As New List(Of ExtrasRow)()
End Class

Public NotInheritable Class ExtrasRow
    Public Property PdfFisier As String
    Public Property DataFisier As String
    Public Property XmlContent As String
    Public Property CaleLocala As String
End Class

' The 200 body of the import.
Public NotInheritable Class ImportExtraseResponse
    Public Property primite As Integer
    Public Property importate As Integer
    Public Property sarite As Integer
    Public Property randuri As Integer
    Public Property avertismente As List(Of String)
    ' Slice EXT0-01. Absent on a server that does not have it yet.
    Public Property noi As List(Of ImportExtraseNouRow)
    ' Slice DISP-05 (server DISP-04). Absent on a server that does not have it yet.
    Public Property linii_db_noi As List(Of Integer)
End Class

Public NotInheritable Class ImportExtraseNouRow
    Public Property pozitie As Integer
    Public Property idexf As Integer
End Class

' The 200 body of GET /api/forexe/extrase/ultima. `data_extras` is null when nothing has
' been imported yet -- which is a legitimate answer, not an error: the first run walks
' the whole FOREXE inbox.
Public NotInheritable Class UltimaDataExtrasResponse
    Public Property data_extras As String
End Class

' The 200 body of GET /api/forexe/extrase/lista (slice 0080-02). Keys ARE the JSON keys;
' dates arrive as ISO `YYYY-MM-DD`.
Public NotInheritable Class GetExtraseListaResponse
    Public Property antete As List(Of GetExtrasAntetRow)
    Public Property operatiuni As List(Of GetExtrasOperatiuneRow)
End Class

Public NotInheritable Class GetExtrasAntetRow
    Public Property idexh As Integer
    Public Property idexf As Integer?
    Public Property data_extras As Date?
    Public Property numar_extras As String
    Public Property id_clsf As Integer?
    Public Property clsf As String
    Public Property denumire As String
    Public Property cod_iban As String
    Public Property cont As String
    Public Property sid As Double
    Public Property sic As Double
    Public Property rpd As Double
    Public Property rpc As Double
    Public Property tsd As Double
    Public Property tsc As Double
    Public Property sfd As Double
    Public Property sfc As Double
    Public Property nume_fisier As String
    Public Property cale_fisier As String
    Public Property pdf_sha As String
End Class

Public NotInheritable Class GetExtrasOperatiuneRow
    Public Property idfxe As Integer
    Public Property idfxh As Integer?
    Public Property data_banca As Date?
    Public Property data_doc As Date?
    Public Property nr_doc As String
    Public Property referinta As String
    Public Property referinta_dest As String
    Public Property platitor_nume As String
    Public Property platitor_cui As String
    Public Property platitor_iban As String
    Public Property suma_debit As Double
    Public Property suma_credit As Double
    Public Property explicatii As String
    Public Property cod_contract As String
    Public Property rand_contract As String
    Public Property cod_program As String
    Public Property cod_ai As String
End Class
