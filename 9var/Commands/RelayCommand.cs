using System;
using System.Windows.Input;

namespace _9var.Commands
{
    /// <summary>
    /// Базовая реализация интерфейса ICommand для выполнения действий без параметров.
    /// Используется для связывания логики из ViewModel с элементами управления (кнопками) в XAML.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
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
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        /// <summary>
        /// Выполняет логику команды.
        /// </summary>
        public void Execute(object? parameter) => _execute();

        /// <summary>
        /// Принудительно вызывает событие CanExecuteChanged, 
        /// чтобы WPF перепроверил доступность элементов управления, привязанных к этой команде.
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}