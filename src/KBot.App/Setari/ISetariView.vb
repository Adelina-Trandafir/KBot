Option Strict On

''' <summary>
''' The contract of one page of the settings window (slice 0072): a UserControl the shell
''' creates lazily at first activation, exactly as <c>KbotForm</c> creates its views.
''' </summary>
Public Interface ISetariView

    ''' <summary>The nav key ("info", "aplicatie", "forexe", "tema", "autentificare").</summary>
    ReadOnly Property ViewKey As String

    ''' <summary>
    ''' The page came on screen. Pages re-read what they show from the stores here, so a
    ''' value changed elsewhere (another page, the DDF view's Adobe combos) is current.
    ''' </summary>
    Sub Activated()

    ''' <summary>
    ''' The window is about to close. A page with unsaved work asks the operator here and
    ''' returns False to keep the window open; every other page returns True.
    ''' </summary>
    Function CanClose() As Boolean

    ''' <summary>One line from the page. The window has no status band: only an error (see <see cref="SetariStatus"/>) is shown, as a message.</summary>
    Event StatusChanged(text As String)

    ''' <summary>The page is waiting on the server; the band shows the busy bar.</summary>
    Event BusyChanged(busy As Boolean)

End Interface

''' <summary>
''' Tells an error from an informative line on <see cref="ISetariView.StatusChanged"/> (operator, 19.12.2026: the window has no
''' status band; only errors reach the operator). A page marks a server refusal with <see cref="Err"/>; the other errors are
''' recognised by their wording, which every page already writes the same way («nu a putut», «nu a reușit», ...).
''' </summary>
Friend Module SetariStatus

    Private Const ErrorMark As Char = ChrW(1)

    Private ReadOnly Phrases As String() = {
        "nu a putut", "nu au putut", "nu s-a putut", "nu s-au putut", "a eșuat", "nu a reușit",
        "trebuie un număr", "trebuie să fie", "nu există o unitate", "nu este conectat"}

    ''' <summary>Marks a line as an error (a server refusal whose text is not known here).</summary>
    Friend Function Err(k_text As String) As String
        Return ErrorMark & If(k_text, String.Empty)
    End Function

    ''' <summary>True when the line is an error; <paramref name="k_clean"/> is the line without the mark.</summary>
    Friend Function IsError(k_text As String, ByRef k_clean As String) As Boolean
        k_clean = If(k_text, String.Empty)
        If k_clean.Length = 0 Then Return False
        If k_clean(0) = ErrorMark Then
            k_clean = k_clean.Substring(1)
            Return k_clean.Length > 0
        End If
        For Each k_phrase As String In Phrases
            If k_clean.Contains(k_phrase, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

End Module
