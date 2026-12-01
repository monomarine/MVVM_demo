using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2var.Models
{
    public class CreditCalculator
    {
        private const decimal MonthsInYear = 12m;
        private const decimal Percent = 100m;

        public (decimal monthlyPayment, decimal overpayment) Calculate(decimal principal, decimal annualRate, int months)
        {
            var monthlyRate = annualRate / Percent / MonthsInYear;
            decimal payment;

            if (monthlyRate == 0)
            {
                payment = principal / months;
            }
            else {
                var pow = (decimal)Math.Pow((double)(1 + monthlyRate), months);
                payment = principal*monthlyRate*pow / (pow -1);
            }
            var overpayment = payment * months - principal;
            return (payment, overpayment);
        }

      

    }
}
