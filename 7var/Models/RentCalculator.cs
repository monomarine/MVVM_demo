using System;
using System.Collections.Generic;
using System.Text;

using System;

using System;

namespace _7var.Models
{
    /// <summary>
    /// Расчёт аренды
    /// </summary>
    public class RentCalculator
    {
        public const decimal MinMonthlyRent = 0m;
        public const int MinMonths = 1;
        public const decimal MinUtility = 0m;

        /// <summary>
        ///  Разобирает входные строки и вычисляет аренду и итог
        /// </summary>
        public bool TryCalculate(
            string monthlyRentText,
            string monthsText,
            string utilityText,
            out decimal rent,
            out decimal total,
            out string error)
        {
            rent = 0m;
            total = 0m;
            error = string.Empty;

            if (!decimal.TryParse(monthlyRentText, out var monthlyRent) || monthlyRent < MinMonthlyRent)
            {
                error = "Аренда >= 0";
                return false;
            }

            if (!int.TryParse(monthsText, out var months) || months < MinMonths)
            {
                error = "Месяцев > 0";
                return false;
            }

            if (!decimal.TryParse(utilityText, out var utility) || utility < MinUtility)
            {
                error = "Коммуналка >= 0";
                return false;
            }

            rent = monthlyRent * months;
            total = rent + utility * months;
            return true;
        }
    }
}