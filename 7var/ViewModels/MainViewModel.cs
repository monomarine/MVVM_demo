using System;
using System.Windows;
using _7var.Models;
using _7var.Commands;

namespace _7var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly RentModel _model = new RentModel();

        // Команды
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        private string _monthlyText = "40000";
        private string _monthsText = "12";
        private string _utilityText = "5000";
        private string _rentResultText;
        private string _totalResultText;
        private string _errorText;

        // Для кнопки "Копировать"  нужно хранить само число
        private decimal _totalValue = 0m;

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            // Кнопка "Копировать" активна только если есть что копировать (итог > 0)
            CopyCommand = new RelayCommand(Copy, () => _totalValue > 0);

            // Первичный расчет при запуске
            Calculate();
        }

        // Убрали вызов Calculate() , теперь считаем только по кнопке
        public string MonthlyText
        {
            get => _monthlyText;
            set => SetProperty(ref _monthlyText, value);
        }

        public string MonthsText
        {
            get => _monthsText;
            set => SetProperty(ref _monthsText, value);
        }

        public string UtilityText
        {
            get => _utilityText;
            set => SetProperty(ref _utilityText, value);
        }

        public string RentResultText
        {
            get => _rentResultText;
            private set => SetProperty(ref _rentResultText, value);
        }

        public string TotalResultText
        {
            get => _totalResultText;
            private set
            {
                SetProperty(ref _totalResultText, value);
                // Как только результат меняется, проверяем, можно ли разблокировать кнопку "Копировать"
                CopyCommand.RaiseCanExecuteChanged();
            }
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        // Логика команд

        private void Calculate()
        {
            ErrorText = string.Empty;
            _totalValue = 0; // Сбрасываем

            if (!decimal.TryParse(MonthlyText, out decimal m) || m <= 0)
            {
                ErrorText = "Аренда >= 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            if (!int.TryParse(MonthsText, out int n) || n <= 0)
            {
                ErrorText = "Месяцев > 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            if (!decimal.TryParse(UtilityText, out decimal u) || u < 0)
            {
                ErrorText = "Коммуналка >= 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            var rent = _model.CalculateRent(m, n);
            var total = _model.CalculateTotal(m, n, u);

            _totalValue = total; // Сохраняем число для копирования

            RentResultText = $"Аренда: {rent:N2}";
            TotalResultText = $"Итого: {total:N2}";
        }

        private void Reset()
        {
            MonthlyText = "40000";
            MonthsText = "12";
            UtilityText = "5000";
            ErrorText = "";
            RentResultText = "Аренда: 0,00";
            TotalResultText = "Итого: 0,00";
            _totalValue = 0; // Сбрасываем значение
            CopyCommand.RaiseCanExecuteChanged(); // Блокируем кнопку копирования
        }

        private void Copy()
        {
            Clipboard.SetText(_totalValue.ToString("N2"));
        }
    }
}