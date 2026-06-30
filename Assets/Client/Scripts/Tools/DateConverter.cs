using System;
using Google.Protobuf.WellKnownTypes;
using Severex.Core.Tools;

namespace Client.Scripts.Tools
{
	public static class DateConverter
	{
		public static DateTime FromLongToDateTime(long unixTime) =>
			DateTimeOffset.FromUnixTimeMilliseconds(unixTime).UtcDateTime;

		public static Timestamp FromLongToTimestamp(long unixTime) =>
			Timestamp.FromDateTime(FromLongToDateTime(unixTime));

		private static DateTime FromStringYYYYMMDDToDateTime(string dateString)
		{
			try
			{
				var dateTime = DateTime.SpecifyKind(DateTime.ParseExact(dateString, "yyyy-MM-dd",
					System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc);

				return dateTime;
			}
			catch (Exception e)
			{
				DDebug.LogError($"can't parse date string: {dateString} to DateTime, error: {e}");
			}

			return DateTime.MinValue;
		}

		public static Timestamp FromStringYYYYMMDDToTimestamp(string dateString) =>
			Timestamp.FromDateTime(FromStringYYYYMMDDToDateTime(dateString));

		public static string FromDateTimeToStringYYYYMMDD(DateTime dateTime)
		{
			try
			{
				return dateTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
			}
			catch (Exception e)
			{
				DDebug.LogError($"can't convert DateTime: {dateTime} to string, error: {e}");
			}

			return string.Empty;
		}
	}
}
