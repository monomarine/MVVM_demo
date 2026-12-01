using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using _10var.Models;
using System.Windows;
using _10var.Commands;


namespace _10var.ViewModels
{
    /// <summary>
    /// ViewModel главного окна: команды расчёта, сброса и копирования.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private string _sizeText = "500";
        private string _speedText = "100";
        private string _secondsText = "Время: 0,00 с";
        private string _formattedText = "Время: 0 мин 0 с";
        private string _errorText = string.Empty;
        private decimal _lastSeconds;

        /// <summary>
        /// размер файла в МБ 
        /// </summary>
        public string SizeText
        {
            get => _sizeText;
            set => SetProperty(ref _sizeText, value);
        }

        /// <summary>
        /// скорость передачи в Мбит/с 
        /// </summary>
        public string SpeedText
        {
            get => _speedText;
            set => SetProperty(ref _speedText, value);
        }

        /// <summary>
        /// время передачи (2 знака после запятой)
        /// </summary>
        public string SecondsText
        {
            get => _secondsText;
            private set
            {
                //проверка доступности «Скопировать»
                if (SetProperty(ref _secondsText, value))
                    CopyCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// время передачи в формате «X мин Y с»
        /// </summary>
        public string FormattedText
        {
            get => _formattedText;
            private set => SetProperty(ref _formattedText, value);
        }

        /// <summary>
        /// валидация 
        /// </summary>
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        /// <summary>
        /// команда расчёта времени передачи
        /// </summary>
        public RelayCommand CalculateCommand { get; }

        /// <summary>
        /// команда сброса ввода и результата к стартовым значениям
        /// </summary>
        public RelayCommand ResetCommand { get; }

        /// <summary>
        /// команда копирования результата 
        /// </summary>
        public RelayCommand CopyCommand { get; }

        /// <summary>
        /// создание ViewModel и инициализирует команды
        /// </summary>
        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);

            //копирование можно только при положительном результате
            CopyCommand = new RelayCommand(Copy, () => _lastSeconds > 0);
        }

        /// <summary>
        /// проверка ввода, валидирует его и обновляет результат расчёта
        /// </summary>
        private void Calculate()
        {
            if (!decimal.TryParse(SizeText, out var size) || size <= 0)
            {
                ErrorText = "Размер > 0";
                return;
            }
            if (!decimal.TryParse(SpeedText, out var speed) || speed <= 0)
            {
                ErrorText = "Скорость > 0";
                return;
            }

            FileTimeCalculator.TryCalculate(size, speed,
                                            out var seconds, out var formatted, out _);

            ErrorText = string.Empty;
            _lastSeconds = seconds;
            SecondsText = $"Время: {seconds.ToString("N2", CultureInfo.CurrentCulture)} с";
            FormattedText = formatted;
        }

        /// <summary>
        /// сброс ввода и результат к стартовым значениям 
        /// </summary>
        private void Reset()
        {
            SizeText = "500";
            SpeedText = "100";
            _lastSeconds = 0m;
            SecondsText = "Время: 0,00 с";
            FormattedText = "Время: 0 мин 0 с";
            ErrorText = string.Empty;
            CopyCommand.RaiseCanExecuteChanged();
        }

        /// <summary>
        /// копирование итогового времени (в секундах) 
        /// </summary>
        private void Copy()
        {
            if (_lastSeconds > 0)
                Clipboard.SetText(_lastSeconds.ToString(CultureInfo.CurrentCulture));
        }
    }
}