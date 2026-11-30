using System.Windows;
using _3var.Commands;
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
        private decimal _netAmount = 0m;

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => NetAmount > 0);
        }

        public string GrossText
        {
            get => _grossText;
            set => SetProperty(ref _grossText, value);
        }

        public string NdflText
        {
            get => _ndflText;
            set => SetProperty(ref _ndflText, value);
        }

        public decimal NetAmount
        {
            get => _netAmount;
            private set
            {
                if (SetProperty(ref _netAmount, value))
                    CopyCommand.RaiseCanExecuteChanged();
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

        internal RelayCommand CalculateCommand { get; }
        internal RelayCommand ResetCommand { get; }
        internal RelayCommand CopyCommand { get; }

        private void Calculate()
        {
            ErrorText = "";

            if (!decimal.TryParse(GrossText, out var gross) || gross < 0)
            {
                ErrorText = "Оклад >= 0";
                NetAmount = 0m;
                return;
            }

            if (!decimal.TryParse(NdflText, out var ndfl) || ndfl < SalaryCalculator.MinNdfl || ndfl > SalaryCalculator.MaxNdfl)
            {
                ErrorText = "НДФЛ 0..100";
                NetAmount = 0m;
                return;
            }

            var tax = _calculator.CalculateTax(gross, ndfl);
            var net = _calculator.CalculateNet(gross, ndfl);

            NdflAmountText = $"НДФЛ: {tax:N2}";
            NetText = $"На руки: {net:N2}";
            NetAmount = net;
        }

        private void Reset()
        {
            GrossText = "100000";
            NdflText = "13";
            NdflAmountText = "НДФЛ: 0,00";
            NetText = "На руки: 0,00";
            ErrorText = "";
            NetAmount = 0m;
        }

        private void Copy()
        {
            Clipboard.SetText(NetAmount.ToString());
        }
    }
}
