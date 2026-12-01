
using System;

namespace _4var.Models
{
    public class FuelCalculator
    {
        private const decimal DistanceUnit = 100m;

        public bool TryCalculate(
            string distanceText,
            string consumptionText,
            string priceText,
            out decimal liters,
            out decimal cost,
            out string error)
        {
            liters = 0;
            cost = 0;
            error = string.Empty;

            if (!decimal.TryParse(distanceText, out decimal distance)
                || distance <= 0)
            {
                error = "Расстояние > 0";
                return false;
            }

            if (!decimal.TryParse(consumptionText, out decimal consumption)
                || consumption <= 0)
            {
                error = "Расход > 0";
                return false;
            }

            if (!decimal.TryParse(priceText, out decimal price)
                || price < 0)
            {
                error = "Цена >= 0";
                return false;
            }

            liters = distance * consumption / DistanceUnit;
            cost = liters * price;

            return true;
        }
    }
}
