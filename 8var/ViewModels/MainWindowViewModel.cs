using _8var.Comands;
using _8var.Models;
using System.Windows;

namespace _8var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private const string DefaultConstText = "60000";
        private const string DefaultSavingText = "2500";

        private const string CostErrorMessage = "Стоимость > 0";
        private const string SavingErrorMessage = "Экономия > 0";

        private readonly PaybackCalculator _calculator = new();

        private string _costText = DefaultConstText;
        private string _savingText = DefaultSavingText;
        private string _errorText = "";
        private double _months;

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Months > 0);
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string CostText
        {
            get => _costText;
            set => SetProperty(ref _costText, value);
        }

        public string SavingText
        {
            get => _savingText;
            set => SetProperty(ref _savingText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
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
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string MonthsText => $"Окупится за: {Months:N0} мес.";
        public string YearsText => $"Примерно {_calculator.MonthToYears(Months):N1} лет";

        private void Calculate()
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

        private void Reset()
        {
            CostText = DefaultConstText;
            SavingText = DefaultSavingText;
            ErrorText = "";
            Months = 0;
        }

        private void Copy()
        {
            Clipboard.SetText($"{MonthsText}{Environment.NewLine}{YearsText}");
        }
    }
}
