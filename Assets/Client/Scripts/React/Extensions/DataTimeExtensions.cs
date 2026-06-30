using System;
using System.Globalization;

namespace Client.Scripts.React.Extensions
{
	public static class DataTimeExtensions
	{
		public static DateTime ParseDate(this string date)
		{
			return DateTime.ParseExact(date, ReactConstants.Formats.DATE_YMD_FORMAT,
				System.Globalization.CultureInfo.InvariantCulture).Date;
		}
		public static DateTime ParseMouthYear(this string date)
		{
			return DateTime.ParseExact(date, "yyyy-MM", CultureInfo.InvariantCulture);
		}

		public static string ToDayMonthString(this DateTime date)
		{
			return date.ToString("dd-MM", System.Globalization.CultureInfo.InvariantCulture);
		}
		public static string ToDateString(this DateTime date)
		{
			return date.ToString(ReactConstants.Formats.DATE_YMD_FORMAT,
				System.Globalization.CultureInfo.InvariantCulture);
		}
		public static string ToYearMonthString(this DateTime date)
		{
			return date.ToString(ReactConstants.Formats.DATE_YM_FORMAT,
				System.Globalization.CultureInfo.InvariantCulture);
		}

		public static DateTime? ParseDayMonth(this string date)
		{
			// Ожидается формат "дд-MM"
			if (string.IsNullOrWhiteSpace(date))
				return null;

			var parts = date.Split('-');

			if (parts.Length != 2 ||
				!int.TryParse(parts[0], out var day) ||
				!int.TryParse(parts[1], out var month) ||
				day < 1 || day > 31 || month < 1 || month > 12)
			{
				return null;
			}

			var year = DateTime.Now.Year;

			if (month > DateTime.Now.Month)
				year--;

			try
			{
				return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
			}
			catch
			{
				return null;
			}
		}
	}
}
