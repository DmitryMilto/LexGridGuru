using System;
using System.Text;
using System.Collections.Generic;
using Client.Scripts.Analytics.Services;
using Client.Scripts.Data;
using Client.Scripts.DataManger.Services;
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
	public class GreenKeyboardLettersTutorial : ATutorial
	{
		protected readonly WindowsManager _windowsManager;
		protected readonly TutorialObjectRegistry _tutorialObjectRegistry;
		protected readonly UserDataService _userDataService;
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly TutorialOnboardingAnalytics _tutorialOnboardingAnalytics;

		private bool _continueClickButton = false;

		private const string GREEN_HEX = "#43B64F";

		private GameWindow _window;
		private TutorialStepWindow _tutorial;
		private bool _wasGameWindowOpened;
		private bool _hasGreenButtonOnLevel;
		private bool _hasCompletedWordOnLevel;
		private int _completedWordsCountOnLevelStart;
		private readonly List<List<int>> _wordRequiredProgressIds = new();

		/// <summary>
		/// Рассказать про зеленые буквы на клавиатуре
		/// Показ:
		/// - На старте первого уровня, если на уровне есть хотя бы одна проставленная буква (то есть зеленая буква/ы на клавиатуре)
		/// - Пользователь правильно завершил одно слово
		/// </summary>
		protected GreenKeyboardLettersTutorial(WindowsManager windowsManager,
											   TutorialObjectRegistry tutorialObjectRegistry,
											   UserDataService userDataService,
											   CurrentLevelProgressDataService currentLevelProgressDataService,
											   TutorialOnboardingAnalytics tutorialOnboardingAnalytics)
		{
			_windowsManager = windowsManager;
			_tutorialObjectRegistry = tutorialObjectRegistry;
			_userDataService = userDataService;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_tutorialOnboardingAnalytics = tutorialOnboardingAnalytics;
		}

		public override bool IsReadyToRun()
		{
			if (_userDataService.GreenKeyboardLettersTutorialCompleted)
				return false;

			if (!_userDataService.TutorialCompleted)
				return false;

			TryUpdateCompletedWordConditionFromProgress();

			return _hasGreenButtonOnLevel || _hasCompletedWordOnLevel;
		}

		protected override async UniTask RunInternalAsync()
		{
			await ShowTutorial();
		}

		private async UniTask ShowTutorial()
		{
			_window = _windowsManager.GetWindow<GameWindow>();
			_tutorial = _windowsManager.GetWindow<TutorialStepWindow>();
			
			if(_window == null || _tutorial == null) return;
			
			var keyboard = _tutorialObjectRegistry.Get("keyboard");
			var phrase = _tutorialObjectRegistry.Get("phrase");

			_tutorial.Initialize(DescriptionWithGreenColor());
			_tutorial.SetOneHeightFromKeyboardTop((RectTransform)_window.KeyboardView.transform);
			_tutorial.SetTwoHeightFromKeyboardTop((RectTransform)_window.KeyboardView.transform);
			_windowsManager.Open(_tutorial);

			_tutorial.Background.BringToFront(_tutorial.Canvas, (RectTransform)keyboard.transform);
			_tutorial.Background.BringToFront(_tutorial.Canvas, (RectTransform)_window.TopPanel.transform);
			_tutorial.Background.BringToFront(_tutorial.Canvas, (RectTransform)phrase.transform);
			_tutorial.Background.BringToFront(_tutorial.Canvas, (RectTransform)_tutorial.ContinueButton.transform, 2);

			_tutorial.ContinueButton.onClick.AddListener(ContinueButton);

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
				_tutorial?.ContinueButton?.onClick.RemoveListener(ContinueButton);
				_continueClickButton = false;
			}

			if (wasCanceled)
				return;

			_userDataService.GreenKeyboardLettersTutorialCompleted = true;

			_tutorial.Background.SendToBack((RectTransform)keyboard.transform);

			_tutorial.Background.SendToBack((RectTransform)_window.TopPanel.transform);
			_tutorial.Background.SendToBack((RectTransform)phrase.transform);

			_windowsManager.Close(_tutorial);

			await UniTask.Yield();
		}

		private void ContinueButton()
		{
			_continueClickButton = true;
			_tutorialOnboardingAnalytics.SendOnboardingTutorialStep6End();
		}

		private string DescriptionWithGreenColor()
		{
			var description = LockitKey.STEP_6_MODAL_TEXT.Translate();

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

		public void SetHasRightLetterOnLevel(bool hasResolvedLetterOnLevel) =>
			_hasGreenButtonOnLevel = hasResolvedLetterOnLevel;

		public void ResetCompletedWordCondition()
		{
			_hasCompletedWordOnLevel = false;
		}

		public void SetCompletedWordsCount(DefaultLevelData levelData)
		{
			_wordRequiredProgressIds.Clear();

			if (levelData.QuestionDataList != null)
			{
				foreach (var questionData in levelData.QuestionDataList)
				{
					_wordRequiredProgressIds.Add(GetRequiredProgressIds(questionData.WordData));
				}
			}

			if (levelData.Solution != null)
			{
				foreach (var row in levelData.Solution)
				{
					if (row == null) continue;

					foreach (var wordData in row)
					{
						_wordRequiredProgressIds.Add(GetRequiredProgressIds(wordData));
					}
				}
			}

			_completedWordsCountOnLevelStart = GetCompletedWordsCountFromProgress();
		}
		
		private void TryUpdateCompletedWordConditionFromProgress()
		{
			if (_wordRequiredProgressIds.Count == 0) return;

			var completedWordsCount = GetCompletedWordsCountFromProgress();

			if (completedWordsCount > _completedWordsCountOnLevelStart)
				_hasCompletedWordOnLevel = true;
		}

		private List<int> GetRequiredProgressIds(WordData wordData)
		{
			var requiredIds = new List<int>(wordData.LettersData?.Count ?? 0);
			if (wordData.LettersData == null) return requiredIds;

			foreach (var letterData in wordData.LettersData)
			{
				if (letterData.ProgressId < 0) continue;
				if (letterData.IsOpened) continue;
				requiredIds.Add(letterData.ProgressId);
			}

			return requiredIds;
		}

		private int GetCompletedWordsCountFromProgress()
		{
			var progressData = _currentLevelProgressDataService.CurrentLevelProgressData;
			if (progressData == null) return 0;

			var completedLetters = progressData.CompletedLettersIndexes;
			if (completedLetters == null) return 0;

			var count = 0;

			foreach (var wordRequiredIds in _wordRequiredProgressIds)
			{
				var isWordCompleted = true;

				foreach (var progressId in wordRequiredIds)
				{
					if (completedLetters.Contains(progressId)) continue;

					isWordCompleted = false;
					break;
				}

				if (isWordCompleted)
					count++;
			}

			return count;
		}
	}
}
