Option Strict On

''' <summary>
''' The groups the owner named for the tables of a database, shared by the tree of the page «Tabele» (<c>DbBrowserView</c>) and the tree of SURSA of the page
''' «Interogări pe baze» (SLICE-ME23-01), so both show the same groups and families: the prefix of a table name decides its group, and a few families
''' (FX_DDF, FX_ORD...) are a level deeper inside their group.
''' </summary>
Friend NotInheritable Class TableGrouping

    ''' <summary>The group of the tables that have no prefix of the groups below; first in the tree.</summary>
    Friend Const NoGroup As String = "_Fara Grupare"

    ''' <summary>The groups the owner named: prefix of the table name -> what the group shows. Any other prefix shows as it is. The groups are ordered by the name they show.</summary>
    Private Shared ReadOnly GroupNames As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {"AD_", "ADECHIT"}, {"EF_", "EFACTURA"}, {"FX_", "FOREXE"}, {"TZ_", "AVACONT"}, {"VC_", "VERCON"},
        {"Parteneri_", "PARTENERI"}, {"Clasificatii_", "CLASIFICATII"}, {"Burse_", "BURSE"}, {"Sablon_", "SABLOANE"}, {"Salarii_", "SALARII"},
        {"ORG_", "ORG"}, {"NavetaCadre_", "NavetaCadre"}}

    Private Const DefaPrefix As String = "Defa"
    Private Const CommonUnitPrefix As String = "Unitati_"

    ' SLICE-ME09-04: groups for AVACONT_COMUN in «Tabele».
    Private Shared ReadOnly CommonGroupNames As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {"CHAT_", "Chat"}, {DefaPrefix, "Defa"}, {"KBOT_MOBIL_", "Kbot_Mobil"}, {"NAVETA_", "Naveta"}, {CommonUnitPrefix, "Unitati"}}

    ''' <summary>Groups made by a longer prefix; a table named like the prefix without «_» is that group's own table (a click on the group opens it, the others are under it).</summary>
    Private Shared ReadOnly LongPrefixes As String() = {"Parteneri_", "Clasificatii_", "Burse_", "Sablon_", "Salarii_", "ORG_", "NavetaCadre_"}

    ''' <summary>
    ''' Slice ME01-49: the families inside a group (FOREXE, and AVACONT since DISP-02). The tables of a family sit one level deeper, under a row named like
    ''' the family; the table named exactly like the family is that row's own (a click on the row opens it).
    ''' </summary>
    Friend Shared ReadOnly Families As String() = {"FX_DDF", "FX_ORD", "FX_Extrase", "FX_Indicatori", "FX_NoteCAB", "FX_Receptii", "FX_Rezervari",
                                                   "TZ_Disp"}

    ''' <summary>The family whose tables do not all put «_» after its name (FX_RezervariMotiv, FX_Rezervarii_IMG): the start of the name is enough.</summary>
    Private Const LooseFamily As String = "FX_Rezervari"

    Private Sub New()
    End Sub

    ''' <summary>The family of a table (see <see cref="Families"/>), or an empty string when it has none.</summary>
    Friend Shared Function FamilyOf(k_name As String) As String
        For Each k_family As String In Families
            If String.Equals(k_name, k_family, StringComparison.OrdinalIgnoreCase) OrElse
               k_name.StartsWith(k_family & "_", StringComparison.OrdinalIgnoreCase) OrElse
               (k_family = LooseFamily AndAlso k_name.StartsWith(k_family, StringComparison.OrdinalIgnoreCase)) Then Return k_family
        Next
        Return String.Empty
    End Function

    ''' <summary>The name a table shows under its group: without the prefix the group already says (AD_Prezenta -> Prezenta). The tag, the tooltip and every call to the server keep the full name.</summary>
    Friend Shared Function ShortName(k_name As String, k_groupKey As String) As String
        Return If(Not String.Equals(k_groupKey, NoGroup, StringComparison.Ordinal) AndAlso k_name.Length > k_groupKey.Length, k_name.Substring(k_groupKey.Length), k_name)
    End Function

    Friend Shared Function GroupCaption(p_key As String) As String
        Dim k_name As String = Nothing
        Return If(GroupNames.TryGetValue(p_key, k_name) OrElse CommonGroupNames.TryGetValue(p_key, k_name), k_name, p_key)
    End Function

    Friend Shared Function GroupTableName(p_groupKey As String) As String
        Return If(p_groupKey = CommonUnitPrefix OrElse LongPrefixes.Contains(p_groupKey), p_groupKey.TrimEnd("_"c), String.Empty)
    End Function

    ''' <summary>The group of a table is its configured long prefix, its two-character prefix followed by an underscore, or «_Fara Grupare».</summary>
    Friend Shared Function GroupOf(p_name As String, Optional p_useCommonGroups As Boolean = False) As String
        If p_useCommonGroups Then
            If String.Equals(p_name, GroupTableName(CommonUnitPrefix), StringComparison.OrdinalIgnoreCase) Then Return CommonUnitPrefix
            For Each k_prefix As String In CommonGroupNames.Keys
                If p_name.Length > k_prefix.Length AndAlso p_name.StartsWith(k_prefix, StringComparison.OrdinalIgnoreCase) AndAlso
                   (k_prefix <> DefaPrefix OrElse p_name(k_prefix.Length) <> "_"c) Then Return k_prefix
            Next
        End If
        ' A table named exactly like a long prefix without the underscore belongs to that group as its own table.
        For Each k_long As String In LongPrefixes
            If String.Equals(p_name, k_long.TrimEnd("_"c), StringComparison.OrdinalIgnoreCase) OrElse
               (p_name.Length > k_long.Length AndAlso p_name.StartsWith(k_long, StringComparison.OrdinalIgnoreCase)) Then Return k_long
        Next
        If p_name.Length > 3 AndAlso p_name(2) = "_"c AndAlso Char.IsLetterOrDigit(p_name(0)) AndAlso Char.IsLetterOrDigit(p_name(1)) Then
            Return p_name.Substring(0, 3).ToUpperInvariant()
        End If
        Return NoGroup
    End Function

End Class
