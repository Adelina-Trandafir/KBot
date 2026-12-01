Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator

' Slice ME01-45: two tax codes. A test database (000_DEMO) has no data of its own: the files of another unit are moved into it.
' The SOURCE code is the one in the unit files (UNIT.CUI): it tells which Access e-invoice messages are the unit's and which Access
' partners carry the unit's own code. The TARGET code is the one typed on the form: where the data carries the source code as the unit's
' own (the unit of a new message, the code of an added partner), the target code is written instead. Nothing else is rewritten, and no
' row already in the target changes. When the two are the same, as for a real unit, nothing is rewritten at all.

''' <summary>The source and the target tax code of one run.</summary>
Friend NotInheritable Class AvcUnitCodes

    Public Sub New(k_source As String, k_target As String)
        Source = If(k_source, String.Empty).Trim()
        Target = If(k_target, String.Empty).Trim()
    End Sub

    ''' <summary>The tax code of the unit the files come from, as written in <c>UNIT.CUI</c>.</summary>
    Public ReadOnly Property Source As String

    ''' <summary>The tax code of the unit written into, as typed on the form.</summary>
    Public ReadOnly Property Target As String

    ''' <summary>True when both are known and name two different codes: only then something is rewritten.</summary>
    Public ReadOnly Property Differ As Boolean
        Get
            Return EfCui.Normalize(Source).Length > 0 AndAlso EfCui.Normalize(Target).Length > 0 AndAlso Not Same(Source, Target)
        End Get
    End Property

    ''' <summary>True for the unit's own code, source or target: no partner is ever linked by it.</summary>
    Public Function IsUnitCode(k_code As String) As Boolean
        Return EfCui.Normalize(k_code).Length > 0 AndAlso (Same(k_code, Source) OrElse Same(k_code, Target))
    End Function

    ''' <summary>True when this Access code is written into the target as another one.</summary>
    Public Function IsRewritten(k_code As String) As Boolean
        Return Differ AndAlso Same(k_code, Source)
    End Function

    ''' <summary>The code to write for an Access tax code: the source unit's becomes the target's (keeping «RO»); any other stays as it is.</summary>
    Public Function ForTarget(k_code As String) As String
        If Not IsRewritten(k_code) Then Return k_code
        Dim k_digits As String = EfCui.Normalize(Target)
        Return If(k_code.Trim().StartsWith("RO", StringComparison.OrdinalIgnoreCase), "RO" & k_digits, k_digits)
    End Function

    Private Shared Function Same(k_a As String, k_b As String) As Boolean
        Return String.Equals(EfCui.Normalize(k_a), EfCui.Normalize(k_b), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>
    ''' Reads <c>UNIT.CUI</c> of every ticked unit file into the context. A unit without a code, or ticked units with different codes, leave a
    ''' problem text in the context (it stops the verification and the write). Never throws: an unreadable file is such a problem too.
    ''' </summary>
    Public Shared Sub ReadSource(k_context As AvcContext)
        k_context.SourceCui = String.Empty
        k_context.SourceCuiProblem = String.Empty
        Try
            Dim k_codes As New List(Of (Unit As String, Code As String))()
            Dim k_missing As New List(Of String)()
            For Each k_unit In k_context.Units
                Dim k_label As String = k_context.UnitLabel(k_unit.IdUnitate)
                Dim k_code As String = String.Empty
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_table As String = AccessSchema.ResolveTableName(k_cn, "UNIT")
                    If k_table IsNot Nothing Then
                        Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_table)
                            ' the first row, as the e-invoice importer does
                            If k_reader.Read() Then k_code = AvcSql.AsText(k_reader.ValueOrMissing("CUI")).Trim()
                        End Using
                    End If
                End Using
                If EfCui.Normalize(k_code).Length = 0 Then
                    k_missing.Add(k_label)
                Else
                    k_codes.Add((k_label, k_code))
                End If
            Next
            If k_missing.Count > 0 Then
                k_context.SourceCuiProblem = "Fișierul unității nu are codul fiscal (tabelul UNIT, coloana CUI) la: " & String.Join(", ", k_missing) & "."
            ElseIf k_codes.Select(Function(k_c) EfCui.Normalize(k_c.Code)).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1 Then
                k_context.SourceCuiProblem = "Unitățile bifate au în fișiere coduri fiscale diferite (UNIT.CUI): " &
                    String.Join(", ", k_codes.Select(Function(k_c) $"{k_c.Unit} {k_c.Code}")) & ". Bifați numai unități cu același cod."
            ElseIf k_codes.Count > 0 Then
                k_context.SourceCui = k_codes(0).Code
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("AvcUnitCodes.ReadSource", ex)
            k_context.SourceCuiProblem = "Codul fiscal din fișierele unităților nu a putut fi citit: " & ex.Message
        End Try
    End Sub

    ''' <summary>Why the run cannot go on for want of a tax code; empty when both codes are there.</summary>
    Public Shared Function Problem(k_context As AvcContext) As String
        If k_context.SourceCuiProblem.Length > 0 Then Return k_context.SourceCuiProblem
        If EfCui.Normalize(k_context.SourceCui).Length = 0 Then Return "Codul fiscal din fișierele unităților nu a fost citit. Apăsați «Citește»."
        If EfCui.Normalize(k_context.CodFiscal).Length = 0 Then Return "Completați «Cod fiscal»: este codul unității în care se scrie."
        Return String.Empty
    End Function

    ''' <summary>The verification line with the two codes.</summary>
    Public Function Describe() As String
        Dim k_text As String = $"Cod fiscal sursă (din fișierele unităților): {Source}; cod fiscal țintă («Cod fiscal»): {Target}."
        If Not Differ Then Return k_text
        Return k_text & " Sunt diferite: mesajele de e-factură noi și partenerii adăugați care au codul sursă primesc codul țintă; rândurile existente nu se schimbă."
    End Function

    ''' <summary>"N … primesc codul fiscal «target» în loc de «source»": how many rows of a step are written with another code.</summary>
    Public Function RewrittenText(k_count As Long, k_what As String) As String
        Return $"{k_count.ToString(CultureInfo.InvariantCulture)} {k_what} primesc codul fiscal «{Target}» în loc de «{Source}»."
    End Function

End Class
