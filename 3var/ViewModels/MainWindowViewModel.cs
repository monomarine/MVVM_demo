using _3var.Models;

namespace _3var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly SalaryCalculator _calculator = new();

        private string _grossText = "100000";
        private string _ndflText = "13";
        private string _ndflAmountText = "НДФЛ: 0,00";
        private string _netText = "На руки: 0,00";
        private string _errorText = "";

        public MainWindowViewModel()
        {
            Recalculate();
        }

        public string GrossText
        {
            get => _grossText;
            set
            {
                if (SetProperty(ref _grossText, value))
                    Recalculate();
            }
        }

        public string NdflText
        {
            get => _ndflText;
            set
            {
                if (SetProperty(ref _ndflText, value))
                    Recalculate();
            }
        }

        public string NdflAmountText
        {
            get => _ndflAmountText;
            private set => SetProperty(ref _ndflAmountText, value);
        }

        public string NetText
        {
            get => _netText;
            private set => SetProperty(ref _netText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private void Recalculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(GrossText, out var gross) || gross < 0)
            {
                ErrorText = "Оклад >= 0";
                return;
            }

            if (!decimal.TryParse(NdflText, out var ndfl) || ndfl < SalaryCalculator.MinNdfl || ndfl > SalaryCalculator.MaxNdfl)
            {
                ErrorText = "НДФЛ 0..100";
                return;
            }

            var tax = _calculator.CalculateTax(gross, ndfl);
            var net = _calculator.CalculateNet(gross, ndfl);

            NdflAmountText = $"НДФЛ: {tax:N2}";
            NetText = $"На руки: {net:N2}";
        }
    }
}
