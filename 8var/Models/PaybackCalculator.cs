namespace _8var.Models
{
    public static class PaybackCalculator
    {
        public const int MonthsInYear = 12;
        public const string CostError = "Стоимость > 0";
        public const string SavingsError = "Экономия > 0";

        public static bool IsValid(decimal value) => value > 0;

        public static double CalculateMonths(decimal cost, decimal savings) => Math.Ceiling((double)(cost / savings));

        public static double MonthsToYears(double months) => months / MonthsInYear;

    }
}
