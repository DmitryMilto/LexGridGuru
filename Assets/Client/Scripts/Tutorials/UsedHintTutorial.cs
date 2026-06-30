using System;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows.Tutorials;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using Severex.Tutorials;
using UnityEngine;

namespace Client.Scripts.Tutorials
{
	[UsedImplicitly]
	public class UsedHintTutorial : ATutorial
	{
		protected readonly WindowsManager _windowsManager;
		protected readonly UserDataService _userDataService;
		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;

		private GameWindow _window;
		private bool _continueClickButton = false;

		protected UsedHintTutorial(WindowsManager windowsManager,
								   UserDataService userDataService,
								   TutorialOnboardingAnalytics tutorialOnboardingAnalytics)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public override bool IsReadyToRun() =>
			!_userDataService.UsedHintTutorialCompleted &&
			_userDataService.TutorialCompleted &&
			IsVisibleHint();

		private bool IsVisibleHint()
		{
			if (!_windowsManager.IsOpened<GameWindow>()) return false;
			_window = _windowsManager.GetWindow<GameWindow>();

			return _window?.HintButton?.gameObject.activeSelf ?? false;
		}

		protected override async UniTask RunInternalAsync()
		{
			_window = _windowsManager.GetWindow<GameWindow>();
			var tutorial = _windowsManager.GetWindow<TutorialStepWindow>();

			if (_window == null || tutorial == null) return;
			
			tutorial.Initialize(LockitKey.STEP_8_MODAL_TEXT.Translate());
			tutorial.SetOneHeightFromKeyboardTop((RectTransform)_window.KeyboardView.transform);
			tutorial.SetThreeHeightFromKeyboardBottom();
			_windowsManager.Open(tutorial);

			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)_window.HintButton.transform, 2);
			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)tutorial.ContinueButton.transform);
			
			_window.HintButton.onClick.AddListener(ContinueButton);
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
				_window?.HintButton?.onClick.RemoveListener(ContinueButton);
				tutorial?.ContinueButton?.onClick.RemoveListener(ContinueButton);
				_continueClickButton = false;
			}

			if (wasCanceled)
				return;

			_userDataService.UsedHintTutorialCompleted = true;

			tutorial.Background.SendToBack((RectTransform)_window.HintButton.transform);

			_windowsManager.Close(tutorial);

			await UniTask.Yield();
		}

		private void ContinueButton()
		{
			_continueClickButton = true;
			_tutorialOnboardingAnalytics.SendOnboardingTutorialStep8End();
		}
	}
}
