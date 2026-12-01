using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace _10var.Commands
{
    /// <summary>
    /// команда с параметром типа T
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Predicate<T?>? _canExecute;

        /// <summary>
        /// создание команды с действием и условием доступности
        /// </summary>
        public RelayCommand(Action<T?> execute, Predicate<T?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// проверка, можно ли выполнить команду с указанным параметром
        /// </summary>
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