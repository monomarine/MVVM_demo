using System.Windows;
using _6var.Commands;
using _6var.Models;

namespace _6var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly VacationCalculator _calculator = new VacationCalculator();

        // ── Входные данные ──
        private string _dailyText = "3000";
        private string _daysText = "14";
        private string _ndflText = "13";

        // ── Результаты (меняются только командой) ──
        private decimal _grossAmount;
        private decimal _netAmount;
        private string _errorText = "";

        public string DailyText
        {
            get => _dailyText;
            set => SetProperty(ref _dailyText, value);   // БЕЗ автопересчёта
        }

        public string DaysText
        {
            get => _daysText;
            set => SetProperty(ref _daysText, value);    // БЕЗ автопересчёта
        }

        public string NdflText
        {
            get => _ndflText;
            set => SetProperty(ref _ndflText, value);    // БЕЗ автопересчёта
        }

        public decimal GrossAmount
        {
            get => _grossAmount;
            private set => SetProperty(ref _grossAmount, value);
        }

        public decimal NetAmount
        {
            get => _netAmount;
            private set
            {
                if (SetProperty(ref _netAmount, value))
                {
                    // Возможность выполнения CopyCommand могла измениться
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        // ── Команды ──
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => NetAmount > 0);

            // Начальный расчёт НЕ делаем — по заданию результат меняется только командой
        }

        private void Calculate()
        {
            ErrorText = "";

            decimal? daily = decimal.TryParse(DailyText, out var d) ? d : (decimal?)null;
            int? days = int.TryParse(DaysText, out var dd) ? dd : (int?)null;
            decimal? ndfl = decimal.TryParse(NdflText, out var n) ? n : (decimal?)null;

            var result = _calculator.Calculate(daily, days, ndfl);

            if (!result.IsSuccess)
            {
                ErrorText = result.ErrorMessage;
                return;
            }

            GrossAmount = result.Gross;
            NetAmount = result.Net;
        }

        private void Reset()
        {
            DailyText = "3000";
            DaysText = "14";
            NdflText = "13";
            GrossAmount = 0m;
            NetAmount = 0m;
            ErrorText = "";
        }

        private void Copy()
        {
            Clipboard.SetText(NetAmount.ToString("N2"));
        }
    }
}