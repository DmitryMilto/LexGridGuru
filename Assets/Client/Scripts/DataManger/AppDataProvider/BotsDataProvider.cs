using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.DataManger.AppDataProvider
{
	[UsedImplicitly]
	public class BotsDataProvider
	{
		private Dictionary<int, int> _progressCheckpoints = new(); // Часы -> проценты

		// Вероятности распределения тем
		private readonly (int topics, float probability)[] _topicChances =
		{
			(1, 16f), // 100	
			(2, 20f), // 200	
			(3, 28f), // 400
			(4, 25f), // 900
			(5, 11f), // 1400
		};

		private readonly (float chance, int min, int max)[] _classRankChances = new[]
		{
			(15f, 0, 7), // 15%: 1-7
			(45f, 8, 13), // 45%: 8-13
			(35f, 14, 16), // 35%: 14-16
			(5f, 17, 18) // 5%: 17-19
		};

		private readonly Dictionary<int, int> _minProgressBotsForHours = new()
		{
			{ 8, 20 },
			{ 11, 40 },
			{ 16, 50 },
			{ 19, 80 }
		};

		public List<LeaderBoardBotData> CreateBots(int botCount, int playerScore)
		{
			if (botCount > 150)
				DDebug.LogError($"[BotsDataProvider] Максимум 150 уникальных ботов -> {botCount}");

			var availableBotIds = Enumerable.Range(1, 150).ToList();

			// Перемешиваем список для оптимизации
			for (var i = availableBotIds.Count - 1; i > 0; i--)
			{
				var j = UnityEngine.Random.Range(0, i + 1);
				(availableBotIds[i], availableBotIds[j]) = (availableBotIds[j], availableBotIds[i]);
			}

			var botList = new List<LeaderBoardBotData>();

			for (var i = 0; i < botCount; i++)
			{
				var botId = availableBotIds[i];

				var bot = new LeaderBoardBotData
				{
					Id = botId,
					MaxTopics = GetMaxTopicsForBot(),
				};

				botList.Add(bot);

				DDebug.Log(
					$"[BotsDataProvider] Create bots Id:{bot.Id} MaxTopics:{bot.MaxTopics}");
			}

			UpdateBotsProgress(botList, playerScore);

			return botList;
		}

		public void UpdateBotsProgress(IEnumerable<LeaderBoardBotData> bots, int playerScore)
		{
			var minRequiredPercent = GetMinRequiredTopicsForCurrentTime();

			foreach (var bot in bots)
			{
				UpdateBotProgress(bot, playerScore, minRequiredPercent);
			}
		}

		public bool IsNeededMoveBots(DateTime lastUpdate, IEnumerable<LeaderBoardBotData> bots)
		{
			var now = DateTime.Now;
			var hoursSinceLastUpdate = (now - lastUpdate).TotalHours;

			DDebug.Log(
				$"[BotsDataProvider] Проверка необходимости перемещения ботов. Прошло часов: {hoursSinceLastUpdate:F2}");

			// Обязательное перемещение каждый час
			if (hoursSinceLastUpdate >= 1)
			{
				DDebug.Log(
					$"[BotsDataProvider] Прошло больше часа ({hoursSinceLastUpdate:F2}), обязательно перемещаем ботов");

				return true;
			}

			// Если не прошел час, проверяем минимальное прохождение
			var minRequiredTopics = GetMinRequiredTopicsForCurrentTime();

			if (minRequiredTopics == 0)
			{
				DDebug.Log($"[BotsDataProvider] Нет требований по минимальному прогрессу на текущее время");

				return false;
			}

			DDebug.Log($"[BotsDataProvider] Минимальное требование на текущий час: {minRequiredTopics} тем");

			foreach (var bot in bots)
			{
				var requiredTopics = Mathf.CeilToInt(bot.MaxTopics * (minRequiredTopics / 100f));

				if (bot.CurrentTopics < requiredTopics)
				{
					DDebug.Log(
						$"[BotsDataProvider] Бот {bot.Id} отстает: {bot.CurrentTopics}/{requiredTopics} тем. Требуется перемещение");

					return true;
				}
			}

			DDebug.Log($"[BotsDataProvider] Все боты в норме, перемещение не требуется");

			return false;
		}

		private int GetMinRequiredTopicsForCurrentTime()
		{
			if (_progressCheckpoints == null || _progressCheckpoints.Count == 0)
			{
				SetProgressCheckpoints();
			}

			var currentHour = DateTime.Now.Hour;

			// Находим максимальный ключ, который меньше или равен текущему часу
			var applicableHour = _progressCheckpoints.Keys
													 .Where(hour => hour <= currentHour)
													 .OrderByDescending(hour => hour)
													 .FirstOrDefault();

			if (applicableHour == 0)
			{
				DDebug.Log($"[BotsDataProvider] Текущий час {currentHour}:00 раньше первой контрольной точки");

				return 0;
			}

			var requiredPercent = _progressCheckpoints[applicableHour];

			DDebug.Log(
				$"[BotsDataProvider] Текущий час {currentHour}:00 попадает в диапазон после {applicableHour}:00. Требуется: {requiredPercent}%");

			return requiredPercent;
		}

		private void UpdateBotProgress(LeaderBoardBotData bot, int playerScore, int minRequiredPercent)
		{
			var requiredTopics = Mathf.CeilToInt(bot.MaxTopics * (minRequiredPercent / 100f));

			// Если бот уже прошел максимум, обновляем только счет и ранг
			if (bot.CurrentTopics >= bot.MaxTopics)
			{
				DDebug.Log($"[BotsDataProvider] Бот {bot.Id} уже достиг максимума ({bot.MaxTopics}), кубик не бросаем");
				bot.Score = CalculateScore(bot.CurrentTopics);
				bot.Rank = GetRank(bot.CurrentTopics);

				return;
			}

			// Если бот отстает, подтягиваем до минимума
			if (bot.CurrentTopics < requiredTopics)
			{
				bot.CurrentTopics = requiredTopics;

				DDebug.Log(
					$"[BotsDataProvider] Бот {bot.Id} отставал на {minRequiredPercent}%, подтянули до минимума: {bot.CurrentTopics}");
			}
			else
			{
				// Бот в норме, бросаем кубик для возможного прогресса
				bot.CurrentTopics = RollTopicProgress(bot.Id, bot.CurrentTopics, bot.MaxTopics, bot.Score, playerScore);
			}

			bot.Score = CalculateScore(bot.CurrentTopics);
			bot.Rank = GetRank(bot.CurrentTopics);

			DDebug.Log($"[BotsDataProvider] Бот {bot.Id} финальное состояние: темы={bot.CurrentTopics}, " +
					   $"очки={bot.Score}, ранг={bot.Rank}");
		}

		private int RollTopicProgress(int botId, int currentTopics, int maxTopics, int botScore, int playerScore)
		{
			var change = GetTopicChangeByCategory(botId, botScore, playerScore);
			var newTopics = Mathf.Clamp(currentTopics + change, 0, maxTopics);

			DDebug.Log($"[BotsDataProvider] Бот {botId} бросает кубик: текущие={currentTopics}, макс={maxTopics}, " +
					   $"изменение={change}, результат={newTopics}");

			return newTopics;
		}

		private int GetTopicChangeByCategory(int botId, int botScore, int playerScore)
		{
			// Определяем категорию бота относительно игрока
			var category = botScore < playerScore ? BotCategory.Behind :
						   botScore == playerScore ? BotCategory.Equal :
						   BotCategory.Ahead;

			var roll = UnityEngine.Random.value * 100f;

			var change = category switch
			{
				BotCategory.Behind => roll < 25f ? 2 : roll < 70f ? 1 : 0, // 25% +2, 45% +1, 30% 0
				BotCategory.Equal => roll < 20f ? 2 : roll < 70f ? 1 : 0, // 20% +2, 50% +1, 30% 0
				BotCategory.Ahead => roll < 5f ? 2 : roll < 55f ? 1 : 0, // 5% +2, 50% +1, 45% 0
				_ => 0
			};

			DDebug.Log(
				$"[BotsDataProvider] Бот {botId}: Категория={category}, очки бота={botScore}, очки игрока={playerScore}, " +
				$"ролл={roll:F2}, изменение={change}");

			return change;
		}

		private int GetMaxTopicsForBot()
		{
			var roll = UnityEngine.Random.value * 100f;
			var cumulative = 0f;

			foreach (var (topics, probability) in _topicChances)
			{
				cumulative += probability;

				if (roll <= cumulative)
					return topics;
			}

			return _topicChances[^1].topics;
		}

		private void SetProgressCheckpoints()
		{
			_progressCheckpoints = _minProgressBotsForHours
								   .OrderBy(kv => kv.Key)
								   .ToDictionary(kv => kv.Key, kv => kv.Value);
		}

		private int CalculateScore(int topics)
		{
			return topics switch
			{
				<= 0 => 0,
				1 => 100,
				2 => 200,
				3 => 400,
				_ => 400 + (topics - 3) * 500
			};
		}

		private RankType GetRank(int topics)
		{
			return topics switch
			{
				>= 4 => RankType.RangGold,
				3 => RankType.RangSilver,
				_ => RankType.RangBronze
			};
		}

		private enum BotCategory
		{
			Behind, // Позади игрока
			Equal, // Наравне с игроком
			Ahead // Впереди игрока
		}
	}
}
