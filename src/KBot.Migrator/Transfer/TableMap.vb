''' <summary>Which resolution map a table feeds as it is written.</summary>
Public Enum ResolutionTarget
    None = 0
    ''' <summary>(Access IdClsf, unit) ▸ the assigned Clasificatii.IDClsf.</summary>
    Clasificatii = 1
    ''' <summary>(CodPartener, unit) ▸ the assigned Parteneri.IdPartener.</summary>
    Parteneri = 2
End Enum

''' <summary>Which Access file a table is read from.</summary>
Public Enum SourceFile
    ''' <summary>No Access file at all - built from the cai registry (Unitati).</summary>
    Derived = 0
    ''' <summary>The unit's own <c>baza&lt;year&gt;.accdb</c>: the nomenclators.</summary>
    UnitFile = 1
    ''' <summary>The unit's <c>FX_&lt;year&gt;.accdb</c>: the FX_* families.</summary>
    ForexeFile = 2
End Enum

''' <summary>
''' How one Access table becomes one MariaDB table.
''' </summary>
''' <remarks>
''' <para>
''' Columns travel BY NAME, case-insensitively, unless this map says otherwise. That is
''' the default because MAPARE_ACCESS_MARIADB.md documents only the DDF and ORD families
''' column by column; the rest of the FX_* set is a name match, exactly as the Python
''' side did it. Rule 4: never compare column names with '=', Access spelling is not
''' predictable.
''' </para>
''' <para>
''' Three things override the name match, and all three are explicit:
''' <list type="number">
''' <item><see cref="Renames"/> - the name is wrong or crosses (IDORD ▸ IDORDP).</item>
''' <item><see cref="Excluded"/> - the column must NOT travel even though a target column
''' of that name exists (FX_DDF.IdUnitate, every mirror column, IdClsfPY everywhere).</item>
''' <item><see cref="Derived"/> - the value does not come from the row at all (the unit,
''' the year, a resolved id, a forced NULL).</item>
''' </list>
''' </para>
''' <para>
''' A GENERATED target column is never written and needs no exclusion entry: it is not in
''' <see cref="TargetSchema.WritableColumns"/> at all. That alone accounts for nine of
''' Clasificatii's would-be name matches (Clsf, Titlu, ClsfSal, ClsfF, ClsfE, ClsfX,
''' Sector, Sursa, SS) and Clasificatii_Buget.TOTAL.
''' </para>
''' </remarks>
Public NotInheritable Class TableMap

    Public Sub New(accessTable As String, targetTable As String, source As SourceFile)
        Me.AccessTable = accessTable
        Me.TargetTable = targetTable
        Me.Source = source
        Renames = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Excluded = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Derived = New List(Of ColumnMapping)()
    End Sub

    ''' <summary>The Access table name. Empty for <see cref="SourceFile.Derived"/>.</summary>
    Public ReadOnly Property AccessTable As String
    Public ReadOnly Property TargetTable As String
    Public ReadOnly Property Source As SourceFile

    ''' <summary>Access column ▸ target column, where the name match is wrong.</summary>
    Public ReadOnly Property Renames As Dictionary(Of String, String)

    ''' <summary>Access columns that must not travel.</summary>
    Public ReadOnly Property Excluded As HashSet(Of String)

    ''' <summary>Target columns whose value does not come from the Access row.</summary>
    Public ReadOnly Property Derived As List(Of ColumnMapping)

    ''' <summary>
    ''' True when the table is written once and never upserted.
    ''' </summary>
    ''' <remarks>
    ''' Decision D8, and it applies to exactly one table: Clasificatii's only unique index
    ''' is PRIMARY KEY (IDClsf), so ON DUPLICATE KEY UPDATE has nothing to match
    ''' (IdClsfAcc, IdUnitate) on. Rather than add an index to the server, the run refuses
    ''' to start when the target already holds rows for a selected unit.
    ''' </remarks>
    Public Property InsertOnly As Boolean

    ''' <summary>
    ''' Target column carrying the row count check for <see cref="InsertOnly"/>, and the
    ''' column an existing-rows refusal is counted on. Usually IdUnitate.
    ''' </summary>
    Public Property UnitScopeColumn As String

    ''' <summary>
    ''' True when this map is NOT written by the generic column-by-column writer: the supplier &lt;-&gt; angajament
    ''' links of slice 0121-02. <c>ParteneriAng</c> becomes two tables (<see cref="TargetTable"/> and
    ''' <see cref="CompanionTable"/>), keyed by the supplier's normalized CodFiscal; <see cref="PartnerLinkReader"/>
    ''' shapes the rows and <c>TransferRunner.WritePartnerLinks</c> writes them.
    ''' </summary>
    Public Property WritesPartnerLinks As Boolean

    ''' <summary>The second table a <see cref="WritesPartnerLinks"/> map writes (the indicators of the links).</summary>
    Public Property CompanionTable As String

    ''' <summary>
    ''' Slice AV19-01: after the generic writer, the accounts of the same Access rows are written to <c>Parteneri_Conturi</c>
    ''' (<c>TransferRunner.WritePartnerAccounts</c>).
    ''' </summary>
    Public Property WritesPartnerAccounts As Boolean

    ''' <summary>Free-text note shown in the log, explaining anything unusual.</summary>
    Public Property Note As String

    ''' <summary>
    ''' The Access table that says which units THIS table's rows serve.
    ''' </summary>
    ''' <remarks>
    ''' <para>
    ''' <b>The arrow points UP from the children, since slice 0046.</b> Until then this was
    ''' a PARENT declaration: an <c>FX_DDF_REV_SA</c> row with a NULL <c>IdUnitate</c>
    ''' asked <c>FX_DDF</c> whose it was. Decision D1 killed that reading -
    ''' <c>FX_DDF.IdUnitate</c> is a relic, never read, and one <c>IDDF</c> can serve many
    ''' units, so it could not have answered honestly even where it was filled in.
    ''' </para>
    ''' <para>
    ''' The two declarations now are <c>FX_DDF</c> ▸ <c>FX_DDF_REV_SA</c> (D2) and
    ''' <c>FX_ORD</c> ▸ <c>FX_ORD_TBL</c> (D3): the head names the child that holds the
    ''' authority, and <see cref="OwnershipPlan"/> reads it once, before the first row is
    ''' written, because the authority table is written AFTER the head it answers for.
    ''' </para>
    ''' </remarks>
    Public Property UnitAuthorityTable As String

    ''' <summary>The key column on THIS table.</summary>
    Public Property UnitAuthorityOwnKeyColumn As String

    ''' <summary>The matching key column on the authority table.</summary>
    Public Property UnitAuthorityKeyColumn As String

    Public ReadOnly Property HasUnitAuthority As Boolean
        Get
            Return Not String.IsNullOrEmpty(UnitAuthorityTable) AndAlso
                   Not String.IsNullOrEmpty(UnitAuthorityOwnKeyColumn) AndAlso
                   Not String.IsNullOrEmpty(UnitAuthorityKeyColumn)
        End Get
    End Property

    ''' <summary>
    ''' Which resolution map this table FEEDS as it is written.
    ''' </summary>
    ''' <remarks>
    ''' Two tables have their key assigned by the server and are looked up later:
    ''' Clasificatii (by IdClsfAcc + unit) and Parteneri (by CodPartener + unit). Those two
    ''' are written a row at a time so LAST_INSERT_ID() belongs to exactly one row - a
    ''' multi-row INSERT returns only the FIRST id of the batch, and consecutive ids are
    ''' not guaranteed under every innodb_autoinc_lock_mode.
    ''' </remarks>
    Public Property Feeds As ResolutionTarget = ResolutionTarget.None

    ''' <summary>The Access column whose value keys the map this table feeds.</summary>
    Public Property FeedKeyColumn As String

    ''' <summary>
    ''' True when neither MAPARE file documents this table column by column, so every
    ''' column travels on a case-insensitive name match.
    ''' </summary>
    ''' <remarks>
    ''' MAPARE_ACCESS_MARIADB.md covers only the DDF and ORD families in detail. A name
    ''' match is the documented default (Rule 4) and is what the Python side did, but it
    ''' is not a READ mapping - so the verifier raises an informational finding naming
    ''' every table in this state, rather than letting it pass unremarked.
    ''' </remarks>
    Public Property NameMatchOnly As Boolean

    ''' <summary>
    ''' True for the seven FX_ tables whose <c>IdClsf</c> became <c>Clasificatii.IDClsf</c> in
    ''' slice 0080-01. The Access <c>IdClsf</c> is resolved row by row
    ''' (<see cref="ColumnSourceKind.ClasificatieByRowUnit"/>); no copy of it is kept on the
    ''' table (operator, 24.09.2026). <c>FX_Extrase_H</c> is the exception: its <c>IdClsf</c>
    ''' is computed from the account (<see cref="WithExtrasHeaderRules"/>).
    ''' </summary>
    Public Property HasClsfPair As Boolean

    ' ---- fluent builders, so the catalogue below reads as a table ----------------

    Public Function Rename(accessColumn As String, targetColumn As String) As TableMap
        Renames(accessColumn) = targetColumn
        Return Me
    End Function

    Public Function Exclude(ParamArray accessColumns As String()) As TableMap
        For Each c In accessColumns
            Excluded.Add(c)
        Next
        Return Me
    End Function

    Public Function Add(mapping As ColumnMapping) As TableMap
        Derived.Add(mapping)
        Return Me
    End Function

    Public Function WithNote(note As String) As TableMap
        Me.Note = note
        Return Me
    End Function

    ''' <summary>See <see cref="WritesPartnerLinks"/>.</summary>
    Public Function AsPartnerLinks(k_companionTable As String) As TableMap
        WritesPartnerLinks = True
        CompanionTable = k_companionTable
        Return Me
    End Function

    ''' <summary>See <see cref="WritesPartnerAccounts"/>.</summary>
    Public Function WithPartnerAccounts() As TableMap
        WritesPartnerAccounts = True
        Return Me
    End Function

    Public Function AsInsertOnly(unitScopeColumn As String) As TableMap
        InsertOnly = True
        Me.UnitScopeColumn = unitScopeColumn
        Return Me
    End Function

    Public Function ScopedBy(unitScopeColumn As String) As TableMap
        Me.UnitScopeColumn = unitScopeColumn
        Return Me
    End Function

    ''' <summary>
    ''' Declares which CHILD table holds the authority on this table's units.
    ''' </summary>
    ''' <remarks>
    ''' Read by <see cref="OwnershipPlan"/> before the run starts. It is not a parent
    ''' chain any more - see <see cref="UnitAuthorityTable"/> for why the direction turned
    ''' around in slice 0046.
    ''' </remarks>
    Public Function OwnedVia(authorityTable As String, ownKeyColumn As String,
                             authorityKeyColumn As String) As TableMap
        UnitAuthorityTable = authorityTable
        UnitAuthorityOwnKeyColumn = ownKeyColumn
        UnitAuthorityKeyColumn = authorityKeyColumn
        Return Me
    End Function

    ''' <summary>
    ''' Declares that the Access <c>IdClsf</c> is resolved into <c>Clasificatii.IDClsf</c>
    ''' on the row's unit (the derived mapping displaces the plain name match).
    ''' </summary>
    Public Function WithClsfPair() As TableMap
        Derived.Add(ColumnMapping.FromClasificatieByRowUnit("IdClsf", "IdClsf"))
        HasClsfPair = True
        Return Me
    End Function

    ''' <summary>
    ''' <c>FX_Extrase_H</c> only: <c>IdUnitate</c>, <c>IdClsf</c> and <c>IdClsfV</c> are
    ''' computed from <c>Cont</c> / <c>CodIBAN</c> by <see cref="ExtrasHeaderRules"/>, the
    ''' rules of the extrase download (operator, 25.09.2026). <c>IdClsf</c> is still
    ''' <c>Clasificatii.IDClsf</c>, so the table keeps <see cref="HasClsfPair"/> and the
    ''' 0080-01 marker check.
    ''' </summary>
    Public Function WithExtrasHeaderRules() As TableMap
        Derived.Add(ColumnMapping.FromExtrasHeaderRule("IdUnitate"))
        Derived.Add(ColumnMapping.FromExtrasHeaderRule("IdClsf"))
        Derived.Add(ColumnMapping.FromExtrasHeaderRule("IdClsfV"))
        HasClsfPair = True
        Return Me
    End Function

    ''' <summary>Declares which resolution map this table feeds, and on which Access key.</summary>
    Public Function Feeding(target As ResolutionTarget, accessKeyColumn As String) As TableMap
        Feeds = target
        FeedKeyColumn = accessKeyColumn
        Return Me
    End Function

    Public Overrides Function ToString() As String
        Return $"{AccessTable} -> {TargetTable}"
    End Function

End Class
