using _1var.Commands;
using _1var.Models;
using System.Windows;


namespace _1var.ViewModels
{
    internal class MainWindowViewModel : BaseViewModel
    {
        private const decimal DefAmount = 100m;
        private const decimal DefRate = 90m;
        private const decimal DefFee = 2m;
        private decimal _amount = DefAmount;
        private decimal _rate = DefRate;
        private decimal _fee = DefFee;
        private decimal _feeAmount = 0m;
        private decimal _toalPrice = 0m;
        private string _errorMessage = "";
        private readonly CurrencyCalculator _calculator = new();

        public decimal TotalPrice
        {
            get => _toalPrice;
            set
            {
                SetProperty(ref _toalPrice, value);
                CopyCommand.RaiseCanExecuteChanged();
            }
        }
        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0);
        }
        
        public decimal Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        public decimal Rate
        {
            get => _rate;
            set => SetProperty(ref _rate, value);
        }

        public decimal Fee
        {
            get => _fee;
            set => SetProperty(ref _fee, value);
        }

        public decimal FeeAmount
        {
            get => _feeAmount;
            set => SetProperty(ref _feeAmount, value);
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }


        // -------- команды
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        // -------- методы
        private void Calculate()
        {
            if (!Validate())
                return;

            FeeAmount = _calculator.CalculateFee(_amount, _rate, _fee);
            TotalPrice = _calculator.CalculateTotal(_amount, _rate, _fee);
        }

        private bool Validate()
        {
            if (_amount < 0) { ErrorMessage = "Сумма >= 0"; return false; }
            if (_rate <= 0) { ErrorMessage = "Курс > 0"; return false; }
            if (_fee < 0) { ErrorMessage = "Комиссия >= 0"; return false; }
            ErrorMessage = "";
            return true;
        }
        private void Reset()
        {
            Amount = DefAmount;
            Rate = DefRate;
            Fee = DefFee;
            FeeAmount = 0m;
            TotalPrice = 0m;
            ErrorMessage = "";
        }

        private void Copy()
        {
            Clipboard.SetText(TotalPrice.ToString());
        }
    }
}
