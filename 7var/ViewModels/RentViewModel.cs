using System.Globalization;
using System.Windows;
using _7var.Commands;
using _7var.Models;

namespace _7var.ViewModels
{
    public class RentViewModel : ViewModelBase
    {
        private readonly RentCalculator _calculator = new RentCalculator();

        private string _monthlyRentText = "40000";
        private string _monthsText = "12";
        private string _utilityText = "5000";

        private string _rentDisplay = "Аренда: 0,00";
        private string _totalDisplay = "Итого: 0,00";
        private string _errorText = string.Empty;

        public RentViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Total > 0);
        }
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }
        public string MonthlyRentText
        {
            get => _monthlyRentText;
            set => SetProperty(ref _monthlyRentText, value);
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
        public string RentDisplay
        {
            get => _rentDisplay;
            private set => SetProperty(ref _rentDisplay, value);
        }

        public string TotalDisplay
        {
            get => _totalDisplay;
            private set => SetProperty(ref _totalDisplay, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }
        private decimal _total = 0m;
        public decimal Total
        {
            get => _total;
            private set
            {
                if (SetProperty(ref _total, value))
                {
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private void Calculate()
        {
            var success = _calculator.TryCalculate(
                _monthlyRentText,
                _monthsText,
                _utilityText,
                out var rent,
                out var total,
                out var error);

            if (!success)
            {
                ErrorText = error;
                RentDisplay = "Аренда: 0,00";
                TotalDisplay = "Итого: 0,00";
                Total = 0m;
                return;
            }

            ErrorText = string.Empty;
            RentDisplay = $"Аренда: {rent.ToString("N2", CultureInfo.CurrentCulture)}";
            TotalDisplay = $"Итого: {total.ToString("N2", CultureInfo.CurrentCulture)}";
            Total = total;
        }

        private void Reset()
        {
            MonthlyRentText = "40000";
            MonthsText = "12";
            UtilityText = "5000";
            ErrorText = string.Empty;
            RentDisplay = "Аренда: 0,00";
            TotalDisplay = "Итого: 0,00";
            Total = 0m;
        }

        private void Copy()
        {
            if (Total > 0)
            {
                Clipboard.SetText(Total.ToString(CultureInfo.CurrentCulture));
            }
        }
    }
}