namespace _1var.Models;

internal static class CurrencyCalculator
{
    private const decimal PercentDivisor = 100m;

    public static (decimal Fee, decimal Total, string Error) Calculate(
        string amountText, string rateText, string feeText)
    {
        if (!decimal.TryParse(amountText, out var amount) || amount < 0)
            return (0, 0, "Сумма >= 0");

        if (!decimal.TryParse(rateText, out var rate) || rate <= 0)
            return (0, 0, "Курс > 0");

        if (!decimal.TryParse(feeText, out var fee) || fee < 0)
            return (0, 0, "Комиссия >= 0");

        var gross = amount * rate;
        var feeAmount = gross * fee / PercentDivisor;
        return (feeAmount, gross - feeAmount, "");
    }
}
