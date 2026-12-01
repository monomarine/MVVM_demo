using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using _3var.Commands;
using _3var.Models;

namespace _3var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private const string DefaultGross = "100000";
        private const string DefaultRate = "13";
        private const string DefaultTaxText = "НДФЛ: 0,00";
        private const string DefaultNetText = "На руки: 0,00";

        private string _grossText = DefaultGross;
        private string _ndflText = DefaultRate;
        private string _ndflAmountText = DefaultTaxText;
        private string _netText = DefaultNetText;
        private string _errorText = "";
        private decimal _netAmount = 0m;


        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => NetAmount > 0);
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string GrossText
        {
            get => _grossText;
            set => SetProperty(ref _grossText, value);
        }

        public string NdflText
        {
            get => _ndflText;
            set => SetProperty(ref _ndflText, value);
        }

        public string NdflAmountText
        {
            get => _ndflAmountText;
            private set => SetProperty(ref _ndflAmountText, value);
        }

        public string NetText
        {
            get => _netText;
            private set => SetProperty(ref _netText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public decimal NetAmount
        {
            get => _netAmount;
            private set
            {
                SetProperty(ref _netAmount, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        }
        private void Calculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(GrossText, out var gross) || !SalaryCalculator.IsGrossValid(gross))
            {
                ErrorText = SalaryCalculator.GrossError;
                return;
            }
            if (!decimal.TryParse(NdflText, out var rate) || !SalaryCalculator.IsRateValid(rate))
            {
                ErrorText = SalaryCalculator.RateError;
                return;
            }

            var tax = SalaryCalculator.CalculateTax(gross, rate);
            var net = SalaryCalculator.CalculateNet(gross, rate);
            NdflAmountText = $"НДФЛ: {tax:N2}";
            NetText = $"На руки: {net:N2}";
        }
        private void Reset()
        {
            GrossText = DefaultGross;
            NdflText = DefaultRate;
            ErrorText = "";
            NdflAmountText = DefaultTaxText;
            NetText = DefaultNetText;
            NetAmount = 0m;
        }

        private void Copy()
        {
            Clipboard.SetText(NetAmount.ToString());
        }
    }
}

   