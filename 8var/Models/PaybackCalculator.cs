using System;
using System.Collections.Generic;
using System.Text;

namespace _8var.Models
{
    /// <summary>
    /// Модель для расчёта окупаемости.
    /// </summary>
    public class PaybackCalculator
    {
        private const int MonthsInYear = 12;

        /// <summary>
        /// Рассчитывает количество месяцев для окупаемости.
        /// </summary>
        public double CalculateMonths(decimal cost, decimal monthlySaving)
        {
            return Math.Ceiling((double)(cost / monthlySaving));
        }

        /// <summary>
        /// Переводит месяцы в годы.
        /// </summary>
        public double ConvertToYears(double months)
        {
            return months / MonthsInYear;
        }
    }
}
