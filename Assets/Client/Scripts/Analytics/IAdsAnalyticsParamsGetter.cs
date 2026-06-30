namespace Client.Scripts.Analytics
{
	public interface IAdsAnalyticsParamsGetter
	{
		public string AnalyticsMode { get; }
		public int AnalyticsLevelTotalMode { get; }
		public int AnalyticsLevel { get; }
	}
}
