using System;
using System.Collections.Generic;
using System.Text;

namespace _4var.Models
{
    public class FuelCalculator
    {
        private const decimal LitersPerHundredKm = 100m;

        public bool TryCalculate(decimal distance, decimal consumption, decimal pricePerLiter, out decimal liters, out decimal cost, out string error)
        {
            liters = 0m;
            cost = 0m;
            error = string.Empty;

            if (distance <= 0) 
            { 
                error = "Расстояние > 0"; return false; 
            }

            if (consumption <= 0) 
            { 
                error = "Расход > 0"; return false; 
            }

            if (pricePerLiter < 0) 
            { 
                error = "Цена >= 0"; return false; 
            }

            liters = distance * consumption / LitersPerHundredKm;
            cost = liters * pricePerLiter;
            return true;
        }
    }
}
