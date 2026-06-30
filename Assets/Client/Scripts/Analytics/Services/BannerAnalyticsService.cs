using System.Collections.Generic;
using Client.Scripts.DataManger.Services;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Session;
using Severex.Purchasing;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public class BannerAnalyticsService : ADefaultAnalyticsService
	{
		private readonly UserDataService _userDataService;
		private readonly ABaseIapController _iapController;

		public BannerAnalyticsService(UserDataService userDataService, ABaseIapController iapController)
		{
			_userDataService = userDataService;
			_iapController = iapController;
		}

		public void SendBannerShow()
		{
			var param = new Dictionary<string, object>
			{
				{ "session_id", SessionManager.SessionID },
				{ "user_id", _userDataService.UserId },
				{ "total_level", _userDataService.CompletedLevelsCount.GetValue() },
				{ "purchase_ads", _iapController.IsNoAds ? "true" : "false" }
			};

			Send("test_banner_show", param, AnalyticPlatforms.Firebase, true);
		}

		public void SendBannerHide()
		{
			var param = new Dictionary<string, object>
			{
				{ "session_id", SessionManager.SessionID },
				{ "user_id", _userDataService.UserId },
				{ "total_level", _userDataService.CompletedLevelsCount.GetValue() },
				{ "purchase_ads", _iapController.IsNoAds ? "true" : "false" }
			};

			Send("test_banner_hide", param, AnalyticPlatforms.Firebase, true);
		}

		public void SendBannerLoaded()
		{
			var param = new Dictionary<string, object>
			{
				{ "session_id", SessionManager.SessionID },
				{ "user_id", _userDataService.UserId },
				{ "total_level", _userDataService.CompletedLevelsCount.GetValue() },
				{ "purchase_ads", _iapController.IsNoAds ? "true" : "false" }
			};

			Send("test_banner_loaded", param, AnalyticPlatforms.Firebase, true);
		}

		public void SendBannerLoadFail(string error)
		{
			var param = new Dictionary<string, object>
			{
				{ "session_id", SessionManager.SessionID },
				{ "user_id", _userDataService.UserId },
				{ "total_level", _userDataService.CompletedLevelsCount.GetValue() },
				{ "purchase_ads", _iapController.IsNoAds ? "true" : "false" },
				{ "message", error }
			};

			Send("test_banner_load_fail", param, AnalyticPlatforms.Firebase, true);
		}
	}
}
