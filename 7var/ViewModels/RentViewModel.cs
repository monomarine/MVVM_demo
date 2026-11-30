using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _7var.Models;
using System.Windows;
using _7var.Commands;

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

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public RentViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => total > 0);
        }

        public string Monthly
        {
            get => monthly;
            set => SetProperty(ref monthly, value);
        }

        public string Months
        {
            get => months;
            set => SetProperty(ref months, value);
        }

        public string Utilities
        {
            get => utilities;
            set => SetProperty(ref utilities, value);
        }

        public string RentResult => $"Аренда: {rent:N2}";

        public string TotalResult => $"Итого: {total:N2}";

        public string Error => error;

        private void Calculate()
        {
            if (!decimal.TryParse(Monthly, out var m))
                m = -1;

            if (!int.TryParse(Months, out var n))
                n = 0;

            if (!decimal.TryParse(Utilities, out var u))
                u = -1;

            error = RentCalculator.Validate(m, n, u);

            OnPropertyChanged(nameof(Error));

            if (error != "")
            {
                rent = 0;
                total = 0;
                UpdateResults();
                return;
            }

            rent = RentCalculator.CalculateRent(m, n);
            total = RentCalculator.CalculateTotal(m, n, u);

            UpdateResults();
        }

        private void Reset()
        {
            Monthly = "40000";
            Months = "12";
            Utilities = "5000";

            rent = 0;
            total = 0;
            error = "";

            OnPropertyChanged(nameof(Error));

            UpdateResults();
        }

        private void Copy()
        {
            Clipboard.SetText(total.ToString("N2"));
        }

        private void UpdateResults()
        {
            OnPropertyChanged(nameof(RentResult));
            OnPropertyChanged(nameof(TotalResult));

            CopyCommand.RaiseCanExecuteChanged();
        }
    }
}