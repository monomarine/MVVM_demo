using System;
using System.Windows.Input;

namespace _9var.Commands
{
    /// <summary>
    /// Обобщенная реализация интерфейса ICommand для выполнения действий с параметром.
    /// Используется для связывания логики из ViewModel с элементами управления (например, передача выбранного элемента списка).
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
        /// <summary>
        /// Событие, возникающее при изменении условий, влияющих на возможность выполнения команды.
        /// </summary>
        public event EventHandler? CanExecuteChanged;
        /// <summary>
        /// Определяет, может ли команда выполняться в ее текущем состоянии.
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            if (parameter is null && typeof(T).IsValueType)
                return false;

            return _canExecute?.Invoke((T?)parameter) ?? true;
        }
        /// <summary>
        /// Выполняет логику команды с переданным параметром.
        /// </summary>
        public void Execute(object? parameter) => _execute((T?)parameter);

        /// <summary>
        /// Принудительно вызывает событие CanExecuteChanged?, 
        /// чтобы WPF перепроверил доступность элементов управления, привязанных к этой команде.
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}