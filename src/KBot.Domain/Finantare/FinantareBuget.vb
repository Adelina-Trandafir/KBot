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
    ''' <summary>The downloaded F1103 file.</summary>
    Public Property Fisier As String = String.Empty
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
