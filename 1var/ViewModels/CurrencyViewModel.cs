using System.Windows;
using _1var.Commands;
using _1var.Models;

namespace _1var.ViewModels;

public sealed class CurrencyViewModel : ViewModelBase
{
    private const string DefaultAmount = "100";
    private const string DefaultRate = "90";
    private const string DefaultFee = "2";

    private string _amount = DefaultAmount;
    private string _rate = DefaultRate;
    private string _fee = DefaultFee;
    private string _error = "";
    private (decimal Fee, decimal Total)? _result;

    public string Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public string Rate
    {
        get => _rate;
        set => SetProperty(ref _rate, value);
    }

    public string Fee
    {
        get => _fee;
        set => SetProperty(ref _fee, value);
    }

    public string FeeAmountText => _result is { } result
        ? $"Комиссия: {result.Fee:N2} "
        : "Комиссия: 0,00 ₽";

    public string TotalText => _result is { } result
        ? $"Итого: {result.Total:N2} "
        : "Итого: 0,00 ₽";

    public string Error => _error;

    public RelayCommand CalculateCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand CopyCommand { get; }

    public CurrencyViewModel()
    {
        CalculateCommand = new RelayCommand(Calculate);
        ResetCommand = new RelayCommand(Reset);
        CopyCommand = new RelayCommand(Copy, () => _result is { Total: > 0 });
    }

    private void Reset()
    {
        Amount = DefaultAmount;
        Rate = DefaultRate;
        Fee = DefaultFee;
        SetProperty(ref _error, "", nameof(Error));
        SetResult(null);
    }

    private void Copy()
    {
        if (_result is { Total: > 0 } result)
            Clipboard.SetText(result.Total.ToString());
    }

    private void Calculate()
    {
        var result = CurrencyCalculator.Calculate(Amount, Rate, Fee);
        SetProperty(ref _error, result.Error, nameof(Error));

        if (result.Error.Length != 0)
            return;

        SetResult((result.Fee, result.Total));
    }

    private void SetResult((decimal Fee, decimal Total)? result)
    {
        _result = result;
        OnPropertyChanged(nameof(FeeAmountText));
        OnPropertyChanged(nameof(TotalText));
        CopyCommand.RaiseCanExecuteChanged();
    }
}
