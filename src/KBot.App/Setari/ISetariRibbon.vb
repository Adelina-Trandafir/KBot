''' <summary>
''' Slice 0114-32: a page of the settings window that has buttons in the ribbon (the right group, while the settings window is open).
''' The window (<c>SetariForm</c>, a modal window of the main window) hands <c>IViewRibbon</c> over to the page on screen: it says which
''' buttons it wants, how each one looks and what each one does. The buttons themselves are made in the designer of <c>AvacontMain</c>.
''' </summary>
Friend Interface ISetariRibbon

    ''' <summary>The caption of the ribbon group while this page is on screen.</summary>
    ReadOnly Property RibbonCaption As String

    ''' <summary>The keys of the buttons that belong to this page.</summary>
    ReadOnly Property RibbonKeys As IReadOnlyList(Of String)

    ''' <summary>How the button with this key looks now.</summary>
    Function RibbonButtonState(k_key As String) As ViewButtonState

    ''' <summary>The operator pressed the button with this key. The page logs and tells the operator what it must; nothing is thrown.</summary>
    Sub RunRibbonButton(k_key As String)

    ''' <summary>Raised when what <see cref="RibbonButtonState"/> answers has changed.</summary>
    Event RibbonStateChanged As EventHandler

End Interface
