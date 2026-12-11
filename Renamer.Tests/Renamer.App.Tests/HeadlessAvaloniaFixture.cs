using System;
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
