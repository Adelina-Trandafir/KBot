Option Strict On
Imports System.Collections.Generic
Imports System.Threading.Tasks

''' <summary>
''' Slice 03EF-15: what the view «Trimite la Vercon» (<see cref="VerconTrimitereView"/>) asks of the window that holds the tree of invoices: the page of the ribbon
''' (<see cref="VerconForm"/>) and the received invoices (<see cref="FacturiCumparareView"/>). The ticks live in the host's tree; the lines, the accounts and the sending are the view's.
''' </summary>
Friend Interface IVerconHost

    ''' <summary>The invoices ticked and not locked (a sent invoice is ticked and locked: it is not among them), in the order of the tree.</summary>
    Function VerconTickedIds() As List(Of Integer)

    ''' <summary>Takes the tick off an invoice (it was written, or it could not be read).</summary>
    Sub VerconUntick(k_idPrimita As Integer)

    ''' <summary>An invoice was taken back: it becomes the only ticked one. Returns the notice about ticks taken off (empty = none).</summary>
    Function VerconRetick(k_idPrimita As Integer) As String

    ''' <summary>Where the invoice is in VERCON, as a sentence (empty = never sent).</summary>
    Function VerconStateText(k_idPrimita As Integer) As String

    ''' <summary>Reads the sendings again and rebuilds the tree where it was.</summary>
    Function VerconRefreshTreeAsync() As Task

    ''' <summary>The ticked invoices were read: the host may update what it says about the ticks.</summary>
    Sub VerconTicksRead()

    ''' <summary>The view reads or writes: the tree must not be pressed meanwhile.</summary>
    Sub VerconBusyChanged(k_busy As Boolean)

End Interface
