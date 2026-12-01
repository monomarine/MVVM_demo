namespace _1var.Models
{ 
    /// <summary>
    /// формулы
    /// </summary>
    internal class CurrencyCalculator
    {
        private const decimal Percent = 100m;
        public decimal CalculateFee(decimal amount, decimal rate, decimal feePercent)
        {
            var gross = amount * rate;
            return gross * feePercent / Percent;
        }

        public decimal CalculateTotal(decimal amount, decimal rate, decimal feePercent)
        {
            return amount * rate - CalculateFee(amount, rate, feePercent);
        }
    }
}

