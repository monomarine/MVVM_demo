using System;

namespace _2var.Models
{
    public class LoanCalculator
    {
        // вынесенные константы вместо магических чисел
        private const decimal PercentBase = 100m;
        private const decimal MonthsPerYear = 12m;

        public decimal MonthlyPayment { get; private set; }
        public decimal Overpayment { get; private set; }
        public string Error { get; private set; } = "";

        public bool TryCalculate(decimal principal, decimal annualRatePercent, int months)
        {
            MonthlyPayment = 0;
            Overpayment = 0;
            Error = "";

            if (principal <= 0) { Error = "Сумма > 0"; return false; }
            if (annualRatePercent < 0) { Error = "Ставка >= 0"; return false; }
            if (months <= 0) { Error = "Срок > 0"; return false; }

            var m = annualRatePercent / PercentBase / MonthsPerYear;
            decimal pay;
            if (m == 0) pay = principal / months;
            else
            {
                var pow = (decimal)Math.Pow((double)(1 + m), months);
                pay = principal * m * pow / (pow - 1);
            }

            MonthlyPayment = pay;
            Overpayment = pay * months - principal;
            return true;
        }
    }
}