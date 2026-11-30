using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


  namespace _7var.Models
  {
        public class RentCalculator
        {
            public static string Validate(
                decimal rent, int months, decimal utilities)
            {
                if (rent < 0)
                    return "Аренда >= 0";

                if (months <= 0)
                    return "Месяцев > 0";

                if (utilities < 0)
                    return "Коммуналка >= 0";

                return "";
            }

            public static decimal CalculateRent(
                decimal rent, int months)
            {
                return rent * months;
            }

            public static decimal CalculateTotal(
                decimal rent, int months, decimal utilities)
            {
                return CalculateRent(rent, months)
                       + utilities * months;
            }
        }
  }

