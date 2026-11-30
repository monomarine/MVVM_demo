using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using _2var.Commands;
using _2var.Models;

namespace _2var.ViewModels
{
    internal class LoanViewModel : ViewModelBase
    {
        private readonly LoanCalculator _calculator = new();

        private string _principalText = "3000000";
        private string _rateText = "12";
        private string _monthsText = "60";

        private decimal _monthlyPayment = 0m;
        private decimal _overpayment = 0m;
        private string _errorMessage = string.Empty;

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public LoanViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => MonthlyPayment > 0);
        }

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

        public decimal MonthlyPayment
        {
            get => _monthlyPayment;
            set
            {
                if (SetProperty(ref _monthlyPayment, value))
                {
                    OnPropertyChanged(nameof(MonthlyPaymentText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public decimal Overpayment
        {
            get => _overpayment;
            set
            {
                if (SetProperty(ref _overpayment, value))
                {
                    OnPropertyChanged(nameof(OverpaymentText));
                }
            }
        }

        public string MonthlyPaymentText => $"Платёж/мес: {MonthlyPayment:N2}";

        public string OverpaymentText => $"Переплата: {Overpayment:N2}";

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        private void Calculate()
        {
            var result = _calculator.Calculate(PrincipalText, RateText, MonthsText);

            if (!result.IsValid)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            ErrorMessage = string.Empty;
            MonthlyPayment = result.MonthlyPayment;
            Overpayment = result.Overpayment;
        }

        private void Reset()
        {
            PrincipalText = "3000000";
            RateText = "12";
            MonthsText = "60";
            MonthlyPayment = 0m;
            Overpayment = 0m;
            ErrorMessage = string.Empty;
        }

        private void Copy()
        {
            Clipboard.SetText($"{MonthlyPaymentText}; {OverpaymentText}");
        }
    }
}
