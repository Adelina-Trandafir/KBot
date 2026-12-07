Option Strict On
Imports System.Collections.Generic

Public Class NavetaPersoana
    Public Property IdOm As Integer
    Public Property Nume As String = ""
End Class

Public NotInheritable Class NavetaPrezenta
    Inherits NavetaPersoana

    Public Property ZileProgram As Integer
    Public Property ZilePrezente As Integer
    Public Property ZileConcediu As Integer
    Public Property ZileSuspendate As Integer
End Class

Public NotInheritable Class NavetaLunaInfo
    Public Property Luna As Integer
    Public Property Inchisa As Boolean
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
End Class

Public NotInheritable Class NavetaDecont
    Public Property IdOm As Integer
    Public Property [Mod] As String = ""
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
