using Client.Analytics;
using Client.GameLifecycle.Data;
using Client.Managers;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Windows;
using Modules.Tutorial;
using Severex.Core.Audio;
using Severex.Core.Tools;
using Severex.Tutorials;
using UnityEngine;
using VContainer;

namespace Client.Gameplay
{
	public class MainGameplay : ACommonGameplay
	{
		private MainGameplayContext _context;
		private ThemesDataService _themesDataService;
		private LocalNotificationManager _notificationManager;
		private AnalyticsManager _analyticsManager;

		[Inject]
		public void Construct(MainGameplayContext context, ThemesDataService themesDataService, LocalNotificationManager notificationManager,
							  AnalyticsManager analyticsManager)
		{
			_context = context;
			_themesDataService = themesDataService;
			_notificationManager = notificationManager;
			_analyticsManager = analyticsManager;
		}

		protected override ThemeLevelProgressData LevelProgressData { get; set; }

		protected override int CountOfRestartsForLevel =>
			CurrentLevelProgressDataService.CurrentLevelProgressData.CountOfLevelRestarts;

		public override void OnLoaded()
		{
			_notificationManager.CancelHelperNotification(true);
			LevelProgressData = CurrentLevelProgressDataService.CurrentLevelProgressData;
			base.OnLoaded();

			_audioManager?.Sfx.Play(AudioKeys.level);

			if (!_context.LevelProgressData.IsInProgress && !_context.LevelProgressData.IsCompleted) { }

			
			DDebug.Log($"[Loading] Ready to play - {Time.realtimeSinceStartup}");
		}

		protected override GameWindow GetGameWindow() => WindowsManager.GetCachedWindowByType<GameWindow>();
		protected override void CompleteLevelAndSave()
		{
			_themesDataService.CompleteLevelInTheme(CountOfWordsInLevel);
		}

		protected override void FillProgressIfRequired()
		{
			base.FillProgressIfRequired();
			CurrentLevelMistakesService.SetMistakesForWidget(GameWindow.TopPanel.MistakeWidget);
		}

		protected override void SetLetterForNotification(WordLetterView wordLetterView) =>
			HintNotificationHelper.SetLetter(LettersMapping.GetKeyByValue(wordLetterView.Index));

		protected override void SetQuestionForNotification(GameplayScrollElement scrollElement) =>
			HintNotificationHelper.SetQuestion(scrollElement.Question);

		protected override void OnExit()
		{
			base.OnExit();
			_notificationManager.CreateHelperNotification();
			HintNotificationHelper.Clear();
		}
		
		protected override void OnWin()
		{
			base.OnWin();
			_analyticsManager.SendCPEnAll();
		}
		
		protected override void IncreaseRestartCountForThisLevel()
		{
			CurrentLevelProgressDataService.CurrentLevelProgressData.CountOfLevelRestarts++;
		}
#if RT_DEV

		protected override void CheatComplete()
		{
			if (Input.GetKeyDown(KeyCode.C))
			{
				OnWin();
			}
		}

		protected override void DebugCompleteLevel()
		{
			OnWin();
		}
#endif
	}
}
