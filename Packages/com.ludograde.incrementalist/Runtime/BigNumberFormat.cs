using System;
using System.Globalization;

namespace LudoGrade.Incrementalist
{
    /// <summary>Short, readable big numbers: 999, 1.23K, 45.6M, then scientific notation past the named suffixes.</summary>
    public static class BigNumberFormat
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

        public static string Format(double value, int significantDigits = 3)
        {
            if (double.IsNaN(value))
                return "NaN";

            if (double.IsInfinity(value))
                return value > 0 ? "Infinity" : "-Infinity";

            string sign = value < 0 ? "-" : string.Empty;
            double abs = Math.Abs(value);
            if (abs < 999.5)
                return sign + Trim(abs, abs < 10 ? 2 : abs < 100 ? 1 : 0);

            int group = (int)Math.Floor(Math.Log10(abs) / 3.0);
            if (group < Suffixes.Length)
            {
                double scaled = abs / Math.Pow(1000.0, group);
                if (scaled >= 999.5 && group + 1 < Suffixes.Length)
                {
                    group++;
                    scaled /= 1000.0;
                }

                int decimals = Math.Max(0, significantDigits - Digits(scaled));
                return sign + Trim(scaled, decimals) + Suffixes[group];
            }

            int exponent = (int)Math.Floor(Math.Log10(abs));
            double mantissa = abs / Math.Pow(10.0, exponent);
            return sign + Trim(mantissa, Math.Max(0, significantDigits - 1)) + "e" + exponent.ToString(CultureInfo.InvariantCulture);
        }

        private static int Digits(double value) => value < 10 ? 1 : value < 100 ? 2 : 3;

        private static string Trim(double value, int decimals)
        {
            string text = value.ToString("F" + decimals, CultureInfo.InvariantCulture);
            if (text.Contains("."))
                text = text.TrimEnd('0').TrimEnd('.');

            return text;
        }
    }
}
