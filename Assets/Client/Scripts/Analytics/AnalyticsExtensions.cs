namespace Client.Analytics.Extensions
{
	public static class AnalyticsExtensions
	{
		public static string ToAnalyticsString(this FontSize fontSize)
		{
			return fontSize switch
			{
				FontSize.Middle => "medium",
				FontSize.Large => "large",
				_ => "normal"
			};
		}
	}
}
