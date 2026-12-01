using System;
using System.Globalization;
using System.Windows;
using _9var.Commands;
using _9var.Models;

namespace _9var.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна приложения.
    /// Отвечает за хранение введенных данных, валидацию, выполнение расчетов 
    /// и взаимодействие с пользователем через команды
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly RideCalculator _calculator = new();

        private string _distanceText = RideCalculator.DefaultDistance.ToString();
        private string _baseText = RideCalculator.DefaultBaseFare.ToString();
        private string _perKmText = RideCalculator.DefaultPricePerKm.ToString();
        private string _errorText = string.Empty;
        private decimal _total = 0;


        /// <summary>
        /// Команда для выполнения расчета стоимости поездки.
        /// </summary>
        public RelayCommand CalculateCommand { get; }

        /// <summary>
        /// Команда для сброса всех полей к значениям по умолчанию.
        /// </summary>
        public RelayCommand ResetCommand { get; }

        /// <summary>
        /// Команда для копирования итоговой стоимости в буфер обмена.
        /// </summary>
        public RelayCommand CopyCommand { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса />.
        /// Настраивает команды и их условия выполнения (CanExecute).
        /// </summary>
        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);

            CopyCommand = new RelayCommand(Copy, () => Total > 0);
        }


        /// <summary>
        /// Текстовое представление расстояния (км), введенное пользователем.
        /// </summary>
        public string DistanceText
        {
            get => _distanceText;
            set => SetProperty(ref _distanceText, value);
        }

        /// <summary>
        /// Текстовое представление стоимости подачи (Р), введенное пользователем.
        /// </summary>
        public string BaseText
        {
            get => _baseText;
            set => SetProperty(ref _baseText, value);
        }

        /// <summary>
        /// Текстовое представление цены за километр (Р), введенное пользователем.
        /// </summary>
        public string PerKmText
        {
            get => _perKmText;
            set => SetProperty(ref _perKmText, value);
        }


        /// <summary>
        /// Сообщение об ошибке валидации, отображаемое в интерфейсе.
        /// </summary>
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        /// <summary>
        /// Итоговая стоимость поездки.
        /// </summary>
        public decimal Total
        {
            get => _total;
            set
            {
                if (SetProperty(ref _total, value))
                {
                    OnPropertyChanged(nameof(TotalText));
                    CopyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// Форматированное строковое представление итоговой стоимости для отображения в UI.
        /// </summary>
        public string TotalText => $"Итого: {Total:N2}";


        /// <summary>
        /// Выполняет парсинг введенных данных, их валидацию и расчет итоговой стоимости.
        /// Вызывается при нажатии на кнопку "Рассчитать".
        /// </summary>
        private void Calculate()
        {
            ErrorText = string.Empty;

            if (!TryParseDecimal(DistanceText, out var distance) || distance < 0)
            {
                ErrorText = "Расстояние >= 0";
                return;
            }

            if (!TryParseDecimal(BaseText, out var baseFare) || baseFare < 0)
            {
                ErrorText = "Подача >= 0";
                return;
            }

            if (!TryParseDecimal(PerKmText, out var perKm) || perKm < 0)
            {
                ErrorText = "Цена/км >= 0";
                return;
            }

            Total = _calculator.CalculateTotal(distance, baseFare, perKm);
        }

        /// <summary>
        /// Сбрасывает все введенные данные и результаты расчета к значениям по умолчанию.
        /// Вызывается при нажатии на кнопку "Сбросить".
        /// </summary>
        private void Reset()
        {
            DistanceText = RideCalculator.DefaultDistance.ToString();
            BaseText = RideCalculator.DefaultBaseFare.ToString();
            PerKmText = RideCalculator.DefaultPricePerKm.ToString();
            ErrorText = string.Empty;
            Total = 0;
        }

        /// <summary>
        /// Копирует текущее значение итоговой стоимости в системный буфер обмена.
        /// Вызывается при нажатии на кнопку "Копировать".
        /// </summary>
        private void Copy()
        {
            Clipboard.SetText(Total.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Вспомогательный метод для безопасного преобразования строки в десятичное число.
        /// Поддерживает как точку, так и запятую в качестве разделителя.
        /// </summary>
  
        private static bool TryParseDecimal(string? text, out decimal value)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                value = 0;
                return false;
            }
            var normalized = text.Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }
    }
}