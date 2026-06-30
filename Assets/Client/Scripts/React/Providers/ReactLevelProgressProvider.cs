using System.Linq;
using Client.Scripts.React.Models;
using ClientMigration.Scripts;
using JetBrains.Annotations;

namespace Client.Scripts.React.Providers
{
	[UsedImplicitly]
	public class ReactLevelProgressProvider
	{
		private const int MAX_MISTAKES = 3;

		public ThemeLevelProgressData GetUnityLevelProgress(ReactLevelData level)
		{
			if (level == null) return null;
			if (level.LevelCompleted) return null;
			if (level.Symbols == null) return null;
			if (level.TableWords == null) return null;
			if (level.Mistakes is >= MAX_MISTAKES) return null;

			var result = new ThemeLevelProgressData();
			var skippedSpecialSymbolsCount = 0;
			var symbols = level.Symbols.Values
								.Where(s => s != null)
								.OrderBy(s => s.Id)
								.ToList();

			foreach (var symbol in symbols)
			{
				if (IsSpecialProgresslessSymbol(symbol))
				{
					skippedSpecialSymbolsCount++;
					continue;
				}

				if (IsQuestionSymbol(symbol.Value)) continue;
				if (string.IsNullOrEmpty(symbol.Correct) || IsQuestionSymbol(symbol.Correct)) continue;
				var progressId = symbol.Id - skippedSpecialSymbolsCount;

				if (progressId < 0) continue;

				if (symbol.IsCorrectState)
				{
					if (!result.CompletedLettersIndexes.Contains(progressId))
					{
						result.CompletedLettersIndexes.Add(progressId);
					}
				}

				if (symbol.IsWrongSymbol)
				{
					result.FilledLetters[progressId] = symbol.Value;
				}
			}

			result.WasStarted = level.ElapsedTime > 0;
			result.WordIndex = level.ActiveTableWordIndex ?? 0;

			if (level.ElapsedTime > 0)
			{
				result.TimeSpent = level.ElapsedTime;
			}

			result.TotalWrongLetters = level.WordFailCount;

			if (level.Mistakes.HasValue)
			{
				result.Mistakes = level.Mistakes.Value;
			}

			return result;
		}

		private static bool IsSpecialProgresslessSymbol(ReactSymbol symbol)
		{
			return IsSpecialSymbol(symbol.Value) ||
				   IsSpecialSymbol(symbol.Correct);
		}

		private static bool IsQuestionSymbol(string value) =>
			!string.IsNullOrEmpty(value) && value.Contains("?");

		private static bool IsSpecialSymbol(string value)
		{
			if (string.IsNullOrEmpty(value) || value.Length != 1) return false;

			return KeyboardData.SPECIAL_SYMBOLS_DICT.ContainsKey(value[0]);
		}
	}
}
