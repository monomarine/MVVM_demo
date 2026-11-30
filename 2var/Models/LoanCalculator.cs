using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2var.Models
{
    public class LoanCalculator
    {
        public const decimal PercentDivisor = 100m;
        public const int MonthsInYear = 12;

        public (bool IsValid, string ErrorMessage, decimal MonthlyPayment, decimal Overpayment) Calculate(
            string principalText,
            string rateText,
            string monthsText)
        {
            if (!decimal.TryParse(principalText, out var principal) || principal <= 0)
            {
                return (false, "Сумма > 0", 0m, 0m);
            }

            if (!decimal.TryParse(rateText, out var annualRate) || annualRate < 0)
            {
                return (false, "Ставка >= 0", 0m, 0m);
            }

            if (!int.TryParse(monthsText, out var months) || months <= 0)
            {
                return (false, "Срок > 0", 0m, 0m);
            }

            decimal monthlyRate = annualRate / PercentDivisor / MonthsInYear;
            decimal monthlyPayment;

            if (monthlyRate == 0)
            {
                monthlyPayment = principal / months;
            }
            else
            {
                decimal pow = (decimal)Math.Pow((double)(1 + monthlyRate), months);
                monthlyPayment = principal * monthlyRate * pow / (pow - 1);
            }

            decimal overpayment = monthlyPayment * months - principal;

            return (true, string.Empty, monthlyPayment, overpayment);
        }
    }
}
