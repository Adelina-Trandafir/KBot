Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice AV19-04: the supplier of a partner row the migration adds (plan <c>PLAN_FURNIZORI.md</c> §6.1, last paragraph), by the same
''' exact search as «Pregatire furnizori»: <c>Tip</c> 1, not the unit's own code, a fiscal code that passes the check and is in
''' <c>AVACONT_COMUN.Furnizori</c>. Nothing else links.
''' </summary>
Friend NotInheritable Class AvcSupplierLink

    Private ReadOnly _suppliers As New Dictionary(Of String, Long)(StringComparer.Ordinal)
    Private ReadOnly _own As HashSet(Of String)

    Private Sub New(k_own As HashSet(Of String))
        _own = k_own
    End Sub

    ''' <summary>The supplier of a partner; Nothing = none.</summary>
    Public Function IdFor(k_rawCode As String, k_tip As String) As Long?
        If If(k_tip, String.Empty).Trim() <> "1" OrElse _own.Contains(Digits(k_rawCode)) Then Return Nothing
        Dim k_code As String = AvcTaxCode.Normalize(k_rawCode)
        Dim k_id As Long
        If k_code.Length = 0 OrElse Not _suppliers.TryGetValue(k_code, k_id) Then Return Nothing
        Return k_id
    End Function

    ''' <summary>True for a partner that would have a supplier if «Furnizori» had its code.</summary>
    Public Function CouldBeSupplier(k_rawCode As String, k_tip As String) As Boolean
        Return If(k_tip, String.Empty).Trim() = "1" AndAlso Not _own.Contains(Digits(k_rawCode)) AndAlso
               AvcTaxCode.Normalize(k_rawCode).Length > 0
    End Function

    ''' <summary>A code without «RO», spaces and leading zeros, with no check: to compare a unit's own code.</summary>
    Public Shared Function Digits(k_code As String) As String
        Return EfCui.Normalize(k_code).TrimStart("0"c)
    End Function

    ''' <summary>The codes that are the unit's own in one run: from the unit files, from the form and the registered one of the database.</summary>
    Public Shared Function OwnCodes(k_context As AvcContext, k_registered As String) As HashSet(Of String)
        Dim k_result As New HashSet(Of String)(StringComparer.Ordinal)
        For Each k_code In {k_context.SourceCui, k_context.CodFiscal, k_registered}
            If Digits(k_code).Length > 0 Then k_result.Add(Digits(k_code))
        Next
        Return k_result
    End Function

    ''' <summary>The suppliers and the unit's own codes. Server I/O: logs and rethrows.</summary>
    Public Shared Function Load(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) As AvcSupplierLink
        Try
            Dim k_common As String = AvcSql.Quote(k_context.CommonDatabase)
            Dim k_registered As String = String.Empty
            Using k_cmd As New MySqlCommand(
                $"SELECT COALESCE(NULLIF(TRIM(d.`CodFiscal`), ''), u.`CF`) FROM {k_common}.`Unitati` u " &
                $"LEFT JOIN {k_common}.`Unitati_Date` d ON d.`DC` = u.`DC` WHERE u.`DC` = @dc", k_cn, k_transaction)
                k_cmd.Parameters.AddWithValue("@dc", k_context.TargetDatabase)
                k_registered = AvcSql.AsText(k_cmd.ExecuteScalar())
            End Using
            Dim k_result As New AvcSupplierLink(OwnCodes(k_context, k_registered))
            Using k_cmd As New MySqlCommand($"SELECT `CodFiscal`, `IdFurnizor` FROM {k_common}.`Furnizori`", k_cn, k_transaction)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result._suppliers(AvcSql.AsText(k_reader.GetValue(0))) = Convert.ToInt64(k_reader.GetValue(1), CultureInfo.InvariantCulture)
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSupplierLink.Load", ex)
            Throw
        End Try
    End Function

    ''' <summary>Why partners cannot be written in the target for want of the AV19 structure; empty when it is there. Server I/O: logs and rethrows.</summary>
    Public Shared Function StructureProblem(k_context As AvcContext, k_cn As MySqlConnection) As String
        Try
            Dim k_db As String = k_context.TargetDatabase
            Dim k_missing As New List(Of String)()
            If AvcSql.MissingColumns(k_cn, k_context.CommonDatabase, "Furnizori", {"IdFurnizor", "CodFiscal", "Denumire"}).Count > 0 Then
                k_missing.Add($"tabelul «Furnizori» din «{k_context.CommonDatabase}» (sql/AV19_02_01_comun.sql)")
            End If
            If AvcSql.MissingColumns(k_cn, k_db, "Parteneri", {"IdFurnizor"}).Count > 0 Then
                k_missing.Add($"coloana «Parteneri.IdFurnizor» din «{k_db}» (sql/AV19_02_02_sursa.sql și «Sincronizare»)")
            End If
            If AvcSql.MissingColumns(k_cn, k_db, AvcPartnerAccounts.Table, AvcPartnerAccounts.TableColumns).Count > 0 Then
                k_missing.Add($"tabelul «{AvcPartnerAccounts.Table}» cu titularul pe furnizor din «{k_db}» ({AvcPartnerAccounts.SqlFile})")
            End If
            k_missing.AddRange(AvcPersons.MissingStructure(k_cn, k_db))   ' slice AV20-01
            If k_missing.Count = 0 Then Return String.Empty
            Return "Lipsesc din bază: " & String.Join("; ", k_missing) & "."
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSupplierLink.StructureProblem", ex)
            Throw
        End Try
    End Function

End Class
