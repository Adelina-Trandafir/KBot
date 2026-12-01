Imports System.Text.RegularExpressions

Friend Module VrcManualeSource
    Friend Const PartnerSetting As String = "VRC_MANUALE_EDITURI"
    Friend Const SectorSettingPrefix As String = "VRC_MANUALE_SS_"
    Friend Const PublisherPrefix As String = "EDITURA"

    Private ReadOnly PublisherCode As New Regex("^" & PublisherPrefix & "[0-9]{20}$", RegexOptions.CultureInvariant)

    Friend Function IsMarked(p_config As IReadOnlyDictionary(Of String, String)) As Boolean
        Dim value As String = Nothing
        Return p_config.TryGetValue("Setari." & PartnerSetting, value) AndAlso value = "1"
    End Function

    Friend Function SectorHint(p_config As IReadOnlyDictionary(Of String, String)) As String
        Dim prefix = "Setari." & SectorSettingPrefix
        Dim hints = p_config.Where(Function(p_entry) p_entry.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) AndAlso
                                        p_entry.Value = "1").
            Select(Function(p_entry) p_entry.Key.Substring(prefix.Length)).ToArray()
        If hints.Length > 1 Then Throw New InvalidOperationException("Sursa Manuale are mai multe surse-sector declarate.")
        Return If(hints.SingleOrDefault(), String.Empty)
    End Function

    Friend Function IsPublisherCode(p_value As String) As Boolean
        Return PublisherCode.IsMatch(p_value)
    End Function
End Module
