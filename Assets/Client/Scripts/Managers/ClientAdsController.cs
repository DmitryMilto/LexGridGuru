using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Ads;
using Severex.Core.Screen;
using Severex.Core.Session;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using SeverexModules.Core.RemoteConfigs;
using UnityEngine;

namespace Client.Managers
{
	[UsedImplicitly]
	public class ClientAdsController : AdsDefaultController
	{
		private readonly UserDataService _user;
		private readonly BannerAnalyticsService _bannerAnalyticsService;

		public ClientAdsController(UserDataService user,
								   BannerAnalyticsService bannerAnalyticsService) : base(null)
		{
			_user = user;
			_bannerAnalyticsService = bannerAnalyticsService;

			_user.StartedLevelsCount.OnVisibleChanged += OnStartNewLevel;
		}

		public override void Initialize()
		{
			if (_initStarted) return;
			base.Initialize();

			OnBeforeInterstitialShow += BeforeVideoHandler;
			OnAfterInterstitialShow += AfterVideoHandler;
			OnBeforeRewardShow += BeforeVideoHandler;
			OnAfterRewardShow += AfterVideoHandler;
			OnBannerLoaded += SendEventLoadedBanner;
			OnBannerFailed += BannerFailed;

			UpdateAdsSettings();

			RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetched;
		}

		private void UpdateAdsSettings()
		{
			SetCustomStartInterCheckGetter(() =>
				!SessionManager.IsThisFirstSession ||
				_user.CompletedLevelsCount >= RemoteConfigManager.GetInt(CoreModuleRemoteKey.inter_start));

			SetAfterRewardInterDelay(RemoteConfigManager.GetInt(CoreModuleRemoteKey.reward_inter_delay));
			SetBannerActive(RemoteConfigManager.GetBool(CoreModuleRemoteKey.ads_on_banners));
			SetCustomInterstitialDelays(GameConstants.AdsPlacement.LevelAdBreak, 0); // This delay is controlled by DynamicInterstitialDelayService

			SetCustomRewardOrInterCondition(() => new Dictionary<AdType, bool>
			{
				{ AdType.Interstitial, true },
				{ AdType.Rewarded, true }
			});

			SetCustomEnableBanner(IsReadyToShowBanner);
			SetReadyToShowBanner(IsReadyToShowBanner());

			SetExpireInterstitialTime(
				RemoteConfigManager.GetInt(CoreModuleRemoteKey.ads_expire_inter_timeout));

			SetExpireRewardTime(RemoteConfigManager.GetInt(CoreModuleRemoteKey.ads_expire_reward_timeout));
			SetInterstitialPlacements();
		}

		public override void UpdateBanner()
		{
			DDebug.Log(
				$"[AdsManager] UpdateBanner enter IsInternalInitialized={IsInternalInitialized}; AdsRequested={IsAdsRequested}; IsAlreadyVisible={_isBannerVisible}");

			if (!IsInternalInitialized || !IsAdsRequested) return;

			var isDisableAdsForTime = AdsDisableService.IsDisableAdsForTime();
			var customBannerEnable = _customBannerEnable?.Invoke() ?? true;

			var enabled = _isBannerActive && _isWindowsHidden && _isBannerEnabled && _isReadyToShowBanner &&
						  !_isBannerHiddenCauseFullScreenAds && !isDisableAdsForTime && customBannerEnable;

#if RT_DEV
			if (IsBannerDisabledFromDevPanel)
			{
				DDebug.Log("[AdsManager] UpdateBanner Banner disabled: from dev panel");
				enabled = false;
			}
#endif

			DDebug.Log($"[AdsManager] UpdateBanner enabled={enabled}; IsBannerActive={_isBannerActive}; " +
					   $"IsWindowsHidden={_isWindowsHidden}; IsBannerEnabled={_isBannerEnabled}; " +
					   $"IsReadyToShowBanner={_isReadyToShowBanner}" +
					   $"IsAlreadyVisible={_isBannerVisible}; " +
					   $"IsBannerHiddenCauseFullScreenAds={_isBannerHiddenCauseFullScreenAds}, " +
					   $"IsDisableAdsForTime={isDisableAdsForTime}" +
					   $"CustomBannerEnable={customBannerEnable}");

			if (_isBannerVisible == enabled) return;

			var isSendEvent = RemoteConfigManager.GetBool(RemoteKey.test_events_banners);

			if (enabled)
			{
				_isBannerVisible = true;

				if (isSendEvent)
					_bannerAnalyticsService.SendBannerShow();

				Platform.ShowBanner();
			}
			else
			{
				_isBannerVisible = false;

				if (isSendEvent)
					_bannerAnalyticsService.SendBannerHide();

				Platform.HideBanner();
			}
		}

