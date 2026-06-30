using System.Collections.Generic;
using System.Linq;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data.Statistics;
using Client.Scripts.Game.Statistics;
using Client.UI.Statistics;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using UnityEngine;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class StatisticsDataService
	{
		public const string STATISTIC_TYPE_BASIC = "basic";

		private static readonly Dictionary<string, string> TRANSLATIONS = new Dictionary<string, string>
		{
			{ STATISTIC_TYPE_BASIC, LockitKey.BASIC_LEVELS },
		};

		private static readonly Dictionary<string, Color32> COLORS = new Dictionary<string, Color32>
		{
			{ STATISTIC_TYPE_BASIC, new Color32(49, 143, 217, 255) },
		};

		private readonly WindowsManager _windowsManager;
		private readonly IEnumerable<IDataStatistics> _statisticsServices;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;

		public StatisticsDataService(WindowsManager windowsManager, IEnumerable<IDataStatistics> statisticsServices,
									 WindowsAnalyticsService windowsAnalyticsService)
		{
			_windowsManager = windowsManager;
			_statisticsServices = statisticsServices;
			_windowsAnalyticsService = windowsAnalyticsService;
		}

		public void OpenWindowStatistics()
		{
			var statisticsPopup = _windowsManager.GetWindow<StatisticsPopup>();
			InitializePopup(statisticsPopup);

			_windowsAnalyticsService.SendStatisticsWindowOpen();
			_windowsManager.Open<StatisticsPopup>();
		}

		private void InitializePopup(StatisticsPopup window)
		{
			var viewData = GetViewData();
			window.Initialize(viewData);
		}

		private List<StatisticView.ViewData> GetViewData()
		{
			var viewsData = new List<StatisticView.ViewData>(_statisticsServices.Count());

			foreach (var service in _statisticsServices)
			{
				AddDataInfo(service, viewsData);
			}

			return viewsData;
		}

		private void AddDataInfo(IDataStatistics info, in List<StatisticView.ViewData> viewData)
		{
#if RT_DEV && CHEATS
			LoggedStatistics(info);
#endif
			if (!info.IsEnable) return;

			var data = new StatisticView.ViewData
			{
				Color = COLORS[info.Key],
				Title = TRANSLATIONS[info.Key].Translate(),
				CompletedText = LockitKey.COMPLETED_LEVELS.Translate(),
				SolvedText = LockitKey.SOLVED_WORDS.Translate(),
				CompletedCounter = info.QuantityCompletedLevels,
				SolvedCounter = info.QuantityCompletedQuests
			};

			viewData.Add(data);
		}

#if RT_DEV && CHEATS
		private void LoggedStatistics(IDataStatistics info)
		{
			DDebug.Log(
				$"[StatisticsDataService] {info.Key} [{info.IsEnable}] - Completed Levels: {info.QuantityCompletedLevels}, Solved Quests: {info.QuantityCompletedQuests}");
		}
#endif
	}
}
