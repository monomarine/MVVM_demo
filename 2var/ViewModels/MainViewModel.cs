using System;
using System.Windows;
using _2var.Models;
using _2var.Commands;

namespace _2var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly LoanCalculator _calculator = new LoanCalculator();

        
        private string _principalText = "3000000";
        public string PrincipalText
        {
            get => _principalText;
            set => SetProperty(ref _principalText, value);
        }

        private string _rateText = "12";
        public string RateText
        {
            get => _rateText;
            set => SetProperty(ref _rateText, value);
        }

        private string _monthsText = "60";
        public string MonthsText
        {
            get => _monthsText;
            set => SetProperty(ref _monthsText, value);
        }

        
        private string _monthlyText = "Платёж/мес: 0,00";
        public string MonthlyText
        {
            get => _monthlyText;
            private set => SetProperty(ref _monthlyText, value);
        }

        private string _overpayText = "Переплата: 0,00";
        public string OverpayText
        {
            get => _overpayText;
            private set => SetProperty(ref _overpayText, value);
        }

        private string _errorText = "";
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        
        private decimal _currentOverpayment = 0;
        private decimal _currentMonthlyPayment = 0;

        
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            
            CopyCommand = new RelayCommand(Copy, () => _currentMonthlyPayment > 0);
        }

        private void Calculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(PrincipalText, out var p) || p <= 0)
            { ErrorText = "Сумма > 0"; return; }
            if (!decimal.TryParse(RateText, out var r) || r < 0)
            { ErrorText = "Ставка >= 0"; return; }
            if (!int.TryParse(MonthsText, out var n) || n <= 0)
            { ErrorText = "Срок > 0"; return; }

            if (!_calculator.TryCalculate(p, r, n))
            {
                ErrorText = _calculator.Error;
                return;
            }

            _currentMonthlyPayment = _calculator.MonthlyPayment;
            _currentOverpayment = _calculator.Overpayment;

            MonthlyText = $"Платёж/мес: {_currentMonthlyPayment:N2}";
            OverpayText = $"Переплата: {_currentOverpayment:N2}";

            
            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Reset()
        {
            PrincipalText = "3000000";
            RateText = "12";
            MonthsText = "60";
            MonthlyText = "Платёж/мес: 0,00";
            OverpayText = "Переплата: 0,00";
            ErrorText = "";
            _currentMonthlyPayment = 0;
            _currentOverpayment = 0;

            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Copy()
        {
            
            Clipboard.SetText(_currentOverpayment.ToString("N2"));
        }
    }
}