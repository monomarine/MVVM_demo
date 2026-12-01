using _7var.Commands;
using _7var.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _7var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly RentCalculator _calc = new();

        private decimal _monthlyRent;
        private int _months;
        private decimal _monthlyUtil;
        private string _error = "";

        private decimal _totalPrice = 0m;
        private string _rentText = "Аренда: 0,00";

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainWindowViewModel()
        {
            _monthlyRent = _calc.MonthlyRent;
            _months = _calc.Months;
            _monthlyUtil = _calc.MonthlyUtil;
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0m);
        }

        public decimal MonthlyRent
        {
            get => _monthlyRent;
            set => SetProperty(ref _monthlyRent, value);
        }
        public int Months
        {
            get => _months;
            set => SetProperty(ref _months, value);
        }
        public decimal MonthlyUtil
        {
            get => _monthlyUtil;
            set => SetProperty(ref _monthlyUtil, value);
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        public string RentText
        {
            get => _rentText;
            private set => SetProperty(ref _rentText, value);
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            set
            {
                if (SetProperty(ref _totalPrice, value))
                {
                    OnPropertyChanged(nameof(TotalText));
                    CopyCommand?.RaiseCanExecuteChanged();
                }
            }
        }

        public string TotalText => $"Итого: {_calc.Total:N2}";

        private void Calculate()
        {
            _calc.MonthlyRent = _monthlyRent;
            _calc.Months = _months;
            _calc.MonthlyUtil = _monthlyUtil;

            Error = _calc.Validate() ?? "";
            if (Error == "")
            {
                RentText = $"Аренда: {_calc.RentTotal:N2}";
                TotalPrice = _calc.Total;
            }
        }

        private void Reset()
        {
            MonthlyRent = 40000m;
            Months = 12;
            MonthlyUtil = 5000m;
            Error = "";
            RentText = "Аренда: 0,00";
            TotalPrice = 0m;
        }

        private void Copy()
        {
            System.Windows.Clipboard.SetText(TotalPrice.ToString("N2"));
        }
    }
}
