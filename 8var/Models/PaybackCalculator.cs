using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8var.Models
{
    public class PaybackCalculator
    {
        public const int MonthsPerYear = 12;
        public bool IsValidCost(decimal cost) => cost > 0;
        public bool IsValidMonthlySaving(decimal monthlySaving) => monthlySaving > 0;

        public double CalculateMonths(decimal cost, decimal monthlySaving) => Math.Ceiling((double)(cost / monthlySaving));
        public double MonthToYears(double months) => months / MonthsPerYear;
    }
}
