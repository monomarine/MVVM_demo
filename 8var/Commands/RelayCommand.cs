using System;
using System.Windows.Input;

namespace _8var.Commands
{
    //класс команды без параметров
    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool> canExecute;

        //создаёт команду
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        //проверяет можно ли выполнить команду
        public bool CanExecute(object parameter)
        {
            return canExecute == null || canExecute();
        }

        //выполняет команду
        public void Execute(object parameter)
        {
            execute();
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

