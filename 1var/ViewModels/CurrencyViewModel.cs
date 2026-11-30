using _1var.Models;

namespace _1var.ViewModels;

public sealed class CurrencyViewModel : ViewModelBase
{
    private string _amount = "100";
    private string _rate = "90";
    private string _fee = "2";
    private string _error = "";
    private (decimal Fee, decimal Total)? _result;

    public string Amount
    {
        get => _amount;
        set
        {
            if (SetProperty(ref _amount, value))
                Recalculate();
        }
    }

    public string Rate
    {
        get => _rate;
        set
        {
            if (SetProperty(ref _rate, value))
                Recalculate();
        }
    }

    public string Fee
    {
        get => _fee;
        set
        {
            if (SetProperty(ref _fee, value))
                Recalculate();
        }
    }

    public string FeeAmountText => _result is { } result
        ? $"Комиссия: {result.Fee:N2} "
        : "Комиссия: 0,00 ₽";

    public string TotalText => _result is { } result
        ? $"Итого: {result.Total:N2} "
        : "Итого: 0,00 ₽";

    public string Error => _error;

    private void Recalculate()
    {
        var result = CurrencyCalculator.Calculate(Amount, Rate, Fee);
        SetProperty(ref _error, result.Error, nameof(Error));

        if (result.Error.Length != 0)
            return;

        _result = (result.Fee, result.Total);
        OnPropertyChanged(nameof(FeeAmountText));
        OnPropertyChanged(nameof(TotalText));
    }
}
