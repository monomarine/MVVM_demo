using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3var.Models
{
    public static class SalaryCalculator
    {
        public const decimal MinGross = 0m;
        public const decimal MinRate = 0m;
        public const decimal MaxRate = 100m;
        private const decimal Percent = 100m;

        public const string GrossError = "Оклад >= 0";
        public const string RateError = "НДФЛ 0..100";

        public static bool IsGrossValid(decimal gross) => gross >= MinGross;

        public static bool IsRateValid(decimal ratePercent) =>
            ratePercent >= MinRate && ratePercent <= MaxRate;

        public static decimal CalculateTax(decimal gross, decimal ratePercent) =>
            gross * ratePercent / Percent;

        public static decimal CalculateNet(decimal gross, decimal ratePercent) =>
            gross - CalculateTax(gross, ratePercent);
    }
}