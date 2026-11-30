using _1var.Models;

namespace _1var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly CurrencyCalculator _calculator = new();

        private string _amountText = CurrencyCalculator.DefaultAmount.ToString();
        private string _rateText = CurrencyCalculator.DefaultRate.ToString();
        private string _feeText = CurrencyCalculator.DefaultFee.ToString();
        private string _feeAmountText = "Комиссия: 0,00 ₽";
        private string _totalText = "Итого: 0,00 ₽";
        private string _errorText = "";

        public string AmountText
        {
            get => _amountText;
            set { if (SetProperty(ref _amountText, value)) Recalculate(); }
        }

        public string RateText
        {
            get => _rateText;
            set { if (SetProperty(ref _rateText, value)) Recalculate(); }
        }

        public string FeeText
        {
            get => _feeText;
            set { if (SetProperty(ref _feeText, value)) Recalculate(); }
        }

        public string FeeAmountText
        {
            get => _feeAmountText;
            private set => SetProperty(ref _feeAmountText, value);
        }

        public string TotalText
        {
            get => _totalText;
            private set => SetProperty(ref _totalText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private void Recalculate()
        {
            if (_calculator.TryCalculate(AmountText, RateText, FeeText,
                                         out var feeAmount, out var total, out var error))
            {
                ErrorText = "";
                FeeAmountText = $"Комиссия: {feeAmount:N2} ";
                TotalText = $"Итого: {total:N2} ";
            }
            else
            {
                ErrorText = error;
            }
        }
    }
}