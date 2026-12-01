Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Domain

' Slice AV03-06 - the documents of a pay roll. Wire field names exactly as routes/avacont/introducere_date/salarii/documente_rute.py.
Partial Public Class ApiClient

    Private NotInheritable Class SrLinieDocWire
        Public Property id As Integer
        Public Property idoper As Integer
        Public Property idrand As Integer?
        Public Property clasificatie As String
        Public Property explicatie As String
        Public Property contdebit As String
        Public Property contdebitden As String
        Public Property partdebit As String
        Public Property partdebitden As String
        Public Property contcredit As String
        Public Property contcreditden As String
        Public Property partcredit As String
        Public Property partcreditden As String
        Public Property stat As Decimal?
        Public Property altedoc As Decimal
        Public Property rest As Decimal
        Public Property curent As Decimal
    End Class

    Private NotInheritable Class SrDocumentWire
        Public Property iddocument As Integer
        Public Property idnota As Integer
        Public Property idjurnal As Integer?
        Public Property compartiment As String
        Public Property numarnc As Integer
        Public Property an As Integer
        Public Property numar As String
        Public Property data As String
        Public Property feldocument As String
        Public Property operatii As List(Of SrLinieDocWire)
    End Class

    Private NotInheritable Class SrNotaWire
        Public Property idnota As Integer
        Public Property numar As Integer
    End Class

    Private NotInheritable Class SrJurnalWire
        Public Property id As Integer
        Public Property cod As String
        Public Property denumire As String
    End Class

    Private NotInheritable Class SrDocumenteWire
        Public Property idsalariih As Integer
        Public Property fel As String
        Public Property zecimale As Integer
        Public Property refuznou As String
        Public Property nou As List(Of SrLinieDocWire)
        Public Property documente As List(Of SrDocumentWire)
        Public Property note As List(Of SrNotaWire)
        Public Property jurnale As List(Of SrJurnalWire)
        Public Property compartimente As List(Of String)
    End Class

    Private NotInheritable Class SrAlesWire
        Public Property id As Integer
        Public Property rest As Decimal
        Public Property suma As Decimal
    End Class

    Private NotInheritable Class SrDocumentNouRequest
        Public Property idsalariih As Integer
        Public Property fel As String
        Public Property an As Integer
        Public Property idnota As Integer?
        Public Property numarnc As Integer?
        Public Property numar As String
        Public Property data As String
        Public Property feldocument As String
        Public Property idjurnal As Integer
        Public Property compartiment As String
        Public Property randuri As List(Of SrAlesWire)
    End Class

    Private NotInheritable Class SrOperatieSumaWire
        Public Property idoper As Integer
        Public Property vechi As Decimal
        Public Property suma As Decimal
    End Class

    Private NotInheritable Class SrDocumentModificaRequest
        Public Property iddocument As Integer
        Public Property an As Integer
        Public Property idnota As Integer?
        Public Property numarnc As Integer?
        Public Property numar As String
        Public Property data As String
        Public Property feldocument As String
        Public Property idjurnal As Integer
        Public Property compartiment As String
        Public Property operatii As List(Of SrOperatieSumaWire)
        Public Property randuri As List(Of SrAlesWire)
    End Class

    Private NotInheritable Class SrDocumentNouWire
        Public Property iddocument As Integer
    End Class

    Private NotInheritable Class SrOperatieRequest
        Public Property idoper As Integer
    End Class

    Private NotInheritable Class SrDocumentRequest
        Public Property iddocument As Integer
    End Class

    Public Async Function GetDocumenteSalariiAsync(k_idStat As Integer, k_fel As String, k_an As Integer, ct As CancellationToken) _
        As Task(Of SalariiDocumente) Implements ISalariiApi.GetDocumenteSalariiAsync
        Try
            Dim k_query As String = String.Format(CultureInfo.InvariantCulture, "idsalariih={0}&fel={1}&an={2}", k_idStat, Uri.EscapeDataString(k_fel), k_an)
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Get, $"{AvacontRoot}{SalariiRoot}/documente?{k_query}", Nothing, "citirea documentelor statului", ct).ConfigureAwait(False)
            Dim k_wire As SrDocumenteWire = JsonSerializer.Deserialize(Of SrDocumenteWire)(k_resp, _json)
            If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis documentele statului.")
            Return New SalariiDocumente() With {
                .IdStat = k_wire.idsalariih, .Fel = If(k_wire.fel, String.Empty), .Zecimale = k_wire.zecimale,
                .RefuzNou = If(k_wire.refuznou, String.Empty),
                .Nou = If(k_wire.nou, New List(Of SrLinieDocWire)()).Select(Function(k_l) ToSalariiLinie(k_l, k_l.id)).ToList(),
                .Documente = If(k_wire.documente, New List(Of SrDocumentWire)()).Select(
                    Function(k_d) New SalariiDocument() With {
                        .IdDocument = k_d.iddocument, .IdNota = k_d.idnota, .IdJurnal = k_d.idjurnal,
                        .Compartiment = If(k_d.compartiment, String.Empty), .NumarNC = k_d.numarnc, .An = k_d.an, .Numar = If(k_d.numar, String.Empty),
                        .Data = Date.ParseExact(k_d.data, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                        .FelDocument = If(k_d.feldocument, String.Empty),
                        .Operatii = If(k_d.operatii, New List(Of SrLinieDocWire)()).Select(Function(k_l) ToSalariiLinie(k_l, k_l.idoper)).ToList()}).ToList(),
                .Note = If(k_wire.note, New List(Of SrNotaWire)()).Select(
                    Function(k_n) New SalariiNota() With {.IdNota = k_n.idnota, .Numar = k_n.numar}).ToList(),
                .Jurnale = If(k_wire.jurnale, New List(Of SrJurnalWire)()).Select(
                    Function(k_j) New SalariiJurnal() With {.Id = k_j.id, .Cod = If(k_j.cod, String.Empty), .Denumire = If(k_j.denumire, String.Empty)}).ToList(),
                .Compartimente = If(k_wire.compartimente, New List(Of String)())}
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.GetDocumenteSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function AdaugaDocumentSalariiAsync(k_cerere As SalariiDocumentCerere, ct As CancellationToken) As Task(Of Integer) _
        Implements ISalariiApi.AdaugaDocumentSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            Dim k_body As New SrDocumentNouRequest() With {
                .idsalariih = k_cerere.IdStat, .fel = k_cerere.Fel, .an = k_cerere.An, .idnota = k_cerere.IdNota, .numarnc = k_cerere.NumarNC,
                .numar = k_cerere.Numar, .data = k_cerere.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                .feldocument = k_cerere.FelDocument, .idjurnal = k_cerere.IdJurnal, .compartiment = k_cerere.Compartiment,
                .randuri = k_cerere.Randuri.Select(Function(k_r) New SrAlesWire() With {.id = k_r.Id, .rest = k_r.Rest, .suma = k_r.Curent}).ToList()}
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/documente/adauga", k_body, "salvarea documentului de salarii", ct).ConfigureAwait(False)
            Dim k_wire As SrDocumentNouWire = JsonSerializer.Deserialize(Of SrDocumentNouWire)(k_resp, _json)
            If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis documentul salvat.")
            Return k_wire.iddocument
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.AdaugaDocumentSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function ModificaDocumentSalariiAsync(k_cerere As SalariiDocumentCerere, ct As CancellationToken) As Task(Of Integer) _
        Implements ISalariiApi.ModificaDocumentSalariiAsync
        Try
            ArgumentNullException.ThrowIfNull(k_cerere)
            If Not k_cerere.IdDocument.HasValue Then Throw New ArgumentException("The request names no document.", NameOf(k_cerere))
            Dim k_body As New SrDocumentModificaRequest() With {
                .iddocument = k_cerere.IdDocument.Value, .an = k_cerere.An, .idnota = k_cerere.IdNota, .numarnc = k_cerere.NumarNC,
                .numar = k_cerere.Numar, .data = k_cerere.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                .feldocument = k_cerere.FelDocument, .idjurnal = k_cerere.IdJurnal, .compartiment = k_cerere.Compartiment,
                .operatii = k_cerere.Operatii.Select(
                    Function(k_o) New SrOperatieSumaWire() With {.idoper = k_o.IdOper, .vechi = k_o.Vechi, .suma = k_o.Suma}).ToList(),
                .randuri = k_cerere.Randuri.Select(Function(k_r) New SrAlesWire() With {.id = k_r.Id, .rest = k_r.Rest, .suma = k_r.Curent}).ToList()}
            Dim k_resp As String = Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/documente/modifica", k_body, "modificarea documentului de salarii", ct).ConfigureAwait(False)
            Dim k_wire As SrDocumentNouWire = JsonSerializer.Deserialize(Of SrDocumentNouWire)(k_resp, _json)
            If k_wire Is Nothing Then Throw New ApiException("Serverul nu a trimis documentul salvat.")
            Return k_wire.iddocument
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.ModificaDocumentSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function StergeOperatieSalariiAsync(k_idOper As Integer, ct As CancellationToken) As Task _
        Implements ISalariiApi.StergeOperatieSalariiAsync
        Try
            Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/documente/sterge-operatie", New SrOperatieRequest() With {.idoper = k_idOper},
                "ștergerea operației", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.StergeOperatieSalariiAsync", ex)
            Throw
        End Try
    End Function

    Public Async Function StergeDocumentSalariiAsync(k_idDocument As Integer, ct As CancellationToken) As Task _
        Implements ISalariiApi.StergeDocumentSalariiAsync
        Try
            Await SendNomenclatoareAsync(
                HttpMethod.Post, $"{AvacontRoot}{SalariiRoot}/documente/sterge-document", New SrDocumentRequest() With {.iddocument = k_idDocument},
                "ștergerea documentului", ct).ConfigureAwait(False)
        Catch ex As ApiException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("ApiClient.StergeDocumentSalariiAsync", ex)
            Throw
        End Try
    End Function

    Private Shared Function ToSalariiLinie(k_wire As SrLinieDocWire, k_id As Integer) As SalariiLinieDocument
        Return New SalariiLinieDocument() With {
            .Id = k_id, .IdRand = k_wire.idrand, .Clasificatie = If(k_wire.clasificatie, String.Empty), .Explicatie = If(k_wire.explicatie, String.Empty),
            .ContDebit = If(k_wire.contdebit, String.Empty), .ContDebitDenumire = If(k_wire.contdebitden, String.Empty),
            .PartDebit = If(k_wire.partdebit, String.Empty), .PartDebitDenumire = If(k_wire.partdebitden, String.Empty),
            .ContCredit = If(k_wire.contcredit, String.Empty), .ContCreditDenumire = If(k_wire.contcreditden, String.Empty),
            .PartCredit = If(k_wire.partcredit, String.Empty), .PartCreditDenumire = If(k_wire.partcreditden, String.Empty),
            .Stat = k_wire.stat, .AlteDoc = k_wire.altedoc, .Rest = k_wire.rest, .Curent = k_wire.curent}
    End Function

End Class
