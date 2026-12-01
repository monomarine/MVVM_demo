using _6var.Commands;
using _6var.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace _6var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly VacationCalculator _calculator = new();

        private decimal _daily = 3000m;
        private int _days = 14;
        private decimal _ndfl = 13m;
        private decimal _gross, _net;
        private string _errorText = "";
        private string _dailyText = "3000", _daysText = "14", _ndflText = "13";
        private string _grossText = "Начислено: 0,00", _netText = "На руки: 0,00";

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Net > 0);
            Calculate();
        }

        public string DailyText { get => _dailyText; set { if (SetProperty(ref _dailyText, value) && decimal.TryParse(value, out var d)) Daily = d; } }
        public string DaysText { get => _daysText; set { if (SetProperty(ref _daysText, value) && int.TryParse(value, out var d)) Days = d; } }
        public string NdflText { get => _ndflText; set { if (SetProperty(ref _ndflText, value) && decimal.TryParse(value, out var n)) Ndfl = n; } }

        public decimal Daily { get => _daily; set => SetProperty(ref _daily, value); }
        public int Days { get => _days; set => SetProperty(ref _days, value); }
        public decimal Ndfl { get => _ndfl; set => SetProperty(ref _ndfl, value); }

        public decimal Gross
        {
            get => _gross;
            private set { if (SetProperty(ref _gross, value)) GrossText = $"Начислено: {value:N2}"; }
        }
        public decimal Net
        {
            get => _net;
            private set
            {
                if (SetProperty(ref _net, value))
                {
                    NetText = $"На руки: {value:N2}";
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }
        public string GrossText { get => _grossText; private set => SetProperty(ref _grossText, value); }
        public string NetText { get => _netText; private set => SetProperty(ref _netText, value); }
        public string ErrorText { get => _errorText; private set => SetProperty(ref _errorText, value); }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        private void Calculate()
        {
            ErrorText = "";
            var err = _calculator.Validate(Daily, Days, Ndfl);
            if (err != null) { ErrorText = err; return; }
            Gross = _calculator.Gross(Daily, Days);
            Net = _calculator.Net(Daily, Days, Ndfl);
        }

        private void Reset()
        {
            Daily = 3000m; Days = 14; Ndfl = 13m;
            DailyText = "3000"; DaysText = "14"; NdflText = "13";
            Gross = 0m; Net = 0m; ErrorText = "";
        }

        private void Copy() => Clipboard.SetText(Net.ToString("N2"));
    }
}
