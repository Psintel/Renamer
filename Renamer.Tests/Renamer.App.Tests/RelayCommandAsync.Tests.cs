using System;
using System.Threading.Tasks;
using Renamer.App.Commands;
using Renamer.App.Interfaces;
using Renamer.App.Services;

namespace Renamer.Tests.Renamer.App.Tests;

public class RelayCommandAsync_Tests
{
    [Fact]
    public async Task TheFailureOfTheExecute_IsReportedWithTheException()
    {
        var failure = new InvalidOperationException("broken");

        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.FromException(failure),
            notifier);

        await command.ExecuteAsync(null);

        Assert.Equal("The operation failed.", notifier.Message);
        Assert.Same(failure, notifier.Exception);
    }

    [Fact]
    public async Task TheUserError_IsReportedWithItsMessage()
    {
        var failure = new FileDialogFailedException(new Exception("aborted"));

        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.FromException(failure),
            notifier);

        await command.ExecuteAsync(null);

        Assert.Equal("The file dialog could not be opened.", notifier.Message);
        Assert.Same(failure, notifier.Exception);
    }

    [Fact]
    public async Task TheCommand_IsUnlockedAfterTheFailure()
    {
        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.FromException(new InvalidOperationException()),
            notifier);

        await command.ExecuteAsync(null);

        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public async Task TheCommand_IsUnlockedAfterTheSuccess()
    {
        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.CompletedTask,
            notifier);

        await command.ExecuteAsync(null);

        Assert.True(command.CanExecute(null));
        Assert.Null(notifier.Message);
    }

    [Fact]
    public async Task TheCommand_LocksWhileItRuns()
    {
        var notifier = new FakeErrorNotifier();

        RelayCommandAsync command = null!;

        command = new RelayCommandAsync(
            () =>
            {
                Assert.False(command.CanExecute(null));
                return Task.CompletedTask;
            },
            notifier);

        await command.ExecuteAsync(null);

        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public void TheCanExecutePredicate_BlocksTheCommand()
    {
        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.CompletedTask,
            notifier,
            () => false);

        Assert.False(command.CanExecute(null));
    }

    [Fact]
    public void TheCanExecutePredicate_IsRespected()
    {
        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.CompletedTask,
            notifier,
            () => true);

        Assert.True(command.CanExecute(null));
    }

    [Fact]
    public void TheRaiseOfCanExecuteChanged_IsRaised()
    {
        var notifier = new FakeErrorNotifier();

        var command = new RelayCommandAsync(
            () => Task.CompletedTask,
            notifier);

        var raised = false;

        command.CanExecuteChanged += (_, _) => raised = true;

        command.RaiseCanExecuteChanged();

        Assert.True(raised);
    }

    private sealed class FakeErrorNotifier : IErrorNotifier
    {
        public string? Message { get; private set; }
        public Exception? Exception { get; private set; }

        public event EventHandler<ErrorNotification>? ErrorNotified;

        public void Notify(string message, Exception? exception = null)
        {
            Message = message;
            Exception = exception;

            ErrorNotified?.Invoke(this, new ErrorNotification(message, exception));
        }
    }
}
