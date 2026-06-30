using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Protobuf;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Ads;
using Severex.Analytics.Services;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using Severex.RateUs;
using VContainer;

namespace Client.GameLifecycle.AStates
{
	public abstract class ACommonWinState : AWinState<WinArgs>
	{
		protected ThemeLevel Level;
		protected WinWindow WinWindow;
		[Inject] public AlertPopupsBehaviorService AlertPopupsBehaviorService { get; set; }
		[Inject] public ThemesDataService ThemesDataService { get; set; }
		[Inject] public RateUsModule RateUsModule { get; set; }
		[Inject] public FactImageService FactImageService { get; set; }
		[Inject] public LevelProgressionAnalytics ProgressionAnalytics { get; set; }
		[Inject] public GameplayProgressionAnalytics GameplayProgressionAnalytics { get; set; }
		[Inject] public WindowsAnalyticsService WindowsAnalyticsService { get; set; }
		[Inject] public IAdsController AdsController { get; set; }

		private int _timer;

		public ACommonWinState(Scope scope) : base(scope) { }

		protected override void DoEnter(WinArgs payload)
		{
			ResetTimer();
			base.DoEnter(payload);
			Level = payload.Level;
			AddListeners();
			ThemesDataService.CheckLastUpdateOfCurrentThemeAsync().Forget();
		}

		protected virtual void AddListeners()
		{
			WinWindow.ContinueButton.onClick.AddListener(CheckConnectionAndOpenNextWindow);
			WinWindow.ShareButton.onClick.AddListener(ShareFact);
			MainTimer.EverySecondTime += UpdateTimer;
		}

		protected virtual void RemoveListeners()
		{
			WinWindow.ContinueButton.onClick.RemoveAllListeners();
			WinWindow.ShareButton.onClick.RemoveAllListeners();
			MainTimer.EverySecondTime -= UpdateTimer;
		}

		protected override void ShowWinWindow(WinArgs payload)
		{
			WinWindow = WindowsManager.GetWindow<WinWindow>();
			WinWindow.Initialize(payload);

			WinWindow.OnOpenedWindow += TryOpenRateUsOrInter;
			WindowsManager.ReplaceCurrent(WinWindow);

			SendWinScreenShowAnalytics();
		}

		protected override void DoExit()
		{
			RemoveListeners();
			FactImageService.ClearFactImageCache(Level.Key);
			base.DoExit();
		}

		protected void GoToDisposeState()
		{
			Scope.StateMachine.Enter(typeof(ADisposeState<>), new DisposeArgs());
		}

		protected virtual void OpenNextWindow() { }

		protected virtual void CheckConnectionAndOpenNextWindow()
		{
			SendWinScreenActionAnalytics("continue");

			if (!NetworkConnectionChecker.IsConnected)
			{
				AlertPopupsBehaviorService.ShowNoInternet(NoInternetPlace.WinWindow, TryAgainNoInternetClickCallback);

				return;
			}

			OpenNextWindow();
		}

		protected virtual SpecialOfferService.SpecialOfferAnalyticsData GetSpecialOfferParamsForWinScreen()
		{
			var startArgs = GameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var data = new SpecialOfferService.SpecialOfferAnalyticsData
			{
				ThemeName = startArgs.ThemeName,
				ThemeID = startArgs.ThemeId,
				LevelID = startArgs.LevelId,
				Level = startArgs.LevelIndex,
				LevelTotalMode = startArgs.LevelTotalMode,
				Placement = "fact_screen",
				Type = "old_offer"
			};

			return data;
		}

		protected virtual void TryOpenRateUsOrInter()
		{
			WinWindow.SetBlockRaycasts(false);

			if (RateUsModule.TryShowRateUs(ActivatingWindow))
			{
#if RT_DEV && CHEATS
				ShowRateUsForCheat();
#endif
			}
			else
			{
				AdsController.ShowInterstitial(GameConstants.AdsPlacement.WinGame, _ => ActivatingWindow());
			}

			return;

			void ActivatingWindow()
			{
				WinWindow.SetBlockRaycasts(true);
			}
		}
#if RT_DEV && CHEATS
		private void ShowRateUsForCheat()
		{
			var rateUsWindow = WindowsManager.GetWindow<RateUsPopupCheat>();
			WindowsManager.ReplaceCurrent(rateUsWindow);
		}
#endif

		protected virtual void TryAgainNoInternetClickCallback()
		{
			if (WinWindow) WinWindow.SetBlockRaycasts(true);
		}

		protected void ShareFact()
		{
			SendWinScreenActionAnalytics("share");

			var nativeShare = new NativeShare();
			var text = Level.Phrase + "\n" + "\n" + LockitKey.SHARE_TEXT.Translate();
			nativeShare.SetText(text).Share();
		}

#region Analytics

		private void ResetTimer()
		{
			_timer = 0;
		}

		protected void UpdateTimer()
		{
			_timer++;
		}

		private void SendWinScreenShowAnalytics()
		{
			var startArgs = GameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>
			{
				{ "level_total_mode", startArgs.LevelTotalMode }
			};

			ProgressionAnalytics.SendWinScreenShow(Scope.Context.LevelProgressionEventParams, additionalParams);
		}

		protected void SendWinScreenActionAnalytics(string action)
		{
			var startArgs = GameplayProgressionAnalytics.GetStartArgs(Scope.Context);

			var additionalParams = new Dictionary<string, object>
			{
				{ "level_total_mode", startArgs.LevelTotalMode },
				{ "time_spent", _timer },
			};

			ProgressionAnalytics.SendWinScreenAction(action, Scope.Context.LevelProgressionEventParams,
				additionalParams);
		}

#endregion
	}
}
