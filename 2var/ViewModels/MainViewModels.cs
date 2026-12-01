using _2var.Commands;
using _2var.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace _2var.ViewModels
{
    public class MainViewModels : BaseViewModels
    {
        private readonly CreditCalculator _calculator = new();

        private string _principalText = "3000000";
        private string _rateText = "12";
        private string _monthsText = "60";
        private string _monthlyPaymentText = "Платёж/мес: 0,00";
        private string _overpaymentText = "Переплата: 0,00";
        private string _errorText = "";

        public string PrincipalText
        {
            get => _principalText;
            set =>  SetProperty(ref _principalText, value);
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
            set => SetProperty(ref _monthlyPaymentText, value);
        }

        public string OverpaymentText
        {
            get => _overpaymentText;
            set => SetProperty(ref _overpaymentText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            set => SetProperty(ref _errorText, value);
        }
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainViewModels()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => MonthlyPaymentText != "Платёж/мес: 0,00");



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

            var result = _calculator.Calculate(p, r, n);

            MonthlyPaymentText = $"Платёж/мес: {result.monthlyPayment:N2}";
            OverpaymentText = $"Переплата: {result.overpayment:N2}";
            CopyCommand.RaiseCanExecuteChanged();
        }
        private void Reset()
        {
            PrincipalText = "0";
            RateText = "0";
            MonthsText = "0";
            MonthlyPaymentText = "Платёж/мес: 0,00";
            OverpaymentText = "Переплата: 0,00";
            ErrorText = "";

            CopyCommand.RaiseCanExecuteChanged(); 
        }

        private void Copy()
        {
            string cleanValue = MonthlyPaymentText.Replace("Платёж/мес: ", "");
            Clipboard.SetText(cleanValue);
        }
    }
}

