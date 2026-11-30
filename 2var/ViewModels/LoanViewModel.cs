using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using _2var.Models;

namespace _2var.ViewModels
{
    public class LoanViewModel : ViewModelBase
    {
        private readonly LoanCalculator _calculator = new();

        private string _principalText = "3000000";
        private string _rateText = "12";
        private string _monthsText = "60";

        private decimal _monthlyPayment;
        private decimal _overpayment;
        private string _errorMessage = string.Empty;

        public string PrincipalText
        {
            get => _principalText;
            set
            {
                if (SetProperty(ref _principalText, value))
                {
                    Recalculate();
                }
            }
        }

        public string RateText
        {
            get => _rateText;
            set
            {
                if (SetProperty(ref _rateText, value))
                {
                    Recalculate();
                }
            }
        }

        public string MonthsText
        {
            get => _monthsText;
            set
            {
                if (SetProperty(ref _monthsText, value))
                {
                    Recalculate();
                }
            }
        }

        public string MonthlyPaymentText => $"Платёж/мес: {_monthlyPayment:N2}";

        public string OverpaymentText => $"Переплата: {_overpayment:N2}";

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        private void Recalculate()
        {
            var result = _calculator.Calculate(PrincipalText, RateText, MonthsText);

            if (!result.IsValid)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            ErrorMessage = string.Empty;
            _monthlyPayment = result.MonthlyPayment;
            _overpayment = result.Overpayment;

            OnPropertyChanged(nameof(MonthlyPaymentText));
            OnPropertyChanged(nameof(OverpaymentText));
        }
    }
}
