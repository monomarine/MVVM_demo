using System;
using System.Collections.Generic;
using System.Text;

namespace _10var.Models
{
    internal class BitCalculator
    {
        // Константа перевода бит в байты
        private const double BitsInMegabyte = 8.0;

        public static bool TryCalculator(double SizeMB, double SpeedMB, out double Second,out string Error)
        {
            Second = 0;
            Error = string.Empty;

            if (SizeMB < 0 || SpeedMB < 0) 
            {
                Error = "Значение не модет быть трицательным";
                return false;
            }

            if (SpeedMB < 0) 
            {
                Error = "Скорость должна тыть больше нуля";
                return false;
            }

            //Расчкт времени необходимый для загрузки файла
            Second = (SizeMB * BitsInMegabyte) / SpeedMB;
            return true;
        }
    }
}
