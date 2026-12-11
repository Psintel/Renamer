using System;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public sealed class ErrorNotifier : IErrorNotifier
{
    public event EventHandler<ErrorNotification>? ErrorNotified;

    public void Notify(string message, Exception? exception = null)
        => ErrorNotified?.Invoke(this, new ErrorNotification(message, exception));
}
