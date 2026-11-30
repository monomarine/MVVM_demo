namespace _3var.Models
{
    public class SalaryCalculator
    {
        public const decimal MinNdfl = 0m;
        public const decimal MaxNdfl = 100m;

        public decimal CalculateTax(decimal gross, decimal ndflPercent)
        {
            return gross * ndflPercent / 100m;
        }

        public decimal CalculateNet(decimal gross, decimal ndflPercent)
        {
            return gross - CalculateTax(gross, ndflPercent);
        }
    }
}
