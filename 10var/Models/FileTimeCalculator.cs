using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10var.Models
{
    /// <summary>
    /// доменная логика - расчёт времени передачи файла
    /// </summary>
    public static class FileTimeCalculator
    {
        private const decimal BitsPerMegabyte = 8m;   
        private const int SecondsPerMinute = 60;

        /// <summary>
        /// считает время передачи файла и форматирует его в «X мин Y с»
        /// возвращает false и текст ошибки, если размер или скорость <= 0
        /// </summary>
        public static bool TryCalculate(decimal sizeMb, decimal speedMbps, out decimal seconds, out string formatted, out string error)
        {
            seconds = 0;
            formatted = string.Empty;
            error = string.Empty;

            if (sizeMb <= 0)
            {
                error = "Размер > 0";
                return false;
            }
            if (speedMbps <= 0)
            {
                error = "Скорость > 0";
                return false;
            }

            seconds = sizeMb * BitsPerMegabyte / speedMbps;

            var total = (int)seconds;
            formatted = $"Время: {total / SecondsPerMinute} мин {total % SecondsPerMinute} с";
            return true;
        }
    }
}