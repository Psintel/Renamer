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
