using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Windows;
using _4var.Models;
using _4var.Commands;

namespace _4var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly FuelCalculator _calculator = new();

        private string _distanceText = "500";
        private string _consumptionText = "8";
        private string _priceText = "55";
        private string _litersText = "Нужно литров: 0,00";
        private string _costText = "Стоимость: 0,00";
        private string _errorText = "";

        private decimal _calculatedCost = 0m;

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string DistanceText
        {
            get => _distanceText;
            set => SetProperty(ref _distanceText, value); 
        }

        public string ConsumptionText
        {
            get => _consumptionText;
            set => SetProperty(ref _consumptionText, value); 
        }

        public string PriceText
        {
            get => _priceText;
            set => SetProperty(ref _priceText, value); 
        }

        public string LitersText
        {
            get => _litersText;
            private set => SetProperty(ref _litersText, value);
        }

        public string CostText
        {
            get => _costText;
            private set => SetProperty(ref _costText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => _calculatedCost > 0);

            Calculate();
        }

        private void Calculate()
        {
            ErrorText = "";
            LitersText = "Нужно литров: 0,00";
            CostText = "Стоимость: 0,00";
            _calculatedCost = 0m;

            if (!decimal.TryParse(DistanceText, NumberStyles.Number, CultureInfo.CurrentCulture, out var d) || d <= 0)
            {
                ErrorText = "Расстояние > 0";
                CopyCommand.RaiseCanExecuteChanged();
                return;
            }

            if (!decimal.TryParse(ConsumptionText, NumberStyles.Number, CultureInfo.CurrentCulture, out var c) || c <= 0)
            {
                ErrorText = "Расход > 0";
                CopyCommand.RaiseCanExecuteChanged();
                return;
            }

            if (!decimal.TryParse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out var p) || p < 0)
            {
                ErrorText = "Цена >= 0";
                CopyCommand.RaiseCanExecuteChanged();
                return;
            }

            if (_calculator.TryCalculate(d, c, p, out var liters, out var cost, out var err))
            {
                _calculatedCost = cost;
                LitersText = $"Нужно литров: {liters:N2}";
                CostText = $"Стоимость: {cost:N2} ";
            }
            else
            {
                ErrorText = err;
            }

            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Reset()
        {
            DistanceText = "500";
            ConsumptionText = "8";
            PriceText = "55";

            ErrorText = "";
            LitersText = "Нужно литров: 0,00";
            CostText = "Стоимость: 0,00";
            _calculatedCost = 0m;

            CopyCommand.RaiseCanExecuteChanged();
        }

        private void Copy()
        {
            if (_calculatedCost > 0)
            {
                Clipboard.SetText(_calculatedCost.ToString("N2"));
            }
        }
    }
}