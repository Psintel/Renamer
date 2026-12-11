using System;

namespace Renamer.App.Interfaces;

public sealed record ErrorNotification(string Message, Exception? Exception);

public interface IErrorNotifier
{
    event EventHandler<ErrorNotification>? ErrorNotified;

    void Notify(string message, Exception? exception = null);
}
