using System.Globalization;
using _5var.Models;

namespace _5var.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly TipCalculator _calculator;

    private string _billText = "1500";
    private string _tipText = "10";
    private string _peopleText = "2";

    private string _errorMessage = string.Empty;
    private decimal _tipAmount;
    private decimal _perPersonAmount;

    public MainWindowViewModel()
        : this(new TipCalculator())
    {
    }

    public MainWindowViewModel(TipCalculator calculator)
    {
        _calculator = calculator;
        Recalculate();
    }

    public string BillText
    {
        get => _billText;
        set
        {
            if (SetProperty(ref _billText, value))
            {
                Recalculate();
            }
        }
    }

    public string TipText
    {
        get => _tipText;
        set
        {
            if (SetProperty(ref _tipText, value))
            {
                Recalculate();
            }
        }
    }

    public string PeopleText
    {
        get => _peopleText;
        set
        {
            if (SetProperty(ref _peopleText, value))
            {
                Recalculate();
            }
        }
    }

    public string TipAmountDisplay => $"Чаевые: {_tipAmount.ToString("N2", CultureInfo.CurrentCulture)}";

    public string PerPersonDisplay => $"С каждого: {_perPersonAmount.ToString("N2", CultureInfo.CurrentCulture)}";

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    private void Recalculate()
    {
        var result = _calculator.Calculate(BillText, TipText, PeopleText);

        ErrorMessage = result.ErrorMessage;
        _tipAmount = result.TipAmount;
        _perPersonAmount = result.PerPersonAmount;

        OnPropertyChanged(nameof(TipAmountDisplay));
        OnPropertyChanged(nameof(PerPersonDisplay));
    }
}