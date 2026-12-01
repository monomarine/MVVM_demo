using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace _1var.Commands
{
    /// <summary>
    /// обобщенная команда с параметром
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Predicate<T?>? _canExecute;

        public RelayCommand(Action<T?> execute, Predicate<T?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// проверка, можно ли выполнить команду
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            if (parameter is null && typeof(T).IsValueType)
                return false;

            return _canExecute?.Invoke((T?)parameter) ?? true;
        }

        public void Execute(object? parameter) => _execute((T?)parameter); // выполняет команду с параметром

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
