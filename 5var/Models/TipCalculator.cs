using System;
using System.Collections.Generic;
using System.Text;

namespace _5var.Models
{
    internal enum TipCalculationError
    {
        None,
        InvalidBill,
        InvalidTipPercent,
        InvalidPeopleCount
    }
    internal static class TipCalculator
    {
        private const decimal PercentDivisor = 100m;

        public static (decimal Tip, decimal PerPerson, TipCalculationError Error) Calculate(
            decimal? bill,
            decimal? tipPercent,
            int? peopleCount)
        {
            if (bill is not decimal billAmount || billAmount < 0)
            {
                return (0, 0, TipCalculationError.InvalidBill);
            }

            if (tipPercent is not decimal percent || percent < 0)
            {
                return (0, 0, TipCalculationError.InvalidTipPercent);
            }

            if (peopleCount is not int people || people <= 0)
            {
                return (0, 0, TipCalculationError.InvalidPeopleCount);
            }

            decimal tip = billAmount * percent / PercentDivisor;
            decimal perPerson = (billAmount + tip) / people;

            return (tip, perPerson, TipCalculationError.None);
        }
    }
}
