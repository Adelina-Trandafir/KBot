Option Strict On
Imports System.Threading.Tasks

''' <summary>
''' A page of the «Sabloane» window (slice AV01-14): the operations of type M, the operations of type A (and later the salary templates).
''' The window shows one at a time and asks the page in front to settle what it has pending before the other page takes over or the window closes.
''' </summary>
Public Interface ISablonPagina

    ''' <summary>True when something was typed, added or deleted and is not saved yet.</summary>
    ReadOnly Property HasPending As Boolean

    ''' <summary>Asks about the unsaved changes (Yes saves, No drops them, Cancel stays). True = the caller may go on.</summary>
    Function CommitAsync() As Task(Of Boolean)

End Interface

''' <summary>
''' A page of a modal window whose buttons stand in the ribbon of the main window: «Sabloane» (slice AV01-20; keys in <see cref="SablonRibbon"/>)
''' and «Operatii contabile» (slice AV02-09; keys in <see cref="OperatiiRibbon"/>). The window passes the questions and the clicks to the page in front.
''' </summary>
Public Interface ISablonRibbonPage
    Inherits ISablonPagina

    ''' <summary>Reads what is still being typed on the page. The ribbon does not take the focus, so nothing is "left" by pressing it.</summary>
    Sub FlushTyped()

    ''' <summary>How the ribbon button with this key looks for the page now. An unknown key throws.</summary>
    Function RibbonState(k_key As String) As ViewButtonState

    ''' <summary>The operator pressed the ribbon button with this key. The page logs and tells the operator what it must; nothing is thrown.</summary>
    Sub RunRibbon(k_key As String)

    ''' <summary>Raised when what <see cref="RibbonState"/> answers may have changed.</summary>
    Event RibbonStateChanged As EventHandler

End Interface

''' <summary>The ribbon buttons of the «Sabloane» window (slice AV01-20) and the rule that says when each one shows.</summary>
Public NotInheritable Class SablonRibbon

    Public Const KeyAdd As String = "sabloane_adauga"
    Public Const KeyModify As String = "sabloane_modifica"
    Public Const KeySave As String = "sabloane_salveaza"
    Public Const KeyDiscard As String = "sabloane_renunta"

    Public Shared ReadOnly Keys As IReadOnlyList(Of String) = {KeyAdd, KeyModify, KeySave, KeyDiscard}

    Private Sub New()
    End Sub

    ''' <param name="k_loaded">The page has read its templates.</param>
    ''' <param name="k_busy">The page is reading or saving: what shows is dimmed.</param>
    ''' <param name="k_canAdd">The selection of the tree is a node a template can be added under.</param>
    ''' <param name="k_onLeaf">The selection of the tree is a template.</param>
    ''' <param name="k_leafOpen">That template is open for typing already.</param>
    ''' <param name="k_dirty">Something is open for typing or waits to be saved.</param>
    Public Shared Function StateOf(k_key As String, k_loaded As Boolean, k_busy As Boolean, k_canAdd As Boolean,
                                   k_onLeaf As Boolean, k_leafOpen As Boolean, k_dirty As Boolean) As ViewButtonState
        Dim k_shown As Boolean
        Dim k_dimmed As Boolean = k_busy
        Select Case k_key
            Case KeyAdd
                k_shown = k_canAdd
            Case KeyModify
                k_shown = k_onLeaf
                k_dimmed = k_busy OrElse k_leafOpen
            Case KeySave, KeyDiscard
                k_shown = k_dirty
            Case Else
                Throw New ArgumentException($"Unknown ribbon key '{k_key}'.", NameOf(k_key))
        End Select
        If Not k_loaded OrElse Not k_shown Then Return ViewButtonState.Hidden
        Return If(k_dimmed, ViewButtonState.Dimmed, ViewButtonState.Enabled)
    End Function

End Class
