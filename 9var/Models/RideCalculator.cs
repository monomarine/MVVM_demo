using System;

namespace _9var.Models
{
    public class RideCalculator
    {
        // Константы по умолчанию (для кнопки "Сбросить")
        public const decimal DefaultDistance = 10m;
        public const decimal DefaultBaseFare = 100m;
        public const decimal DefaultPricePerKm = 30m;

        /// <summary>
        /// Итоговая стоимость поездки.
        /// </summary>
        public decimal CalculateTotal(decimal distanceKm, decimal baseFare, decimal pricePerKm)
        {
            if (distanceKm < 0) throw new ArgumentOutOfRangeException(nameof(distanceKm), "Расстояние >= 0");
            if (baseFare < 0) throw new ArgumentOutOfRangeException(nameof(baseFare), "Подача >= 0");
            if (pricePerKm < 0) throw new ArgumentOutOfRangeException(nameof(pricePerKm), "Цена/км >= 0");

            return baseFare + distanceKm * pricePerKm;
        }
    }
}