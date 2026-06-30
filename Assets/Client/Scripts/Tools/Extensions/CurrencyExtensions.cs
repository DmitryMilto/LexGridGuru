using System.Globalization;
using Severex.Core.Localizations;

namespace Client.Tools.Extensions
{
    public static class CurrencyExtensions
    {
        public static string ToCurrencyString(this int currencyCount)
        {
            return currencyCount > 999
                ? currencyCount.ToString(GetValidFormat(currencyCount), CultureInfo.InvariantCulture)
                : currencyCount.ToString();
        }

        public static string ToCurrencyString(this int currencyCount, string format)
        {
            return string.Format(format, ToCurrencyString(currencyCount));
        }

        private static string GetValidFormat(int number)
        {
            return number <= 999999
                ? LocalizationManager.TranslateKey("currency_format_less")
                : LocalizationManager.TranslateKey("currency_format_more");
        }

        public static string ToCurrencyStringShort(this int num)
        {
            if (num >= 10000000)
            {
                return (num / 1000000D).ToString("0M");
            }

            if (num >= 1000000)
            {
                return (num / 1000000D).ToString("0.#M");
            }

            if (num >= 10000)
            {
                return (num / 1000D).ToString("0K");
            }

            if (num >= 1000)
            {
                return (num / 1000D).ToString("0.#K");
            }

            return num.ToString("#,0");
        }
    }
}