Option Strict On
Imports System.Collections.Generic

''' <summary>
''' Slice AV25-01: one line of a version as it is saved on the server (<c>ORG_BugetCheltuiala</c> / <c>ORG_BugetVenit</c>), quarter by quarter:
''' the whole budget for the initial version, only the influences (what it changed) for a rectification (slice AV25-06).
''' </summary>
Public NotInheritable Class FinantareTrimLinie
    Public Property Sursa As String = String.Empty
    ''' <summary>«65.04.02».</summary>
    Public Property Cf As String = String.Empty
    ''' <summary>«20.01.01»; empty on a revenue line.</summary>
    Public Property Ce As String = String.Empty
    ''' <summary>The four quarters: the whole budget (initial) or the influences (rectification).</summary>
    Public ReadOnly Property Buget As Decimal?() = New Decimal?(3) {}
End Class

''' <summary>Slice AV25-01: one version of finantare.org, whole, as it is sent to the server.</summary>
Public NotInheritable Class FinantareTrimVersiune
    Public Property IdFinantare As Integer
    Public Property Denumire As String = String.Empty
    Public Property DataText As String = String.Empty
    Public Property Data As Date
    ''' <summary>The document number of a rectification.</summary>
    Public Property Motiv As String = String.Empty
    ''' <summary>«Initial» or «Rectificare».</summary>
    Public Property Tip As String = String.Empty
    ''' <summary>The fiscal code in the Excel file (the server checks it against the unit's own).</summary>
    Public Property CuiUnitate As String = String.Empty
    ''' <summary>What the file holds: <see cref="FinantareVersiuneSalvata.FelInfluente"/> or <see cref="FinantareVersiuneSalvata.FelTotal"/>.</summary>
    Public Property Fel As String = String.Empty
    Public ReadOnly Property Linii As New List(Of FinantareTrimLinie)()
End Class

''' <summary>Slice AV25-01: what the unit's database already holds of the versions with quarters.</summary>
Public NotInheritable Class FinantareTrimIstoric
    ''' <summary>The unit's own fiscal code, normalized; empty when the unit has none.</summary>
    Public Property CuiUnitate As String = String.Empty
    ''' <summary>The site's budget numbers already saved.</summary>
    Public ReadOnly Property IdSalvate As New HashSet(Of Integer)()
End Class

''' <summary>Slice AV25-07: one line of a saved version, already linked to its classification on the server.</summary>
Public NotInheritable Class FinantareLinieSalvata
    ''' <summary>True on a revenue line: <see cref="Id"/> is then an <c>IdClsfV</c>.</summary>
    Public Property Venit As Boolean
    ''' <summary><c>IdClsf</c> of an expense line, <c>IdClsfV</c> of a revenue one.</summary>
    Public Property Id As Integer
    Public Property Ss As String = String.Empty
    Public Property Clsf As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property Trim1 As Decimal
    Public Property Trim2 As Decimal
    Public Property Trim3 As Decimal
    Public Property Trim4 As Decimal
End Class

''' <summary>Slice AV25-07: one version of finantare.org as the server holds it: the whole budget (initial) or the influences (rectification).</summary>
Public NotInheritable Class FinantareVersiuneSalvata
    Public Property IdFinantare As Integer
    Public Property Denumire As String = String.Empty
    Public Property DataText As String = String.Empty
    Public Property Data As Date
    ''' <summary>The document number of a rectification.</summary>
    Public Property Motiv As String = String.Empty
    ''' <summary>«Initial» or «Rectificare».</summary>
    Public Property Tip As String = String.Empty
    Public ReadOnly Property Linii As New List(Of FinantareLinieSalvata)()
    ''' <summary>What the saved values are; empty on a version saved before this was kept.</summary>
    Public Property Fel As String = String.Empty
    Public Const FelInfluente As String = "influente"
    Public Const FelTotal As String = "total"

    Public ReadOnly Property EsteInitial As Boolean
        Get
            Return String.Equals(Tip, "Initial", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property
End Class

''' <summary>Slice AV25-06: what «Preia» wrote into Clasificatii.</summary>
Public NotInheritable Class FinantarePreluare
    ''' <summary>Budget versions written (new or replaced on the same day).</summary>
    Public Property Initiale As Integer
    Public Property RectificariNoi As Integer
    Public Property RectificariActualizate As Integer
End Class
