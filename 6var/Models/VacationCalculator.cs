using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6var.Models
{
    public class VacationCalculator
    {
        public const decimal MinNdfl = 0m;
        public const decimal MaxNdfl = 100m;

        public string? Validate(decimal daily, int days, decimal ndfl)
        {
            if (daily < 0) return "Заработок >= 0";
            if (days <= 0) return "Дней > 0";
            if (ndfl < MinNdfl || ndfl > MaxNdfl) return "НДФЛ 0..100";
            return null;
        }

        public decimal Gross(decimal daily, int days) => daily * days;

        public decimal Tax(decimal gross, decimal ndflPercent) => gross * ndflPercent / 100m;

        public decimal Net(decimal daily, int days, decimal ndflPercent)
        {
            var gross = Gross(daily, days);
            return gross - Tax(gross, ndflPercent);
        }
    }
}
