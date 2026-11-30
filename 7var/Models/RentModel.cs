using System;

namespace _7var.Models
{
    /// <summary>
    /// Доменная логика расчет аренды и коммунальных услуг
    /// </summary>
    public class RentModel
    {
        /// <summary>
        /// Рассчитывает аренду (аренда в месяц * кол-во месяцев)
        /// </summary>
        public decimal CalculateRent(decimal monthlyRent, int months)
        {
            return monthlyRent * months;
        }

        /// <summary>
        /// Рассчитывает итоговую сумму (аренда + коммуналка * кол-во месяцев)
        /// </summary>
        public decimal CalculateTotal(decimal monthlyRent, int months, decimal utility)
        {
            return CalculateRent(monthlyRent, months) + (utility * months);
        }
    }
}