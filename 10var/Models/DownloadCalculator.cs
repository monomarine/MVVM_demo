namespace _10var.Models
{
    /// <summary>
    /// Расчёт времени загрузки файла. Чистый C#, без System.Windows.
    /// </summary>
    internal class DownloadCalculator
    {
        public const int BitsPerByte = 8;        // 1 байт = 8 бит (МБ -> Мбит)
        public const int SecondsPerMinute = 60;

        /// <summary>Проверка входных данных. Возвращает текст ошибки или null.</summary>
        public string? Validate(decimal? size, decimal? speed)
        {
            if (size is null || size <= 0) return "Размер > 0";
            if (speed is null || speed <= 0) return "Скорость > 0";
            return null;
        }

        /// <summary>Время загрузки в секундах: размер (МБ) * 8 / скорость (Мбит/с).</summary>
        public decimal GetSeconds(decimal size, decimal speed) => size * BitsPerByte / speed;

        public int GetMinutes(decimal seconds) => (int)seconds / SecondsPerMinute;

        public int GetRestSeconds(decimal seconds) => (int)seconds % SecondsPerMinute;

        /// <summary>Разбор числа из строки (как в исходном коде - decimal.TryParse).</summary>
        public static decimal? Parse(string? text) =>
            decimal.TryParse(text, out var value) ? value : null;
    }
}
