Imports KBot.Domain

' Înlocuiește globalele VBA (globANL, globCF, globNumeUnit, globCodProgram, globSectorSursa...).
' Identitatea se încarcă o singură dată la login (Populate); anul / SS / CodProgram
' devin valori de RUNTIME, setate de MainForm după login (din /api/auth/periods).
' Instanță singleton injectată (vezi Program.ConfigureServices).
Public Class SessionContext
    ' --- identitate, din login ---
    Public Property OperatorName As String = String.Empty   ' acum e-mailul operatorului
    Public Property Token As String = String.Empty
    Public Property CF As String = String.Empty
    Public Property NumeUnitate As String = String.Empty
    Public Property Role As String = String.Empty   ' Contabil / Administrator (neaplicat încă)
    ' Numele bazei de date a unității (ex. "018_GRRS"). Devine țintă a upsert-ului
    ' (db_name) și valoare DC în FX_Angajamente. Populat la login.
    Public Property DbName As String = String.Empty

    ' --- runtime, set by the main window after login (SelectSubunit) ---
    Public ReadOnly Property An As Integer
    ' Hint from the login: the last source chosen on this database (may be Nothing). Used only to preselect a subunit.
    Public Property LastSS As String

    ''' <summary>Slice 0133-01: the subunit in force, or «Toate». Changes only through <see cref="SelectSubunit"/>.</summary>
    Public ReadOnly Property Choice As SubunitChoice = SubunitChoice.All

    ''' <summary>Sector + source of the subunit in force; empty on «Toate».</summary>
    Public ReadOnly Property SectorSursa As String
        Get
            Return Choice.SectorSursa
        End Get
    End Property

    ''' <summary>Program of the subunit in force; empty on «Toate».</summary>
    Public ReadOnly Property CodProgram As String
        Get
            Return Choice.CodProgram
        End Get
    End Property

    ''' <summary>True = «Toate»: no subunit is in force, nothing is narrowed to a source.</summary>
    Public ReadOnly Property ToateSursele As Boolean
        Get
            Return Choice.IsAll
        End Get
    End Property

    ''' <summary>The subunit in force; Nothing on «Toate».</summary>
    Public ReadOnly Property IdSubunitate As Integer?
        Get
            Return Choice.IdSubunitate
        End Get
    End Property

    ''' <summary>What a list asks the server for: the sector+source, or <see cref="SubunitChoice.AllKey"/> on «Toate».</summary>
    Public ReadOnly Property SourceFilter As String
        Get
            Return Choice.SourceFilter
        End Get
    End Property

    ''' <summary>
    ''' App-wide message: the year or the subunit changed. Raised on the thread that called <see cref="SelectSubunit"/>
    ''' (the UI thread); every window that follows them listens to this one event, not to the selector of the main window.
    ''' A handler must not throw.
    ''' </summary>
    Public Event PeriodChanged As EventHandler(Of PeriodChangedEventArgs)

    ' Token-ul bearer opac emis de server la login. Este SINGURA credențială pe
    ' care clientul o deține după fluxul de login; ApiClient îl trimite per-request
    ' (Authorization: Bearer). Golit de Clear / la deconectare.

    ' Autentificat == avem un token viu de la server. Derivat, nu setat manual.
    Public ReadOnly Property IsAuthenticated As Boolean
        Get
            Return Not String.IsNullOrEmpty(Token)
        End Get
    End Property

    Public ReadOnly Property IsLoaded As Boolean
        Get
            Return Not String.IsNullOrEmpty(CF)
        End Get
    End Property

    ''' <summary>
    ''' Populează IDENTITATEA dintr-un răspuns de login. Anul / SS / CodProgram NU se
    ''' setează aici — sunt valori de runtime (vezi SetPeriod). Username-ul e păstrat în
    ''' OperatorName (numele istoric al câmpului). Respinge un token gol.
    ''' </summary>
    Public Sub Populate(username As String, token As String, ctx As SessionContextDto)
        If ctx Is Nothing Then Throw New ArgumentNullException(NameOf(ctx))
        If String.IsNullOrEmpty(token) Then Throw New ArgumentException("Token de sesiune gol.", NameOf(token))
        Me.OperatorName = username
        Me.Token = token
        Me.Role = If(ctx.Role, String.Empty)
        ' A subunit belongs to its database: another database starts on «Toate».
        If Not String.Equals(Me.DbName, ctx.DbName, StringComparison.Ordinal) Then _Choice = SubunitChoice.All
        Me.DbName = ctx.DbName
        Me.CF = ctx.CF
        Me.NumeUnitate = ctx.NumeUnitate
    End Sub

    ''' <summary>The one way the working year and subunit change.</summary>
    ''' <param name="k_subunit">Nothing = «Toate».</param>
    ''' <remarks>Raises <see cref="PeriodChanged"/> only when the year, the subunit, its source or its program differ.</remarks>
    Public Sub SelectSubunit(k_an As Integer, k_subunit As SubunitateInfo)
        Dim k_choice As New SubunitChoice(k_subunit)
        Dim k_changed As Boolean = Me.An <> k_an OrElse
                                   Not String.Equals(Choice.Key, k_choice.Key, StringComparison.Ordinal) OrElse
                                   Not String.Equals(SectorSursa, k_choice.SectorSursa, StringComparison.Ordinal) OrElse
                                   Not String.Equals(CodProgram, k_choice.CodProgram, StringComparison.Ordinal)
        _An = k_an
        _Choice = k_choice
        If k_changed Then RaiseEvent PeriodChanged(Me, New PeriodChangedEventArgs(k_an, k_choice))
    End Sub

    ''' <summary>Golește contextul (deconectare / închidere).</summary>
    Public Sub Clear()
        Me.Token = String.Empty
        Me.OperatorName = String.Empty
        Me.Role = String.Empty
        Me.DbName = String.Empty
        Me.CF = String.Empty
        Me.NumeUnitate = String.Empty
        _An = 0
        _Choice = SubunitChoice.All
        Me.LastSS = Nothing
    End Sub
End Class

''' <summary>The period now in force on the session (see <see cref="SessionContext.PeriodChanged"/>). POCO.</summary>
Public NotInheritable Class PeriodChangedEventArgs
    Inherits EventArgs

    Public ReadOnly Property An As Integer
    Public ReadOnly Property Choice As SubunitChoice

    Public Sub New(k_an As Integer, k_choice As SubunitChoice)
        Me.An = k_an
        Me.Choice = k_choice
    End Sub
End Class
