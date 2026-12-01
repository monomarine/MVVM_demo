using System.Globalization;

namespace _5var.Models;

public sealed record TipCalculationResult(
    bool IsValid,
    string ErrorMessage,
    decimal TipAmount,
    decimal PerPersonAmount);

public sealed class TipCalculator
{
    // Минимально допустимые значения
    private const decimal PercentDivisor = 100m;
    private const decimal MinBill = 0m;
    private const decimal MinTipPercent = 0m;
    private const int MinPeople = 1;

    public TipCalculationResult Calculate(string? billText, string? tipText, string? peopleText)
    {
        if (!TryParseDecimal(billText, out var bill) || bill < MinBill)
        {
            return new TipCalculationResult(false, "Счёт >= 0", 0m, 0m);
        }

        if (!TryParseDecimal(tipText, out var tipPercent) || tipPercent < MinTipPercent)
        {
            return new TipCalculationResult(false, "Чаевые >= 0", 0m, 0m);
        }

        if (!int.TryParse(peopleText?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var people)
            && !int.TryParse(peopleText?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out people)
            || people < MinPeople)
        {
            return new TipCalculationResult(false, "Человек > 0", 0m, 0m);
        }
        // Считаем сумму чаевых и итоговую долю на одного человека
        var tipAmount = bill * tipPercent / PercentDivisor;
        var perPersonAmount = (bill + tipAmount) / people;

        return new TipCalculationResult(true, string.Empty, tipAmount, perPersonAmount);
    }

    private static bool TryParseDecimal(string? input, out decimal value)
    {
        var trimmed = input?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            value = 0m;
            return false;
        }

        return decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}