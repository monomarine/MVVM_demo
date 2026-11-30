using System.Globalization;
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

        public MainViewModel()
        {
            Recalculate();
        }

        //Входные свойства
        public decimal Distance
        {
            get => _distance;
            set
            {
                if (SetProperty(ref _distance, value))
                    Recalculate();
            }
        }

        public decimal Consumption
        {
            get => _consumption;
            set
            {
                if (SetProperty(ref _consumption, value))
                    Recalculate();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (SetProperty(ref _price, value))
                    Recalculate();
            }
        }

        //Вычисляемые свойства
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

        //Логика пересчёта
        private void Recalculate()
        {
            if (!FuelCalculator.TryCalculate(_distance, _consumption, _price,
                    out var result, out var error))
            {
                ErrorText = error;
                return;
            }

            ErrorText = string.Empty;
            LitersText = $"Нужно литров: {result.Liters.ToString("N2", CultureInfo.CurrentCulture)}";
            CostText = $"Стоимость: {result.Cost.ToString("N2", CultureInfo.CurrentCulture)}";
        }
    }
}