Option Strict On
Imports System.Collections.Generic
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Api
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice OP02-01 -- what the window (OpuriForm, which holds the TREE of the orders) asks of the page, and what the page tells the window: the list was read, the list is
''' gone, the PDF is ready. The page holds only the data of the order on screen; the tree, its options and its menu are the window's.
''' </summary>
Partial Public Class OpuriPage

    ''' <summary>The list of the orders was read (or read again): the window builds its tree and says which order is selected.</summary>
    Public Event ListRead As EventHandler(Of OpuriListEventArgs)

    ''' <summary>The orders on screen are gone (the page is bound again): the window empties its tree.</summary>
    Public Event ListCleared As EventHandler

    ''' <summary>The PDF «Ordin de plata» of the order on screen was written: the window shows it over the data.</summary>
    Public Event PdfReady As EventHandler(Of OpuriPdfEventArgs)

    ' The order on screen (the one whose node the tree has selected); Nothing = none.
    Private _current As OpuriLinie

    ' A new order is one of a supplier: the tree goes back to the suppliers when the list is read after the save.
    Private _resetKind As Boolean

    ''' <summary>True while an order is being added or modified (the tree is then locked).</summary>
    Public ReadOnly Property IsEditing As Boolean
        Get
            Return _mode <> PageMode.View
        End Get
    End Property

    ''' <summary>True when the operator may move to another order: the page is bound, at rest and not working.</summary>
    Public ReadOnly Property CanPick As Boolean
        Get
            Return _bound AndAlso Not _filling AndAlso _mode = PageMode.View
        End Get
    End Property

    ''' <summary>True while the page reads or saves.</summary>
    Public ReadOnly Property IsWorking As Boolean
        Get
            Return _busy
        End Get
    End Property

    ''' <summary>The order on screen (the one whose node the tree has selected); Nothing = none.</summary>
    Public ReadOnly Property CurrentOrder As OpuriLinie
        Get
            Return _current
        End Get
    End Property

    ''' <summary>The order of a node becomes the one on screen; its details are read (unless they are already there).</summary>
    Public Async Function ShowOrderAsync(k_line As OpuriLinie) As Task
        If k_line Is Nothing Then Return
        If k_line Is _current AndAlso _details IsNot Nothing AndAlso _details.IdOP = k_line.IdOP Then Return
        _current = k_line
        Await LoadDetailsAsync().ConfigureAwait(True)
    End Function

    ''' <summary>The tree holds no order: the data on screen go.</summary>
    Public Sub ClearOrder()
        _current = Nothing
        _detailsSeq += 1
        _details = Nothing
        ClearDetailsView()
        RaiseRibbon()
    End Sub

    ''' <summary>«Modifica» on the node of an order: its details are read when they are not there, then the fields open.</summary>
    Public Async Function ModifyOrderAsync(k_line As OpuriLinie) As Task
        If _busy OrElse _mode <> PageMode.View OrElse k_line Is Nothing Then Return
        If _details Is Nothing OrElse _details.IdOP <> k_line.IdOP Then
            _current = k_line
            Await LoadDetailsAsync().ConfigureAwait(True)
        End If
        If _details IsNot Nothing AndAlso _details.IdOP = k_line.IdOP Then Await StartEditAsync().ConfigureAwait(True)
    End Function

    ''' <summary>«Sterge» on the node of an order that is not locked: after a question; the server has the last word.</summary>
    Public Async Function DeleteOrderAsync(k_line As OpuriLinie) As Task
        If _busy OrElse _mode <> PageMode.View OrElse k_line Is Nothing Then Return
        Try
            If KBotMessage.Show(Me, $"Ștergeți ordinul de plată {k_line.NrOP.ToString(Globalization.CultureInfo.InvariantCulture)}?", "Ordine de plată",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            SetBusy(True)
            Try
                Await _gate.RunAsync(Function() _api.StergeOpAsync(If(k_line.IdSubunitate > 0, k_line.IdSubunitate, _idSubunitate.GetValueOrDefault()), _session.An, k_line.IdOP, CancellationToken.None)).ConfigureAwait(True)
            Finally
                If Not IsDisposed Then SetBusy(False)
            End Try
            If IsDisposed Then Return
            Await LoadAllAsync(0).ConfigureAwait(True)
        Catch ex As ApiException
            GlobalErrorLog.Write("OpuriPage.DeleteOrderAsync", ex)
            If Not IsDisposed Then KBotMessage.Show(Me, ex.Message, "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("OpuriPage.DeleteOrderAsync", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Ordinul de plată nu a putut fi șters. Detalii în jurnalul de erori.", "Ordine de plată", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Function

End Class
