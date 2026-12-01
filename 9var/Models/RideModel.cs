using System;
using System.Collections.Generic;
using System.Text;

namespace _9var.Models
{
    public class RideModel
    {
        public decimal Distance { get; set; }
        public decimal BaseFee { get; set; }
        public decimal PricePerKm { get; set; }

        public decimal RideCost => Distance * PricePerKm;
        public decimal Total => RideCost + BaseFee;

        public static bool TryParseNonNegative(string text, out decimal value)
        {
            if (!decimal.TryParse(text, out value)) return false;
            return value >= 0;
        }
    }
}
