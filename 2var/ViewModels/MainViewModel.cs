using System;
using System.Windows;
using _2var.Commands;
using _2var.Models;

namespace _2var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _principalText = "3000000";
        private string _rateText = "12";
        private string _monthsText = "60";

        public string PrincipalText
        {
            get => _principalText;
            set => SetProperty(ref _principalText, value);
        }

        public string RateText
        {
            get => _rateText;
            set => SetProperty(ref _rateText, value);
        }

        public string MonthsText
        {
            get => _monthsText;
            set => SetProperty(ref _monthsText, value);
        }

        private decimal _monthlyPayment;
        private decimal _overpayment;

        private string _monthlyPaymentText = "Платёж/мес: 0,00";
        public string MonthlyPaymentText
        {
            get => _monthlyPaymentText;
            private set => SetProperty(ref _monthlyPaymentText, value);
        }

        private string _overpaymentText = "Переплата: 0,00";
        public string OverpaymentText
        {
            get => _overpaymentText;
            private set
            {
                if (SetProperty(ref _overpaymentText, value))
                    CopyCommand.RaiseCanExecuteChanged();
            }
        }

        private string _errorText = string.Empty;
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            // Разрешаем копирование, если расчет был успешным (сумма больше нуля)
            CopyCommand = new RelayCommand(Copy, () => _overpayment > 0);
        }

        private void Calculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(PrincipalText, out var p) || p <= 0)
            {
                ErrorText = "Сумма > 0";
                ClearResults();
                return;
            }

            if (!decimal.TryParse(RateText, out var r) || r < 0)
            {
                ErrorText = "Ставка >= 0";
                ClearResults();
                return;
            }

            if (!int.TryParse(MonthsText, out var n) || n <= 0)
            {
                ErrorText = "Срок > 0";
                ClearResults();
                return;
            }

            var result = CreditCalculator.Calculate(p, r, n);

            if (!result.IsValid)
            {
                ErrorText = result.ErrorMessage;
                ClearResults();
                return;
            }

            _monthlyPayment = result.MonthlyPayment;
            _overpayment = result.Overpayment;

            MonthlyPaymentText = $"Платёж/мес: {_monthlyPayment:N2}";
            OverpaymentText = $"Переплата: {_overpayment:N2}";
        }

        private void ClearResults()
        {
            _monthlyPayment = 0;
            _overpayment = 0;
            MonthlyPaymentText = "Платёж/мес: 0,00";
            OverpaymentText = "Переплата: 0,00";
        }

        private void Reset()
        {
            PrincipalText = "3000000";
            RateText = "12";
            MonthsText = "60";
            ErrorText = "";
            ClearResults();
        }

        private void Copy()
        {
            if (_overpayment > 0)
                Clipboard.SetText(_overpayment.ToString("N2"));
        }
    }
}