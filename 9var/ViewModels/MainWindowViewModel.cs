using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using _9var.Commands;
using _9var.Models;

namespace _9var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly RideModel _model = new();

        private string _distanceText = "10";
        private string _baseText = "100";
        private string _perKmText = "30";
        private string _error = "";
        private string _rideText = "Поездка: 0,00";
        private string _totalText = "Итого: 0,00";
        private decimal _total = 0m;

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string DistanceText
        {
            get => _distanceText;
            set => SetProperty(ref _distanceText, value);
        }

        public string BaseText
        {
            get => _baseText;
            set => SetProperty(ref _baseText, value);
        }

        public string PerKmText
        {
            get => _perKmText;
            set => SetProperty(ref _perKmText, value);
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        public string RideText
        {
            get => _rideText;
            private set => SetProperty(ref _rideText, value);
        }

        public string TotalText
        {
            get => _totalText;
            private set => SetProperty(ref _totalText, value);
        }

        public decimal Total
        {
            get => _total;
            set
            {
                if (SetProperty(ref _total, value))
                    CopyCommand.RaiseCanExecuteChanged();
            }
        }

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Total > 0);
        }

        private void Calculate()
        {
            Error = "";

            if (!RideModel.TryParseNonNegative(DistanceText, out var d))
            { Error = "Расстояние >= 0"; return; }

            if (!RideModel.TryParseNonNegative(BaseText, out var b))
            { Error = "Подача >= 0"; return; }

            if (!RideModel.TryParseNonNegative(PerKmText, out var p))
            { Error = "Цена/км >= 0"; return; }

            _model.Distance = d;
            _model.BaseFee = b;
            _model.PricePerKm = p;

            RideText = $"Поездка: {_model.RideCost:N2}";
            Total = _model.Total;
            TotalText = $"Итого: {_model.Total:N2}";
        }

        private void Reset()
        {
            DistanceText = "10";
            BaseText = "100";
            PerKmText = "30";
            Error = "";
            RideText = "Поездка: 0,00";
            Total = 0m;
            TotalText = "Итого: 0,00";
        }

        private void Copy()
        {
            Clipboard.SetText(Total.ToString());
        }
    }
}
