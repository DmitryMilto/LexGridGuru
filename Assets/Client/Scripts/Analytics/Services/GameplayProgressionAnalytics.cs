using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Severex.Analytics;
using Severex.Core.GameLifecycle.Gameplay.Data;
using AnalyticsManager = Client.Analytics.AnalyticsManager;

namespace Client.Scripts.Analytics.Services
{
	public class GameplayProgressionAnalytics : ADefaultAnalyticsService
	{
		/// <summary>
		/// Отправляет событие завершения слова или уровня квиза.
		/// </summary>
		/// <param name="levelIndexInTheme">Уровень темы / квиза.</param>
		/// <param name="levelId">ID уровня.</param>
		/// <param name="countOfRestarts">Номер рестарта уровня.</param>
		/// <param name="themeName">Название темы / квиза.</param>
		/// <param name="themeId">ID темы / квиза.</param>
		/// <param name="answer">Правильный ответ.</param>
		/// <param name="type">Тип: solution / words / chosen_answer (для квиза).</param>
		public void SendGameWordEnd(int levelIndexInTheme, long levelId, int countOfRestarts, string themeName,
									string themeId, string answer, string type)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "level", levelIndexInTheme },
				{ "level_id", levelId.ToString() },
				{ "try", countOfRestarts },
				{ "themeName", themeName },
				{ "theme_id", themeId },
				{ "answer", answer },
				{ "type", type },
			};

			Send(AnalyticsConstants.GAME_WORD_END, parameters: parameters, analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendGameLetterFail(int levelIndexInTheme, long levelId, int countOfRestarts, string themeName,
									   string themeId, string answer, char result, int index, string type)
		{
			var parameters = GetLetterInputParameters(levelIndexInTheme, levelId, countOfRestarts, themeName, themeId,
				answer, index, type, result);

			Send(AnalyticsConstants.GAME_LETTER_FAIL, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendGameLetterWin(int levelIndexInTheme, long levelId, int countOfRestarts, string themeName,
									  string themeId, string answer, int index, string type)
		{
			var parameters = GetLetterInputParameters(levelIndexInTheme, levelId, countOfRestarts, themeName, themeId,
				answer, index, type);

			Send(AnalyticsConstants.GAME_LETTER_WIN, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		private Dictionary<string, object> GetLetterInputParameters(int levelIndexInTheme, long levelId,
																	int countOfRestarts, string themeName, string themeId,
																	string answer, int index, string type, char? result = null)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "level", levelIndexInTheme },
				{ "level_id", levelId.ToString() },
				{ "try", countOfRestarts },
				{ "themeName", themeName },
				{ "theme_id", themeId },
				{ "answer", answer },
				{ "index", index },
				{ "type", type },
			};

			if (result.HasValue)
			{
				parameters.Add("result", result.Value);
			}

			return parameters;
		}
		
		public void SendTodayChallengeShow(string themeName, string themeID, long levelID, int level,
										   int levelTotalMode)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "themeName", themeName },
				{ "theme_id", themeID },
				{ "level_id", levelID.ToString() },
				{ "level", level },
				{ "level_total_mode", levelTotalMode },
			};

			Send(AnalyticsConstants.TODAY_CHALLENGE_SHOW, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}

		public void SendMainContentCompleted(int levelCount, int themeCount)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "level_count", levelCount },
				{ "theme_count", themeCount },
			};

			SendOnce(AnalyticsConstants.MAIN_CONTENT_COMPLETION, parameters: parameters,
				analyticsEnum: AnalyticPlatforms.Firebase);
		}
		
		public StartArgs GetStartArgs(IGameplayContext context)
		{
			return context switch
			{
				MainGameplayContext mainGameplayContext => mainGameplayContext.StartArgs,
				_ => default
			};
		}
	}
}
