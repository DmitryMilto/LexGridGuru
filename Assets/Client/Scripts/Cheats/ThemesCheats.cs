using System.Runtime.InteropServices.ComTypes;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.RemoteConfig;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using LunarConsolePlugin;
using Severex.Cheats;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.RemoteConfig;
using UnityEditor;
using UnityEngine;

#if CHEATS
namespace Client.Scripts.Cheats
{
	[UsedImplicitly]
	public class ThemesCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly FeaturesStateService _featuresStateService;
		private readonly ThemesDataService _themesDataService;
		private readonly ThemeImagesDataService _themesImagesDataService;
		private readonly LevelsDataProvider _levelsDataProvider;
		private readonly ProgressDataService _progressDataService;
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;

		private const string NAME_TAB = "Themes";
		private bool _somethingLoading;

		public ThemesCheats(CheatsWindowController cheatsWindowController,
							FeaturesStateService featuresStateService,
							ThemesDataService themesDataService,
							LevelsDataProvider levelsDataProvider,
							ProgressDataService progressDataService,
							CurrentLevelProgressDataService currentLevelProgressDataService,
							ThemeImagesDataService themesImagesDataService)
		{
			_cheatsWindowController = cheatsWindowController;
			_featuresStateService = featuresStateService;
			_themesDataService = themesDataService;
			_levelsDataProvider = levelsDataProvider;
			_progressDataService = progressDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_themesImagesDataService = themesImagesDataService;
		}

		public void Build()
		{
			InitGroups();
			InitProgress();
			InitFetching();
			InitDevInfo();
		}

		private void InitFetching()
		{
			async UniTask FetchWithNewGroup(string group)
			{
				await UniTask.Delay(3000);
				RemoteConfigHelper.CheatSetThemesGroup(group);
				_themesDataService.CheatFetchAsync();
			}

			var s = _cheatsWindowController.GetSection("Fetching", NAME_TAB);

			s.AddButtonString("Fetch With Group After 3 sec", (s) => FetchWithNewGroup(s).Forget(),
				closeAfterClick: true);
		}

		private void InitGroups()
		{
			string GetCheatGroup()
			{
				var group = RemoteConfigHelper.CHEAT_GROUP;
				group = string.IsNullOrEmpty(group) ? "-" : group;

				return $"Cheat Group: {group}";
			}

			async UniTaskVoid SetCheatGroup(string group)
			{
				RemoteConfigHelper.CheatSetThemesGroup(group);
				_somethingLoading = true;
				_levelsDataProvider.CheatRemoveCachedList();
				await _themesDataService.ReInit(default);
				_somethingLoading = false;
			}

			async UniTaskVoid ResetCheatGroup()
			{
				RemoteConfigHelper.CHEAT_GROUP = null;
				_somethingLoading = true;
				_levelsDataProvider.CheatRemoveCachedList();
				await _themesDataService.ReInit(default);
				_somethingLoading = false;
			}

			var s = _cheatsWindowController.GetSection("Themes", NAME_TAB);
			s.AddDynamicLabel(() => "Current group key: " + _themesDataService.CheatCurrentGroup);
			s.AddDynamicLabel(GetCheatGroup);
			s.AddDynamicLabel(() => $"Something loading: {_somethingLoading}");
			s.AddLineBreaker();
			s.AddButtonString("Set Cheat Group", (string p) => SetCheatGroup(p).Forget());
			s.AddLineBreaker();
			s.AddButton("Reset Cheat Group", () => ResetCheatGroup().Forget());
		}

		private void InitProgress()
		{
			var s = _cheatsWindowController.GetSection("Progress", NAME_TAB);

			async UniTaskVoid SetLevel(int index)
			{
				_progressDataService.CheatSetThemeIndex(index);
				_currentLevelProgressDataService.ResetCurrentLevelProgressData();
				await _currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync();
				_somethingLoading = true;
				_levelsDataProvider.CheatRemoveCachedList();
				await _themesDataService.ReInit(default);
				_somethingLoading = false;
			}

			s.AddDynamicLabel(() =>
				$"Current level has progress: {_currentLevelProgressDataService.CurrentLevelProgressData.HasProgress}");

			s.AddDynamicLabel(() =>
				$"ThemeIndexForLoading: {_progressDataService.ProgressData.ThemeIndexForLoading}");

			s.AddLineBreaker();

			s.AddDynamicLabel(() =>
				$"Current level in theme: {_progressDataService.ProgressData.CurrentThemeLevelIndex}");

			s.AddLineBreaker();
			// s.AddButtonInt("Set Theme index", (i) => SetLevel(i).Forget());
			s.AddButtonInt("Set Theme level index", SetThemeLevelIndex);
			s.AddLineBreaker();
			s.AddButton("Send LoopIndex non-fatal", _themesDataService.CheatSendLoopIndexBoundsNonFatal);
			s.AddButton("Send ThemeIndexForLoading non-fatal",
				_themesDataService.CheatSendThemeIndexForLoadingBoundsNonFatal);
			s.AddLineBreaker();
			s.AddButton("Set negative TIFL, save and quit", () => SetNegativeThemeIndexForLoadingAndQuit().Forget());
			s.AddLineBreaker();
			s.AddDynamicLabel(() => $"Something loading: {_somethingLoading}");

			async UniTaskVoid SetNegativeThemeIndexForLoadingAndQuit()
			{
				await _progressDataService.CheatSetThemeIndexForLoadingAndSave(-1);
				PlayerPrefsExtensions.SetBool(GameConstants.Migration.NegativeThemeIndexHealingCompletedKey, false);
				Application.Quit();
			}

			void SetThemeLevelIndex(int index)
			{
				_progressDataService.CheatSetThemeLevelIndex(index);
				_currentLevelProgressDataService.ResetCurrentLevelProgressData();
				_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
			}
		}

		public void CheatSetLastThemeLevelIndex()
		{
			var levelIndex = _themesDataService.CachedThemes.Peek().Levels.Count - 1;
			_progressDataService.CheatSetThemeLevelIndex(levelIndex);
			_currentLevelProgressDataService.ResetCurrentLevelProgressData();
			_currentLevelProgressDataService.SaveCurrentLevelProgressDataAsync().Forget();
		}

		private void InitDevInfo()
		{
			var s = _cheatsWindowController.GetSection("Dev", NAME_TAB);
			s.AddDynamicLabel(() => "group key: " + _themesDataService?.CheatCurrentGroup);
			s.AddLineBreaker();
			s.AddDynamicLabel(() => $"CachedThemesCount: {_themesDataService?.CachedThemes?.Count}");
			s.AddLineBreaker();

			s.AddDynamicLabel(() =>
				"CountOfRequests: " + _themesDataService?.CheatThemesQueueLoader?.CheatCountOfRequests);

			s.AddLineBreaker();
			s.AddDynamicLabel(() => "ImagesRequestsCount: " + _themesImagesDataService?.CheatLoadingImagesCount);
		}
	}
}
#endif
