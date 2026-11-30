using _10var.Models;

namespace _10var.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly DownloadCalculator _calculator = new();

        private string _sizeText = "500";
        private string _speedText = "100";
        private string _secondsText = "Время: 0,00 с";
        private string _formattedText = "Время: 0 мин 0 с";

        public MainWindowViewModel()
        {
            Calculate();
        }

        //------ входные данные (живой пересчёт при изменении)
        public string SizeText
        {
            get => _sizeText;
            set
            {
                if (SetProperty(ref _sizeText, value))
                    Calculate();
            }
        }

        public string SpeedText
        {
            get => _speedText;
            set
            {
                if (SetProperty(ref _speedText, value))
                    Calculate();
            }
        }

        //------ результаты (только для чтения снаружи)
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

        // вычисляемое свойство только для чтения
        public string ErrorText =>
            _calculator.Validate(DownloadCalculator.Parse(SizeText), DownloadCalculator.Parse(SpeedText)) ?? "";

        private void Calculate()
        {
            OnPropertyChanged(nameof(ErrorText));
            if (ErrorText != "")
                return; // при ошибке прошлый результат остаётся, как и было раньше

            var seconds = _calculator.GetSeconds(DownloadCalculator.Parse(SizeText)!.Value,
                                                 DownloadCalculator.Parse(SpeedText)!.Value);
            SecondsText = $"Время: {seconds:N2} с";
            FormattedText = $"Время: {_calculator.GetMinutes(seconds)} мин {_calculator.GetRestSeconds(seconds)} с";
        }
    }
}
