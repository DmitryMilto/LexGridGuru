using System;
using System.Globalization;

namespace Client.Tools.Extensions
{
	public static class DateTimeExtensions
	{
		private static CultureInfo OriginalCultureInfo;

		public static DayOfWeek FirstDayOfWeekByCulture
			=> OriginalCultureInfo?.DateTimeFormat.FirstDayOfWeek ?? CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
		  
		public static DateTime ToYM(this DateTime date) => new(date.Year, date.Month, 1, 0, 0, 0);

		public static DateTime GetWeekOfMonth(DateTime date)
		{
			do
				date = date.AddDays(1);
			while (date.DayOfWeek != FirstDayOfWeekByCulture);
			return date;
		}
	}
}
