Option Strict On
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The «Vizualizare» / «Documente» tabs above the first grid (slice EXT0-02), as in the DDF and ORD views.
''' «Vizualizare» is what the panel always showed. «Documente» replaces ALL of it, top to bottom (operator, 10.12.2026,
''' as the DDF and ORD views do), with the ORIGINAL PDF of the statement that was selected, in the same
''' <see cref="ReaderHostPreview"/> (PDFV2) the other document views use. The statement is the one the grids had selected
''' (the first header of the node when a node is clicked); the grids keep filling while hidden. The panel does not talk to the API: the host gives a <see cref="DocumentResolver"/>
''' that returns the path of the PDF on this computer (the server copy through the cache).
'''
''' <para>Nothing is generated and nothing is signed or uploaded here: the PDF is the signed file as the bank sent it.</para>
''' </summary>
Partial Public Class ExtrasePanel

    Private Const PAGE_VIZUALIZARE As String = "vizualizare"
    Private Const PAGE_DOCUMENTE As String = "documente"

    ' The statement on screen in the PDF surface: «IdExh|sha» -- a reload of the same statement does not reopen Adobe.
    ' Nothing = the surface holds nothing.
    Private _docKey As String
    ' Stale guard of the async load: the latest request wins.
    Private _docToken As Integer

    ''' <summary>Returns the path of a statement's PDF on this computer, or Nothing when there is none. Set by the host.</summary>
    <ComponentModel.Browsable(False)>
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property DocumentResolver As Func(Of ExtrasAntet, Task(Of String))

    ''' <summary>The «Vizualizare» / «Documente» bar above the grids. Off where the host has no PDF to show (the window).</summary>
    <ComponentModel.DefaultValue(False)>
    Public Property ShowDocumentNav As Boolean
        Get
            Return navSub.Visible
        End Get
        Set(value As Boolean)
            If navSub.Visible = value Then Return
            navSub.Visible = value
            ' Without the bar there is no way back from the PDF: the grids return.
            If Not value AndAlso String.Equals(navSub.SelectedKey, PAGE_DOCUMENTE, StringComparison.Ordinal) Then
                navSub.SelectedKey = PAGE_VIZUALIZARE
            End If
        End Set
    End Property

    ' Called once from the constructor: the first tab is «Vizualizare».
    Private Sub InitDocumentNav()
        navSub.SelectedKey = PAGE_VIZUALIZARE
    End Sub

    ' The PDF tab is chosen (and the bar is on screen).
    Private ReadOnly Property DocMode As Boolean
        Get
            Return navSub.Visible AndAlso String.Equals(navSub.SelectedKey, PAGE_DOCUMENTE, StringComparison.Ordinal)
        End Get
    End Property

    Private Sub NavSub_SelectionChanged(key As String) Handles navSub.SelectionChanged
        Try
            ApplyLowerPane()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("ExtrasePanel.NavSub_SelectionChanged", ex)
        End Try
    End Sub

    ' Adobe may start only on a surface that is on screen: the load waits for the surface to become visible.
    Private Sub PreviewPdf_VisibleChanged(sender As Object, e As EventArgs) Handles previewPdf.VisibleChanged
        Try
            RefreshDocument()
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("ExtrasePanel.PreviewPdf_VisibleChanged", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The area under the tabs follows the tab: the PDF over everything under «Documente»; the grids under
    ''' «Vizualizare» (their own panes are set by <c>ShowNode</c>). Leaving «Documente» lets the document go.
    ''' </summary>
    Private Sub ApplyLowerPane()
        Dim doc As Boolean = DocMode
        innerSplit.Visible = Not doc
        previewPdf.Visible = doc
        If doc Then
            RefreshDocument()
        Else
            ReleaseDocument()
        End If
    End Sub

    ' The statement the selected row of the top grid belongs to (a header row, or the header of an operation).
    Private Function CurrentAntet() As ExtrasAntet
        Dim detalii As Boolean = _current IsNot Nothing AndAlso (_current.IsDay OrElse _display = ExtraseDisplayMode.OperatiiDetalii)
        Dim grid As KBotDataView = If(detalii, gridZi, gridAntete)
        Return AntetOf(grid.CurrentRow)
    End Function

    ''' <summary>Shows the PDF of the selected statement when «Documente» is chosen and the surface is on screen.</summary>
    Private Sub RefreshDocument()
        If Not DocMode OrElse Not previewPdf.Visible Then Return
        Dim antet As ExtrasAntet = CurrentAntet()
        Dim key As String = If(antet Is Nothing, "-", antet.IdExh.ToString(Globalization.CultureInfo.InvariantCulture) & "|" & antet.PdfSha256)
        If String.Equals(key, _docKey, StringComparison.Ordinal) Then Return
        _docKey = key
        _docToken += 1
        If antet Is Nothing Then
            previewPdf.ShowNotice("Selectați un extras.")
            Return
        End If
        LoadDocumentAsync(antet, _docToken)
    End Sub

    ' UI boundary (started without await): logs and SHOWS the error on the surface.
    Private Async Sub LoadDocumentAsync(antet As ExtrasAntet, token As Integer)
        Try
            If _documentResolver Is Nothing Then Throw New InvalidOperationException("DocumentResolver is not set on the Extrase panel.")
            previewPdf.ShowNotice("Se aduce extrasul…")
            Dim k_path As String = Await _documentResolver(antet).ConfigureAwait(True)
            If token <> _docToken OrElse IsDisposed OrElse Not DocMode Then Return
            If String.IsNullOrEmpty(k_path) Then
                previewPdf.ShowNotice(ExtrasPdfActions.MissingMessage(antet))
                Return
            End If
            previewPdf.ShowDocument(k_path, True)
        Catch ex As Exception
            GlobalErrorLog.Write("ExtrasePanel.LoadDocumentAsync", ex)
            If token <> _docToken OrElse IsDisposed Then Return
            _docKey = Nothing   ' the next selection tries again
            previewPdf.ShowNotice("Extrasul nu a putut fi adus: " & ex.Message)
        End Try
    End Sub

    ''' <summary>Closes the document shown in Adobe (the host put the view away, or «Vizualizare» was chosen).</summary>
    Public Sub ReleaseDocument()
        Try
            _docToken += 1
            If _docKey Is Nothing Then Return
            _docKey = Nothing
            previewPdf.Clear()
        Catch ex As Exception
            ' UI boundary (called from view switches): log and swallow.
            GlobalErrorLog.Write("ExtrasePanel.ReleaseDocument", ex)
        End Try
    End Sub

    ''' <summary>
    ''' The view is about to be put away: back to «Vizualizare» (a tab without a PDF) and the document is let go, so Adobe
    ''' is closed while nobody looks at it (slice 0113-01 rule).
    ''' </summary>
    Public Sub PutAwayDocument()
        Try
            If DocMode Then navSub.SelectedKey = PAGE_VIZUALIZARE
            ReleaseDocument()
        Catch ex As Exception
            GlobalErrorLog.Write("ExtrasePanel.PutAwayDocument", ex)
            Throw
        End Try
    End Sub

End Class
