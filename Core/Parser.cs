using System;
using System.Globalization;
namespace Core
{
    public static class Parser
    {
        public static double ParseTrig(string s)
        {
            // 1. Убираем пробелы и меняем запятую на точку (для русской локали)
            s = s.Replace(" ", "").Replace(",", ".");

            // 2. Если это дробь (есть символ '/')
            int slash = s.IndexOf('/');
            if (slash >= 0)
            {
                string numPart = s.Substring(0, slash);
                string denPart = s.Substring(slash + 1);
                return ParseSqrt(numPart) / ParseSqrt(denPart);
            }

            // 3. Если дроби нет, просто парсим как число/корень
            return ParseSqrt(s);
        }

        public static double ParseSqrt(string s)
        {
            s = s.Trim().Replace(",", ".");

            int idx = s.IndexOf('√');
            if (idx < 0)
            {
                // Нет корня, обычное число
                return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            }

            // Если есть корень
            string outsideStr = s.Substring(0, idx);
            string insideStr = s.Substring(idx + 1);

            // Коэффициент перед корнем (если пусто, значит 1)
            double outside = string.IsNullOrEmpty(outsideStr)
                ? 1.0
                : double.Parse(outsideStr, System.Globalization.CultureInfo.InvariantCulture);

            // Число под корнем
            double inside = double.Parse(insideStr, System.Globalization.CultureInfo.InvariantCulture);

            return outside * Math.Sqrt(inside);
        }
    }
}