using _5var.Models;
using System;
using System.Collections.Generic;
using System.Text;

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

        public TipCalculatorViewModel()
        {
            Recalculate();
        }

        public string BillText
        {
            get => _billText;
            set
            {
                if (SetProperty(ref _billText, value))
                {
                    Recalculate();
                }
            }
        }

        public string TipPercentText
        {
            get => _tipPercentText;
            set
            {
                if (SetProperty(ref _tipPercentText, value))
                {
                    Recalculate();
                }
            }
        }

        public string PeopleCountText
        {
            get => _peopleCountText;
            set
            {
                if (SetProperty(ref _peopleCountText, value))
                {
                    Recalculate();
                }
            }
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

            _tip = result.Tip;
            _perPerson = result.PerPerson;
            OnPropertyChanged(nameof(TipAmountText));
            OnPropertyChanged(nameof(PerPersonText));
        }
    }
}
