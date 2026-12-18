Imports KBot.Domain

' Înlocuiește globalele VBA (globANL, globCF, globNumeUnit, globCodProgram, globSectorSursa...).
' Identitatea se încarcă o singură dată la login (Populate); anul / SS / CodProgram
' devin valori de RUNTIME, setate de MainForm după login (din /api/auth/periods).
' Instanță singleton injectată (vezi Program.ConfigureServices).
Public Class SessionContext
    ' --- identitate, din login ---
    Public Property OperatorName As String = String.Empty   ' acum e-mailul operatorului
    Private _token As String = String.Empty
    ' A work snapshot (slice 0097-19) does not hold a token of its own: it reads the live session's, so a re-login refreshes it.
    Private _tokenSource As SessionContext
    Public Property Token As String
        Get
            Return If(_tokenSource IsNot Nothing, _tokenSource.Token, _token)
        End Get
        Set(k_value As String)
            If _tokenSource IsNot Nothing Then Throw New InvalidOperationException("A work snapshot reads the token of the live session; it never takes its own.")
            _token = k_value
        End Set
    End Property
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
    ''' App-wide message (slice 0097-18): the unit, the year or the subunit changed -- the ONE message every window that follows the
    ''' title bar listens to (never to the selectors of the main window). <see cref="ContextChangedEventArgs.Kinds"/> says what changed.
    ''' Raised on the thread that made the change (the UI thread); inside <see cref="HoldEvents"/> it is raised once, when the scope
    ''' closes. A handler must not throw.
    ''' </summary>
    Public Event ContextChanged As EventHandler(Of ContextChangedEventArgs)

    ' HoldEvents: while > 0 nothing is raised; the state at the first hold is what the closing message is compared with.
    Private _holdDepth As Integer
    Private _heldDbName As String = String.Empty
    Private _heldAn As Integer
    Private _heldChoice As SubunitChoice = SubunitChoice.All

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
        Dim k_oldAn As Integer = Me.An
        Dim k_oldChoice As SubunitChoice = Choice
        _An = k_an
        _Choice = k_choice
        If _holdDepth > 0 Then Return
        RaiseIfChanged(Me.DbName, k_oldAn, k_oldChoice, Me.DbName, Me.An, Choice)
    End Sub

    ''' <summary>
    ''' Opens a scope in which <see cref="ContextChanged"/> is NOT raised: a unit switch (or a year change followed by the tree reload)
    ''' changes the session in several steps, and a window must hear ONE message, when the whole context is in place.
    ''' Disposing the scope raises one message with everything that differs from the state at the opening (nothing, if nothing does).
    ''' Scopes nest; the message leaves when the outermost closes.
    ''' </summary>
    Public Function HoldEvents() As IDisposable
        If _holdDepth = 0 Then
            _heldDbName = Me.DbName
            _heldAn = Me.An
            _heldChoice = Choice
        End If
        _holdDepth += 1
        Return New HoldScope(Me)
    End Function

    Private Sub ReleaseHold()
        If _holdDepth = 0 Then Return
        _holdDepth -= 1
        If _holdDepth > 0 Then Return
        RaiseIfChanged(_heldDbName, _heldAn, _heldChoice, Me.DbName, Me.An, Choice)
    End Sub

    ' Compares the old state with the one now and raises the message when they differ. Another unit means a new year catalogue and new
    ' subunits, so Unit always comes with Year and Subunit.
    Private Sub RaiseIfChanged(k_oldDb As String, k_oldAn As Integer, k_oldChoice As SubunitChoice,
                               k_newDb As String, k_newAn As Integer, k_newChoice As SubunitChoice)
        Dim k_kinds As ContextKinds = ContextKinds.None
        If Not String.Equals(k_oldDb, k_newDb, StringComparison.Ordinal) Then k_kinds = ContextKinds.Unit Or ContextKinds.Year Or ContextKinds.Subunit
        If k_oldAn <> k_newAn Then k_kinds = k_kinds Or ContextKinds.Year
        If Not String.Equals(k_oldChoice.Key, k_newChoice.Key, StringComparison.Ordinal) OrElse
           Not String.Equals(k_oldChoice.SectorSursa, k_newChoice.SectorSursa, StringComparison.Ordinal) OrElse
           Not String.Equals(k_oldChoice.CodProgram, k_newChoice.CodProgram, StringComparison.Ordinal) Then
            k_kinds = k_kinds Or ContextKinds.Subunit
        End If
        If k_kinds = ContextKinds.None Then Return
        RaiseEvent ContextChanged(Me, New ContextChangedEventArgs(k_kinds, k_newDb, Me.NumeUnitate, k_newAn, k_newChoice, k_oldDb, k_oldAn, k_oldChoice))
    End Sub

    Private NotInheritable Class HoldScope
        Implements IDisposable

        Private _owner As SessionContext

        Public Sub New(k_owner As SessionContext)
            _owner = k_owner
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Dim k_owner As SessionContext = _owner
            _owner = Nothing   ' a second Dispose does nothing
            k_owner?.ReleaseHold()
        End Sub
    End Class

    ''' <summary>
    ''' Slice 0097-19: a copy of this session as it is NOW, for one robot operation: the unit, the year, the subunit (source, program)
    ''' and the identity are frozen, so a change in the title bar while the operation waits or runs does not move what it writes. The
    ''' token is NOT frozen: the copy reads the live session's, so a silent re-login keeps working. The copy never raises
    ''' <see cref="ContextChanged"/>.
    ''' </summary>
    Public Function WorkSnapshot() As SessionContext
        Dim k_copy As New SessionContext() With {
            .OperatorName = Me.OperatorName, .CF = Me.CF, .NumeUnitate = Me.NumeUnitate, .Role = Me.Role,
            .DbName = Me.DbName, .LastSS = Me.LastSS}
        k_copy._tokenSource = If(_tokenSource, Me)
        k_copy._An = Me.An
        k_copy._Choice = Me.Choice
        Return k_copy
    End Function

    ''' <summary>
    ''' False when this is a work snapshot whose unit is no longer the unit of the live session (the token now points to another
    ''' database, so the operation must not run). True for a live session and for a snapshot still on its unit.
    ''' </summary>
    Public Function IsOnSourceUnit() As Boolean
        Return _tokenSource Is Nothing OrElse String.Equals(_tokenSource.DbName, Me.DbName, StringComparison.Ordinal)
    End Function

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

''' <summary>What changed in the session context (slice 0097-18). Flags: a unit change always carries Year and Subunit too.</summary>
<Flags>
Public Enum ContextKinds As Integer
    None = 0
    Unit = 1
    Year = 2
    Subunit = 4
