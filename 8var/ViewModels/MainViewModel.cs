using System;
using System.Windows;
using _8var.Commands;
using _8var.Models;

namespace _8var.ViewModels
{
    /// <summary>
    /// ViewModel главного окна, управляет командами и данными
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly PaybackCalculator _calculator = new PaybackCalculator();

        private string _costText = "60000";
        private string _saveText = "2500";
        private string _monthsText = "Окупится за: 0 мес.";
        private string _yearsText = "Это ≈ 0 лет";
        private string _errorText = string.Empty;

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);

            CopyCommand = new RelayCommand(Copy, () => MonthsText != "Окупится за: 0 мес.");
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

        public string MonthsText
        {
            get => _monthsText;
            private set => SetProperty(ref _monthsText, value);
        }

        public string YearsText
        {
            get => _yearsText;
            private set => SetProperty(ref _yearsText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        /// <summary>
        /// Выполняет расчет окупаемости.
        /// </summary>
        private void Calculate()
        {
            ErrorText = string.Empty;

            if (!decimal.TryParse(CostText, out var cost) || cost <= 0)
            {
                ErrorText = "Стоимость > 0";
                MonthsText = "Окупится за: 0 мес.";
                YearsText = "Это ≈ 0 лет";
                return;
            }

            if (!decimal.TryParse(SaveText, out var save) || save <= 0)
            {
                ErrorText = "Экономия > 0";
                MonthsText = "Окупится за: 0 мес.";
                YearsText = "Это ≈ 0 лет";
                return;
            }

            var months = _calculator.CalculateMonths(cost, save);
            var years = _calculator.ConvertToYears(months);

            MonthsText = $"Окупится за: {months:N0} мес.";
            YearsText = $"Примерно {years:N1} лет";

            CopyCommand.RaiseCanExecuteChanged();
        }

        /// <summary>
        /// Сбрасывает все поля к начальным значениям.
        /// </summary>
        private void Reset()
        {
            CostText = "60000";
            SaveText = "2500";
            MonthsText = "Окупится за: 0 мес.";
            YearsText = "Это ≈ 0 лет";
            ErrorText = string.Empty;

            CopyCommand.RaiseCanExecuteChanged();
        }

        /// <summary>
        /// Копирует результат в буфер обмена.
        /// </summary>
        private void Copy()
        {
            Clipboard.SetText(MonthsText);
        }
    }
}