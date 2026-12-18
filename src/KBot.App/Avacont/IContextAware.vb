Option Strict On
Imports KBot.Common

''' <summary>What a page did with a context change (slice 0097-18).</summary>
Public Enum ContextReaction
    ''' <summary>It read its data again for the new context.</summary>
    Reloaded = 0
    ''' <summary>
    ''' It cannot be refreshed in place: the main window closes it and opens it again through the history registry, on the new
    ''' context, and puts back the page that was on screen. Nothing of the old unit survives in it.
    ''' </summary>
    Rebuilds = 3
    ''' <summary>Its data makes no sense in the new context: the main window closes it.</summary>
    Closes = 1
    ''' <summary>The change does not concern it.</summary>
    Ignores = 2
End Enum

''' <summary>
''' A page of the main window that follows the title bar (slice 0097-18): the unit, the year and the subunit. The main window
''' listens to <see cref="SessionContext.ContextChanged"/> ONCE and tells each open page, put away ones included; a page does not
''' subscribe by itself. A page that is neither <see cref="IContextAware"/> nor <see cref="IContextIndependent"/> is closed before
''' a unit switch, so no page ever shows the data of another unit.
''' </summary>
Public Interface IContextAware

    ''' <summary>
    ''' Asked BEFORE the context changes. False = the operator refused (the page told them why, e.g. unsaved work): nothing changes.
    ''' </summary>
    Function CanFollowAsync(k_kinds As ContextKinds) As Task(Of Boolean)

    ''' <summary>The context changed (after the change, once the whole new context is in place). Must not throw.</summary>
    Function OnContextChangedAsync(k_e As ContextChangedEventArgs) As Task(Of ContextReaction)

End Interface

''' <summary>A page whose data does not depend on the unit (help, version history): it stays open across a unit switch.</summary>
Public Interface IContextIndependent
End Interface
