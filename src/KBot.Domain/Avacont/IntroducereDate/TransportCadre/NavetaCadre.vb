Option Strict On
Imports System.Collections.Generic

' SLICE-SC01-02 / SC01-05: the commuting settlements of the teaching staff, as the server gives and takes them
' (routes/avacont/introducere_date/transport_cadre). Money is in bani.

Public Class NavetaPersoana
    Public Property IdOm As Integer
    Public Property Nume As String = ""
    Public Property Cnp As String = ""
    ''' <summary>Slice SC01-13: the city of the identity card; empty when it was never written.</summary>
    Public Property Oras As String = ""
End Class

Public NotInheritable Class NavetaPersoanaNoua
    Public Property Cnp As String = ""
    Public Property Nume As String = ""
    Public Property Adresa As String = ""
    ''' <summary>Slice SC01-13: the city of the identity card, apart from the address.</summary>
    Public Property Oras As String = ""
End Class

Public NotInheritable Class NavetaPrezenta
    Inherits NavetaPersoana

    Public Property IdPontaj As Integer
    Public Property ZileProgram As Integer
    Public Property ZilePrezente As Integer
    Public Property ZileConcediu As Integer
    Public Property ZileSuspendate As Integer

    ''' <summary>True when one of the day counts differs from <paramref name="k_other"/>.</summary>
    Public Function ZileDiferite(k_other As NavetaPrezenta) As Boolean
        ArgumentNullException.ThrowIfNull(k_other)
        Return ZileProgram <> k_other.ZileProgram OrElse ZilePrezente <> k_other.ZilePrezente OrElse
               ZileConcediu <> k_other.ZileConcediu OrElse ZileSuspendate <> k_other.ZileSuspendate
    End Function
End Class

Public NotInheritable Class NavetaLunaInfo
    Public Property Luna As Integer
    Public Property Inchisa As Boolean
    Public Property HotarareCA As String = ""
End Class

Public NotInheritable Class NavetaStare
    Public Property Versiune As Integer
    Public Property Inchisa As Boolean
End Class

Public NotInheritable Class NavetaLuna
    Public Property Versiune As Integer
    Public Property Inchisa As Boolean
    Public Property HotarareCA As String = ""
    Public Property Prezenta As New List(Of NavetaPrezenta)
    Public Property Deconturi As New List(Of NavetaDecont)
    ''' <summary>SLICE-SC01-12: the working days of the month, as the server counts them. Never sent back.</summary>
    Public Property Calendar As NavetaCalendar
End Class

''' <summary>SLICE-SC01-12: one legal holiday of the month.</summary>
Public NotInheritable Class NavetaSarbatoare
    Public Property Data As Date
    Public Property Denumire As String = ""
    Public Property InWeekend As Boolean
End Class

''' <summary>SLICE-SC01-12: how the maximum of working days of a month is reached (calendar days, weekends, holidays).</summary>
Public NotInheritable Class NavetaCalendar
    ''' <summary>The month number (1..12).</summary>
    Public Property Luna As Integer
    ''' <summary>False when the holidays of the year were never downloaded: <see cref="Maxim"/> cannot be trusted then.</summary>
    Public Property Descarcat As Boolean
    Public Property ZileCalendaristice As Integer
    Public Property ZileWeekend As Integer
    Public Property Sarbatori As New List(Of NavetaSarbatoare)
    Public Property Maxim As Integer
End Class

