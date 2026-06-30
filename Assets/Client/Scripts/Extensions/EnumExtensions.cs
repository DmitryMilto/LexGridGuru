namespace Client.Extensions
{
	public static class EnumExtensions
	{
		public static RankType GetRankByTopics(this int topics)
		{
			return topics switch
			{
				>= 4 => RankType.RangGold,
				3 => RankType.RangSilver,
				_ => RankType.RangBronze
			};
		}
	}
}
