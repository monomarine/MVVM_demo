using _9var.Models;

namespace _9var.ViewModels;

public sealed class TaxiViewModel : ViewModelBase
{
    private string _distanceText = "10";
    private string _baseFareText = "100";
    private string _pricePerKmText = "30";
    private string _errorText = "";
    private decimal _ride;
    private decimal _total;

    public TaxiViewModel()
    {
        Recalculate();
    }

    public string DistanceText
    {
        get => _distanceText;
        set
        {
            if (SetProperty(ref _distanceText, value))
            {
                Recalculate();
            }
        }
    }

    public string BaseFareText
    {
        get => _baseFareText;
        set
        {
            if (SetProperty(ref _baseFareText, value))
            {
                Recalculate();
            }
        }
    }

    public string PricePerKmText
    {
        get => _pricePerKmText;
        set
        {
            if (SetProperty(ref _pricePerKmText, value))
            {
                Recalculate();
            }
        }
    }

    public string ErrorText
    {
        get => _errorText;
        private set => SetProperty(ref _errorText, value);
    }

    public string RideText => $"Поездка: {_ride:N2}";
    public string TotalText => $"Итого: {_total:N2}";

    private void Recalculate()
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

        _ride = TaxiCalculator.CalculateRide(distance, pricePerKm);
        OnPropertyChanged(nameof(RideText));

        _total = TaxiCalculator.CalculateTotal(_ride, baseFare);
        OnPropertyChanged(nameof(TotalText));
    }

    private static bool TryReadInput(string text, out decimal value)
    {
        return decimal.TryParse(text, out value) && TaxiCalculator.IsValidInput(value);
    }
}
