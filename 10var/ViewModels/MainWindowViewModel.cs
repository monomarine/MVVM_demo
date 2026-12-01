using _10var.Commands;
using _10var.Models;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Media;

namespace _10var.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private double _size = 0;
        private double _speed = 0;
        private string _secondsText = "Время: 0,00 с";
        private string _formattedTimeText = "Время: 0 мин 0 с";
        private string _errorText = string.Empty;
        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);

            CopyCommand = new RelayCommand(Copy, () => _secondsText != "Время: 0,00 с" && string.IsNullOrEmpty(ErrorText));
        }
        //------свойства
        public double Size
        {
            get => _size;
            set => SetProperty(ref _size, value);
        }

        public double Speed
        {
            get => _speed;
            set => SetProperty(ref _speed, value);
        }

        public string SecondsText
        {
            get => _secondsText;
            private set => SetProperty(ref _secondsText, value);
        }

        public string FormattedTimeText
        {
            get => _formattedTimeText;
            private set => SetProperty(ref _formattedTimeText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        //--------команды
        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        // методы, с совпадабщей сигнатурой для записи в команды
        private void Calculate()
        {
            if (BitCalculator.TryCalculator(Size, Speed, out double seconds, out string error))
            {
                ErrorText = string.Empty;
                // Обновляем секунды (с двумя знаками после запятой)
                SecondsText = $"Время: {seconds:F2} с";

                // Вычисляем минуты и секунды
                int mins = (int)(seconds / 60);
                int secs = (int)(seconds % 60);
                FormattedTimeText = $"Время: {mins} мин {secs} с";
            }
            else
            {
                ErrorText = error;
                SecondsText = "Время: 0,00 с";
                FormattedTimeText = "Время: 0 мин 0 с";
            }

            // Сообщаем кнопке "Копировать", что ее состояние (доступность) могло измениться
            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Reset()
        {
            Size = 0;
            Speed = 0;
            ErrorText = string.Empty;
            SecondsText = "Время: 0,00 с";
            FormattedTimeText = "Время: 0 мин 0 с";

            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Copy()
        {
            // Копируем итоговое время в буфер обмена
            Clipboard.SetText(SecondsText.Replace("Время: ", ""));
        }
    }
}