Option Strict On
Imports System.Collections.Generic
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

' Slice CAB0-09: the right click menu of the notes tree -- the delete of a note nobody has signed, as the
' ordonantare tree does it (OrdView). The view only offers it; the confirmation and the delete are the shell's.
Partial Public Class NoteCabView

    Private Const MenuDelete As String = "sterge"
    Private Const MenuDeleteMonth As String = "sterge-luna"

    ''' <summary>
    ''' A signature on the note: the roles the server holds, or a signed copy kept on this computer that has not
    ''' reached the server yet. A signed note is not deleted.
    ''' </summary>
    Friend Shared Function IsSignedForDelete(k_note As CabCorrectionNote, k_unit As String) As Boolean
        If k_note Is Nothing Then Return False
        Return k_note.IsSigned OrElse PendingPdfUploads.TryGet(PdfDocKind.Nc, k_note.IdNc, k_unit) IsNot Nothing
    End Function

    ' A signed note: no menu. A month: the delete of all its notes, only when none is signed.
    Private Sub ShowDeleteMenu(k_node As AdvancedTreeControl.TreeItem)
        If _deleteNotes Is Nothing OrElse DirectorMode.IsActive(_session) Then Return
        Dim k_payload As CabNoteNodePayload = TryCast(k_node?.Tag, CabNoteNodePayload)
        If k_payload Is Nothing OrElse k_payload.Notes.Count = 0 Then Return
        Dim k_unit As String = PendingPdfUploads.UnitOf(_apiClient)
        If k_payload.Notes.Any(Function(n) IsSignedForDelete(n, k_unit)) Then Return

        Dim k_entry As CustomPopupItem =
            If(k_payload.Note IsNot Nothing,
               New CustomPopupItem(MenuDelete, "Șter&ge nota"),
               New CustomPopupItem(MenuDeleteMonth, "Șterge &TOATE notele lunii"))
        Dim k_notes As List(Of CabCorrectionNote) = k_payload.Notes.ToList()
        Dim k_label As String = If(k_payload.Note IsNot Nothing, String.Empty,
            $"luna {MonthLabel(k_notes(0).NoteDate.Month)} {k_notes(0).NoteDate.Year}")
        Dim k_menu As New CustomPopup(New List(Of CustomPopupItem) From {k_entry})
        AddHandler k_menu.ItemClicked,
            Sub(s As Object, ev As CustomPopupItemEventArgs) RunDeleteMenu(ev.Item.Key, k_notes, k_label)
        k_menu.ShowAtCursor(tree)
    End Sub

    ' UI boundary (menu click, the delete is not awaited -- it reports its own failures): log and swallow.
    Private Sub RunDeleteMenu(k_key As String, k_notes As List(Of CabCorrectionNote), k_label As String)
        Try
            If k_key <> MenuDelete AndAlso k_key <> MenuDeleteMonth Then
                Throw New ArgumentException($"Comandă de meniu necunoscută: {k_key}", NameOf(k_key))
            End If
            _deleteNotes(FindForm(), k_notes, k_label)
        Catch ex As Exception
            GlobalErrorLog.Write("NoteCabView.RunDeleteMenu", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The shell is about to delete these notes: when one of them is on screen, its document is let go (Adobe
    ''' frees the file) and nothing stays selected.
    ''' </summary>
    Friend Sub LetGoBeforeDelete(k_notes As IReadOnlyList(Of CabCorrectionNote))
        Try
            If _selected Is Nothing OrElse Not k_notes.Any(Function(n) n.IdNc = _selected.IdNc) Then Return
            EndSigning()
            ReleaseDocument()
            _selected = Nothing
            _resolvedPath = Nothing
            _resolvedFor = 0
            _reopenOnClick = 0
            PushToActivePage()
        Catch ex As Exception
            GlobalErrorLog.Write("NoteCabView.LetGoBeforeDelete", ex)
            Throw
        End Try
    End Sub

End Class
