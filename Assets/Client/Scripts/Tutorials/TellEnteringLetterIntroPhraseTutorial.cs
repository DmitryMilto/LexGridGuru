using System;
using System.Collections.Generic;
using System.Text;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Windows.Tutorials;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using Severex.Tutorials;
using Severex.Tutorials.UI;
using UnityEngine;

namespace Client.Scripts.Tutorials
{
	public class TellEnteringLetterIntroPhraseTutorial : ATutorial
	{
		protected readonly WindowsManager _windowsManager;
		protected readonly TutorialObjectRegistry _tutorialObjectRegistry;
		protected readonly UserDataService _userDataService;
		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;

		private bool _waitingUsedButton = false;
		private bool _continueClickButton = false;
		private bool _isCompletedIndexGroupsBaselineInitialized;
		private readonly HashSet<int> _completedIndexGroupsOnLevelStart = new();
		private int _triggeredCompletedLetterIndex = -1;

		private const string GREEN_HEX = "#43B64F";

		/// <summary>
		/// Рассказать о возможности ввода букв во фразу
		/// Показ
		/// - Один раз на любом уровне показать тул тип после того, как игрок полностью проставит одну из букв во все доступные ячейки в ответах
		/// </summary>
		protected TellEnteringLetterIntroPhraseTutorial(WindowsManager windowsManager,
														TutorialObjectRegistry tutorialObjectRegistry,
														UserDataService userDataService,
														TutorialOnboardingAnalytics tutorialOnboardingAnalytics)
		{
			_windowsManager = windowsManager;
			_tutorialObjectRegistry = tutorialObjectRegistry;
			_userDataService = userDataService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public override bool IsReadyToRun() =>
			!_userDataService.TellEnteringLetterIntroPhraseTutorialCompleted &&
			_userDataService.TutorialCompleted && IsAllLettersWithIndexCompletedInScrollElements();

		private bool IsAllLettersWithIndexCompletedInScrollElements()
		{
			if (!_windowsManager.IsOpened<GameWindow>())
			{
				ResetLevelState();

				return false;
			}

			var currentWindow = _windowsManager.GetWindow<GameWindow>();

			if (currentWindow?.AllScrollLetterViews == null || currentWindow.AllScrollLetterViews.Count == 0)
				return false;

			if (_triggeredCompletedLetterIndex > 0)
				return true;

			var completedGroups = GetCompletedScrollIndexGroups(currentWindow);

			if (!_isCompletedIndexGroupsBaselineInitialized)
			{
				_completedIndexGroupsOnLevelStart.Clear();

				foreach (var completedGroup in completedGroups)
				{
					_completedIndexGroupsOnLevelStart.Add(completedGroup);
				}

				_isCompletedIndexGroupsBaselineInitialized = true;

				return false;
			}

			foreach (var completedGroup in completedGroups)
			{
				if (_completedIndexGroupsOnLevelStart.Contains(completedGroup))
					continue;

				_triggeredCompletedLetterIndex = completedGroup;

				return true;
			}

			return false;
		}

		private static List<int> GetCompletedScrollIndexGroups(GameWindow window)
		{
			var completedGroups = new List<int>();

			foreach (var letterGroup in window.AllScrollLetterViews)
			{
				var letterViews = letterGroup.Value;

				if (letterViews == null || letterViews.Count == 0 || letterGroup.Key == -1) continue;

				var isGroupCompleted = true;

				foreach (var letterView in letterViews)
				{
					if (letterView?.IsResolved == true) continue;

					isGroupCompleted = false;

					break;
				}

				if (isGroupCompleted)
					completedGroups.Add(letterGroup.Key);
			}

			return completedGroups;
		}

		protected override async UniTask RunInternalAsync()
		{
			var window = _windowsManager.GetWindow<GameWindow>();
			var tutorial = _windowsManager.GetWindow<TutorialStepWindow>();
			
			if(window == null || tutorial == null) return;
			var keyboard = _tutorialObjectRegistry.Get("keyboard");
			var phrase = _tutorialObjectRegistry.Get("phrase");

			TrySelectCompletedLetterInPhrase(window);

			tutorial.Initialize(DescriptionWithGreenColor());
			tutorial.SetOneHeightFromKeyboardTop((RectTransform)window.KeyboardView.transform);
			tutorial.SetTwoHeightFromKeyboardTop((RectTransform)window.KeyboardView.transform);
			_tutorialOnboardingAnalytics.SendOnboardingTutorialStep7Show();
			_windowsManager.Open(tutorial);

			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)keyboard.transform);
			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)window.TopPanel.transform);
			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)phrase.transform);
			tutorial.Background.BringToFront(tutorial.Canvas, (RectTransform)tutorial.ContinueButton.transform, 2);

			tutorial.ContinueButton.onClick.AddListener(ContinueButton);

			var destroyToken = window.GetCancellationTokenOnDestroy();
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
			{
				ResetLevelState();

				return;
			}

			_userDataService.TellEnteringLetterIntroPhraseTutorialCompleted = true;
			ResetLevelState();

			tutorial.Background.SendToBack((RectTransform)keyboard.transform);

			tutorial.Background.SendToBack((RectTransform)window.TopPanel.transform);
			tutorial.Background.SendToBack((RectTransform)phrase.transform);

			_windowsManager.Close(tutorial);

			await UniTask.Yield();
		}

		private void ContinueButton()
		{
			_continueClickButton = true;
			_tutorialOnboardingAnalytics.SendOnboardingTutorialStep7End();
		}

		private string DescriptionWithGreenColor()
		{
			var description = LockitKey.STEP_7_MODAL_TEXT.Translate();

			if (string.IsNullOrEmpty(description))
				return description;

			var builder = new StringBuilder(description.Length + 32);
			var isInsideGreenColorSpan = false;

			foreach (var symbol in description)
			{
				if (symbol == '*')
				{
					builder.Append(isInsideGreenColorSpan ? "</color>" : $"<color={GREEN_HEX}>");
					isInsideGreenColorSpan = !isInsideGreenColorSpan;

					continue;
				}

				builder.Append(symbol);
			}

			if (isInsideGreenColorSpan)
				builder.Append("</color>");

			return builder.ToString();
		}

		private void TrySelectCompletedLetterInPhrase(GameWindow window)
		{
			if (window?.AllPhraseWordsContainers == null || _triggeredCompletedLetterIndex <= 0)
				return;

			foreach (var phraseWordContainer in window.AllPhraseWordsContainers)
			{
				var letterViews = phraseWordContainer?.WordView?.LetterViews;

				if (letterViews == null || letterViews.Count == 0) continue;

				for (var i = 0; i < letterViews.Count; i++)
				{
					var letterView = letterViews[i];

					if (letterView == null || letterView.Index != _triggeredCompletedLetterIndex)
						continue;

					phraseWordContainer.WordView.SelectLetter(i);

					return;
				}
			}
		}

		private void ResetLevelState()
		{
			_isCompletedIndexGroupsBaselineInitialized = false;
			_completedIndexGroupsOnLevelStart.Clear();
			_triggeredCompletedLetterIndex = -1;
		}
	}
}
