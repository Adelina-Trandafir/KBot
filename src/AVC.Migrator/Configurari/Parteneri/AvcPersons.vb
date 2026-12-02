Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice AV20-01: the natural persons (plan <c>PLAN_AV_BURSE.md</c> §5.3, P1-P10). After partners are written, every partner of ANY
''' <c>Tip</c> whose <c>CodFiscal</c> is a valid CNP points at its person (<c>Parteneri.IdOm</c>, table <c>Persoane</c>: <c>IdOm</c> is the
''' key, the CNP is unique). The doubles of Access (the same CNP on several codes) all point at the same person, and the accounts written
''' on those rows go to the person. <c>Tip</c> stays as it is.
''' </summary>
''' <remarks>
''' The statements are the data part of <c>sql/AV20_01_01_persoane.sql</c> (change both or none); they only take partners without a
''' person, so running them after every step that adds partners is safe. The person's name is the one of the named partner with the
''' smallest <c>IdPartener</c>; a CNP whose partners all have an empty name gets no person (nothing is invented). A partner without a
''' valid CNP keeps <c>IdOm</c> empty and is named in the report (P9).
''' </remarks>
Friend NotInheritable Class AvcPersons

    Public Const Table As String = "Persoane"
    Public Const SqlFile As String = "sql/AV20_01_01_persoane.sql"
    Private Const ScholarType As String = "3"
    Private Const CnpLength As Integer = 13
    Private Shared ReadOnly Weights As Integer() = {2, 7, 9, 1, 4, 6, 3, 5, 8, 2, 7, 9}
    ' Counties 80 and 81 are not a county: persons born abroad who later got a Romanian CNP.
    Private Shared ReadOnly ForeignBorn As Integer() = {80, 81}

    ' Index in LinkStatements of the UPDATE that sets Parteneri.IdOm (its row count is the number of partners linked).
    Private Const LinkIndex As Integer = 8

    Private Shared ReadOnly LinkStatements As String() = {
        "DROP TEMPORARY TABLE IF EXISTS av20_cnp",
        "CREATE TEMPORARY TABLE av20_cnp (IdPartener int NOT NULL PRIMARY KEY, Cnp char(13) NOT NULL, Nume varchar(255) NOT NULL, " &
            "Adresa varchar(255) NULL, KEY IX_av20_cnp (Cnp)) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci",
        "INSERT INTO av20_cnp (IdPartener, Cnp, Nume, Adresa) SELECT x.IdPartener, x.Cnp, x.Nume, x.Adresa " &
            "FROM (SELECT P.IdPartener, REGEXP_REPLACE(COALESCE(P.CodFiscal, ''), '[[:space:]]', '') AS Cnp, " &
            "LEFT(TRIM(COALESCE(P.DenumirePartener, '')), 255) AS Nume, NULLIF(LEFT(TRIM(COALESCE(P.Adresa, '')), 255), '') AS Adresa " &
            "FROM Parteneri P WHERE P.IdOm IS NULL) x WHERE x.Cnp REGEXP '^[1-9][0-9]{12}$'",
        "DELETE FROM av20_cnp WHERE CAST(SUBSTRING(Cnp, 4, 2) AS UNSIGNED) > 12 OR CAST(SUBSTRING(Cnp, 6, 2) AS UNSIGNED) > 31 " &
            "OR (CAST(SUBSTRING(Cnp, 8, 2) AS UNSIGNED) > 52 AND SUBSTRING(Cnp, 8, 2) NOT IN ('80', '81')) " &
            "OR IF(" & ControlSum() & " = 10, 1, " & ControlSum() & ") <> CAST(SUBSTRING(Cnp, 13, 1) AS UNSIGNED)",
        "DROP TEMPORARY TABLE IF EXISTS av20_prim",
        "CREATE TEMPORARY TABLE av20_prim (Cnp char(13) NOT NULL PRIMARY KEY, IdPartener int NOT NULL) " &
            "CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci",
        "INSERT INTO av20_prim (Cnp, IdPartener) SELECT Cnp, MIN(IdPartener) FROM av20_cnp WHERE Nume <> '' GROUP BY Cnp",
        "INSERT INTO Persoane (CNP, Nume, Adresa) SELECT t.Cnp, t.Nume, t.Adresa FROM av20_cnp t " &
            "JOIN av20_prim m ON m.IdPartener = t.IdPartener WHERE NOT EXISTS (SELECT 1 FROM Persoane O WHERE O.CNP = t.Cnp)",
        "UPDATE Parteneri P JOIN av20_cnp t ON t.IdPartener = P.IdPartener JOIN Persoane O ON O.CNP = t.Cnp " &
            "SET P.IdOm = O.IdOm WHERE P.IdOm IS NULL",
        "DROP TEMPORARY TABLE av20_prim",
        "DROP TEMPORARY TABLE av20_cnp",
        "UPDATE Parteneri_Conturi c JOIN (SELECT MIN(c2.IdCont) AS IdCont FROM Parteneri_Conturi c2 " &
            "JOIN Parteneri p2 ON p2.IdPartener = c2.IdPartener WHERE p2.IdOm IS NOT NULL " &
            "AND NOT EXISTS (SELECT 1 FROM Parteneri_Conturi k WHERE k.IdOm = p2.IdOm AND k.IBAN = c2.IBAN) " &
            "GROUP BY p2.IdOm, c2.IBAN) m ON m.IdCont = c.IdCont JOIN Parteneri p ON p.IdPartener = c.IdPartener " &
            "LEFT JOIN (SELECT DISTINCT IdOm FROM Parteneri_Conturi WHERE IdOm IS NOT NULL AND Implicit = 1) d ON d.IdOm = p.IdOm " &
            "SET c.Implicit = IF(d.IdOm IS NULL, c.Implicit, 0), c.IdOm = p.IdOm, c.IdPartener = NULL",
        "UPDATE Parteneri_Angajamente_Indicatori I JOIN Parteneri_Conturi c ON c.IdCont = I.IdCont " &
            "JOIN Parteneri p ON p.IdPartener = c.IdPartener JOIN Parteneri_Conturi k ON k.IdOm = p.IdOm AND k.IBAN = c.IBAN " &
            "SET I.IdCont = k.IdCont WHERE p.IdOm IS NOT NULL",
        "DELETE c FROM Parteneri_Conturi c JOIN Parteneri p ON p.IdPartener = c.IdPartener " &
            "JOIN Parteneri_Conturi k ON k.IdOm = p.IdOm AND k.IBAN = c.IBAN WHERE p.IdOm IS NOT NULL",
        "UPDATE Parteneri_Conturi c JOIN (SELECT IdOm, MIN(IdCont) AS Pastrat FROM Parteneri_Conturi " &
            "WHERE IdOm IS NOT NULL AND Implicit = 1 GROUP BY IdOm HAVING COUNT(*) > 1) x ON x.IdOm = c.IdOm " &
            "SET c.Implicit = 0 WHERE c.Implicit = 1 AND c.IdCont <> x.Pastrat",
        "UPDATE Parteneri_Conturi c JOIN (SELECT MIN(IdCont) AS IdCont FROM Parteneri_Conturi " &
            "WHERE IdOm IS NOT NULL GROUP BY IdOm HAVING COUNT(*) = 1 AND MAX(Implicit) = 0) u ON u.IdCont = c.IdCont " &
            "SET c.Implicit = 1"}

    Private Sub New()
    End Sub

    ' The weighted sum of the first 12 digits modulo 11, in SQL.
    Private Shared Function ControlSum() As String
        Dim k_terms As New List(Of String)()
        For k_index As Integer = 0 To Weights.Length - 1
            k_terms.Add($"SUBSTRING(Cnp, {k_index + 1}, 1) * {Weights(k_index)}")
        Next
        Return "MOD(" & String.Join(" + ", k_terms) & ", 11)"
    End Function

    ''' <summary>
    ''' The CNP of a fiscal code (spaces dropped) when it is valid, else empty: the rule of vercnp as ported in
    ''' <c>routes/adechit/domain.py</c> (month up to 12, day up to 31, county up to 52 or 80 / 81, the control digit), plus a first digit
    ''' other than 0. The same rule as <c>utils/persoane.py</c> and the SQL file.
    ''' </summary>
    Public Shared Function CnpOf(k_code As String) As String
        Dim k_cnp As String = New String(If(k_code, String.Empty).Where(Function(k_c) Not Char.IsWhiteSpace(k_c)).ToArray())
        If k_cnp.Length <> CnpLength OrElse Not k_cnp.All(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c) OrElse k_cnp(0) = "0"c Then Return String.Empty
        If Digits(k_cnp, 3, 2) > 12 OrElse Digits(k_cnp, 5, 2) > 31 Then Return String.Empty
        Dim k_county As Integer = Digits(k_cnp, 7, 2)
        If k_county > 52 AndAlso Not ForeignBorn.Contains(k_county) Then Return String.Empty
        Dim k_sum As Integer = 0
        For k_index As Integer = 0 To Weights.Length - 1
            k_sum += Digits(k_cnp, k_index, 1) * Weights(k_index)
        Next
        Dim k_control As Integer = k_sum Mod 11
        If k_control = 10 Then k_control = 1
        Return If(k_control = Digits(k_cnp, 12, 1), k_cnp, String.Empty)
    End Function

    Private Shared Function Digits(k_text As String, k_start As Integer, k_length As Integer) As Integer
        Return Integer.Parse(k_text.Substring(k_start, k_length), CultureInfo.InvariantCulture)
    End Function

    ''' <summary>A partner that looks like a person: a scholarship beneficiary (Tip 3) or a code of 13 digits.</summary>
    Private Shared Function LooksLikePerson(k_code As String, k_type As String) As Boolean
        Dim k_compact As String = New String(If(k_code, String.Empty).Where(Function(k_c) Not Char.IsWhiteSpace(k_c)).ToArray())
        Return If(k_type, String.Empty).Trim() = ScholarType OrElse
               (k_compact.Length = CnpLength AndAlso k_compact.All(Function(k_c) k_c >= "0"c AndAlso k_c <= "9"c))
    End Function

    ''' <summary>
    ''' Verification of the partners a step adds (each with the type it is written with): how many get a person, and (P9) the ones that
    ''' look like persons and get none, with the reason.
    ''' </summary>
    Public Shared Sub AddFindings(k_findings As List(Of Finding), k_context As AvcContext, k_area As String,
                                  k_news As IEnumerable(Of (Row As AvcPartnerRow, Type As String)))
        Dim k_persons As Integer = 0
        Dim k_without As New List(Of (Row As AvcPartnerRow, Reason As String))()
        For Each k_item In k_news
            Dim k_cnp As String = CnpOf(k_item.Row.CodFiscal)
            If k_cnp.Length > 0 AndAlso k_item.Row.Denumire.Trim().Length > 0 Then
                k_persons += 1
            ElseIf k_cnp.Length > 0 Then
                k_without.Add((k_item.Row, "CNP valid, dar fără denumire"))
            ElseIf LooksLikePerson(k_item.Row.CodFiscal, k_item.Type) Then
                k_without.Add((k_item.Row, If(k_item.Row.CodFiscal.Trim().Length = 0, "fără CNP", "CNP nevalid")))
            End If
        Next
        k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, k_area, "IdOm",
                                   $"{k_persons} dintre partenerii noi au CNP valid și se leagă de persoana lor din «{Table}».", k_persons))
        If k_without.Count = 0 Then Return
        k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.REZUMAT, FindingClass.Atentie, k_area, "IdOm",
                           $"{k_without.Count} parteneri noi par persoane fizice, dar nu au CNP valid: intră fără persoană (nu se inventează CNP-uri)", k_without.Count).
            WithDetail(String.Join(vbLf, k_without.Select(Function(k_w) $"unitatea {k_context.UnitLabel(k_w.Row.IdUnitate)}, cod {k_w.Row.CodPartener} «{k_w.Row.Denumire}», " &
                                                                        $"cod fiscal «{k_w.Row.CodFiscal}»: {k_w.Reason}"))),
            k_without.Select(Function(k_w) k_w.Row.SourceRow)))
    End Sub

    ''' <summary>
    ''' Inside the write, after partners were added: the partners without a person that have a valid CNP get it (added when missing), and
    ''' the accounts written on their rows go to the person. Returns how many partners were linked. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Link(k_cn As MySqlConnection, k_transaction As MySqlTransaction, k_dump As SqlDumpWriter) As Integer
        Try
            Dim k_linked As Integer = 0
            For k_index As Integer = 0 To LinkStatements.Length - 1
                Using k_cmd As New MySqlCommand(LinkStatements(k_index), k_cn, k_transaction)
                    k_dump.WriteStatement(Table, LinkStatements(k_index))
                    Dim k_rows As Integer = k_cmd.ExecuteNonQuery()
                    If k_index = LinkIndex Then k_linked = k_rows
                End Using
            Next
            Return k_linked
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPersons.Link", ex)
            Throw
        End Try
    End Function

    ''' <summary>What the target lacks of the AV20-01 structure, one text per piece (empty when it is all there). Server I/O: the caller logs.</summary>
    Public Shared Function MissingStructure(k_cn As MySqlConnection, k_db As String) As List(Of String)
        Dim k_missing As New List(Of String)()
        If AvcSql.MissingColumns(k_cn, k_db, Table, {"IdOm", "CNP", "Nume", "Adresa"}).Count > 0 Then
            k_missing.Add($"tabelul «{Table}» din «{k_db}» ({SqlFile})")
        End If
        If AvcSql.MissingColumns(k_cn, k_db, "Parteneri", {"IdOm"}).Count > 0 Then
            k_missing.Add($"coloana «Parteneri.IdOm» din «{k_db}» ({SqlFile})")
        End If
        If AvcSql.MissingColumns(k_cn, k_db, AvcPartnerAccounts.Table, {"IdOm"}).Count > 0 Then
            k_missing.Add($"coloana «{AvcPartnerAccounts.Table}.IdOm» din «{k_db}» ({SqlFile})")
        End If
        Return k_missing
    End Function

End Class
