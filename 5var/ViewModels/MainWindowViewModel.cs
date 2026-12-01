using _5var.Commands;
using _5var.Models;
using System.Globalization;
using System.Windows;

namespace _5var.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private const string DefaultBillText = "1500";
    private const string DefaultTipText = "10";
    private const string DefaultPeopleText = "2";

    private readonly TipCalculator _calculator;

    private string _billText = DefaultBillText;
    private string _tipText = DefaultTipText;
    private string _peopleText = DefaultPeopleText;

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
        CalculateCommand = new RelayCommand(Calculate);
        ResetCommand = new RelayCommand(Reset);
        CopyCommand = new RelayCommand(Copy, CanCopy);
    }

    public RelayCommand CalculateCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand CopyCommand { get; }

    public string BillText
    {
        get => _billText;
        set => SetProperty(ref _billText, value);
    }

    public string TipText
    {
        get => _tipText;
        set => SetProperty(ref _tipText, value);
    }

    public string PeopleText
    {
        get => _peopleText;
        set => SetProperty(ref _peopleText, value);
    }

    public string TipAmountDisplay => $"Чаевые: {_tipAmount.ToString("N2", CultureInfo.CurrentCulture)}";

    public string PerPersonDisplay => $"С каждого: {_perPersonAmount.ToString("N2", CultureInfo.CurrentCulture)}";

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    private void Calculate()
    {
        var result = _calculator.Calculate(BillText, TipText, PeopleText);

        ErrorMessage = result.ErrorMessage;
        _tipAmount = result.TipAmount;
        _perPersonAmount = result.PerPersonAmount;

        OnPropertyChanged(nameof(TipAmountDisplay));
        OnPropertyChanged(nameof(PerPersonDisplay));

        // Обновляем доступность кнопки "Скопировать" после пересчёта
        CopyCommand.RaiseCanExecuteChanged();
    }

    private void Reset()
    {
        BillText = DefaultBillText;
        TipText = DefaultTipText;
        PeopleText = DefaultPeopleText;

        ErrorMessage = string.Empty;
        _tipAmount = 0m;
        _perPersonAmount = 0m;

        OnPropertyChanged(nameof(TipAmountDisplay));
        OnPropertyChanged(nameof(PerPersonDisplay));

        CopyCommand.RaiseCanExecuteChanged();
    }

    private bool CanCopy() => _perPersonAmount > 0m || _tipAmount > 0m;

    private void Copy()
    {
        var textToCopy = $"{TipAmountDisplay}, {PerPersonDisplay}";
        Clipboard.SetText(textToCopy);
    }
}