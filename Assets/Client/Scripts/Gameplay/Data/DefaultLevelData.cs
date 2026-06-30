using System.Collections.Generic;

namespace Client.Scripts.Data
{
    public struct DefaultLevelData
	{
		public bool IsNineOrMoreSymbolsInAnswer;
        public List<List<WordData>> Solution;
        public List<QuestionData> QuestionDataList;
		
		public int LevelIndexInThemeAnalytics;
		public string ThemeNameAnalytics;
		public string ThemeIdAnalytics;
		public long LevelKeyAnalytics;
		public int CountOfKeyboardRows;
	}
}