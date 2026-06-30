using Client.GameLifecycle.AStates;
using Client.GameLifecycle.Data;
using Client.Routing;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game.Loadings;
using Severex.Core.GameLifecycle.Gameplay.Data;
using VContainer;

namespace Client.GameLifecycle
{
	public class WinState : ACommonWinState
	{
		private const int DailyCompetitionSkipMaxCompletedLevels = 3;

		[Inject] public AppRouting AppRouting {get; set; }
		[Inject] public MainGameplayContext Context {get; set; }
		[Inject] public UserDataService User {get; set; }
		[Inject] public SpecialOfferService SpecialOfferService {get; set; }
		public WinState(Scope scope) : base(scope) { }

		protected override void DoExit()
		{
			base.DoExit();
			User.CompletedLevelsCount.UpdateVisible();
			// Progresses.RemoveProgress(Context.Progress.Level.Meta.Id);
		}

		protected override void CheckConnectionAndOpenNextWindow()
		{
			if (User.CompletedLevelsCount.GetValue() <= DailyCompetitionSkipMaxCompletedLevels)
			{
				SendButtonTouchAnalytics();
			}

			base.CheckConnectionAndOpenNextWindow();
		}

		private void SendButtonTouchAnalytics()
		{
			var analyticParams = ThemesDataService.GetParamsForAnalytics();

			WindowsAnalyticsService.SendGameStartTouch(analyticParams.themeName, analyticParams.themeID,
				analyticParams.levelID, analyticParams.level, "game_start", "fact_screen");
		}

		protected override void OpenNextWindow()
		{
			if (User.CompletedLevelsCount.GetValue() <= DailyCompetitionSkipMaxCompletedLevels)
			{
				var completedThemesCountForNextLevel = ThemesDataService.CompletedThemes?.Count ?? 0;

				if (ThemesDataService.AllThemesQueueLoaded ||
					ThemesDataService.CachedThemes.Count + completedThemesCountForNextLevel >=
					ThemesDataService.COUNT_OF_DOWNLOADED_THEMES)
				{
					OpenNextLevelAndDispose();
				}
				else
				{
					AlertPopupsBehaviorService.ShowLoadingLevelsPopup(NoInternetPlace.WinWindow, RemoveLoadListener);
					ThemesDataService.OnAllThemesLoaded += OpenNextLevelAndClosePopup;

					void OpenNextLevelAndClosePopup()
					{
						WindowsManager.Close<LoadingLevelPopup>();
						OpenNextLevelAndDispose();
					}

					void RemoveLoadListener()
					{
						ThemesDataService.OnAllThemesLoaded -= OpenNextLevelAndClosePopup;
						WinWindow.SetBlockRaycasts(true);
					}
				}

				return;
			}

			var completedThemesCount = ThemesDataService.CompletedThemes?.Count ?? 0;
			if (ThemesDataService.AllThemesQueueLoaded ||
				ThemesDataService.CachedThemes.Count + completedThemesCount >=
				ThemesDataService.COUNT_OF_DOWNLOADED_THEMES)
			{
				OpenDailyCompetitionAndDispose();
			}
			else
			{
				AlertPopupsBehaviorService.ShowLoadingLevelsPopup(NoInternetPlace.WinWindow, RemoveLoadListener);
				ThemesDataService.OnAllThemesLoaded += OpenDailyCompetitionAndClosePopup;

				void OpenDailyCompetitionAndClosePopup()
				{
					WindowsManager.Close<LoadingLevelPopup>();
					OpenDailyCompetitionAndDispose();
				}

				void RemoveLoadListener()
				{
					ThemesDataService.OnAllThemesLoaded -= OpenDailyCompetitionAndClosePopup;
					WinWindow.SetBlockRaycasts(true);
				}
			}

			return;

			void OpenNextLevelAndDispose()
			{
				if (SpecialOfferService.TryShowSpecialOffer())
				{
					SpecialOfferService.OnCloseSpecialOffer += OpenNextLevel;
					var data = GetSpecialOfferParamsForWinScreen();

					SpecialOfferService.OpenSpecialOffer(data);

					return;
				}

				AdsController.ShowInterstitial(GameConstants.AdsPlacement.FinishLevel, _ => OpenNextLevel());
			}

			void OpenNextLevel()
			{
				SpecialOfferService.OnCloseSpecialOffer -= OpenNextLevel;
				GoToDisposeState();

				AppRouting.Gameplay.StartGame(true, GameConstants.Analytics.PlacementNames.WinScreen);
			}

			void OpenDailyCompetitionAndDispose()
			{
				if (SpecialOfferService.TryShowSpecialOffer())
				{
					SpecialOfferService.OnCloseSpecialOffer += OpenDailyCompetition;
					var data = GetSpecialOfferParamsForWinScreen();

					SpecialOfferService.OpenSpecialOffer(data);

					return;
				}

				AdsController.ShowInterstitial(GameConstants.AdsPlacement.FinishLevel, _ => OpenDailyCompetition());
			}

			void OpenDailyCompetition()
			{
				SpecialOfferService.OnCloseSpecialOffer -= OpenDailyCompetition;
				var args = GameplayProgressionAnalytics.GetStartArgs(Scope.Context);
				AppRouting.OpenDailyCompetition(args);

				GameplayProgressionAnalytics.SendTodayChallengeShow(args.ThemeName,
					args.ThemeId, args.LevelId,
					args.LevelIndex, args.LevelTotalMode);

				GoToDisposeState();
			}
		}
	}
}
