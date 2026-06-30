namespace Client.Scripts.React.Extensions
{
	public static class StringExtensions
	{
		public static string ToReactString(this string str) => $"\"{str}\"";
		
		public static string Unwrap(this string value)
		{
			if (string.IsNullOrEmpty(value)) return value;

			if (value.StartsWith("\"") && value.EndsWith("\"") && value.Length > 1)
				return value.Substring(1, value.Length - 2);

			return value;
		}
	}
}
