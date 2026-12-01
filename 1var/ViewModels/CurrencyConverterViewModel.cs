using _1var.Commands;
using _1var.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;

namespace _1var.ViewModels
{
    /// <summary>
    /// ViewModel для конвертера валют
    /// </summary>
    public sealed class CurrencyConverterViewModel : ViewModelBase
    {
        private readonly CurrencyConverter _converter = new();

        private string _amountText = "100";
        private string _rateText = "90";
        private string _feeText = "2";

        private decimal _feeAmount;
        private decimal _total;
        private string _errorText = string.Empty;

        public CurrencyConverterViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate, CanCalculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Total > 0m);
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

        public decimal FeeAmount
        {
            get => _feeAmount;
            private set
            {
                if (SetProperty(ref _feeAmount, value))
                {
                    OnPropertyChanged(nameof(FeeAmountText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public decimal Total
        {
            get => _total;
            private set
            {
                if (SetProperty(ref _total, value))
                {
                    OnPropertyChanged(nameof(TotalText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string FeeAmountText =>
            $"Комиссия: {FeeAmount.ToString("N2", CultureInfo.CurrentCulture)} ₽";

        public string TotalText =>
            $"Итого: {Total.ToString("N2", CultureInfo.CurrentCulture)} ₽";

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private bool CanCalculate() =>
            TryParseDecimal(AmountText, out _) &&
            TryParseDecimal(RateText, out _) &&
            TryParseDecimal(FeeText, out _);

        private void Calculate()
        {
            ErrorText = string.Empty;

            if (!TryParseDecimal(AmountText, out var amount))
            {
                Fail("Сумма >= 0");
                return;
            }

            if (!TryParseDecimal(RateText, out var rate))
            {
                Fail("Курс > 0");
                return;
            }

            if (!TryParseDecimal(FeeText, out var fee))
            {
                Fail("Комиссия >= 0");
                return;
            }

            var result = _converter.Convert(amount, rate, fee);

            if (!result.IsSuccess)
            {
                Fail(result.ErrorMessage ?? "Ошибка");
                return;
            }

            FeeAmount = result.FeeAmount;
            Total = result.Total;
        }

        private void Reset()
        {
            AmountText = "100";
            RateText = "90";
            FeeText = "2";
            FeeAmount = 0m;
            Total = 0m;
            ErrorText = string.Empty;
        }

        private void Copy()
        {
            if (Total <= 0m)
                return;
            Clipboard.SetText(Total.ToString(CultureInfo.CurrentCulture));
        }

        private void Fail(string message)
        {
            ErrorText = message;
            FeeAmount = 0m;
            Total = 0m;
        }

        private static bool TryParseDecimal(string? input, out decimal value) =>
            decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
    }
}
