namespace _1var.Models
{
    public class CurrencyCalculator
    {
        public const decimal DefaultAmount = 100m;
        public const decimal DefaultRate = 90m;
        public const decimal DefaultFee = 2m;
        public const decimal PercentDivisor = 100m;

        public bool TryCalculate(
            string amountText, string rateText, string feeText,
            out decimal feeAmount, out decimal total, out string error)
        {
            feeAmount = 0m;
            total = 0m;
            error = "";

            if (!decimal.TryParse(amountText, out var amount) || amount < 0)
            { error = "Сумма >= 0"; return false; }

            if (!decimal.TryParse(rateText, out var rate) || rate <= 0)
            { error = "Курс > 0"; return false; }

            if (!decimal.TryParse(feeText, out var fee) || fee < 0)
            { error = "Комиссия >= 0"; return false; }

            var gross = amount * rate;
            feeAmount = gross * fee / PercentDivisor;
            total = gross - feeAmount;
            return true;
        }
    }
}