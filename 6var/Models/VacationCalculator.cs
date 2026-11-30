namespace _6var.Models
{
    public class VacationCalculator
    {
        public const decimal MinDailyEarnings = 0m;
        public const int MinDays = 1;
        public const decimal MinNdflPercent = 0m;
        public const decimal MaxNdflPercent = 100m;

        public VacationCalculationResult Calculate(
            decimal? dailyEarnings,
            int? days,
            decimal? ndflPercent)
        {
            if (dailyEarnings is null || dailyEarnings < MinDailyEarnings)
                return VacationCalculationResult.Error("Заработок >= 0");

            if (days is null || days < MinDays)
                return VacationCalculationResult.Error("Дней > 0");

            if (ndflPercent is null || ndflPercent < MinNdflPercent || ndflPercent > MaxNdflPercent)
                return VacationCalculationResult.Error("НДФЛ 0..100");

            var gross = dailyEarnings.Value * days.Value;
            var tax = gross * ndflPercent.Value / 100m;
            return VacationCalculationResult.Success(gross, gross - tax);
        }
    }
}