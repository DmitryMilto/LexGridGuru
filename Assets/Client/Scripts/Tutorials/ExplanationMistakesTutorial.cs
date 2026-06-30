using System;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Windows.Tutorials;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using Severex.Tutorials;
using Severex.Tutorials.UI;
using UnityEngine;

namespace Client.Scripts.Tutorials
{
	[UsedImplicitly]
	public class ExplanationMistakesTutorial : ATutorial
	{
		protected readonly WindowsManager _windowsManager;
		protected readonly UserDataService _userDataService;
		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;

		private GameWindow _window;
		private bool _continueClickButton = false;

		protected ExplanationMistakesTutorial(WindowsManager windowsManager,
											  UserDataService userDataService,
											  TutorialOnboardingAnalytics tutorialOnboardingAnalytics)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public override bool IsReadyToRun() =>
			!_userDataService.ExplanationMistakesTutorialCompleted &&
			_userDataService.TutorialCompleted &&
			IsVisibleMistakes();

		private bool IsVisibleMistakes()
		{
			if (!_windowsManager.IsOpened<GameWindow>()) return false;
			_window = _windowsManager.GetWindow<GameWindow>();

			return _window.TopPanel?.MistakeWidget?.gameObject.activeSelf ?? false;
		}

		protected override async UniTask RunInternalAsync()
		{
			_window = _windowsManager.GetWindow<GameWindow>();
			var tutorial = _windowsManager.GetWindow<TutorialMistakesWindow>();
			if(_window == null || tutorial == null) return;

			tutorial.Initialize(LockitKey.MISTAKES_TUTORIAL.Translate());
			_windowsManager.Open(tutorial);
			
			tutorial.ContinueButton.onClick.AddListener(ContinueButton);

			var destroyToken = _window.GetCancellationTokenOnDestroy();
			var wasCanceled = false;

			try
			{
				await UniTask.WaitUntil(() => _continueClickButton, cancellationToken: destroyToken);
			}
			catch (OperationCanceledException) when (destroyToken.IsCancellationRequested)
			{
				wasCanceled = true;
			}
			finally
			{
				tutorial?.ContinueButton?.onClick.RemoveListener(ContinueButton);
				_continueClickButton = false;
			}

			if (wasCanceled)
				return;

			_userDataService.ExplanationMistakesTutorialCompleted = true;

			_windowsManager.Close(tutorial);

			await UniTask.Yield();
		}

		private void ContinueButton()
		{
			_continueClickButton = true;
			_tutorialOnboardingAnalytics.SendOnboardingTutorialStep9End();
		}
	}
}
