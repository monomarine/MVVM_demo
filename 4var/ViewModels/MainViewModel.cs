using System.Globalization;
using System.Windows;
using _4var.Commands;
using _4var.Models;

namespace _4var.ViewModels
{
    public sealed class MainViewModel : ViewModelBase
    {
        private decimal _distance = 500m;
        private decimal _consumption = 8m;
        private decimal _price = 55m;

        private string _litersText = "Нужно литров: 0,00";
        private string _costText = "Стоимость: 0,00";
        private string _errorText = string.Empty;

        // Свойства команд
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Cost > 0); 
        }

        //Входные свойства
        public decimal Distance
        {
            get => _distance;
            set => SetProperty(ref _distance, value);
        }

        public decimal Consumption
        {
            get => _consumption;
            set => SetProperty(ref _consumption, value);
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        // Вычисляемые свойства
        public string LitersText
        {
            get => _litersText;
            private set => SetProperty(ref _litersText, value);
        }

        public string CostText
        {
            get => _costText;
            private set => SetProperty(ref _costText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private decimal _costValue;
        public decimal Cost
        {
            get => _costValue;
            private set
            {
                if (SetProperty(ref _costValue, value))
                {
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        //Методы команд
        private void Calculate()
        {
            if (!FuelCalculator.TryCalculate(_distance, _consumption, _price, out var result, out var error))
            {
                ErrorText = error;
                return;
            }

            ErrorText = string.Empty;
            Cost = result.Cost; // Обновление значение для CanExecute
            LitersText = $"Нужно литров: {result.Liters.ToString("N2", CultureInfo.CurrentCulture)}";
            CostText = $"Стоимость: {result.Cost.ToString("N2", CultureInfo.CurrentCulture)}";
        }

        private void Reset()
        {
            Distance = 500m;
            Consumption = 8m;
            Price = 55m;
            LitersText = "Нужно литров: 0,00";
            CostText = "Стоимость: 0,00";
            Cost = 0m;
            ErrorText = string.Empty;
        }

        private void Copy()
        {
            Clipboard.SetText(CostText);
        }
    }
}