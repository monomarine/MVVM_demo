using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using _7var.Models;
namespace _7var.ViewModels
{
    public class RentViewModel : ViewModelBase
    {
        private string monthly = "40000";
        private string months = "12";
        private string utilities = "5000";

        private decimal rent;
        private decimal total;
        private string error = "";

        public RentViewModel()
        {
            Calculate();
        }

        public string Monthly
        {
            get => monthly;
            set
            {
                if (SetProperty(ref monthly, value))
                    Calculate();
            }
        }

        public string Months
        {
            get => months;
            set
            {
                if (SetProperty(ref months, value))
                    Calculate();
            }
        }

        public string Utilities
        {
            get => utilities;
            set
            {
                if (SetProperty(ref utilities, value))
                    Calculate();
            }
        }

        public string RentResult => $"Аренда: {rent:N2}";

        public string TotalResult => $"Итого: {total:N2}";

        public string Error => error;

        private void Calculate()
        {
            bool validRent = decimal.TryParse(Monthly, out var m);
            bool validMonths = int.TryParse(Months, out var n);
            bool validUtilities = decimal.TryParse(Utilities, out var u);

            if (!validRent) m = -1;
            if (!validMonths) n = 0;
            if (!validUtilities) u = -1;

            error = RentCalculator.Validate(m, n, u);

            OnPropertyChanged(nameof(Error));

            if (error != "")
                return;

            rent = RentCalculator.CalculateRent(m, n);
            total = RentCalculator.CalculateTotal(m, n, u);

            OnPropertyChanged(nameof(RentResult));
            OnPropertyChanged(nameof(TotalResult));
        }
    }
}