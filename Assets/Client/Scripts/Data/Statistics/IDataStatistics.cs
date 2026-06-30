namespace Client.Scripts.Data.Statistics
{
	public interface IDataStatistics
	{
		public bool IsEnable { get; }
		public string Key { get; }
		public int QuantityCompletedLevels { get; }
		public int QuantityCompletedQuests { get; }
	}
}
