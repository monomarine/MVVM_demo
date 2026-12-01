using System;
using System.Windows.Input;

namespace _8var.Commands
{
    //класс команды с параметром
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> execute;
        private readonly Predicate<T> canExecute;

        //создаёт команду
        public RelayCommand(Action<T> execute, Predicate<T> canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        //проверяет можно ли выполнить команду
        public bool CanExecute(object parameter)
        {
            if (parameter == null && typeof(T).IsValueType)
            {
                return false;
            }

            return canExecute == null || canExecute((T)parameter);
        }

        //выполняет команду
        public void Execute(object parameter)
        {
            execute((T)parameter);
        }

        //событие изменения доступности команды
        public event EventHandler CanExecuteChanged;

        //сообщает впфке об изменении доступности команды
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
