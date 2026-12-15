Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>An item of a fixed list: the key the server knows and the words the operator reads.</summary>
Friend NotInheritable Class NavetaChoice
    Public ReadOnly Key As String
    Public ReadOnly Caption As String

    Public Sub New(k_key As String, k_caption As String)
        Key = k_key
        Caption = k_caption
    End Sub

    Public Shared Sub Fill(k_combo As KBotComboBox, ParamArray k_choices As NavetaChoice())
        k_combo.CaptionSelector = Function(k_item) DirectCast(k_item, NavetaChoice).Caption
        k_combo.Items.AddRange(k_choices)
    End Sub

    Public Shared Sub [Select](k_combo As KBotComboBox, k_key As String)
        For k_index As Integer = 0 To k_combo.Items.Count - 1
            If DirectCast(k_combo.Items(k_index), NavetaChoice).Key <> k_key Then Continue For
            k_combo.SelectedIndex = k_index
            Return
        Next
    End Sub

    ''' <summary>The key of the chosen item; empty when nothing is chosen.</summary>
    Public Shared Function Selected(k_combo As KBotComboBox) As String
        Return If(TryCast(k_combo.SelectedItem, NavetaChoice)?.Key, "")
    End Function
End Class

''' <summary>What the windows of «Transport cadre» share (slice SC01-06). Only warnings and errors reach the operator.</summary>
Friend Module NavetaUi
    Friend Const Titlu As String = "Transport cadre"
    Friend Const MesajBlocat As String = "Decontul are operații contabile sau ordin de plată și nu mai poate fi modificat sau șters."
    Friend ReadOnly Ro As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
    Friend ReadOnly Alfabetic As StringComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)

    Friend Function PersoanaCaption(k_item As Object) As String
        Dim k_person = DirectCast(k_item, NavetaPersoana)
        Return $"{k_person.Nume} · {k_person.Cnp}"
    End Function

    Friend Sub Avertizeaza(k_owner As Form, k_text As String)
        KBotMessage.Show(k_owner, k_text, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ''' <summary>A refused value is a warning; a failure is an error, logged.</summary>
    Friend Sub ArataEroarea(k_owner As Form, k_error As Exception, k_source As String)
        If TypeOf k_error Is ArgumentException Then
            Avertizeaza(k_owner, k_error.Message)
            Return
        End If
        GlobalErrorLog.Write(k_source, k_error)
        Dim k_text = If(TypeOf k_error Is ApiException, k_error.Message, "Operația nu a putut fi efectuată prin KBOT.")
        KBotMessage.Show(k_owner, k_text, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>The same fiche, only for reading: the fields are locked (the ribbon then shows no «Salvare» / «Renunță», only «Închide»).</summary>
    Friend Sub DoarCitire(k_fields As Control)
        For Each k_control As Control In k_fields.Controls
            If Not TypeOf k_control Is Label Then k_control.Enabled = False
        Next
    End Sub

    ''' <summary>Slice SC01-13: the text without diacritics and in lower case, for comparing a city with a station.</summary>
    Friend Function Plain(k_text As String) As String
        If String.IsNullOrEmpty(k_text) Then Return ""
        Dim k_built As New StringBuilder()
        For Each k_char As Char In k_text.Normalize(NormalizationForm.FormD)
            If CharUnicodeInfo.GetUnicodeCategory(k_char) <> UnicodeCategory.NonSpacingMark Then k_built.Append(k_char)
        Next
        Return k_built.ToString().Normalize(NormalizationForm.FormC).Trim().ToLower(Ro)
    End Function

    ''' <summary>Slice SC01-13: the tariff products of a subscription, the ones the own-car choice offers (the codes of the server catalog).</summary>
    Friend Function AutoProducts() As List(Of NavetaProdus)
        Return New List(Of NavetaProdus) From {
            New NavetaProdus With {.Cod = "lunar-L-V", .Denumire = "Abonament lunar L–V"},
            New NavetaProdus With {.Cod = "lunar-L-S", .Denumire = "Abonament lunar L–S"},
            New NavetaProdus With {.Cod = "lunar-L-D", .Denumire = "Abonament lunar L–D"},
            New NavetaProdus With {.Cod = "saptamanal-L-V", .Denumire = "Abonament săptămânal L–V"},
            New NavetaProdus With {.Cod = "saptamanal-L-S", .Denumire = "Abonament săptămânal L–S"},
            New NavetaProdus With {.Cod = "saptamanal-L-D", .Denumire = "Abonament săptămânal L–D"}}
    End Function

    Friend Function ReadInt(k_field As KBotTextBox, k_label As String, k_min As Integer, k_max As Integer) As Integer
        Dim k_number As Integer
        If Not Integer.TryParse(k_field.Text.Trim(), NumberStyles.None, Ro, k_number) OrElse k_number < k_min OrElse k_number > k_max Then
            Throw New ArgumentException($"{k_label} trebuie să fie între {k_min} și {k_max}.")
        End If
        Return k_number
    End Function

    ''' <summary>The typed lei as bani.</summary>
    Friend Function ReadMoney(k_field As KBotTextBox, k_label As String) As Integer
        Dim k_number As Decimal
        Dim k_input = k_field.Text.Trim()
        If Not Decimal.TryParse(k_input, NumberStyles.AllowDecimalPoint, Ro, k_number) AndAlso
           Not Decimal.TryParse(k_input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, k_number) Then
            Throw New ArgumentException($"Completați {k_label} în lei.")
        End If
        If k_number <= 0D OrElse k_number > 10000000D OrElse Decimal.Truncate(k_number * 100D) <> k_number * 100D Then
            Throw New ArgumentException($"{k_label} trebuie să fie pozitivă și să aibă cel mult două zecimale.")
        End If
        Return CInt(k_number * 100D)
    End Function

    Friend Function Money(k_bani As Integer) As String
        Return (k_bani / 100D).ToString("0.00", Ro)
    End Function

    Friend Function ModeLabel(k_mode As String) As String
        Select Case k_mode
            Case "auto" : Return "Autoturism propriu"
            Case "bilet" : Return "Bilete zilnice"
            Case "tren" : Return "Tren clasa a II-a"
            Case "tren-alternativ" : Return "Tren alternativ clasa a II-a"
            Case Else : Return "Abonament auto/naval"
        End Select
    End Function

    Friend Function PeriodLabel(k_period As String) As String
        Select Case k_period
            Case NavetaDecont.Lunar : Return "Lunar"
            Case NavetaDecont.Saptamanal : Return "Săptămânal"
            Case Else : Return ""
        End Select
    End Function

    Friend Function ReasonLabel(k_reason As String) As String
        Select Case k_reason
            Case "fara-abonament" : Return "Pe rută nu se emite abonament"
            Case "mai-multe-mijloace" : Return "Se folosesc mai multe mijloace de transport"
            Case "mai-multe-unitati" : Return "Normă în unități din localități diferite"
            Case Else : Return ""
        End Select
    End Function
End Module

''' <summary>
''' Slice SC01-13: the ribbon side of the dialogs of «Transport cadre». The dialogs have no buttons of their own: «Salvare»
''' (Ctrl+S) is the ribbon's own Save with the words of the dialog, «Renunță» (Ctrl+Q) closes it unanswered. A dialog opened only
''' for reading shows neither (the ribbon's «Închide» is enough).
''' </summary>
Friend NotInheritable Class NavetaDialogRibbon
    Private ReadOnly _form As Form
    Private ReadOnly _saveHeader As String
    Private ReadOnly _saveText As String
    Private ReadOnly _onSave As Action
    Private ReadOnly _canSave As Func(Of Boolean)

    Public ReadOnly Actions As New ViewRibbonActions()

    ''' <summary>True for a fiche opened only for reading.</summary>
    Public Property ReadOnlyFiche As Boolean

    Public Sub New(k_form As Form, k_saveHeader As String, k_saveText As String, k_onSave As Action, k_canSave As Func(Of Boolean))
        _form = k_form
        _saveHeader = k_saveHeader
        _saveText = k_saveText
        _onSave = k_onSave
        _canSave = k_canSave
        AddHandler Actions.QueryState, AddressOf Actions_QueryState
        AddHandler Actions.SaveClicked, AddressOf Actions_Save
        AddHandler Actions.DiscardClicked, AddressOf Actions_Discard
    End Sub

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs)
        If ReadOnlyFiche Then Return
        Select Case e.Action
            Case KBotRibbonAction.Save
                e.Show(_canSave(), _saveHeader, _saveText)
            Case KBotRibbonAction.Discard
                e.Show(True, "Renunță", "Închide fereastra fără să păstrezi ce ai scris.")
        End Select
    End Sub

    ' UI boundary (ribbon command): the dialog shows its own refusals and errors.
    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs)
        _onSave()
    End Sub

    ' UI boundary (ribbon command).
    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs)
        _form.DialogResult = DialogResult.Cancel
    End Sub
End Class
