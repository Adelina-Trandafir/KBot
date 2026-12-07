Option Strict On
Imports System.Globalization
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

    ''' <summary>The same fiche, only for reading: the fields are locked and the confirm button is gone.</summary>
    Friend Sub DoarCitire(k_fields As Control, k_confirm As Button, k_cancel As Button)
        For Each k_control As Control In k_fields.Controls
            If Not TypeOf k_control Is Label Then k_control.Enabled = False
        Next
        k_confirm.Visible = False
        k_cancel.Text = "Închide"
    End Sub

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
