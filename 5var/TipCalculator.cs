namespace _5var.Models
{
    public class TipCalculator
    {
        private const decimal PercentDivisor = 100m;

        public decimal CalculateTip(decimal bill, decimal tipPercent)
            => bill * tipPercent / PercentDivisor;

        public decimal CalculatePerPerson(decimal bill, decimal tipPercent, int people)
            => (bill + CalculateTip(bill, tipPercent)) / people;

        // возвращает текст ошибки или null
        public string? Validate(string billText, string tipText, string peopleText)
        {
            if (!decimal.TryParse(billText, out var b) || b < 0)
                return "Счёт >= 0";
            if (!decimal.TryParse(tipText, out var t) || t < 0)
                return "Чаевые >= 0";
            if (!int.TryParse(peopleText, out var p) || p <= 0)
                return "Человек > 0";
            return null;
        }
    }
}