using System.Collections.Generic;
using Client.Protobuf;
using Client.Scripts.Data.Levels;
using Client.Scripts.React.ServerResponses;
using Google.Protobuf.Collections;

namespace Client.Scripts.Tools
{
	public static partial class JsonToProtobufConverters
	{
		public static void FillFromJsonObject(this ThemeData themeData, ServerResponseThemeData reactTheme,
											  string groupKey)
		{
			themeData.Key = reactTheme.Key;
			themeData.Name = reactTheme.Name;
			themeData.Prior = reactTheme.Prior;
			themeData.Levels.FillFromJsonObject(reactTheme.Levels);
			themeData.LastUpdate = DateConverter.FromLongToTimestamp(reactTheme.LastUpdate);
			themeData.HasLargeIcon = reactTheme.HasLargeIcon;
			themeData.IsLooped = reactTheme.IsLooped;
			themeData.GroupKey = groupKey;
		}

		private static void FillFromJsonObject(this RepeatedField<ThemeLevel> levels, List<ReactThemeLevel> reactLevels)
		{
			levels.Clear();

			foreach (var reactLevel in reactLevels)
			{
				var level = new ThemeLevel
				{
					Key = reactLevel.Key,
					Prior = reactLevel.Prior,
					Phrase = reactLevel.Phrase,
					Solution = reactLevel.Solution,
					LastUpdate = DateConverter.FromLongToTimestamp(reactLevel.LastUpdate),
					HasFactImg = reactLevel.HasFactImg,
					HasFactTabImg = reactLevel.HasFactTabImg
				};

				if (reactLevel.SolutionOpenSymbols != null)
					level.SolutionOpenSymbols.Add(reactLevel.SolutionOpenSymbols);

				level.Words.FillFromJsonObject(reactLevel.Words);
				levels.Add(level);
			}
		}

		private static void FillFromJsonObject(this RepeatedField<ThemeLevelWord> levels,
											   List<ReactThemeWord> reactLevels)
		{
			levels.Clear();

			foreach (var reactLevel in reactLevels)
			{
				var levelWord = new ThemeLevelWord()
				{
					Question = reactLevel.Question,
					Word = reactLevel.Word
				};

				if (reactLevel.OpenSymbols != null)
					levelWord.OpenSymbols.Add(reactLevel.OpenSymbols);

				levels.Add(levelWord);
			}
		}
	}
}
