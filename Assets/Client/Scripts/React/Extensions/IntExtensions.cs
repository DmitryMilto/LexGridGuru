namespace Client.Scripts.React.Extensions
{
	public static class IntExtensions
	{
		public static string ToReactString(this int? value) => value.HasValue ? value.Value.ToString() : "null";
	}
}
