namespace Client.Scripts.React.Extensions
{
	public static class BoolExtensions
	{
		public static string ToReactString(this bool value) => value ? "true" : "false";
		public static string ToReactString(this bool? value) => value.HasValue ? (value.Value ? "true" : "false") : "null";
	}
}
