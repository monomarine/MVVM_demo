using System;
using System.Collections.Generic;
using System.Text;

namespace _7var.Models
{
    public class RentCalculator
    {
        public decimal MonthlyRent { get; set; } = 40000m;
        public int Months { get; set; } = 12;
        public decimal MonthlyUtil { get; set; } = 5000m;

        public decimal RentTotal => MonthlyRent * Months;
        public decimal Total => RentTotal + MonthlyUtil * Months;

        public string? Validate()
        {
            if (MonthlyRent < 0) return "Аренда >= 0";
            if (Months <= 0) return "Месяцев > 0";
            if (MonthlyUtil < 0) return "Коммуналка >= 0";
            return null;
        }
    }
}
