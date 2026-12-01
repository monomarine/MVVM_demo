using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace _7var.Commands
{
    /// <summary>
    /// Обобщённая реализация команды 
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Predicate<T?>? _canExecute;

        /// <summary>
        /// Конструктор обобщённой команды
        /// </summary>
        public RelayCommand(Action<T?> execute, Predicate<T?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Событие для WPF
        /// </summary>
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter)
        {
            if (parameter is null && typeof(T).IsValueType)
                return false;
            return _canExecute?.Invoke((T?)parameter) ?? true;
        }
        public void Execute(object? parameter) => _execute((T?)parameter);
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}