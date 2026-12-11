using System;

namespace Renamer.App.Interfaces;

/// <summary>
/// Runs an action later, and only once: a new action replaces the pending one.
/// </summary>
/// <remarks>
/// The preview of the files is expensive now: it checks the name of every file against the
/// disk. A burst of changes (the tick of a checkbox, the addition of a file) has to cost one
/// preview instead of one preview per change.
/// </remarks>
public interface IPreviewScheduler
{
    /// <summary>
    /// Schedules the action. The action that is pending, if there is one, is replaced.
    /// </summary>
    void Schedule(Action action);
}
