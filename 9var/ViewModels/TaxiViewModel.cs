using System.Windows;
using _9var.Commands;
using _9var.Models;

namespace _9var.ViewModels;

public sealed class TaxiViewModel : ViewModelBase
{
    private const string DefaultDistance = "10";
    private const string DefaultBaseFare = "100";
    private const string DefaultPricePerKm = "30";

    private string _distanceText = DefaultDistance;
    private string _baseFareText = DefaultBaseFare;
    private string _pricePerKmText = DefaultPricePerKm;
    private string _errorText = "";
    private decimal _ride;
    private decimal _totalPrice;

    public TaxiViewModel()
    {
        CalculateCommand = new RelayCommand(Calculate);
        ResetCommand = new RelayCommand(Reset);
        CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0m);
    }

    public RelayCommand CalculateCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand CopyCommand { get; }

    public string DistanceText
    {
        get => _distanceText;
        set => SetProperty(ref _distanceText, value);
    }

    public string BaseFareText
    {
        get => _baseFareText;
        set => SetProperty(ref _baseFareText, value);
    }

    public string PricePerKmText
    {
        get => _pricePerKmText;
        set => SetProperty(ref _pricePerKmText, value);
    }

    public string ErrorText
    {
        get => _errorText;
        private set => SetProperty(ref _errorText, value);
    }

    public decimal TotalPrice
    {
        get => _totalPrice;
        private set
        {
            if (SetProperty(ref _totalPrice, value))
            {
                OnPropertyChanged(nameof(TotalText));
                CopyCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string RideText => $"Поездка: {_ride:N2}";
    public string TotalText => $"Итого: {TotalPrice:N2}";

    private void Calculate()
    {
        ErrorText = "";

        if (!TryReadInput(DistanceText, out var distance))
        {
            ErrorText = "Расстояние >= 0";
            return;
        }

        if (!TryReadInput(BaseFareText, out var baseFare))
        {
            ErrorText = "Подача >= 0";
            return;
        }

        if (!TryReadInput(PricePerKmText, out var pricePerKm))
        {
            ErrorText = "Цена/км >= 0";
            return;
        }

        decimal ride = TaxiCalculator.CalculateRide(distance, pricePerKm);
        decimal total = TaxiCalculator.CalculateTotal(ride, baseFare);

        SetProperty(ref _ride, ride, nameof(RideText));
        TotalPrice = total;
    }

    private void Reset()
    {
        DistanceText = DefaultDistance;
        BaseFareText = DefaultBaseFare;
        PricePerKmText = DefaultPricePerKm;
        ErrorText = "";

        SetProperty(ref _ride, 0m, nameof(RideText));
        TotalPrice = 0m;
    }

    private void Copy()
    {
        Clipboard.SetText(TotalPrice.ToString());
    }

    private static bool TryReadInput(string text, out decimal value)
    {
        return decimal.TryParse(text, out value)
            && TaxiCalculator.IsValidInput(value);
    }
}