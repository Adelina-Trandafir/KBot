Imports Row = VRC.Manuale.ManualeRow

Friend NotInheritable Class ManualeYear
    Friend Property Tables As Dictionary(Of String, List(Of Row))
    Friend Property Report As YearReport
End Class

Friend NotInheritable Class YearReport
    Public Property An As Integer
    Public Property FisierSursa As String
    Public Property Sha256Sursa As String
    Public Property Zecimale As Integer
    Public Property DocumenteIntrare As Integer
    Public Property BonuriConsum As Integer
    Public Property LiniiIntrare As Integer
    Public Property LiniiIesire As Integer
    Public Property CantitateIntrari As Decimal
    Public Property CantitateIesiri As Decimal
    Public Property SoldCantitativ As Decimal
    Public Property ValoareIntrari As Decimal
    Public Property ValoareIesiri As Decimal
    Public Property SoldValoric As Decimal
    Public ReadOnly Property Edituri As New List(Of ManualePublisher)()
    Public ReadOnly Property StocuriInitiale As New List(Of OpeningReceipt)()
    Public ReadOnly Property AnteteCuMaiMulteConturi As New List(Of MixedReceipt)()
    Public ReadOnly Property DiferenteBonuri As New List(Of BonDifference)()
    Public ReadOnly Property ProvenientaIesiri As New List(Of ExitOrigin)()
    Public ReadOnly Property Observatii As New List(Of String)()
End Class

Friend NotInheritable Class OpeningReceipt
    Public Property IdIntrare As Integer
    Public Property NumarFacturaSursa As String
End Class

Friend NotInheritable Class MixedReceipt
    Public Property IdIntrare As Integer
    Public Property Conturi As String()
End Class

Friend NotInheritable Class BonDifference
    Public Property IdBonConsum As Integer
    Public Property NumarBon As String
    Public Property TotalAntet As Decimal
    Public Property SumaLinii As Decimal
End Class

Friend NotInheritable Class ExitOrigin
    Public Property IdLinieIesire As Integer
    Public Property IdBonConsum As Integer
    Public Property NumarBon As String
    Public Property DataBon As DateTime
    Public Property IdIntrare As Integer
    Public Property IdLinieIntrare As Integer
    Public Property IdProdus As Integer
    Public Property DenumireProdus As String
    Public Property Cont As String
    Public Property Editura As String
    Public Property Cantitate As Decimal
End Class
