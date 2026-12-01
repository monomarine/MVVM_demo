 using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MVVM_demo.Commands
{
#pragma warning disable
    internal class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Predicate<T?> _canEcecute;
        public RelayCommand(Action<T?> execute, Predicate<T?> canEcecute)
        {
            _execute = execute;
            _canEcecute = canEcecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            if (parameter is null && typeof(T).IsValueType)
                return false;

            return _canEcecute?.Invoke((T)parameter) ?? true; 
        }

        public void Execute(object? parameter) => _execute((T)parameter);

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    internal class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
