using System.Windows;
using _8var.Commands;
using _8var.Models;

namespace _8var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private const string DefaultCost = "60000";
        private const string DefaultSave = "2500";

        private string _costText = DefaultCost;
        private string _saveText = DefaultSave;
        private string _errorText = "";
        private double _months;

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Сalculate);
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

        public string SaveText
        {
            get => _saveText;
            set => SetProperty(ref _saveText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private double Months
        {
            get => _months;
            set
            {
                if (SetProperty(ref _months, value))
                {
                    OnPropertyChanged(nameof(MonthsText));
                    OnPropertyChanged(nameof(YearsText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }
        public string MonthsText => $"Окупится за: {_months:N0} мес.";
        public string YearsText => $"Примерно {PaybackCalculator.MonthsToYears(_months):N1} лет";

        private void Сalculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(CostText, out var cost) || !PaybackCalculator.IsValid(cost))
            {
                ErrorText = PaybackCalculator.CostError;
                return;
            }

            if (!decimal.TryParse(SaveText, out var save) || !PaybackCalculator.IsValid(save))
            {
                ErrorText = PaybackCalculator.SavingsError;
                return;
            }

            Months = PaybackCalculator.CalculateMonths(cost, save);
        }
        private void Reset()
        {
            CostText = DefaultCost;
            SaveText = DefaultSave;
            ErrorText = "";
            Months = 0;
        }

        private void Copy()
        {
            Clipboard.SetText($"{MonthsText}{Environment.NewLine}{YearsText}");
        }
    }
}
