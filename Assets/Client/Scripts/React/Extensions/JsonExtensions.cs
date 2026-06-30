using System.Linq;
using Client.Scripts.Data.Levels;
using Client.Scripts.React.Data.Themes;
using Client.Scripts.React.ServerResponses;

namespace Client.Scripts.React.Extensions
{
	public static class JsonExtensions
	{
        
        public static ServerResponseThemeData ConvertToServerResponseThemeData(this ThemesData themeData)
        {
            if (themeData == null) return null;
        
            return new ServerResponseThemeData
            {
                Key = themeData.key,
                Name = themeData.name,
                Prior = themeData.prior,
                LastUpdate = themeData.lastupdate,
                HasLargeIcon = !string.IsNullOrEmpty(themeData.large_icon),
                IsLooped = false,
                Levels = themeData.levels?.OrderBy(l => l.prior).Select(ConvertToReactThemeLevel).ToList()
            };
        }
        
        // Пример преобразования LevelData → ReactThemeLevel
        private static ReactThemeLevel ConvertToReactThemeLevel(ThemesLevel level)
        {
            if (level == null) return null;
        
			return new ReactThemeLevel
			{
				Key = level.key,
				Prior = level.prior,
				Phrase = level.phrase,
				Solution = level.solution,
				Words = level.words?.Select(ConvertToReactThemeWord).ToList(),
				LastUpdate = level.lastupdate ?? 0,
				HasFactImg = level.hasFact_img ?? false,
				HasFactTabImg = level.hasFact_tab_img ?? false
			};
        }
		private static ReactThemeWord ConvertToReactThemeWord(ThemesWord word)
		{
			if (word == null) return null;
			
			return new ReactThemeWord
			{
				Word = word.Word,
				Question = word.Question,
				OpenSymbols = word.OpenSymbols
			};
		}

		public static bool ValidateThemeData(this ThemesData themeData)
		{
			// Проверка коллекции уровней
			if (themeData?.levels == null || themeData.levels.Count == 0) return false;

			// Проверка каждого уровня
			foreach (var level in themeData.levels)
			{
				if (level?.words == null || level.words.Count == 0) return false;

				// Проверка каждого слова
				if (level.words.Any(word => word == null))
				{
					return false;
				}
			}

			return true;
		}
	}
}
