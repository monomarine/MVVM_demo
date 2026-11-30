using System.Windows; // нужно для Clipboard
using _1var.Commands;
using _1var.Models;

namespace _1var.ViewModels
{
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly CurrencyCalculator _calculator = new();

        private string _amountText = CurrencyCalculator.DefaultAmount.ToString();
        private string _rateText = CurrencyCalculator.DefaultRate.ToString();
        private string _feeText = CurrencyCalculator.DefaultFee.ToString();
        private string _errorText = "";

        private decimal _feeAmount;
        private decimal _totalPrice;

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0m);
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string AmountText
        {
            get => _amountText;
            set => SetProperty(ref _amountText, value);
        }

        public string RateText
        {
            get => _rateText;
            set => SetProperty(ref _rateText, value);
        }

        public string FeeText
        {
            get => _feeText;
            set => SetProperty(ref _feeText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public decimal FeeAmount
        {
            get => _feeAmount;
            private set
            {
                if (SetProperty(ref _feeAmount, value))
                    OnPropertyChanged(nameof(FeeAmountText));
            }
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            private set
            {
                if (SetProperty(ref _totalPrice, value))
                {
                    OnPropertyChanged(nameof(TotalText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string FeeAmountText => $"Комиссия: {FeeAmount:N2} ₽";
        public string TotalText => $"Итого: {TotalPrice:N2} ₽";

        private void Calculate()
        {
            if (_calculator.TryCalculate(AmountText, RateText, FeeText,
                                         out var feeAmount, out var total, out var error))
            {
                ErrorText = "";
                FeeAmount = feeAmount;
                TotalPrice = total;
            }
            else
            {
                ErrorText = error;
            }
        }

        private void Reset()
        {
            AmountText = CurrencyCalculator.DefaultAmount.ToString();
            RateText = CurrencyCalculator.DefaultRate.ToString();
            FeeText = CurrencyCalculator.DefaultFee.ToString();
            ErrorText = "";
            FeeAmount = 0m;
            TotalPrice = 0m;
        }

        private void Copy()
        {
            Clipboard.SetText(TotalPrice.ToString());
        }
    }
}