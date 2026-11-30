using System.Windows.Input;

namespace _1var.Commands;

public sealed class RelayCommand<T>(Action<T?> execute, Predicate<T?>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        if (parameter is T value)
            return canExecute?.Invoke(value) ?? true;

        if (parameter is null && !typeof(T).IsValueType)
            return canExecute?.Invoke(default) ?? true;

        return false;
    }

    public void Execute(object? parameter) => execute((T?)parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