''' <summary>SLICE-SC01-12: what «Descarca zile libere» brought.</summary>
Public NotInheritable Class NavetaZileLibere
    Public Property An As Integer
    Public Property Numar As Integer
End Class

Public NotInheritable Class NavetaDecont
    Public Const Lunar As String = "L"
    Public Const Saptamanal As String = "S"

    Public Property IdDecont As Integer
    Public Property IdOm As Integer
    Public Property [Mod] As String = ""
    ''' <summary>Subscriptions only: <see cref="Lunar"/> or <see cref="Saptamanal"/>; empty otherwise.</summary>
    Public Property Perioada As String = ""
    Public Property Ruta As String = ""
    Public Property Document As String = ""
    Public Property Zile As Integer
    Public Property ZileBaza As Integer
    Public Property DocumentBani As Integer
    Public Property ReferintaBani As Integer
    Public Property MotivBilet As String = ""
    Public Property AutoEligibil As Boolean
    Public Property DocumentReferinta As String = ""
    Public Property Catalog As NavetaSelectieTarif
    Public Property Tarif As NavetaTarif
    Public Property BazaBani As Integer
    Public Property SumaBani As Integer
    ''' <summary>The settlement has accounting operations, a payment order or a statement line: it cannot change.</summary>
    Public Property Blocat As Boolean

    ''' <summary>One such row per person and month: the monthly subscription or the own-car settlement.</summary>
    Public Function EsteLunar() As Boolean
        Return [Mod] = "auto" OrElse Perioada = Lunar
    End Function

    ''' <summary>Own car with a weekly subscription as reference: the base days are the days of that subscription.</summary>
    Public Function EsteAutoSaptamanal() As Boolean
        Return [Mod] = "auto" AndAlso Catalog IsNot Nothing AndAlso Catalog.Produs.StartsWith("saptamanal", StringComparison.Ordinal)
    End Function

    Public Sub Calculeaza()
        BazaBani = DocumentBani
        Select Case [Mod]
            Case "tren-alternativ"
                BazaBani = Math.Min(DocumentBani, ReferintaBani)
            Case "auto"
                BazaBani = If(Tarif Is Nothing, ReferintaBani, Tarif.Bani)
        End Select
        SumaBani = If([Mod] = "bilet", BazaBani,
            CInt(Math.Round(CDec(BazaBani) * Zile / ZileBaza, 0, MidpointRounding.AwayFromZero)))
    End Sub

    ''' <summary>
    ''' A copy recalculated after the attendance of its person changed. Days that were the whole attendance follow it,
    ''' days that no longer fit are cut to it; the base days follow the working days the same way.
    ''' </summary>
    Public Function DupaPontaj(k_before As NavetaPrezenta, k_after As NavetaPrezenta) As NavetaDecont
        ArgumentNullException.ThrowIfNull(k_before)
        ArgumentNullException.ThrowIfNull(k_after)
        Dim k_copy = DirectCast(MemberwiseClone(), NavetaDecont)
        If Zile = k_before.ZilePrezente OrElse Zile > k_after.ZilePrezente Then k_copy.Zile = k_after.ZilePrezente
        If [Mod] <> "bilet" AndAlso Not EsteAutoSaptamanal() Then
            If ZileBaza = k_before.ZileProgram OrElse ZileBaza > k_after.ZileProgram Then k_copy.ZileBaza = k_after.ZileProgram
            If k_copy.ZileBaza < k_copy.Zile Then k_copy.ZileBaza = k_copy.Zile
        End If
        k_copy.Calculeaza()
        Return k_copy
    End Function
End Class

Public Class NavetaRuta
    Public Property Revizie As Integer
    Public Property Grupa As Integer
    Public Property Cod As String = ""
    Public Property Denumire As String = ""
End Class

Public NotInheritable Class NavetaSelectieTarif
    Inherits NavetaRuta

    Public Property Produs As String = ""
    Public Property Plecare As Integer
    Public Property Sosire As Integer
End Class

Public NotInheritable Class NavetaTraseu
    Public Property Statii As New List(Of String)
    Public Property Produse As New List(Of NavetaProdus)
End Class

Public NotInheritable Class NavetaProdus
    Public Property Cod As String = ""
    Public Property Denumire As String = ""
    Public Property Zile As Integer?
End Class

''' <summary>Slice SC01-13: the cheapest route the catalog has between two stations, with its tariff.</summary>
Public NotInheritable Class NavetaDrumScurt
    Public Property Selectie As New NavetaSelectieTarif()
    Public Property Tarif As New NavetaTarif()
End Class

Public NotInheritable Class NavetaTarif
    Public Property Bani As Integer
    Public Property Matrice As String = ""
    Public Property Pdf As String = ""
    Public Property Pagina As Integer
    Public Property Sursa As String = ""
    Public Property StatiePlecare As String = ""
    Public Property StatieSosire As String = ""
    Public Property Zile As Integer?
End Class

' Slice SC01-07: the two nomenclatures of the window, only for reading.

''' <summary>A person of <c>Persoane</c> with the address.</summary>
Public NotInheritable Class NavetaPersoanaNomenclator
    Inherits NavetaPersoana

    Public Property Adresa As String = ""
End Class

''' <summary>A month that has published tariffs.</summary>
Public NotInheritable Class NavetaPublicatie
    Public Property An As Integer
    Public Property Luna As Integer
End Class

''' <summary>The segments of a route; <see cref="NavetaSegment.Preturi"/> follows the order of <see cref="Produse"/>.</summary>
Public NotInheritable Class NavetaTarifeTraseu
    Public Property Produse As New List(Of String)
    Public Property Segmente As New List(Of NavetaSegment)
End Class

Public NotInheritable Class NavetaSegment
    Public Property Plecare As String = ""
    Public Property Sosire As String = ""
    ''' <summary>Bani; Nothing where the publication has no price.</summary>
    Public Property Preturi As New List(Of Integer?)
End Class

''' <summary>SLICE-SC01-09: the server's answer to «start the download of a month»: Stare is «pornita», «existenta» (the month is already published) or «ocupat».</summary>
Public NotInheritable Class NavetaDescarcarePornire
    Public Property Stare As String = ""
    Public Property An As Integer
    Public Property Luna As Integer
End Class

''' <summary>SLICE-SC01-09: where the download stands. Stare: «liber», «in lucru», «gata» or «eroare»; Jurnal holds the lines from the asked one on.</summary>
Public NotInheritable Class NavetaDescarcareStare
    Public Property Stare As String = ""
    Public Property Luna As String = ""
    Public Property Eroare As String = ""
    Public Property Procent As Integer
    ''' <summary>What the operator must still be told after a download that went through (a month the site does not have, a month left out), with the technical reasons under it; empty = nothing.</summary>
    Public Property Avertisment As String = ""
    Public Property Jurnal As New List(Of String)
    Public Property JurnalTotal As Integer
End Class
