Option Strict On
Imports System.Threading.Tasks
Imports KBot.Controls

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
''' A page of a modal window whose commands stand in the ribbon of the main window: «Sabloane» (slice AV01-20) and «Operatii contabile»
''' (slice AV02-09). The window hands over the default commands of the page in front (slice RBB0-01).
''' </summary>
Public Interface ISablonRibbonPage
    Inherits ISablonPagina, IRibbonActionsView

    ''' <summary>Reads what is still being typed on the page. The ribbon does not take the focus, so nothing is "left" by pressing it.</summary>
    Sub FlushTyped()

    ''' <summary>Raised when what the ribbon buttons of the page show may have changed.</summary>
    Event RibbonStateChanged As EventHandler

End Interface

''' <summary>A page of «Operatii contabile», which also has buttons of its own in the view group (keys in <see cref="OperatiiRibbon"/>).</summary>
Public Interface IOperatiiRibbonPage
    Inherits ISablonRibbonPage

    ''' <summary>How the page's own ribbon button with this key looks now. An unknown key throws.</summary>
    Function RibbonState(k_key As String) As ViewButtonState

    ''' <summary>The operator pressed the page's own ribbon button with this key.</summary>
    Sub RunRibbon(k_key As String)

End Interface

''' <summary>When each default command of the «Sabloane» window shows (slices AV01-20, RBB0-01).</summary>
Public NotInheritable Class SablonRibbon

    Private Sub New()
    End Sub

    ''' <param name="k_loaded">The page has read its templates.</param>
    ''' <param name="k_busy">The page is reading or saving: what shows is dimmed.</param>
    ''' <param name="k_canAdd">The selection of the tree is a node a template can be added under.</param>
    ''' <param name="k_onLeaf">The selection of the tree is a template.</param>
    ''' <param name="k_leafOpen">That template is open for typing already.</param>
    ''' <param name="k_dirty">Something is open for typing or waits to be saved.</param>
    Public Shared Sub Answer(e As ViewRibbonStateEventArgs, k_loaded As Boolean, k_busy As Boolean, k_canAdd As Boolean,
                             k_onLeaf As Boolean, k_leafOpen As Boolean, k_dirty As Boolean)
        If Not k_loaded Then Return
        Select Case e.Action
            Case KBotRibbonAction.Add
                If k_canAdd Then e.Show(Not k_busy, "Adaugă", "Adaugă un șablon sub nodul ales în arbore.")
            Case KBotRibbonAction.Modify
                If k_onLeaf Then e.Show(Not k_busy AndAlso Not k_leafOpen, "Modifică", "Deschide pentru scriere șablonul ales în arbore.")
            Case KBotRibbonAction.Save
                If k_dirty Then e.Show(Not k_busy, "Salvează", "Salvează șabloanele modificate și ștergerile de pe pagină.")
            Case KBotRibbonAction.Discard
                If k_dirty Then e.Show(Not k_busy, "Renunță", "Renunță la tot ce nu e salvat pe pagină.")
        End Select
    End Sub

End Class
