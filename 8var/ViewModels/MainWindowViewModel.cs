using _8var.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private const string CostErrorMessage = "Стоимость > 0";
        private const string SavingErrorMessage = "Экономия > 0";

        private readonly PaybackCalculator _calculator = new();
        private string _costText = "600000";
        private string _savingText = "2500";
        private string _errorText = "";
        private double _months;

        public MainWindowViewModel()
        {
            Recalculate();
        }

        public string CostText
        {
            get => _costText;
            set
            {
                if (SetProperty(ref _costText, value))
                    Recalculate();
            }
        }

        public string SavingText
        {
            get => _savingText;
            set
            {
                if (SetProperty(ref _savingText, value))
                    Recalculate();
            }
        }

        public string ErrorText
        {
            get => _errorText;
            set => SetProperty(ref _errorText, value);
        }

        public double Months
        {
            get => _months;
            private set
            {
                if(SetProperty(ref _months, value))
                {
                    OnPropertyChanged(nameof(MonthsText));
                    OnPropertyChanged(nameof(YearsText));
                }
            }
        }

        public string MonthsText => $"Окупится за: {Months:N0} мес.";
        public string YearsText => $"Примерно {_calculator.MonthToYears(Months):N1} лет";

        private void Recalculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(CostText, out var cost) || !_calculator.IsValidCost(cost))
            {
                ErrorText = CostErrorMessage;
                return;
            }
            if(!decimal.TryParse(SavingText, out var saving) || !_calculator.IsValidMonthlySaving(saving))
            {
                ErrorText = SavingErrorMessage;
                return;
            }

            Months = _calculator.CalculateMonths(cost, saving);
        }
    }
}
