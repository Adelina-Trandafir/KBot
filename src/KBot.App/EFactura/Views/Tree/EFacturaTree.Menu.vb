Option Strict On
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice 03EF-16: the options of the header and the menu of an invoice (moved out of FacturiCumparareView).
Partial Public Class EFacturaTree

    Friend Const MenuZip As String = "zip"
    Friend Const MenuXml As String = "xml"
    Friend Const MenuLega As String = "lega"
    Friend Const MenuScoate As String = "scoate"
    Friend Const MenuLegaAlege As String = "legaalege"
    Friend Const MenuScoatePrefix As String = "scoate:"
    Friend Const MenuArhiveaza As String = "arhiveaza"
    Friend Const MenuScoateArhiva As String = "scoatearhiva"
    Friend Const MenuContare As String = "adaugacontare"

    ' ── Tree header ─────────────────────────────────────────────────────────────

    Private Const OptFaraOperatii As String = "fara_operatii"
    Private Const OptCuOperatii As String = "cu_operatii"
    Private Const OptFaraReceptii As String = "fara_receptii"
    Private Const OptNoi As String = "noi"
    Private Const OptNetrimise As String = "netrimise_vercon"
    Private Const OptArhiva As String = "arhiva"
    Private Const OptPeFurnizor As String = "grup_furnizor"
    Private Const OptPeLuna As String = "grup_luna"
    Private Const OptCrescator As String = "ord_cresc"
    Private Const OptDescrescator As String = "ord_desc"

    ''' <summary>
    ''' The options button of the tree's header opens the menu of what is shown and how the tree is grouped (slice 00EF-35):
    ''' four options of one choice (the invoices with no operations in AVACONT; those with operations; slice 0093-08: those with no reception; the archive), then the filter of the invoices brought in this session -- offered only when this session
    ''' brought some, otherwise nothing tells which are new, and never in the view of an angajament, slice 0114-17), a separator, the grouping (only the one that is NOT in force is
    ''' offered: it is the switch), and, with the supplier as the root, a separator and the two orders of its invoices.
    ''' UI boundary: logs and swallows.
    ''' </summary>
    Private Sub Tree_HeaderRightIconClicked(e As MouseEventArgs) Handles tree.HeaderRightIconClicked
        Try
            If _angajamentView Then Return   ' the view has no button; a stray click does nothing
            ' A second press on the button CLOSES the menu (the press already closed it, so without this guard it would reopen at once).
            If CustomPopup.ClosedJustNow Then Return
            Dim k_anchor As Rectangle = tree.HeaderRightIconRect
            If k_anchor.IsEmpty Then Return
            Dim k_items As New List(Of CustomPopupItem) From {
                New CustomPopupItem(OptFaraOperatii, "Afișare facturi fără operații în AVACONT") With {.Checked = _onlyWithoutOperations},
                New CustomPopupItem(OptCuOperatii, "Afișare facturi cu operații în AVACONT") With {.Checked = _onlyWithOperations},
                New CustomPopupItem(OptFaraReceptii, "Afișare facturi fără recepții") With {.Checked = _onlyWithoutReceptii},
                New CustomPopupItem(OptNetrimise, "Afișare facturi netrimise în VERCON") With {.Checked = _onlyNotSent}}
            If _newIds.Count > 0 AndAlso Not _idDdf.HasValue Then
                k_items.Add(New CustomPopupItem(OptNoi, "Afișare facturi noi") With {.Checked = _onlyNew})
            End If
            k_items.Add(New CustomPopupItem(OptArhiva, "Afișare facturi din arhivă") With {.Checked = _showArchived})
            k_items.Add(CustomPopupItem.Separator())
            If _groupBySupplier Then
                k_items.Add(New CustomPopupItem(OptPeLuna, "Grupare după lună"))
                k_items.Add(CustomPopupItem.Separator())
                k_items.Add(New CustomPopupItem(OptCrescator, "Ordonare crescătoare facturi") With {.Checked = _ascending})
                k_items.Add(New CustomPopupItem(OptDescrescator, "Ordonare descrescătoare facturi") With {.Checked = Not _ascending})
            Else
                k_items.Add(New CustomPopupItem(OptPeFurnizor, "Grupare după furnizor"))
            End If
            If InReceptii Then k_items.InsertRange(0, ReceptiiFilterItems())   ' slice KE21: the filter of the view «Recepții»
            Dim k_menu As New CustomPopup(k_items)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) OptionChosen(k_args.Item.Key)
            k_menu.ShowBelow(tree, k_anchor)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.Tree_HeaderRightIconClicked", ex)
        End Try
    End Sub

    ' A row of the options menu: the option changes and the tree is built again with the shown invoice kept. UI boundary: logs and swallows.
    Private Sub OptionChosen(k_key As String)
        Try
            If ChooseReceptiiFilter(k_key) Then Return
            Select Case k_key
                Case OptFaraOperatii
                    ' Slice 03EF-14: the three «Afisare» options are a radio choice: exactly one is on, a click on the one in force changes nothing.
                    _onlyWithoutOperations = True
                    _onlyWithOperations = False
                    _onlyWithoutReceptii = False
                    _onlyNotSent = False
                    _showArchived = False
                Case OptCuOperatii
                    _onlyWithoutOperations = False
                    _onlyWithOperations = True
                    _onlyWithoutReceptii = False
                    _onlyNotSent = False
                    _showArchived = False
                Case OptFaraReceptii
                    ' Slice 0093-08: same radio choice as the two above; the archive stays out (the working list only).
                    _onlyWithoutOperations = False
                    _onlyWithOperations = False
                    _onlyWithoutReceptii = True
                    _onlyNotSent = False
                    _showArchived = False
                Case OptNetrimise
                    _onlyWithoutOperations = False
                    _onlyWithOperations = False
                    _onlyWithoutReceptii = False
                    _onlyNotSent = True
                    _showArchived = False
                Case OptNoi
                    _onlyNew = Not _onlyNew
                Case OptArhiva
                    _onlyWithoutOperations = False
                    _onlyWithOperations = False
                    _onlyWithoutReceptii = False
                    _onlyNotSent = False
                    _showArchived = True
                Case OptPeFurnizor
                    _groupBySupplier = True
                Case OptPeLuna
                    _groupBySupplier = False
                Case OptCrescator
                    _ascending = True
                Case OptDescrescator
                    _ascending = False
                Case Else
                    Throw New ArgumentException($"Rând necunoscut în meniul de opțiuni: {k_key}", NameOf(k_key))
            End Select
            Rebuild()
            If String.Equals(k_key, OptNetrimise, StringComparison.Ordinal) Then
                Dim k_ignored As Task = RefreshNotSentAsync()
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.OptionChosen", ex)
        End Try
    End Sub

    ' ── Menu and files ──────────────────────────────────────────────────────────

    Private Sub ShowMenu(k_p As EFacturaPrimita, k_screen As Point)
        Dim k_items As New List(Of CustomPopupItem)()
        ' Slice 01EF-07: the accounting operations of an invoice start here (the all-invoices window only): the invoice is ticked, the page «Contări» is filled with it
        ' and the other invoices of the same supplier get a tick box.
        If OfferAccounting AndAlso Not _angajamentView Then
            k_items.Add(New CustomPopupItem(MenuContare, "&Adaugă operații contabile"))
            k_items.Add(CustomPopupItem.Separator())
        End If
        k_items.Add(New CustomPopupItem(MenuZip, "Salvează ca &ZIP"))
        k_items.Add(New CustomPopupItem(MenuXml, "Salvează ca &XML"))
        If _idDdf.HasValue Then
            Dim k_how As String = Nothing
            If Not _linked.TryGetValue(k_p.IdPrimita, k_how) Then
                k_items.Add(CustomPopupItem.Separator())
                k_items.Add(New CustomPopupItem(MenuLega, "&Leagă de acest DDF"))
            ElseIf k_how = "manual" Then
                k_items.Add(CustomPopupItem.Separator())
                k_items.Add(New CustomPopupItem(MenuScoate, "Scoate legătura cu acest &DDF"))
            End If
        Else
            ' Without a DDF (the window of all the invoices): the link is chosen from a list of fundamentari (slice 00EF-20). The links
            ' the operator made are known once the invoice is shown (a click on it), so they are offered for removal then.
            k_items.Add(CustomPopupItem.Separator())
            k_items.Add(New CustomPopupItem(MenuLegaAlege, "&Leagă de un DDF…"))
            Dim k_d As EFacturaPrimitaDetaliu = Detail
            If k_d IsNot Nothing AndAlso k_d.Factura.IdPrimita = k_p.IdPrimita Then
                For Each k_link As EFacturaPrimitaDdf In k_d.LegaturiManuale
                    k_items.Add(New CustomPopupItem(MenuScoatePrefix & k_link.IdDdf.ToString(CultureInfo.InvariantCulture),
                                                    $"Scoate legătura cu {k_link.CodAngajament}"))
                Next
            End If
        End If
        ' Slice 01EF-03: the archive (the all-invoices window only; an invoice with accounting operations cannot be archived).
        If Not _angajamentView Then
            If _archived.ContainsKey(k_p.IdPrimita) Then
                k_items.Add(CustomPopupItem.Separator())
                k_items.Add(New CustomPopupItem(MenuScoateArhiva, "Scoate din &arhivă"))
            ElseIf k_p.NrOperatii = 0 Then
                k_items.Add(CustomPopupItem.Separator())
                k_items.Add(New CustomPopupItem(MenuArhiveaza, "&Arhivează factura"))
            End If
        End If
        Dim k_menu As New CustomPopup(k_items)
        AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) RunInvoiceCommand(k_args.Item.Key, k_p)
        k_menu.ShowAt(tree, k_screen)
    End Sub

    ' UI boundary (async Sub): logs and swallows; a failure becomes a line in the notice.
    Friend Async Sub RunInvoiceCommand(k_key As String, k_p As EFacturaPrimita)
        Try
            If k_key.StartsWith(MenuScoatePrefix, StringComparison.Ordinal) Then
                Dim k_idDdf As Integer = Integer.Parse(k_key.Substring(MenuScoatePrefix.Length), CultureInfo.InvariantCulture)
                Await _gate.RunAsync(Function() _api.UnlinkPrimitaAsync(k_p.IdPrimita, k_idDdf, _cts.Token)).ConfigureAwait(True)
                Await ReloadAfterLinkAsync(k_p.IdPrimita).ConfigureAwait(True)
                Return
            End If
            Select Case k_key
                Case MenuContare
                    RaiseEvent AccountingRequested(k_p)
                Case MenuLegaAlege
                    Using k_dialog As New AlegeDdfForm(_api, _gate, $"{k_p.NrFact} ({k_p.Furnizor})")
                        If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK OrElse k_dialog.Ales Is Nothing Then Return
                        Dim k_target As Integer = k_dialog.Ales.IdDdf
                        Await _gate.RunAsync(Function() _api.LinkPrimitaAsync(k_p.IdPrimita, k_target, _cts.Token)).ConfigureAwait(True)
                    End Using
                    Await ReloadAfterLinkAsync(k_p.IdPrimita).ConfigureAwait(True)
                Case MenuArhiveaza
                    Await _gate.RunAsync(Function() _api.ArchiveAsync(k_p.IdPrimita, Nothing, _cts.Token)).ConfigureAwait(True)
                    Await ReloadAsync().ConfigureAwait(True)
                Case MenuScoateArhiva
                    Await _gate.RunAsync(Function() _api.UnarchiveAsync(k_p.IdPrimita, _cts.Token)).ConfigureAwait(True)
                    Await ReloadAsync().ConfigureAwait(True)
                Case MenuZip
                    Await SaveFileAsync(k_p, "zip", "Arhivă ZIP (*.zip)|*.zip",
                                        Function() _api.GetPrimitaZipAsync(k_p.IdPrimita, _cts.Token)).ConfigureAwait(True)
                Case MenuXml
                    Await SaveFileAsync(k_p, "xml", "Fișier XML (*.xml)|*.xml",
                                        Function() _api.GetPrimitaXmlAsync(k_p.IdPrimita, _cts.Token)).ConfigureAwait(True)
                Case MenuLega
                    Await _gate.RunAsync(Function() _api.LinkPrimitaAsync(k_p.IdPrimita, _idDdf.Value, _cts.Token)).ConfigureAwait(True)
                    Await ReloadAsync().ConfigureAwait(True)
                Case MenuScoate
                    Await _gate.RunAsync(Function() _api.UnlinkPrimitaAsync(k_p.IdPrimita, _idDdf.Value, _cts.Token)).ConfigureAwait(True)
                    Await ReloadAsync().ConfigureAwait(True)
                Case Else
                    ' No silent no-ops: an unknown key is a programming defect.
                    Throw New ArgumentException($"Comandă de meniu necunoscută: {k_key}", NameOf(k_key))
            End Select
        Catch ex As OperationCanceledException
            ' The host was closed.
        Catch ex As ApiException
            GlobalErrorLog.Write("EFacturaTree.RunMenuAction", ex)
            RaiseEvent Notice(ex.Message, NoticeKind.Error)
        Catch ex As Exception
            GlobalErrorLog.Write("EFacturaTree.RunMenuAction", ex)
            RaiseEvent Notice("Acțiunea nu a putut fi dusă la capăt. Detalii în jurnalul de erori.", NoticeKind.Error)
        End Try
    End Sub

    Private Async Function ReloadAfterLinkAsync(k_id As Integer) As Task
        Await ReloadAsync().ConfigureAwait(True)
        RaiseEvent LinksChanged(k_id)
    End Function

    ' Asks where to save, then fetches and writes. Nothing is fetched when the operator cancels the dialog.
    Friend Async Function SaveFileAsync(k_p As EFacturaPrimita, k_extension As String, k_filter As String,
                                         k_fetch As Func(Of Task(Of Byte()))) As Task
        Using k_dialog As New SaveFileDialog() With {
            .Filter = k_filter, .DefaultExt = k_extension, .AddExtension = True, .OverwritePrompt = True,
            .FileName = SuggestedName(k_p, k_extension)}
            If k_dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim k_path As String = AsciiNames.FilePath(k_dialog.FileName)
            Dim k_bytes As Byte() = Await _gate.RunAsync(k_fetch).ConfigureAwait(True)
            File.WriteAllBytes(k_path, k_bytes)
        End Using
    End Function

    Friend Shared Function SuggestedName(k_p As EFacturaPrimita, k_extension As String) As String
        Dim k_base As String = String.Join("_", {k_p.CuiNormalizat, k_p.NrFact}.Where(Function(k_s) Not String.IsNullOrWhiteSpace(k_s)))
        If k_base.Length = 0 Then k_base = "factura_" & k_p.IdPrimita.ToString(CultureInfo.InvariantCulture)
        Return Regex.Replace(AsciiNames.Fold(k_base), "[^A-Za-z0-9_.-]", "_") & "." & k_extension
    End Function

End Class
