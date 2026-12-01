
using System.Globalization;
using System.Windows;
using _4var.Commands;
using _4var.Models;

namespace _4var.ViewModels
{
    public class FuelCalculatorViewModel : ViewModelBase
    {
        private readonly FuelCalculator _calculator = new();

        private string _distance = "500";
        private string _consumption = "8";
        private string _price = "55";

        private string _errorText = string.Empty;
        private string _litersText = "Нужно литров: 0,00";
        private decimal _liters;

        private decimal _totalCost;
        private string _costText = "Стоимость: 0,00";

        public FuelCalculatorViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalCost > 0);
        }

        // Команды
        public RelayCommand CalculateCommand { get; }

        public RelayCommand ResetCommand { get; }

        public RelayCommand CopyCommand { get; }

        // Входные данные
        public string Distance
        {
            get => _distance;
            set => SetProperty(ref _distance, value);
        }

        public string Consumption
        {
            get => _consumption;
            set => SetProperty(ref _consumption, value);
        }

        public string Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        // Сообщение об ошибке
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        // Количество топлива
        public string LitersText
        {
            get => _litersText;
            private set => SetProperty(ref _litersText, value);
        }

        // Итоговая стоимость
        public decimal TotalCost
        {
            get => _totalCost;
            private set
            {
                if (SetProperty(ref _totalCost, value))
                {
                    OnPropertyChanged(nameof(CostText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string CostText
        {
            get => _costText;
            private set => SetProperty(ref _costText, value);
        }

        // Расчёт
        private void Calculate()
        {
            if (!_calculator.TryCalculate(
                Distance,
                Consumption,
                Price,
                out decimal liters,
                out decimal cost,
                out string error))
            {
                ErrorText = error;
                _liters = 0;
                LitersText = "Нужно литров: 0,00";
                TotalCost = 0;
                CostText = "Стоимость: 0,00";
                return;
            }

            ErrorText = string.Empty;

            _liters = liters;
            LitersText = $"Нужно литров: {liters:N2}";

            TotalCost = cost;
            CostText = $"Стоимость: {cost:N2}";
        }

        // Сброс
        private void Reset()
        {
            Distance = "500";
            Consumption = "8";
            Price = "55";

            _liters = 0;
            LitersText = "Нужно литров: 0,00";

            TotalCost = 0;
            CostText = "Стоимость: 0,00";

            ErrorText = string.Empty;
        }

        // Копирование результата
        private void Copy()
        {
            if (TotalCost > 0)
            {
                Clipboard.SetText(
                    TotalCost.ToString("N2", CultureInfo.CurrentCulture));
            }
        }
    }
}
