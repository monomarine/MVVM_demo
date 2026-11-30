namespace _9var.Models;

public static class TaxiCalculator
{
    private const decimal MinimumValue = 0m;

    public static bool IsValidInput(decimal value) => value >= MinimumValue;

    public static decimal CalculateRide(decimal distance, decimal pricePerKm)
        => distance * pricePerKm;

    public static decimal CalculateTotal(decimal ride, decimal baseFare)
        => ride + baseFare;
}
