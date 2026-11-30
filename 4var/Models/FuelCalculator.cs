using System;

namespace _4var.Models
{
    public readonly record struct FuelCalculation(decimal Liters, decimal Cost);
    public static class FuelCalculator
    {
        /// <summary>
        /// Коэффициент перевода из "л/100км" в литры на километр.
        /// </summary>
        public const decimal LitersPer100KmDivisor = 100m;

        /// <summary>
        /// Рассчитывает количество литров и стоимость поездки.
        /// </summary>
        /// <param name="distance">Расстояние, км. Должно быть &gt; 0.</param>
        /// <param name="consumption">Расход, л/100км. Должен быть &gt; 0.</param>
        /// <param name="price">Цена за литр. Должна быть &gt;= 0.</param>
        /// <param name="result">Результат расчёта при успехе.</param>
        /// <param name="error">Сообщение об ошибке при неуспехе.</param>
        /// <returns>true, если расчёт выполнен успешно.</returns>
        public static bool TryCalculate(
            decimal distance,
            decimal consumption,
            decimal price,
            out FuelCalculation result,
            out string error)
        {
            result = default;
            error = string.Empty;

            if (distance <= 0)
            {
                error = "Расстояние > 0";
                return false;
            }

            if (consumption <= 0)
            {
                error = "Расход > 0";
                return false;
            }

            if (price < 0)
            {
                error = "Цена >= 0";
                return false;
            }

            var liters = distance * consumption / LitersPer100KmDivisor;
            var cost = liters * price;

            result = new FuelCalculation(liters, cost);
            return true;
        }
    }
}
