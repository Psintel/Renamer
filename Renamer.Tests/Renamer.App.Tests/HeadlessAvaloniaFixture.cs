using System;
using System.Threading;
using Avalonia.Headless;

namespace Renamer.Tests.Renamer.App.Tests;

/// <summary>
/// The session of the headless Avalonia: the window of the application is opened
/// on the dispatcher thread, without a display.
/// </summary>
public sealed class HeadlessAvaloniaFixture : IDisposable
{
    public HeadlessUnitTestSession Session { get; }

    public HeadlessAvaloniaFixture()
    {
        Session = HeadlessUnitTestSession.StartNew(typeof(global::Renamer.App.App));
    }

    /// <summary>
    /// Runs the action on the thread of the headless Avalonia.
    ///
    /// The application of Avalonia is created inside every dispatch, and the creation of
    /// the compositor of the new application can lose the race for the global dispatcher
    /// of Avalonia: the thread of the render loop of the previous application takes it
    /// first, and the new compositor is then built on the dispatcher of another thread.
    /// The action has not run yet when this happens, so the dispatch is repeated.
    /// </summary>
    public void Run(Action action)
    {
        const int attempts = 3;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                Session.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();
                return;
            }
            catch (InvalidOperationException ex) when (attempt < attempts && IsDispatcherRace(ex))
            {
            }
        }
    }

    private static bool IsDispatcherRace(Exception ex)
        => ex.Message.Contains("different thread owns it", StringComparison.Ordinal);

    public void Dispose()
    {
        Session.Dispose();
    }
}

/// <summary>
/// The name of the collection of the tests that open a window.
/// </summary>
public static class AvaloniaCollection
{
    public const string Name = "Avalonia";
}

/// <summary>
/// The tests of the windows share one session of the headless Avalonia and run one after
/// another. The state of Avalonia is global (the cache of the properties of the controls),
/// two sessions that work at the same time corrupt it.
/// </summary>
[CollectionDefinition(AvaloniaCollection.Name)]
public sealed class AvaloniaCollectionDefinition : ICollectionFixture<HeadlessAvaloniaFixture>
{
}
