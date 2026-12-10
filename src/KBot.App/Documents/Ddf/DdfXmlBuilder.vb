Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports System.Xml.Linq
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Constructorul XML-ului XFA pentru documentul DDF (felia 0020-05), portat FIDEL din
''' mdl_FX_DDF_PDF: <c>GenereazaXML_PentruPython</c> (arborele «form1»),
''' <c>GenereazaXML_NOTAFD</c> (nota FD) și <c>InsereazaAtasamente</c> (nodul «Attachments»).
''' Pur (fără I/O, fără WinForms) -> se poate testa fără STA. Generarea e PER REVIZIE (tabelele
''' Access <c>tmpFX_*</c> țin datele unei singure revizii); aici primim antetul, revizia și
''' liniile/secțiunea B ale acelei revizii.
'''
''' Fidelități portate din sursă (fiecare cu test):
'''   * numerele se scriu DOAR prin <c>DocNumbers.Text</c> (slice 0134-01): rotunjite la 2 zecimale, cu punct,
'''     «0.00» (129705 -> «129705.00»); lei întregi în NOTAFD (<c>NotafdWholeLei</c>);
'''   * <c>AdaugaSubnod</c> — omite nodul-text când valoarea e goală (element gol «&lt;Cell4/&gt;»,
'''     nu «&lt;Cell4&gt;&lt;/Cell4&gt;»);
'''   * primul <c>Row1</c> e FICTIV (index 0, doar Cell1 gol) — macheta îl sare;
'''   * <c>Int()</c> din NOTAFD e trunchiere spre −∞ (floor), nu spre zero;
'''   * lățimile de câmp <c>Left(…, N)</c> din NOTAFD sunt intenționate;
'''   * <c>Cell7</c> e sărit intenționat în secțiunea B;
'''   * sumele NOTAFD (<c>sum_rezv_crdt_ang_act</c> etc.) se CALCULEAZĂ (anterior+influență),
'''     nu se citesc dintr-o coloană.
'''
''' Decizie §2.9 ANULATĂ (operator, 23.10.2026, slice 0114-27): codul de program NU mai vine din sesiune
''' (<c>globCodProgram</c>): cu «Ordonează după data creării» selectorul sector/sursă e ascuns, deci sesiunea nu spune nimic
''' despre angajament. Vine din <c>FX_DDF.Program</c> (antetul documentului) prin <see cref="Context.ForDocument"/>, fără valoare
''' de rezervă, în Cell2/program, și la fel în documentul interimar (nu mai există placeholder de program).
'''
''' RISC DE FIDELITATE NEVERIFICAT: <c>EncodeBase64</c> din VBA folosea
''' <c>StrConv(…, vbFromUnicode)</c> = octeți ANSI (codul de pagină al sistemului). Aici
''' NOTAFD se codează UTF-8. Fără o machetă DDF reală de comparat (vezi firul deschis din
''' STATUS — <c>ddf_demo.xml</c> e de fapt ORD), nu se poate decide care e corect; UTF-8 e
''' fără pierderi pentru diacritice, ANSI ar tăia caracterele din afara codului de pagină.
''' </summary>
Public NotInheritable Class DdfXmlBuilder

    Private Sub New()
    End Sub

    Private Const XmlDeclForm As String = "<?xml version=""1.0"" encoding=""UTF-8""?>"
    Private Const XmlDeclNotafd As String = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>"
    Private Const NotafdNs As String = "mfp:anaf:dgti:notafd:declaratie:v1"
    ''' <summary>The XFA data namespace (the template's <c>xfa:datasets</c>), for <c>xfa:contentType</c>.</summary>
    Private Const XfaDataNs As String = "http://www.xfa.org/schema/xfa-data/1.0/"
    ''' <summary>Globalii de sesiune de care are nevoie constructorul (§2.9). POCO pur.</summary>
    Public NotInheritable Class Context
        Public Property NumeUnitate As String = String.Empty
        Public Property CodFiscal As String = String.Empty
        ''' <summary>Codul de program (globCodProgram). Scris ca atare: nu poate lipsi din sesiune.</summary>
        Public Property CodProgram As String = String.Empty

        Public Shared Function FromSession(s As Global.KBot.Common.SessionContext) As Context
            If s Is Nothing Then Return New Context()
            Return New Context() With {
                .NumeUnitate = If(s.NumeUnitate, String.Empty),
                .CodFiscal = If(s.CF, String.Empty),
                .CodProgram = If(s.CodProgram, String.Empty)}
        End Function

        ''' <summary>
        ''' Slice 0114-27 (operator, 23.10.2026): the context of a REAL document. The unit's name and tax code come from the
        ''' session; the program comes from the DOCUMENT'S header (<c>FX_DDF.Program</c>), never from the session -- with «Ordonează
        ''' după data creării» the sector / source selector is hidden, so the session's program says nothing about the angajament.
        ''' A header without a program is refused (throws): a document with an empty or borrowed program must not be produced.
        ''' </summary>
        Public Shared Function ForDocument(s As Global.KBot.Common.SessionContext, k_antet As DdfAntet) As Context
            Dim k_program As String = If(k_antet?.Program, String.Empty).Trim()
            If k_program.Length = 0 Then
                Throw New InvalidOperationException("The document header has no program: the document cannot be produced.")
            End If
            Dim k_context As Context = FromSession(s)
            k_context.CodProgram = k_program
            Return k_context
        End Function
    End Class

    ' ── Documentul complet ────────────────────────────────────────────────────

    ''' <summary>
    ''' XML-ul final (form1 + Attachments cu NOTAFD.xml și fișierele), gata de scris pe disc
    ''' și dat lui XfaWriter. Oglindește GenereazaPDF: form1 -> NOTAFD -> InsereazaAtasamente.
    '''
    ''' <para>Slice 0081-02: <paramref name="mode"/> = <see cref="DdfPdfMode.Interim"/> for a revision
    ''' not sent yet -- no FOREXE capture rides along, and (slice 0078-04) section B is a PLACEHOLDER,
    ''' ticked: one row per section A row with Cod angajament = the stored «!…» code (0078-06; else
    ''' «___________», 11) and Indicator «___» (the program is the document's real one, slice 0114-27) -- with B empty the
    ''' form's «Valideaza» never enables the signature field. The operator signs A on it; the real B
    ''' values are written into the signed file after the send (<c>DdfSectionBInsert</c>).
    ''' <see cref="DdfPdfMode.Final"/> is the whole document (the output before this slice).</para>
    '''
    ''' <para>Slice 0081-05: <paramref name="capturi"/> = the FOREXE captures (base64 PNG, in the
    ''' order they were taken), drawn in <c>SubformSectiuneaB/Subform51/Table4</c> of the FINAL
    ''' document -- and ONLY there: the form says «in rubrica de mai jos sau ca anexa», and both
    ''' would double the size, so a <c>PrtScr</c> row is never also a file attachment.</para>
    ''' </summary>
    Public Shared Function BuildComplete(ctx As Context, antet As DdfAntet, revizie As RevizieRow,
                                         linii As IEnumerable(Of LinieSaRow),
                                         sbRows As IEnumerable(Of SectiuneBRow),
                                         attRows As IEnumerable(Of AtasamentRow),
                                         Optional mode As DdfPdfMode = DdfPdfMode.Final,
                                         Optional capturi As IEnumerable(Of String) = Nothing) As String
        Dim interim As Boolean = mode = DdfPdfMode.Interim
        Dim onlyA As Boolean = mode = DdfPdfMode.OnlyA
        ' Slice 0078-04: the interim document carries a PLACEHOLDER section B (code and indicator only), ticked --
        ' with section B empty the form's «Valideaza» button never enables the signature field.
        If interim OrElse onlyA Then ctx = InterimContext(ctx)
        ' OnlyA (bench): nothing of section B -- no rows and option 1 unticked. The element itself stays: the template's own saved data
        ' has option 1 ticked and a blank row, and only an explicit 0 / no rows overrides them. The form's «Valideaza» may then refuse the signature.
        Dim sb As IEnumerable(Of SectiuneBRow) = If(interim, InterimSectionB(linii, antet, sbRows),
                                                    If(onlyA, Enumerable.Empty(Of SectiuneBRow)(), sbRows))
        ' FOREXE captures (PrtScr) are section B's Table4, never a file attachment (0081-05).
        Dim att As IEnumerable(Of AtasamentRow) = SafeEnum(attRows).Where(Function(a) Not a.PrtScr)
        Dim poze As IEnumerable(Of String) = If(interim OrElse onlyA, Enumerable.Empty(Of String)(), capturi)
        Dim formXml As String = BuildFormXml(ctx, antet, revizie, linii, sb, sectiuneaB:=Not onlyA, capturi:=poze)
        Dim notafdXml As String = BuildNotafdXml(ctx, antet, revizie, linii, sb, sectiuneaB:=Not onlyA)
        Return InsertAttachments(formXml, notafdXml, att)
    End Function

    ' ── Interim placeholders (slice 0078-04) ──────────────────────────────────

    ''' <summary>
    ''' Placeholder Cod angajament of the interim document (forexecab gives the real one at the send).
    ''' 11 characters: the form's «Valideaza» refuses any other length («Cod angajament trebuie sa aiba
    ''' lungimea de 11 caractere», seen in adobe_preview.log 28.09.2026).
    ''' </summary>
    Public Const InterimCodAngajament As String = "___________"
    ''' <summary>Placeholder Indicator of the interim document.</summary>
    Public Const InterimIndicator As String = "___"
    ' Slice 0114-27 (operator, 23.10.2026): the interim document used to carry a placeholder program («0000000000») in
    ' sections A and B and in NOTAFD, so section A was SIGNED with a program that could be wrong (an 01A angajament must have
    ' 0000002510) and section B copied it. The program is critical: the interim document now carries the REAL program of the
    ' document (the caller's context, built by Context.ForDocument from the header). Only the code and the indicator of
    ' section B stay placeholders.
    Private Shared Function InterimContext(ctx As Context) As Context
        Dim src As Context = If(ctx, New Context())
        Return New Context() With {.NumeUnitate = src.NumeUnitate, .CodFiscal = src.CodFiscal, .CodProgram = src.CodProgram}
    End Function

    ''' <summary>
    ''' Section B of the interim document: one row per section A row, with section A's SSI (the same
    ''' text as A's Cell3) and A's values (before + current).
    ''' ASSUMPTION: the form only needs B filled for «Valideaza»; the real rows replace these later
    ''' (slice 0078-06, <c>DdfSectionBInsert</c>).
    '''
    ''' <para>Slice 0078-06: the code and the indicator are the ones MariaDB holds for the revision
    ''' -- a new angajament's «!» + 10 characters, and <c>FX_DDF_REV_SB.CodIndicator</c> matched by
    ''' position when both sections have the same number of rows -- whenever they have the length
    ''' the form demands (11 / 3; its «Valideaza» refuses any other). Otherwise the placeholders.
    ''' K-BOT's own indicator is «!» + 3 characters (4), so in practice the indicator stays «___».</para>
    ''' </summary>
    Private Shared Function InterimSectionB(linii As IEnumerable(Of LinieSaRow), antet As DdfAntet,
                                            sbRows As IEnumerable(Of SectiuneBRow)) As List(Of SectiuneBRow)
        Dim a As List(Of LinieSaRow) = SafeEnum(linii).ToList()
        Dim server As List(Of SectiuneBRow) = SafeEnum(sbRows).ToList()
        Dim cod As String = InterimValue(antet?.CodAngajament, InterimCodAngajament)
        Return a.Select(Function(l, i) New SectiuneBRow With {
            .Idrev = l.Idrev,
            .CodAngajament = cod,
            .CodIndicator = InterimValue(If(server.Count = a.Count, server(i).CodIndicator, Nothing), InterimIndicator),
            .CodSSI = Cell3Of(l),
            .CaAnterior = l.ValPrec, .Inf1 = l.ValCur,
            .CbAnterior = l.ValPrec, .Inf2 = l.ValCur}).ToList()
    End Function

    ''' <summary>The stored value when it has the placeholder's length, else the placeholder.</summary>
    Public Shared Function InterimValue(stored As String, placeholder As String) As String
        Dim v As String = If(stored, String.Empty).Trim()
        Return If(v.Length = placeholder.Length, v, placeholder)
    End Function

    ' ── form1 (GenereazaXML_PentruPython) ─────────────────────────────────────

    Public Shared Function BuildFormXml(ctx As Context, antet As DdfAntet, revizie As RevizieRow,
                                        linii As IEnumerable(Of LinieSaRow),
                                        sbRows As IEnumerable(Of SectiuneBRow),
                                        Optional sectiuneaB As Boolean = True,
                                        Optional capturi As IEnumerable(Of String) = Nothing) As String
        If ctx Is Nothing Then ctx = New Context()
        Dim program As String = If(ctx.CodProgram, String.Empty)

        Dim antetNode As New XElement("SubformAntet")
        If antet IsNot Nothing Then
            AddNode(antetNode, "DenInstPb", UCaseSafe(ctx.NumeUnitate))
            AddNode(antetNode, "cif", ctx.CodFiscal)
            AddNode(antetNode, "NrUnicInreg", CualText(antet))
            AddNode(antetNode, "SubtitluDF", antet.ObiectDDF)
        End If
        If revizie IsNot Nothing Then
            AddNode(antetNode, "DataRevizuirii", DateForm(revizie.DataRev))
            AddNode(antetNode, "Revizuirea", revizie.NumarRev.ToString(CultureInfo.InvariantCulture))
        End If
        AddNode(antetNode, "CheckBox1", "0")
        ' NO universalCode: it is the MFP template's own version stamp. A data value overrides the
        ' template default, so writing it stamps an old version on a newer template (Access did).

        ' Secțiunea A
        Dim sub123 As New XElement("Subform123")
        If antet IsNot Nothing Then AddNode(sub123, "ComparimentSpecialitate", UCaseSafe(antet.Comp))
        If revizie IsNot Nothing Then
            AddNode(sub123, "DescrieObFundRevizuireScurt", revizie.DescScurta)
            AddNode(sub123, "DescrieObFundRevizuireLung", revizie.DescLunga)
        End If

        Dim table1 As New XElement("Table1")
        ' Row1 FICTIV (index 0) — macheta îl sare.
        table1.Add(New XElement("Row1", New XElement("Cell1")))
        For Each l As LinieSaRow In SafeEnum(linii)
            Dim row As New XElement("Row1")
            AddNode(row, "Cell1", l.ElementFund)
            AddNode(row, "Cell2", program)
            AddNode(row, "Cell3", Cell3Of(l))
            AddNode(row, "Cell4", l.ParametriiFund)
            AddNode(row, "Cell5", DocNumbers.Text(l.ValPrec, DocNumberKind.DdfXml))
            AddNode(row, "Cell6", DocNumbers.Text(l.ValCur, DocNumberKind.DdfXml))
            table1.Add(row)
        Next

        Dim sub4 As New XElement("Subform4",
            New XElement("Subform41", New XElement("CheckBox2", "1")),
            table1)
        Dim sub5 As New XElement("Subform5",
            New XElement("CheckBox5", "1"), New XElement("CheckBox6", "1"))
        Dim sectA As New XElement("SubformSectiuneaA", sub123, sub4, sub5)

        ' Secțiunea B (Table3): Row1 fictiv + un rând per linie SB (Cell7 sărit).
        Dim table3 As New XElement("Table3")
        table3.Add(New XElement("Row1", New XElement("Cell1")))
        For Each sb As SectiuneBRow In SafeEnum(sbRows)
            Dim row As New XElement("Row1")
            AddNode(row, "Cell1", sb.CodAngajament)
            AddNode(row, "Cell2", sb.CodIndicator)
            AddNode(row, "Cell3", program)
            AddNode(row, "Cell4", sb.CodSSI)
            AddNode(row, "Cell5", DocNumbers.Text(sb.CaAnterior, DocNumberKind.DdfXml))
            AddNode(row, "Cell6", DocNumbers.Text(sb.Inf1, DocNumberKind.DdfXml))
            AddNode(row, "Cell8", DocNumbers.Text(sb.CbAnterior, DocNumberKind.DdfXml))
            AddNode(row, "Cell9", DocNumbers.Text(sb.Inf2, DocNumberKind.DdfXml))
            table3.Add(row)
        Next
        ' Option 1 of section B (0081-02 left it unticked on the interim; 0078-04 ticks it on both).
        Dim sectB As New XElement("SubformSectiuneaB", New XElement("CheckBox9", If(sectiuneaB, "1", "0")), table3)
        Dim table4 As XElement = Table4Of(capturi)
        If table4 IsNot Nothing Then sectB.Add(New XElement("Subform51", table4))

        Dim form1 As New XElement("form1", antetNode, sectA, sectB)
        Return XmlDeclForm & form1.ToString()
    End Function

    ''' <summary>
    ''' Slice 0081-05: <c>Table4</c> of the captures, the shape of the template's own data
    ''' (<c>Surse/doc_fund_xdp.xml</c>): the hidden template <c>Row1</c> first (empty, like
    ''' Table1 / Table3), then one <c>Row1/Cell1</c> per image, with its
    ''' <c>xfa:contentType</c> and the image as base64 text. Nothing when there is no capture
    ''' -- the template keeps its defaults.
    ''' </summary>
    Public Shared Function Table4Of(capturi As IEnumerable(Of String)) As XElement
        Dim lista As List(Of String) = SafeEnum(capturi).Where(Function(c) Not String.IsNullOrWhiteSpace(c)).ToList()
        If lista.Count = 0 Then Return Nothing
        Dim xfa As XNamespace = XfaDataNs
        Dim table4 As New XElement("Table4", New XAttribute(XNamespace.Xmlns + "xfa", XfaDataNs))
        table4.Add(New XElement("Row1", New XElement("Cell1")))
        For Each c As String In lista
            table4.Add(New XElement("Row1",
                New XElement("Cell1",
                    New XAttribute(xfa + "contentType", TipulImaginii(c)),
                    New XAttribute("href", String.Empty),
                    c.Trim())))
        Next
        Return table4
    End Function

    ''' <summary>
    ''' What the cell says the image is, read from the base64 itself: a JPEG starts with
    ''' «/9j/», a PNG with «iVBORw0KGgo». The captures K-BOT takes in the FOREXE page are
    ''' JPEG since 28.09.2026 (the operator asked for smaller pictures - they live inside a
    ''' PDF); everything older is PNG, and both must be labelled truthfully.
    '''
    ''' <para>Should Adobe turn out to refuse <c>image/jpeg</c> in this cell, the fix is one
    ''' step earlier - the generator re-encodes the bytes before they get here - not a lie in
    ''' this attribute.</para>
    ''' </summary>
    Private Shared Function TipulImaginii(base64 As String) As String
        Dim text As String = If(base64, String.Empty).TrimStart()
        If text.StartsWith("/9j/", StringComparison.Ordinal) Then Return "image/jpeg"
        Return "image/png"
    End Function

    ' ── NOTAFD (GenereazaXML_NOTAFD) ──────────────────────────────────────────

    Public Shared Function BuildNotafdXml(ctx As Context, antet As DdfAntet, revizie As RevizieRow,
                                          linii As IEnumerable(Of LinieSaRow),
                                          sbRows As IEnumerable(Of SectiuneBRow),
                                          Optional sectiuneaB As Boolean = True) As String
        If ctx Is Nothing Then ctx = New Context()
        Dim ns As XNamespace = NotafdNs
        Dim program As String = Left(ctx.CodProgram, 10)

        Dim root As New XElement(ns + "NOTAFD")
        If antet IsNot Nothing Then
            root.Add(New XAttribute("Cif", ctx.CodFiscal))
            root.Add(New XAttribute("DenInstPb", Left(UCaseSafe(ctx.NumeUnitate), 150)))
            root.Add(New XAttribute("SubtitluDF", Left(antet.ObiectDDF, 150)))
            root.Add(New XAttribute("NrUnicInreg", Left(CualText(antet), 20)))
        End If
        If revizie IsNot Nothing Then
            root.Add(New XAttribute("Revizuirea", Left(revizie.NumarRev.ToString(CultureInfo.InvariantCulture), 3)))
            root.Add(New XAttribute("DataRevizuirii", DateNotafd(revizie.DataRev)))
        End If

        ' Secțiunea A. ABATERE DELIBERATĂ de la VBA: macheta folosea `createElement` (fără
        ' namespace) pentru copii, ceea ce produce elemente în NICIUN namespace — INVALID față
        ' de XSD-ul NOTAFD, care e `elementFormDefault="qualified"` (toate elementele trebuie în
        ' `mfp:anaf:dgti:notafd:declaratie:v1`). Aici TOATE elementele poartă namespace-ul,
        ' pentru un XML valid. (Atributele rămân ne-calificate — `attributeFormDefault="unqualified"`.)
        Dim sectA As New XElement(ns + "sectiuneaA")
        If antet IsNot Nothing Then sectA.Add(New XAttribute("compartiment_specialitate", Left(UCaseSafe(antet.Comp), 150)))
        If revizie IsNot Nothing Then
            sectA.Add(New XAttribute("obiect_fd_reviz_scurt", Left(revizie.DescScurta, 250)))
            sectA.Add(New XAttribute("obiect_fd_reviz_lung", Left(revizie.DescLunga, 500)))
        End If

        Dim angVal As New XElement(ns + "ang_legale_val", New XAttribute("ckbx_stab_tin_cont", "1"))
        For Each l As LinieSaRow In SafeEnum(linii)
            Dim row As New XElement(ns + "rowT_ang_pl_val")
            row.Add(New XAttribute("element_fd", Left(l.ElementFund, 150)))
            row.Add(New XAttribute("program", program))
            row.Add(New XAttribute("codSSI", If(l.SS, String.Empty)))
            row.Add(New XAttribute("param_fd", Left(l.ParametriiFund, 500)))
            row.Add(New XAttribute("valt_rev_prec", DocNumbers.Text(l.ValPrec, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("influente", DocNumbers.Text(l.ValCur, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("valt_actualiz", DocNumbers.Text(l.ValPrec + l.ValCur, DocNumberKind.NotafdWholeLei)))
            angVal.Add(row)
        Next
        sectA.Add(angVal)
        sectA.Add(New XElement(ns + "ang_legale_plati", New XAttribute("ckbx_fara_ang_emis_ancrt", "1")))
        root.Add(sectA)

        ' Secțiunea B
        Dim sectB As New XElement(ns + "sectiuneaB", New XAttribute("ckbx_secta_inreg_ctrl_ang", If(sectiuneaB, "1", "0")))
        For Each sb As SectiuneBRow In SafeEnum(sbRows)
            Dim row As New XElement(ns + "rowT_ang_ctrl_ang")
            row.Add(New XAttribute("cod_angajament", Left(sb.CodAngajament, 11)))
            row.Add(New XAttribute("indicator_angajament", Left(sb.CodIndicator, 3)))
            row.Add(New XAttribute("program", program))
            row.Add(New XAttribute("cod_SSI", Left(sb.CodSSI, 15)))
            row.Add(New XAttribute("sum_rezv_crdt_ang_af_rvz_prc", DocNumbers.Text(sb.CaAnterior, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("influente_c6", DocNumbers.Text(sb.Inf1, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("sum_rezv_crdt_ang_act", DocNumbers.Text(sb.CaAnterior + sb.Inf1, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("sum_rezv_crdt_bug_af_rvz_prc", DocNumbers.Text(sb.CbAnterior, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("influente_c9", DocNumbers.Text(sb.Inf2, DocNumberKind.NotafdWholeLei)))
            row.Add(New XAttribute("sum_rezv_crdt_bug_act", DocNumbers.Text(sb.CbAnterior + sb.Inf2, DocNumberKind.NotafdWholeLei)))
            sectB.Add(row)
        Next
        root.Add(sectB)

        Return XmlDeclNotafd & root.ToString()
    End Function

    ' ── InsereazaAtasamente ───────────────────────────────────────────────────

    ''' <summary>
    ''' Adaugă nodul «Attachments» pe rădăcina «form1»: NOTAFD.xml (base64) + fiecare fișier
    ''' din <paramref name="attRows"/> (DateFisier e deja base64). Întoarce XML-ul final.
    ''' </summary>
    Public Shared Function InsertAttachments(formXml As String, notafdXml As String,
                                             attRows As IEnumerable(Of AtasamentRow)) As String
        Dim doc As XDocument = XDocument.Parse(formXml)
        Dim root As XElement = doc.Root      ' form1

        Dim attachments As New XElement("Attachments")
        If Not String.IsNullOrEmpty(notafdXml) Then
            AddAttachment(attachments, "NOTAFD.xml", EncodeBase64(notafdXml))
        End If
        For Each a As AtasamentRow In SafeEnum(attRows)
            If Not String.IsNullOrEmpty(a.CaleFisier) AndAlso Not String.IsNullOrEmpty(a.DateFisier) Then
                AddAttachment(attachments, a.CaleFisier, a.DateFisier)   ' deja base64
            End If
        Next
        root.Add(attachments)

        Return XmlDeclForm & root.ToString()
    End Function

    Private Shared Sub AddAttachment(parent As XElement, fileName As String, base64Data As String)
        parent.Add(New XElement("Attachment",
                                New XElement("FileName", fileName),
                                New XElement("FileData", base64Data)))
    End Sub

    ''' <summary>
    ''' Base64 al textului NOTAFD. VEZI riscul de fidelitate din antetul clasei: VBA folosea
    ''' octeți ANSI (StrConv vbFromUnicode); aici folosim UTF-8.
    ''' </summary>
    Public Shared Function EncodeBase64(text As String) As String
        If text Is Nothing Then Return String.Empty
        Return Convert.ToBase64String(Encoding.UTF8.GetBytes(text))
    End Function

    ' ── Helperi ───────────────────────────────────────────────────────────────

    ' AdaugaSubnod: adaugă text DOAR când e ne-gol (element gol altfel, ca în VBA).
    Private Shared Sub AddNode(parent As XElement, name As String, value As String)
        If String.IsNullOrEmpty(value) Then
            parent.Add(New XElement(name))
        Else
            parent.Add(New XElement(name, value))
        End If
    End Sub

    ' Cell3 = SS + Left(clsf,2) + Replace(Mid(clsf,7),".","") — cu gărzi pentru șiruri scurte.
    Private Shared Function Cell3Of(l As LinieSaRow) As String
        Dim clsf As String = If(l.Clsf, String.Empty)
        Dim primele2 As String = If(clsf.Length >= 2, clsf.Substring(0, 2), clsf)
        Dim delaPoz7 As String = If(clsf.Length >= 7, clsf.Substring(6), String.Empty)
        Return If(l.SS, String.Empty) & primele2 & delaPoz7.Replace(".", String.Empty)
    End Function

    Private Shared Function CualText(antet As DdfAntet) As String
        Return antet.Cual.ToString(CultureInfo.InvariantCulture)
    End Function

    Private Shared Function DateForm(d As Date?) As String
        Return If(d.HasValue, d.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                  Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
    End Function

    Private Shared Function DateNotafd(d As Date?) As String
        Return If(d.HasValue, d.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                  Date.Today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture))
    End Function

    Private Shared Function UCaseSafe(s As String) As String
        Return If(s, String.Empty).ToUpperInvariant()
    End Function

    Private Shared Function Left(s As String, n As Integer) As String
        Dim v As String = If(s, String.Empty)
        Return If(v.Length <= n, v, v.Substring(0, n))
    End Function

    Private Shared Function SafeEnum(Of T)(items As IEnumerable(Of T)) As IEnumerable(Of T)
        Return If(items, Enumerable.Empty(Of T)())
    End Function

End Class

''' <summary>Slice 0081-02: which of the two PDFs of a revision is being built.</summary>
Public Enum DdfPdfMode
    ''' <summary>Before the send: header + section A + a placeholder section B (slice 0078-04); no captures.</summary>
    Interim = 0
    ''' <summary>After every forexecab action of the revision: header + A + B (+ captures, 0081-05).</summary>
    Final = 1
    ''' <summary>Bench only: header + section A and NOTHING of section B (no rows, option 1 explicitly unticked, in the form data and in NOTAFD); no captures.</summary>
    OnlyA = 2
End Enum
