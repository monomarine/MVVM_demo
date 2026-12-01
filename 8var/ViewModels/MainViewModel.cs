using _8var.Commands;
using _8var.Models;
using System.Windows;

namespace _8var.ViewModels
{
    //класс для работы главного окна
    public class MainViewModel : ViewModelBase
    {
        private PaybackCalculator calculator = new PaybackCalculator();

        private string costText = "60000";
        private string saveText = "2500";

        private string monthsText = "Окупится за: 0 мес.";
        private string yearsText = "Это ≈ 0 лет";
        private string errorText = "";
        private double calculatedMonths = 0;

        //команда расчёта
        public RelayCommand CalculateCommand { get; }

        //команда сброса
        public RelayCommand ResetCommand { get; }

        //команда копирования
        public RelayCommand CopyCommand { get; }

        //создает команды 
        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(calculate);
            ResetCommand = new RelayCommand(reset);
            CopyCommand = new RelayCommand(copy, () => calculatedMonths > 0);
        }

        //стоимость покупки
        public string CostText
        {
            get { return costText; }
            set { SetProperty(ref costText, value); }
        }

        //экономия в месяц
        public string SaveText
        {
            get { return saveText; }
            set { SetProperty(ref saveText, value); }
        }

        //результат в месяцах
        public string MonthsText
        {
            get { return monthsText; }
            set { SetProperty(ref monthsText, value); }
        }

        //результат в годах
        public string YearsText
        {
            get { return yearsText; }
            set { SetProperty(ref yearsText, value); }
        }

        //сообщение об ошибке
        public string ErrorText
        {
            get { return errorText; }
            set { SetProperty(ref errorText, value); }
        }

        //считает время окупаемости
        private void calculate()
        {
            if (calculator.calculate(CostText, SaveText, out double months, out string error))
            {
                calculatedMonths = months;

                ErrorText = "";
                MonthsText = $"Окупится за: {months:N0} мес.";
                YearsText = $"Примерно {months / 12.0:N1} лет";
            }
            else
            {
                calculatedMonths = 0;

                ErrorText = error;
                MonthsText = "Окупится за: 0 мес.";
                YearsText = "Это ≈ 0 лет";
            }
            CopyCommand.RaiseCanExecuteChanged();
        }
        //cбрасывает значения
        private void reset()
        {
            CostText = "60000";
            SaveText = "2500";

            calculatedMonths = 0;
            MonthsText = "Окупится за: 0 мес.";
            YearsText = "Это ≈ 0 лет";
            ErrorText = "";

            CopyCommand.RaiseCanExecuteChanged();
        }
        //копирует результат
        private void copy()
        {
            Clipboard.SetText(MonthsText);
        }
    }
}

