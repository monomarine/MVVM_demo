using System;

namespace _8var.Models
{
    //класс для расчета окупаемости покупки
    public class PaybackCalculator
    {
        public bool calculate(string costText, string saveText,
            out double months, out string error)
        {
            months = 0;
            error = "";

            if (!decimal.TryParse(costText, out var cost) || cost <= 0)
            {
                error = "Стоимость > 0";
                return false;
            }

            if (!decimal.TryParse(saveText, out var save) || save <= 0)
            {
                error = "Экономия > 0";
                return false;
            }

            months = Math.Ceiling((double)(cost / save));

            return true;
        }
    }
}