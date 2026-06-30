using System;
using System.Collections.Generic;
using Client.Analytics.Extensions;
using Client.GameLifecycle;
using Client.Localizations;
using Client.Scripts.Analytics;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Tools;
using JetBrains.Annotations;
using Modules.Core;
using Severex.Analytics;
using Severex.Core.Localizations;
using Severex.Core.Lives;
using Severex.Purchasing;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;

namespace Client.Analytics
{
	[UsedImplicitly]
	public class AnalyticsManager
	{
		private readonly UserDataService _user;
		private readonly CoreConfig _coreConfig;
		private readonly ABaseIapController _iapController;
		private readonly DefaultHintCurrencyManager _hintCurrencyManager;
		private readonly LeaderboardProgressDataService _leaderboardProgressDataService;
		private readonly LivesController _livesController;

		public AnalyticsManager(UserDataService user, CoreConfig coreConfig, ABaseIapController iapController,
								DefaultHintCurrencyManager hintCurrencyManager,
								LeaderboardProgressDataService leaderboardProgressDataService,
								LivesController livesController)
		{
			_user = user;
			_coreConfig = coreConfig;
			_iapController = iapController;
			_hintCurrencyManager = hintCurrencyManager;
			_leaderboardProgressDataService = leaderboardProgressDataService;
			_livesController = livesController;
		}

		public AnalyticsParameters GetParameters() =>
			new()
			{
				MainAnalyticsPlatforms = _coreConfig.MainAnalytics,
				AllAnalyticsPlatforms = _coreConfig.AllAnalytics,
				DefaultParamsGetters = new()
				{
					["levels_completed"] = () => _user?.CompletedLevelsCount?.GetValue(),
					["levels_list_group"] = () =>
						RemoteConfigHelper.GetThemesGroupKey(LocalizationManager.CurrentLanguage),
					["is_remove_ads"] = () => _iapController.IsNoAds ? 1 : 0,
					["lives_count"] = () => _livesController?.Count ?? 0,
					["hint_count"] = () => _hintCurrencyManager?.Data?.GetVisibleValue(),
					["points_count"] = () => _leaderboardProgressDataService?.LeaderboardData?.User.Score ?? 0,
					["language_level"] = () => AppLocalization.GetCurrentLanguageString(),
					["language_device"] = () => LocalizationManager.GetDeviceLanguage(),
					["font_size"] = () =>
						_user?.UserData?.FontSize.ToAnalyticsString() ?? GameConstants.Analytics.Params.NullKey,
					["one_hand_gameplay"] = () => _user?.UserData?.OneHandEnabled == true ? 1 : 0,
					["highlight_cells"] = () => _user?.UserData?.HighlightCellsSelectionEnabled == true ? 1 : 0,
				},
				PurchaseAdditionalParams = new()
				{
					["level"] = () => GetAnalyticsLevel(),
					["mode"] = GetAnalyticsMode,
					["level_total_mode"] = () => GetAnalyticsLevelTotalMode(),
				},
				AdsAdditionalParams = new()
				{
					["level"] = () => GetAnalyticsLevel(),
					["mode"] = GetAnalyticsMode,
					["level_total_mode"] = () => GetAnalyticsLevelTotalMode(),
				},
				SsValueGetParamsGetters = new Dictionary<string, Func<object>>()
				{
					["level"] = () => GetAnalyticsLevel(),
				},
				SsValueSpendParamsGetters = new Dictionary<string, Func<object>>()
				{
					["level"] = () => GetAnalyticsLevel(),
					["level_total_mode"] = () => GetAnalyticsLevelTotalMode(),
				},
				IsAdsInterShownActive = static () => true,
				IsAdsRewardShownActive = static () => true,
				CpeNAll = static () => RemoteConfigManager.GetInt(CoreModuleRemoteKey.cpe_n_all),
				IsAdImpressionForIosActive = static () => true,
				IsSendRestoreEvent = true,
			};

		public void SendCPEnAll()
		{
			Severex.Analytics.AnalyticsManager.SendCPEnAll(_user.CompletedLevelsCount);
		}

		private string GetAnalyticsMode() =>
			AdditionalParamsProvider.AdsAnalyticsParamsGetter?.AnalyticsMode ?? "no_mode";

		private int GetAnalyticsLevelTotalMode() =>
			AdditionalParamsProvider.AdsAnalyticsParamsGetter?.AnalyticsLevelTotalMode ?? 0;

		private int GetAnalyticsLevel() => AdditionalParamsProvider.AdsAnalyticsParamsGetter?.AnalyticsLevel ?? -1;
	}
}
