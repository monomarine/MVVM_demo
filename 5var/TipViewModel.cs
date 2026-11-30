using System.Windows;
using _5var.Commands;
using _5var.Models;

namespace _5var.ViewModels
{
    public class TipViewModel : ViewModelBase
    {
        private readonly TipCalculator _calc = new();

        //  Свойства ввода 
        private string _billText = "1500";
        public string BillText
        {
            get => _billText;
            set => SetProperty(ref _billText, value); 
        }

        private string _tipText = "10";
        public string TipText
        {
            get => _tipText;
            set => SetProperty(ref _tipText, value);
        }

        private string _peopleText = "2";
        public string PeopleText
        {
            get => _peopleText;
            set => SetProperty(ref _peopleText, value);
        }

        // Свойства вывода
        private string _errorText = "";
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private decimal _tipAmount = 0;
        public decimal TipAmount
        {
            get => _tipAmount;
            set
            {
                if (SetProperty(ref _tipAmount, value))
                {
                    CopyCommand.RaiseCanExecuteChanged(); // Проверка, можно ли включить кнопку "Копировать"
                }
            }
        }

        private decimal _perPersonTotal = 0;
        public decimal PerPersonTotal
        {
            get => _perPersonTotal;
            set => SetProperty(ref _perPersonTotal, value);
        }

        //  Команды 
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public TipViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            // Кнопка "Копировать" активна, только если чаевые > 0
            CopyCommand = new RelayCommand(Copy, () => TipAmount > 0);
        }

        private void Calculate()
        {
            ErrorText = "";
            var error = _calc.Validate(BillText, TipText, PeopleText);
            if (error != null)
            {
                ErrorText = error;
                return;
            }

            var b = decimal.Parse(BillText);
            var t = decimal.Parse(TipText);
            var p = int.Parse(PeopleText);

            TipAmount = _calc.CalculateTip(b, t);
            PerPersonTotal = _calc.CalculatePerPerson(b, t, p);
        }

        private void Reset()
        {
            BillText = "1500";
            TipText = "10";
            PeopleText = "2";
            TipAmount = 0;
            PerPersonTotal = 0;
            ErrorText = "";
        }

        private void Copy()
        {
            Clipboard.SetText(PerPersonTotal.ToString("N2"));
        }
    }
}