using _6var.Models;

namespace _6var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly VacationCalculator _calculator = new VacationCalculator();

        private string _dailyText = "3000";
        private string _daysText = "14";
        private string _ndflText = "13";

        private decimal _grossAmount;
        private decimal _netAmount;
        private string _errorText = "";

        public string DailyText
        {
            get => _dailyText;
            set { if (SetProperty(ref _dailyText, value)) Recalculate(); }
        }

        public string DaysText
        {
            get => _daysText;
            set { if (SetProperty(ref _daysText, value)) Recalculate(); }
        }

        public string NdflText
        {
            get => _ndflText;
            set { if (SetProperty(ref _ndflText, value)) Recalculate(); }
        }

        public decimal GrossAmount
        {
            get => _grossAmount;
            private set => SetProperty(ref _grossAmount, value);
        }

        public decimal NetAmount
        {
            get => _netAmount;
            private set => SetProperty(ref _netAmount, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public MainViewModel()
        {
            Recalculate();
        }

        private void Recalculate()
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
    }
}