		private void BannerFailed(string error)
		{
			var isSendEvent = RemoteConfigManager.GetBool(RemoteKey.test_events_banners);

			if (!isSendEvent) return;
			_bannerAnalyticsService.SendBannerLoadFail(error);
		}

		private void SetInterstitialPlacements()
		{
			ClearCustomInterstitialPlacementsActive();

			var placementsString = RemoteConfigManager.GetString(CoreModuleRemoteKey.ad_inter_placements_off);

			DDebug.Log($"[ClientAdsController] SetInterstitialPlacements placementsString: {placementsString}");

			if (string.IsNullOrEmpty(placementsString)) return;

			var placements = placementsString.Split(',', StringSplitOptions.RemoveEmptyEntries);

			if (placements.Length < 1) return;

			foreach (var placement in placements)
			{
				if (string.IsNullOrEmpty(placement)) continue;

				SetCustomInterstitialPlaceActive(placement, false);
			}
		}

		private void BeforeVideoHandler() { }

		private void AfterVideoHandler() { }

		private void OnRemoteConfigFetched(bool isFetched)
		{
			DDebug.Log($"[ClientAdsController] OnRemoteConfigFetched isFetched: {isFetched}");

			if (!isFetched) return;

			UpdateAdsSettings();
		}

		private new bool IsReadyToShowBanner()
		{
			var bannerStart = RemoteConfigManager.GetInt(CoreModuleRemoteKey.banner_start);

			return RemoteConfigManager.GetBool(CoreModuleRemoteKey.ads_on_banners) &&
				   _user.CompletedLevelsCount.GetValue() >= bannerStart && _user.StartedLevelsCount > bannerStart;
		}

		private void OnStartNewLevel(int startedLevels)
		{
			if (_isReadyToShowBanner || !IsReadyToShowBanner()) return;

			_user.StartedLevelsCount.OnVisibleChanged -= OnStartNewLevel;
			SetReadyToShowBanner(true);
		}

		private void SendEventLoadedBanner(IAdInfo adInfo)
		{
			var isSendEvent = RemoteConfigManager.GetBool(RemoteKey.test_events_banners);

			if (!isSendEvent) return;

			_bannerAnalyticsService.SendBannerLoaded();
		}

		public override float GetBannerHeight(float canvasHeight) =>
			Platform.GetBannerHeight() * canvasHeight / Severex.Core.Screen.Screen.ScreenHeight;

#if RT_DEV
		private const string DevBannerDisabledPrefsKey = "DevBannerDisabled";
		private static bool IsBannerDisabledFromDevPanel
		{
			get => PlayerPrefs.GetInt(DevBannerDisabledPrefsKey, 0) == 1;
			set => PlayerPrefs.SetInt(DevBannerDisabledPrefsKey, value ? 1 : 0);
		}
#endif

#if CHEATS && RT_DEV
		public bool IsBannerActivated_Cheat => !IsBannerDisabledFromDevPanel;
		public void ChangeBannerActivation_Cheat(bool isEnabled)
		{
			DDebug.Log($"[AdsController][Cheat] Change banner activation to {isEnabled}");
			IsBannerDisabledFromDevPanel = !isEnabled;

			if (!IsInternalInitialized) return;
			OnAdsChanged(!(IAPController.IsNoAds || IAPController.IsSubscribed));
		}

		public bool IsActivatedAds_Cheat => IsBannerEnabled && IsInterEnabled;
		public void ChangeActivationAds_Cheat(bool isEnabled)
		{
			DDebug.Log($"[AdsController][Cheat] Change ads activation to {isEnabled}");
			OnAdsChanged(isEnabled);
		}
#endif
	}
}
