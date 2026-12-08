Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

' Saving of «Operațiuni necorelate»: «Salvează» (slice CAB0-06) saves ONLY the ticked rows, one note per
' number (slice 0088-05).
Partial Class CabNoteForm

    Private Const SaveCaption As String = "Nota de corecție"

    ' One note: number k_number, made of the grid rows k_rows. Its mistakes go to k_errors.
    Private Function BuildNote(k_number As Integer, k_rows As IEnumerable(Of Integer), k_errors As List(Of String)) As CabCorrectionNote
        Dim today As Date = Date.Today
        Dim commitments As List(Of String) = k_rows.Select(Function(i) _drafts(i).CommitmentCode).
            Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        If commitments.Count > 1 Then k_errors.Add(SharedNumberError(k_number, commitments))
        If _preparation.UsedNumbers.Contains(k_number) Then
            k_errors.Add($"Numărul {k_number} este deja folosit de o notă de corecție din {today.Year} pe server.")
        End If
        Dim note As New CabCorrectionNote With {
            .NoteNumber = k_number, .Year = today.Year, .NoteDate = today,
            .EntityName = CabCorrectionNoteRules.EntityName(txtDenumire.Text),
            .EntityTaxCode = CabCorrectionNoteRules.TaxCode(txtCif.Text)}
        For Each i As Integer In k_rows
            note.Corrections.Add(_drafts(i))
        Next
        k_errors.AddRange(CabCorrectionNoteRules.Validate(note).Select(Function(x) $"Nota nr. {k_number}: {x}"))
        Return note
    End Function

    Private Shared Function SharedNumberError(k_number As Integer, k_commitments As IEnumerable(Of String)) As String
        Return $"Numărul {k_number} este dat la angajamente diferite ({String.Join(", ", k_commitments)}): " &
               "fiecare angajament nou are numărul lui."
    End Function

    Private Sub ShowNotSaved(k_errors As List(Of String))
        lblStare.Text = "Nu s-a salvat nimic."
        KBotMessage.Show(Me, "Nu s-a salvat nimic:" & Environment.NewLine & Environment.NewLine &
                         String.Join(Environment.NewLine, k_errors.Distinct().Select(Function(x) "• " & x)),
                         SaveCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ''' <summary>
    ''' Stores the notes (one server transaction), then makes one PDF per note on this computer; a PDF that
    ''' fails goes to <paramref name="k_pdfWarnings"/>. False = nothing was saved (the operator was told). The
    ''' grid, the editors and «Ieșire» are off meanwhile.
    ''' </summary>
    Private Async Function StoreNotesAsync(k_notes As List(Of CabCorrectionNote), k_pdfWarnings As List(Of String)) As Task(Of Boolean)
        _saving = True
        UpdateSaveEnabled()
        tlyCorp.Enabled = False
        btnInchide.Enabled = False
        UseWaitCursor = True
        Try
            lblStare.Text = If(k_notes.Count = 1, "Se salvează nota...", $"Se salvează {k_notes.Count} note...")
            Try
                ' All or nothing: the server stores every note in one transaction.
                Await _gate.RunAsync(Function() _api.SaveCabNotesAsync(k_notes, CancellationToken.None))
            Catch ex As ApiException
                GlobalErrorLog.Write("CabNoteForm.StoreNotesAsync.Save", ex)
                lblStare.Text = "Nu s-a salvat nimic."
                KBotMessage.Show(Me, "Nu s-a salvat nimic: " & ex.Message, SaveCaption,
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try

            ' One PDF per note (operator: two numbers = two documents), on THIS computer only. Slice CAB0-04
            ' (operator, 08.12.2026): an unsigned PDF NEVER goes to the server; the first one stored there is
            ' the signed one (PdfSigningSession).
            For Each note As CabCorrectionNote In k_notes
                lblStare.Text = $"Se face PDF-ul notei nr. {note.NoteNumber}..."
                Dim current As CabCorrectionNote = note
                Try
                    Await Task.Run(Function() CabNoteFiles.Generate(current))
                Catch ex As Exception
                    ' The note IS saved: the failure is a warning, never a reason to ask for the save again.
                    GlobalErrorLog.Write("CabNoteForm.StoreNotesAsync.Pdf", ex)
                    k_pdfWarnings.Add($"Nota nr. {note.NoteNumber}: PDF-ul nu a putut fi făcut ({ex.Message}); " &
                                      "se poate genera din nou din vederea «Note corecție».")
                End Try
            Next
            Return True
        Finally
            _saving = False
            UseWaitCursor = False
            tlyCorp.Enabled = True
            btnInchide.Enabled = True
        End Try
    End Function

    ''' <summary>
    ''' Slice CAB0-06: saves ONLY the ticked (complete) rows, one note per number, all or nothing. The
    ''' saved rows leave the grid, the others stay with what was filled, and the window closes when none is
    ''' left. A saved number cannot be used again, so an unticked row holding one moves to the next free
    ''' number, after the operator agrees. UI boundary (async Sub): log and tell, never rethrow.
    ''' </summary>
    Private Async Sub btnSalveaza_Click(sender As Object, e As EventArgs) Handles btnSalveaza.Click
        Try
            If _skippedMode OrElse _saving Then Return
            Dim k_ticked As List(Of Integer) = Enumerable.Range(0, _operations.Count).
                Where(Function(i) RowProblems(i).Count = 0).ToList()
            If k_ticked.Count = 0 Then Return

            Dim k_errors As New List(Of String)()
            Dim k_notes As New List(Of CabCorrectionNote)()
            For Each k_group In k_ticked.GroupBy(AddressOf RowNumber).OrderBy(Function(k_g) k_g.Key)
                k_notes.Add(BuildNote(k_group.Key, k_group, k_errors))
            Next

            ' Unticked rows holding a number that is about to be used up.
            Dim k_sharing As New List(Of Integer)()
            For Each k_note As CabCorrectionNote In k_notes
                Dim k_number As Integer = k_note.NoteNumber
                Dim k_open As List(Of Integer) = Enumerable.Range(0, _operations.Count).
                    Where(Function(i) Not k_ticked.Contains(i) AndAlso RowNumber(i) = k_number).ToList()
                ' The same number on two angajamente is the same mistake whether the row is ticked or not.
                Dim k_commitment As String = k_note.Corrections(0).CommitmentCode
                Dim k_others As List(Of String) = k_open.Select(Function(i) _drafts(i).CommitmentCode).
                    Where(Function(k_c) Not String.IsNullOrEmpty(k_c) AndAlso Not String.Equals(k_c, k_commitment, StringComparison.OrdinalIgnoreCase)).
                    Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                If k_others.Count > 0 Then k_errors.Add(SharedNumberError(k_number, {k_commitment}.Concat(k_others)))
                k_sharing.AddRange(k_open)
            Next
            If k_errors.Count > 0 Then
                ShowNotSaved(k_errors)
                Return
            End If

            ' Old number -> new one: rows that shared a number keep sharing the new one.
            Dim k_newNumbers As New Dictionary(Of Integer, Integer)()
            For Each k_old As Integer In k_sharing.Select(AddressOf RowNumber).Distinct().OrderBy(Function(k_n) k_n)
                k_newNumbers(k_old) = NextFreeNumber(-1, k_newNumbers.Values)
            Next
            If k_sharing.Count > 0 Then
                Dim k_rows As String = String.Join(Environment.NewLine, k_sharing.Select(
                    Function(i) $"• {_operations(i).TreasuryReference} / nr. {_operations(i).DocumentNumber}: numărul {k_newNumbers(RowNumber(i))}"))
                Dim k_question As String = "Se salvează doar rândurile bifate." & Environment.NewLine & Environment.NewLine &
                    "Rândurile nebifate de mai jos au un număr de notă care se folosește acum și vor primi altul:" &
                    Environment.NewLine & k_rows & Environment.NewLine & Environment.NewLine & "Continui?"
                If KBotMessage.Show(Me, k_question, SaveCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            End If

            ' Taken before the grid changes: the indexes are of the grid as it is now.
            Dim k_gone As List(Of UncorrectedOperation) = k_ticked.Select(Function(i) _operations(i)).ToList()
            Dim k_pdfWarnings As New List(Of String)()
            If Not Await StoreNotesAsync(k_notes, k_pdfWarnings) Then Return

            _savedNotes.AddRange(k_notes)
            For Each k_note As CabCorrectionNote In k_notes
                _preparation.UsedNumbers.Add(k_note.NoteNumber)
            Next
            For Each i As Integer In k_sharing
                _numberTexts(i) = k_newNumbers(RowNumber(i)).ToString(CultureInfo.InvariantCulture)
            Next
            RemoveRows(k_gone)
            If k_pdfWarnings.Count > 0 Then
                Dim k_summary As String = If(k_notes.Count = 1,
                    $"Nota nr. {k_notes(0).NoteNumber} a fost salvată.",
                    $"Au fost salvate {k_notes.Count} note: nr. {String.Join(", ", k_notes.Select(Function(k_n) k_n.NoteNumber))}.")
                KBotMessage.Show(Me, k_summary & Environment.NewLine & Environment.NewLine & String.Join(Environment.NewLine, k_pdfWarnings),
                                 SaveCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            ' Slice 0088-09: the note has no signatures yet, so it is NOT offered for upload into CAB here;
            ' the operator signs it in «Note corecție» and uploads it from there.
            If _operations.Count = 0 Then
                DialogResult = DialogResult.OK
                Close()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("CabNoteForm.btnSalveaza_Click", ex)
            lblStare.Text = "Salvarea s-a oprit. Detalii în jurnalul de erori."
            KBotMessage.Show(Me, "Salvarea notelor s-a oprit: " & ex.Message, SaveCaption,
                             MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UpdateSaveEnabled()
        End Try
    End Sub

End Class