End Enum

''' <summary>The context now in force on the session, and what it was (see <see cref="SessionContext.ContextChanged"/>). POCO.</summary>
Public NotInheritable Class ContextChangedEventArgs
    Inherits EventArgs

    Public ReadOnly Property Kinds As ContextKinds
    Public ReadOnly Property DbName As String
    Public ReadOnly Property NumeUnitate As String
    Public ReadOnly Property An As Integer
    Public ReadOnly Property Choice As SubunitChoice
    Public ReadOnly Property OldDbName As String
    Public ReadOnly Property OldAn As Integer
    Public ReadOnly Property OldChoice As SubunitChoice

    Public Sub New(k_kinds As ContextKinds, k_dbName As String, k_numeUnitate As String, k_an As Integer, k_choice As SubunitChoice,
                   k_oldDbName As String, k_oldAn As Integer, k_oldChoice As SubunitChoice)
        Kinds = k_kinds
        DbName = k_dbName
        NumeUnitate = k_numeUnitate
        An = k_an
        Choice = k_choice
        OldDbName = k_oldDbName
        OldAn = k_oldAn
        OldChoice = k_oldChoice
    End Sub

    Public Function Has(k_kind As ContextKinds) As Boolean
        Return (Kinds And k_kind) <> ContextKinds.None
    End Function
End Class
