Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text.Json

Friend Module Program
    <STAThread>
    Friend Function Main(p_args As String()) As Integer
        If p_args.Length = 0 OrElse (p_args.Length = 1 AndAlso p_args(0) = "--help") Then
            Console.WriteLine("VRC.Manuale [--ss sursă-sector] <an=cale-tz.accdb> [an=cale-tz.accdb ...]")
            Return If(p_args.Length = 0, 2, 0)
        End If

        Try
            Dim sector As String = String.Empty
            Dim sourceArgs = p_args.AsEnumerable()
            If p_args(0) = "--ss" Then
                If p_args.Length < 3 Then Throw New ArgumentException("Indicați sursa-sector după --ss și cel puțin un fișier.")
                sector = p_args(1).Trim().ToUpperInvariant()
                If sector.Length = 0 OrElse sector.Length > 3 OrElse sector.Any(AddressOf Char.IsControl) Then
                    Throw New ArgumentException("Sursa-sector trebuie să aibă între 1 și 3 caractere.")
                End If
                sourceArgs = p_args.Skip(2)
            End If
            Dim sources = sourceArgs.Select(AddressOf ParseSource).OrderBy(Function(p_input) p_input.Year).ToList()
            If sources.Select(Function(p_input) p_input.Year).Distinct().Count() <> sources.Count OrElse
                sources.Select(Function(p_input) p_input.Path).Distinct(StringComparer.OrdinalIgnoreCase).Count() <> sources.Count Then
                Throw New ArgumentException("Indicați un fișier sursă distinct pentru fiecare an.")
            End If

            Dim outputs = sources.Select(Function(p_source) OutputPaths(p_source.Path, p_source.Year)).ToArray()
            For Each output In outputs
                For Each filePath In {output.Database, output.Report}
                    If File.Exists(filePath) OrElse Directory.Exists(filePath) Then
                        Throw New IOException($"Destinația există deja și conversia s-a oprit. {filePath}")
                    End If
                Next
            Next

            Dim sourceStage = Directory.CreateTempSubdirectory("VRC.Manuale-surse-").FullName
            Dim outputStages As New List(Of String)()
            Dim pending As New List(Of (StagedPath As String, FinalPath As String))()
            Try
                Dim converter As New ManualeConversion()
                Dim converted As New List(Of ManualeYear)()
                Dim provider As String = Nothing
                For Each source In sources
                    Dim copyPath = Path.Combine(sourceStage, $"tz_{source.Year}.accdb")
                    Dim sourceHash = Sha256Of(source.Path)
                    File.Copy(source.Path, copyPath)
                    If Sha256Of(copyPath) <> sourceHash OrElse Sha256Of(source.Path) <> sourceHash Then
                        Throw New IOException($"Sursa pentru {source.Year} s-a schimbat în timpul copierii. Închideți baza în Access și reluați.")
                    End If
                    Console.WriteLine($"Se citesc manualele pentru {source.Year}.")
                    converted.Add(converter.ConvertYear(source.Year, source.Path, sourceHash, sector, AccessFiles.ReadSource(copyPath, provider)))
                Next

                For index = 0 To converted.Count - 1
                    Dim result = converted(index)
                    Dim output = outputs(index)
                    Dim outputStage = Path.Combine(Path.GetDirectoryName(output.Database), ".vrc-manuale-" & Guid.NewGuid().ToString("N"))
                    Directory.CreateDirectory(outputStage)
                    outputStages.Add(outputStage)

                    Dim stagedDatabase = Path.Combine(outputStage, Path.GetFileName(output.Database))
                    Dim stagedReport = Path.Combine(outputStage, Path.GetFileName(output.Report))
                    AccessFiles.WriteDatabase(stagedDatabase, provider, result.Tables)
                    Dim report = New With {.Slice = "SLICE-VM01-03", .An = result.Report}
                    File.WriteAllText(stagedReport, JsonSerializer.Serialize(report, New JsonSerializerOptions With {.WriteIndented = True}))
                    pending.Add((stagedDatabase, output.Database))
                    pending.Add((stagedReport, output.Report))
                Next
                PublishOutputs(pending)
            Finally
                For Each folder In outputStages.Append(sourceStage)
                    Try
                        Directory.Delete(folder, recursive:=True)
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                        Console.Error.WriteLine($"Folderul temporar {folder} nu a putut fi șters. {ex.Message}")
                    End Try
                Next
            End Try

            Console.WriteLine("Conversia este gata.")
            For Each file In pending
                Console.WriteLine(file.FinalPath)
            Next
            Return 0
        Catch ex As Exception
            Console.Error.WriteLine(ex.Message)
            Return 1
        End Try
    End Function

    Private Function OutputPaths(p_source As String, p_year As Integer) As (Database As String, Report As String)
        Dim folder = Path.GetDirectoryName(p_source)
        Return (Path.Combine(folder, $"tz_{p_year}.accdb"), Path.Combine(folder, $"raport-conversie-{p_year}.json"))
    End Function

    Private Sub PublishOutputs(p_files As List(Of (StagedPath As String, FinalPath As String)))
        Dim published As New List(Of String)()
        Try
            For Each item In p_files
                File.Move(item.StagedPath, item.FinalPath)
                published.Add(item.FinalPath)
            Next
        Catch
            For Each filePath In Enumerable.Reverse(published)
                Try
                    File.Delete(filePath)
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    Console.Error.WriteLine($"Fișierul creat în această rulare a rămas la {filePath}. {ex.Message}")
                End Try
            Next
            Throw
        End Try
    End Sub

    Private Function ParseSource(p_specification As String) As (Year As Integer, Path As String)
        Dim separator = p_specification.IndexOf("="c)
        Dim year As Integer
        If separator <> 4 OrElse Not Integer.TryParse(p_specification.Substring(0, separator), NumberStyles.None,
                                                     CultureInfo.InvariantCulture, year) OrElse year < 1990 OrElse year > 2099 Then
            Throw New ArgumentException($"Argumentul «{p_specification}» trebuie să aibă forma an=cale-fisier.accdb.")
        End If
        Dim source = Path.GetFullPath(p_specification.Substring(separator + 1))
        If Not String.Equals(Path.GetExtension(source), ".accdb", StringComparison.OrdinalIgnoreCase) OrElse Not File.Exists(source) Then
            Throw New FileNotFoundException($"Sursa pentru {year} trebuie să fie un fișier .accdb existent. {source}")
        End If
        Return (year, source)
    End Function

    Private Function Sha256Of(p_path As String) As String
        Using stream = File.Open(p_path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
            Return Convert.ToHexString(SHA256.HashData(stream))
        End Using
    End Function
End Module
