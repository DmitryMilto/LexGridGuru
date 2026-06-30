#if CHEATS
using System;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.DataManger;
using Client.Scripts.Game.Loadings;
using Client.Scripts.React.Services;
using Client.Windows;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Cheats;
using Severex.Core.DataModel;
using Severex.Crashlytics;
using Severex.Core.Localizations;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class CommonCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly DefaultHintCurrencyManager _defaultHintCurrencyManager;
		private readonly UserDataService _userDataService;
		private readonly WindowsManager _windowsManager;

		private const string NAME_TAB = "CommonCheats";

		public CommonCheats(CheatsWindowController cheatsWindowController,
							DefaultHintCurrencyManager defaultHintCurrencyManager,
							FeaturesStateService featuresStateService,
							WindowsManager windowsManager,
							UserDataService userDataService)
		{
			_cheatsWindowController = cheatsWindowController;
			_defaultHintCurrencyManager = defaultHintCurrencyManager;
			_userDataService = userDataService;
			_windowsManager = windowsManager;
		}

		public void Build()
		{
			InitCommonCheats();
		}

		private void InitCommonCheats()
		{
			void SetHints(int count)
			{
				if (count < 0) Application.Quit();
				_defaultHintCurrencyManager.Set(count, "Cheats", "cheats_set_hints");
			}
			
			var s = _cheatsWindowController.GetSection("Common", NAME_TAB);
			s.AddHeader("Game Data");
			s.AddLineBreaker();
			s.AddButtonInt("Set hints", SetHints);
			s.AddLineBreaker();
			s.AddHeader("Ids");
			s.AddDynamicLabel(() => GetIdLabel("UserDataService.UserId", () => _userDataService.UserId));
			s.AddDynamicLabel(() => GetIdLabel("AnalyticsManager.GetUserId()", AnalyticsManager.GetUserId));
			s.AddDynamicLabel(() => GetIdLabel("PlayerPrefsData.AnalyticsUserId", () => PlayerPrefsData.AnalyticsUserId));
			s.AddDynamicLabel(() => GetIdLabel("CrashlyticsManager.GetDefaultUserId()", CrashlyticsManager.GetDefaultUserId));
			s.AddLineBreaker();
			// s.AddHeader("Info");
			// s.AddLineBreaker();
			s.AddLabel($"Current Language: {AppLocalization.CurrentLanguage}");
			s.AddLineBreaker();
			s.AddDynamicLabel(ShowWindowSortingOrder);
			s.AddLineBreaker();
			s.AddDynamicLabel(() => $"completed levels count: {_userDataService.CompletedLevelsCount}");
			s.AddDynamicLabel(() => $"LevelsCompleted: {((ILevelsCompletedDataProvider)_userDataService).LevelsCompleted}");

			string ShowWindowSortingOrder()
			{
				var (sortingOrder, layer) = GetTopWindowSortingOrder();
				return $"WindowType: {layer},  SortingOrder: {sortingOrder}";
			}

			string GetIdLabel(string title, Func<string> getter)
			{
				try
				{
					var value = getter?.Invoke();
					return $"{title}: {(string.IsNullOrEmpty(value) ? "<empty>" : value)}";
				}
				catch (Exception ex)
				{
					return $"{title}: <error> {ex.GetType().Name}";
				}
			}
			// s.AddHeader("ChoiceLanguage:");

			// var counter = 0;

			// foreach (var supportLanguage in AppLocalization.SupportLanguages)
			// {
			// 	s.AddButton(supportLanguage.ToString().Substring(0, 2), () => SetLanguage(supportLanguage));
			//
			// 	if (counter % 5 == 0)
			// 		s.AddLineBreaker();
			//
			// 	counter++;
			// }
		}

		private void SetLanguage(SystemLanguageSeverex language)
		{
			AppLocalization.CurrentLanguage = language;
			Application.Quit();
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#endif
		}

		private (int SortingOrder, WindowLayersEnum? Layer) GetTopWindowSortingOrder()
		{
			BaseWindow topWindow = null;
			var topLayer = WindowLayersEnum.Fullscreen;
			var maxSortingOrder = int.MinValue;

			foreach (WindowLayersEnum layer in Enum.GetValues(typeof(WindowLayersEnum)))
			{
				var window = _windowsManager.TopWindow(layer);
				if (window == null)
				{
					continue;
				}

				if (window.SortingOrder > maxSortingOrder ||
					(window.SortingOrder == maxSortingOrder && layer > topLayer))
				{
					maxSortingOrder = window.SortingOrder;
					topWindow = window;
					topLayer = layer;
				}
			}

			if (topWindow == null)
			{
				return (-1, null);
			}

			return (topWindow.SortingOrder, topLayer);
		}
	}
}
#endif
