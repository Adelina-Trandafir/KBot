Option Strict On
Imports System.Collections.Generic

''' <summary>One budget version as the robot met it on finantare.org (slice ORG0-02), with the file it downloaded.</summary>
Public NotInheritable Class FinantareVersiune
    ''' <summary>The site's own number of the budget: what a saved version is recognised by.</summary>
    Public Property IdFinantare As Integer
    ''' <summary>The name of the version, as the site shows it.</summary>
    Public Property Denumire As String = String.Empty
    ''' <summary>The date of the version, the text exactly as the site shows it.</summary>
    Public Property DataText As String = String.Empty
    ''' <summary>The downloaded file: the F1103 XML (Setari), or the whole-budget Excel (slice AV25-01).</summary>
    Public Property Fisier As String = String.Empty
    ''' <summary>
    ''' Slice AV25-01: the «Motiv» column of the site's table. For a rectification it is the number of the document
    ''' («HCL nr.208/29.06.2026»), the one a rectification of Clasificatii carries; runs of spaces are collapsed. Empty on a list
    ''' written before this column was kept.
    ''' </summary>
    Public Property Motiv As String = String.Empty
    ''' <summary>Slice AV25-01: «Initial» or «Rectificare», as the tooltip of the version's name says on the site.</summary>
    Public Property Tip As String = String.Empty

    ''' <summary>Slice AV25-01: the first version of the year, the initial budget.</summary>
    Public ReadOnly Property EsteInitial As Boolean
        Get
            Return String.Equals(Tip, "Initial", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ''' <summary>Slice AV25-01: the date of the version (the site writes «dd/MM/yyyy»); Nothing when the text is not a date.</summary>
    Public ReadOnly Property Data As Date?
        Get
            Dim k_parsed As Date
            If Date.TryParseExact(DataText, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture,
                                  Globalization.DateTimeStyles.None, k_parsed) Then Return k_parsed
            Return Nothing
        End Get
    End Property
End Class

''' <summary>What the unit's database holds of finantare.org (slice ORG0-02).</summary>
Public NotInheritable Class FinantareIstoric
    ''' <summary>The unit's own fiscal code, normalized; empty when the unit has none. Only its budgets are taken.</summary>
    Public Property CuiUnitate As String = String.Empty
    ''' <summary>The saved versions, the newest first.</summary>
    Public ReadOnly Property Bugete As New List(Of FinantareBugetSalvat)()
End Class

''' <summary>A saved budget version (slice ORG0-02), read back from the unit's database.</summary>
Public NotInheritable Class FinantareBugetSalvat
    Public Property IdFinantare As Integer
    Public Property Denumire As String = String.Empty
    Public Property DataText As String = String.Empty
    Public Property An As Integer
    Public Property LunaR As String = String.Empty
    Public Property TipBug As String = String.Empty
    Public Property NumeIp As String = String.Empty
    Public Property CuiIp As String = String.Empty
    Public ReadOnly Property Linii As New List(Of FinantareBugetLinie)()
End Class

''' <summary>
''' A saved line. The codes and the name come from the nomenclator row the line points to by key
''' (Clasificatii for an expense, Clasificatii_Venituri for a revenue).
''' </summary>
Public NotInheritable Class FinantareBugetLinie
    Public Property Venit As Boolean
    ''' <summary>Sector + source: «02A».</summary>
    Public Property SursaSector As String = String.Empty
    Public Property CodFunctional As String = String.Empty
    ''' <summary>Empty on a revenue line.</summary>
    Public Property CodEconomic As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property CodProgBug As String = String.Empty
    Public Property Sect As String = String.Empty
    Public Property CbAn0 As Decimal?
    Public Property CbAn1 As Decimal?
    Public Property CbAn2 As Decimal?
    Public Property CbAn3 As Decimal?
    Public Property CbAnUlt As Decimal?
    Public Property CaAn0 As Decimal?
    Public Property LimitaCaAn0 As Decimal?
End Class
