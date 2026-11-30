using _5var.Models;
using System;
using System.Collections.Generic;
using System.Text;
using _5var.Commands;
using System.Windows;
using System.Windows.Input;

namespace _5var.ViewModels
{
    public sealed class TipCalculatorViewModel : ViewModelBase
    {
        private string _billText = "1500";
        private string _tipPercentText = "10";
        private string _peopleCountText = "2";
        private string _errorText = string.Empty;
        private decimal _tip;
        private decimal _perPerson;
        private readonly RelayCommand _copyCommand;
        public ICommand CalculateCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand CopyCommand => _copyCommand;

        public TipCalculatorViewModel()
        {
            CalculateCommand = new RelayCommand(Recalculate);
            ResetCommand = new RelayCommand(Reset);
            _copyCommand = new RelayCommand(Copy, () => _perPerson > 0);
        }

        public string BillText
        {
            get => _billText;
            set => SetProperty(ref _billText, value);
        }

        public string TipPercentText
        {
            get => _tipPercentText;
            set => SetProperty(ref _tipPercentText, value);
        }

        public string PeopleCountText
        {
            get => _peopleCountText;
            set => SetProperty(ref _peopleCountText, value);
        }

        public string ErrorText => _errorText;
        public string TipAmountText => $"Чаевые: {_tip:N2}";
        public string PerPersonText => $"С каждого: {_perPerson:N2}";

        private void Recalculate()
        {
            decimal? bill = decimal.TryParse(BillText, out decimal billAmount)
                ? billAmount
                : null;
            decimal? tipPercent = decimal.TryParse(TipPercentText, out decimal percent)
                ? percent
                : null;
            int? peopleCount = int.TryParse(PeopleCountText, out int people)
                ? people
                : null;

            var result = TipCalculator.Calculate(bill, tipPercent, peopleCount);

            string errorText = result.Error switch
            {
                TipCalculationError.InvalidBill => "Счёт >= 0",
                TipCalculationError.InvalidTipPercent => "Чаевые >= 0",
                TipCalculationError.InvalidPeopleCount => "Человек > 0",
                _ => string.Empty
            };

            SetProperty(ref _errorText, errorText, nameof(ErrorText));

            if (result.Error != TipCalculationError.None)
            {
                return;
            }

            SetResult(result.Tip, result.PerPerson);
        }

        private void Reset()
        {
            BillText = "1500";
            TipPercentText = "10";
            PeopleCountText = "2";
            SetProperty(ref _errorText, string.Empty, nameof(ErrorText));
            SetResult(0, 0);
        }

        private void Copy()
        {
            Clipboard.SetText(_perPerson.ToString());
        }

        private void SetResult(decimal tip, decimal perPerson)
        {
            _tip = tip;
            _perPerson = perPerson;

            OnPropertyChanged(nameof(TipAmountText));
            OnPropertyChanged(nameof(PerPersonText));
            _copyCommand.RaiseCanExecuteChanged();
        }
    }
}