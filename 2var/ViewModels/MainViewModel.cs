using System;
using System.Windows;
using _2var.Commands;
using _2var.Models;

namespace _2var.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        private readonly LoanCalculator _calculator = new();

        private string _principalText = "3000000";
        private string _rateText = "12";
        private string _monthsText = "60";

        private string _monthlyPaymentText = "Платёж/мес: 0,00";
        private string _overpaymentText = "Переплата: 0,00";
        private string _errorMessage = "";

        private bool _hasResult;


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

        public string MonthlyPaymentText
        {
            get => _monthlyPaymentText;
            private set
            {
                SetProperty(ref _monthlyPaymentText, value);
                CopyCommand.RaiseCanExecuteChanged(); 
            }
        }

        public string OverpaymentText
        {
            get => _overpaymentText;
            private set
            {
                SetProperty(ref _overpaymentText, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public bool HasResult
        {
            get => _hasResult;
            private set
            {
                SetProperty(ref _hasResult, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }


        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => HasResult);

            Calculate();
        }


        private void Calculate()
        {
            ErrorMessage = "";
            HasResult = false;

            if (!decimal.TryParse(PrincipalText, out var principal) || principal <= 0)
            {
                ErrorMessage = "Сумма > 0";
                ClearResults();
                return;
            }

            if (!decimal.TryParse(RateText, out var rate) || rate < 0)
            {
                ErrorMessage = "Ставка >= 0";
                ClearResults();
                return;
            }

            if (!int.TryParse(MonthsText, out var months) || months <= 0)
            {
                ErrorMessage = "Срок > 0";
                ClearResults();
                return;
            }

            var (pay, overpay) = _calculator.Calculate(principal, rate, months);

            MonthlyPaymentText = $"Платёж/мес: {pay:N2}";
            OverpaymentText = $"Переплата: {overpay:N2}";
            HasResult = true;
        }

        private void Reset()
        {
            PrincipalText = "3000000";
            RateText = "12";
            MonthsText = "60";
            ErrorMessage = "";
            ClearResults();
        }

        private void Copy()
        {
            Clipboard.SetText($"{MonthlyPaymentText} | {OverpaymentText}");
        }

        private void ClearResults()
        {
            MonthlyPaymentText = "Платёж/мес: 0,00";
            OverpaymentText = "Переплата: 0,00";
            HasResult = false;
        }
    }
}