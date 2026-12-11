using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Renamer.App.Interfaces;
using Renamer.App.Services;

namespace Renamer.App.Commands;

public class RelayCommandAsync : ICommand
{
    private readonly Func<Task> _execute;
    private readonly IErrorNotifier _notifier;
    private bool _isExecuting;

    public RelayCommandAsync(Func<Task> execute, IErrorNotifier notifier)
    {
        _execute = execute;
        _notifier = notifier;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
        => !_isExecuting;

    public async void Execute(object? parameter)
        => await ExecuteAsync(parameter);

    public async Task ExecuteAsync(object? parameter)
    {
        if (_isExecuting)
            return;

        try
        {
            _isExecuting = true;
            RaiseCanExecuteChanged();
            await _execute();
        }
        catch (Exception ex)
        {
            _notifier.Notify(UserError.GetMessage(ex, "The operation failed."), ex);
        }
        finally
        {
            _isExecuting = false;
            RaiseCanExecuteChanged();
        }
    }

    private void RaiseCanExecuteChanged()
        => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
