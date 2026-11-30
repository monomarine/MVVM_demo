using System;
using System.Collections.Generic;
using System.Text;

namespace _2var.Models
{
    internal class LoanCalculator
    {
        private const int MonthsInYear = 12;
        private const decimal PercentBase = 100m;
        public (decimal MonthlyPayment, decimal Overpayment) Calculate(
            decimal principal, decimal annualRate, int months)
        {
            if (months <= 0) throw new ArgumentException("Срок должен быть > 0");

            var monthlyRate = annualRate / PercentBase / MonthsInYear;

            decimal pay;
            if (monthlyRate == 0)
                pay = principal / months;
            else
            {
                var pow = (decimal)Math.Pow((double)(1 + monthlyRate), months);
                pay = principal * monthlyRate * pow / (pow - 1);
            }

            var overpay = pay * months - principal;
            return (pay, overpay);
        }
    }
}
