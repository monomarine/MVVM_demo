using _10var.Commands;
using _10var.Models;
using System.Windows;

namespace _10var.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly DownloadCalculator _calculator = new();

        private string _sizeText = "500";
        private string _speedText = "100";
        private string _secondsText = "Время: 0,00 с";
        private string _formattedText = "Время: 0 мин 0 с";
        private string _errorText = "";
        private decimal _totalSeconds = 0m;

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalSeconds > 0);
        }

        //------ входные данные (расчёт теперь только по кнопке "Рассчитать")
        public string SizeText
        {
            get => _sizeText;
            set => SetProperty(ref _sizeText, value);
        }

        public string SpeedText
        {
            get => _speedText;
            set => SetProperty(ref _speedText, value);
        }

        //------ результаты
        public string SecondsText
        {
            get => _secondsText;
            private set => SetProperty(ref _secondsText, value);
        }

        public string FormattedText
        {
            get => _formattedText;
            private set => SetProperty(ref _formattedText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        // результат меняется только командами
        public decimal TotalSeconds
        {
            get => _totalSeconds;
            private set
            {
                SetProperty(ref _totalSeconds, value);
                SecondsText = $"Время: {value:N2} с";
                FormattedText = $"Время: {_calculator.GetMinutes(value)} мин {_calculator.GetRestSeconds(value)} с";
                CopyCommand.RaiseCanExecuteChanged(); // возможность копирования могла измениться
            }
        }

        //------ команды
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        private void Calculate()
        {
            var size = DownloadCalculator.Parse(SizeText);
            var speed = DownloadCalculator.Parse(SpeedText);

            ErrorText = _calculator.Validate(size, speed) ?? "";
            if (ErrorText != "")
                return;

            TotalSeconds = _calculator.GetSeconds(size!.Value, speed!.Value);
        }

        private void Reset()
        {
            SizeText = "500";
            SpeedText = "100";
            ErrorText = "";
            TotalSeconds = 0m;
        }

        private void Copy()
        {
            Clipboard.SetText(FormattedText);
        }
    }
}
