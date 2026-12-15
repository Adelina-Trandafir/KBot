''' <summary>
''' The migrations AVC.Migrator knows, in the order they run. The order follows the porting stages (stage 1 first) and what
''' points into what: a step only appears after the steps it depends on.
''' </summary>
Friend NotInheritable Class AvcCatalog

    Private Sub New()
    End Sub

    ''' <summary>A fresh set of steps (they keep what they read, so every file read starts from new instances).</summary>
    ''' <remarks>
    ''' Slice ME01-43: one list. First the configuration, up to the accounting operations: subunits, classifications (they point at the
    ''' subunits, slice 0133-05), accounts, partners, journals, templates.
    ''' Then the data steps: the two opening balances (ticked like the rest, slice ME01-46), pay rolls, operations, payments, scholarships,
    ''' budget credit orders (slice DISP-03), E-Factura.
    ''' </remarks>
    Public Shared Function Create() As List(Of AvcStep)
        Return New List(Of AvcStep) From {
            New AvcSubunitsStep(),
            New AvcUnitatiStep(),
            New AvcPlanContStep(),
            New AvcParteneriStep(),
            New AvcBurseStep(),
            New AvcJurnaleStep(),
            New AvcSablonOperatiiStep(),
            New AvcSablonSalariiStep(),
            New AvcSoldContStep(),
            New AvcParteneriSiStep(),
            New AvcStatSalariiStep(),
            New AvcOperatiiStep(),
            New AvcPlatiStep(),
            New AvcBurseDateStep(),
            New AvcDispStep(),
            New AvcEFacturaStep()
        }
    End Function

End Class
