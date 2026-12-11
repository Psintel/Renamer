using System;
using Avalonia.Threading;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

/// <summary>
/// The scheduler of the preview: it runs the preview on the UI thread after a short delay.
/// </summary>
/// <remarks>
/// The timer is the timer of the dispatcher of the UI thread, so the preview runs where the
/// rows of the table are updated.
/// </remarks>
public sealed class DispatcherPreviewScheduler : IPreviewScheduler, IDisposable
{
    public static readonly TimeSpan DefaultDelay = TimeSpan.FromMilliseconds(250);

    private readonly DispatcherTimer _timer;
    private Action? _pending;

    public DispatcherPreviewScheduler(TimeSpan? delay = null)
    {
        _timer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = delay ?? DefaultDelay,
        };

        _timer.Tick += OnTick;
    }

    public void Schedule(Action action)
    {
        _pending = action;

        _timer.Stop();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _timer.Stop();

        var action = _pending;

        _pending = null;

        action?.Invoke();
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;
    }
}
