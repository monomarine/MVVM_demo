using System;
using _7var.Models;

namespace _7var.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна, связывает UI и бизнес-логику
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly RentModel _model = new RentModel();

        private string _monthlyText = "40000";
        private string _monthsText = "12";
        private string _utilityText = "5000";
        private string _rentResultText;
        private string _totalResultText;
        private string _errorText;

        /// <summary>
        /// Конструктор. Вызывает расчет при запуске, чтобы данные появились сразу
        /// </summary>
        public MainViewModel()
        {
            Calculate();
        }

        public string MonthlyText
        {
            get => _monthlyText;
            set { if (SetProperty(ref _monthlyText, value)) Calculate(); }
        }

        public string MonthsText
        {
            get => _monthsText;
            set { if (SetProperty(ref _monthsText, value)) Calculate(); }
        }

        public string UtilityText
        {
            get => _utilityText;
            set { if (SetProperty(ref _utilityText, value)) Calculate(); }
        }

        public string RentResultText
        {
            get => _rentResultText;
            private set => SetProperty(ref _rentResultText, value);
        }

        public string TotalResultText
        {
            get => _totalResultText;
            private set => SetProperty(ref _totalResultText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        /// <summary>
        /// Основной метод расчета с проверкой ввода
        /// </summary>
        private void Calculate()
        {
            ErrorText = string.Empty;

            if (!decimal.TryParse(MonthlyText, out decimal m) || m <= 0)
            {
                ErrorText = "Аренда >= 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            if (!int.TryParse(MonthsText, out int n) || n <= 0)
            {
                ErrorText = "Месяцев > 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            if (!decimal.TryParse(UtilityText, out decimal u) || u < 0)
            {
                ErrorText = "Коммуналка >= 0";
                RentResultText = "Аренда: 0,00";
                TotalResultText = "Итого: 0,00";
                return;
            }

            var rent = _model.CalculateRent(m, n);
            var total = _model.CalculateTotal(m, n, u);

            RentResultText = $"Аренда: {rent:N2}";
            TotalResultText = $"Итого: {total:N2}";
        }
    }
}