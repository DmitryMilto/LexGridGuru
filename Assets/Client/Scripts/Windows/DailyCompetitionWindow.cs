using System;
using System.Collections;
using System.Collections.Generic;
using Client.Scripts.Services;
using Client.UI.Elements.TopPanels;
using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Scripts.UI.Elements.Themes;
using Severex.Core.Audio;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.UI.Elements.Tooltip;
using Severex.Core.UI.Elements.Tooltip.Data;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Screen = Severex.Core.Screen.Screen;

namespace Client.Scripts.Windows
{
	public class DailyCompetitionWindow : BaseWindowAnimatedMultiple
	{
		[SerializeField] private HorizontalOrVerticalLayoutGroup _layoutGroup;
		[SerializeField] private MainTopPanel _mainTopPanel;
		[SerializeField] private TMP_Text _titleText;
		[SerializeField] private List<DailyCompetitionTheme> _themes;
		[SerializeField] private Button _startButton;
		[SerializeField] private TMP_Text _startButtonDescription;
		
		[SerializeField] private MenuTooltip _menuTooltipPrefab;
		public MainTopPanel MainTopPanel => _mainTopPanel;
		public Button StartButton => _startButton;
		public List<DailyCompetitionTheme> ThemeViews => _themes;

		private List<DailyCompetitionService.DailyCompetitionThemeData> _themesDataList;
		private MenuTooltip _menuTooltip;
		private bool _isAnimationRequired;
		public event Action Destroyed;
		public event Action<string> OnPlaySound;
		public event Action StartHide;

		public void Initialize(List<DailyCompetitionService.DailyCompetitionThemeData> themeDataList, int nextLevel, string title, bool isAnimationRequired)
		{
			_isAnimationRequired = isAnimationRequired;
			_themesDataList = themeDataList;
			_titleText.text = title;

			if (themeDataList.Count != 4)
			{
				DDebug.LogError("themeDataList count is not equal to 4.");

				return;
			}

			for (var i = 0; i < themeDataList.Count; i++)
			{
				_themes[i].Init(themeDataList[i]);
			}

			_startButtonDescription.text = string.Format(LockitKey.LEVEL_N.Translate(), nextLevel);

			if (isAnimationRequired)
				PrepareForAnimation(themeDataList);
		}

		private void ShowTooltip(KitTooltipDynamicData<KitTooltipLocalizedTextContent> data)
		{
			if (_menuTooltip == null) InstantiateKitTooltip();
			_menuTooltip.ShowAsync(data, _canvas.GetCancellationTokenOnDestroy()).Forget();
			_menuTooltip.InitClose();
		}

		private void InstantiateKitTooltip()
		{
			_menuTooltip = Instantiate(_menuTooltipPrefab, transform);
			_menuTooltip.OnPlayClickSound += PlaySoundHandler;
		}

		private void PlaySoundHandler() => OnPlaySound?.Invoke(AudioKeys.click);

		private void OnDestroy()
		{
			OnPlaySound = null;
			_startButton.onClick.RemoveAllListeners();
			Destroyed?.Invoke();
			Destroyed = null;
			StartHide = null;
		}

		public override Sequence Show()
		{
			var sequence = DOTween.Sequence();
			sequence.Append(base.Show());

			return sequence;
		}

		public override void OnStartHide()
		{
			StartHide?.Invoke();
			base.OnStartHide();
		}

		public override void OnShowed()
		{
			base.OnShowed();
			AnimateAfterShow().Forget();
		}

		private async UniTask AnimateAfterShow()
		{
			if (!_isAnimationRequired) return;

			try
			{
				var animationSequence = AnimateCompleteLevel();

				if (animationSequence != null)
				{
					await animationSequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
						this.GetCancellationTokenOnDestroy());
				}

				await UniTask.Delay(TimeSpan.FromSeconds(0.5f),
					cancellationToken: this.GetCancellationTokenOnDestroy());

				await UniTask.Delay(TimeSpan.FromSeconds(0.5f),
					cancellationToken: this.GetCancellationTokenOnDestroy());

				var leaderboard = MainTopPanel.LeaderboardPanel.ShowAsync();

				await UniTask.WhenAll(leaderboard);
			}
			catch (OperationCanceledException)
			{
				DDebug.Log($"[DailyCompetitionWindow] AnimateAfterShow cancelled");
			}
		}

		private Sequence AnimateCompleteLevel()
		{
			DailyCompetitionService.DailyCompetitionThemeData activeThemeData;
			int activeThemeIndex;

			(activeThemeData, activeThemeIndex) = GetCurrentActiveThemeDataAndIndex();

			if (activeThemeIndex == -1)
			{
				DDebug.Log("[DailyCompetitionWindow] No active theme found");

				return DOTween.Sequence();
			}

			return activeThemeData.CurrentLevelInTheme == 0
					   ? AnimateCompleteThemeAnimation(ThemeViews, activeThemeIndex, _themesDataList)
					   : AnimateCompleteLevelAnimation(activeThemeData, activeThemeIndex);
		}

		private Sequence AnimateCompleteThemeAnimation(List<DailyCompetitionTheme> themeViews,
													   int activeThemeIndex,
													   List<DailyCompetitionService.DailyCompetitionThemeData>
														   themeDataList)
		{
			const float intervalBetweenSequences = 0.5f;
			var sequence = DOTween.Sequence();
			var currentTheme = themeViews[activeThemeIndex];

			var previousThemeIndex = activeThemeIndex - 1;

			if (previousThemeIndex < 0)
			{
				return sequence;
			}

			var previousTheme = previousThemeIndex >= 0 ? themeViews[previousThemeIndex] : null;
			var previousThemeData = previousThemeIndex >= 0 ? themeDataList[previousThemeIndex] : default;

			sequence.Append(previousTheme?.AnimateCompleteLevelAsync(previousThemeData.LevelsCount - 1));
			sequence.AppendCallback(() => OnPlaySound?.Invoke(AudioKeys.goal));
			sequence.AppendInterval(intervalBetweenSequences);
			sequence.Append(CompletePrevTheme());
			sequence.AppendCallback(() => OnPlaySound?.Invoke(AudioKeys.finish));
			sequence.AppendInterval(intervalBetweenSequences);
			sequence.Append(EnableCurrentTheme());

			Sequence EnableCurrentTheme() => currentTheme?.AnimateActivateTheme();
			Sequence CompletePrevTheme() => previousTheme?.AnimateCompleteTheme();

			return sequence;
		}

		private Sequence AnimateCompleteLevelAnimation(DailyCompetitionService.DailyCompetitionThemeData
														   activeThemeData, int activeThemeIndex)
		{
			var currentActiveTheme = _themes[activeThemeIndex];
			currentActiveTheme.OnPlaySound += PlaySoundHandler;

			return currentActiveTheme.AnimateCompleteLevelAsync(activeThemeData.CurrentLevelInTheme - 1);

			void PlaySoundHandler() => OnPlaySound?.Invoke(AudioKeys.goal);
		}

		private void PrepareForAnimation(List<DailyCompetitionService.DailyCompetitionThemeData> themeDataList)
		{
			DailyCompetitionService.DailyCompetitionThemeData activeThemeData;
			int activeThemeIndex;

			(activeThemeData, activeThemeIndex) = GetCurrentActiveThemeDataAndIndex();

			if (activeThemeData.CurrentLevelInTheme == 0)
				PrepareForCompleteThemeAnimation(ThemeViews, activeThemeIndex, themeDataList);
			else
				PrepareForCompleteLevelAnimation(_themes[activeThemeIndex], activeThemeData);
		}

		private void PrepareForCompleteThemeAnimation(List<DailyCompetitionTheme> themeViews,
													  int activeThemeIndex,
													  List<DailyCompetitionService.DailyCompetitionThemeData>
														  themeDataList)
		{
			var currentTheme = themeViews[activeThemeIndex];
			var currentThemeData = themeDataList[activeThemeIndex];

			var previousThemeIndex = activeThemeIndex - 1;
			var previousTheme = previousThemeIndex >= 0 ? themeViews[previousThemeIndex] : null;
			var previousThemeData = previousThemeIndex >= 0 ? themeDataList[previousThemeIndex] : default;

			currentThemeData.Status = DailyCompetitionService.ThemeStatus.Closed;
			currentTheme.SetClosed();

			previousThemeData.Status = DailyCompetitionService.ThemeStatus.Active;
			previousThemeData.CurrentLevelInTheme = previousThemeData.LevelsCount - 1;
			if (previousTheme != null) previousTheme.Init(previousThemeData);
		}

		private void PrepareForCompleteLevelAnimation(DailyCompetitionTheme themeForAnimation,
													  DailyCompetitionService.DailyCompetitionThemeData themeData)
		{
			themeData.CurrentLevelInTheme -= 1;
			themeForAnimation.Init(themeData);
		}

		private (DailyCompetitionService.DailyCompetitionThemeData, int) GetCurrentActiveThemeDataAndIndex()
		{
			for (var i = 0; i < _themesDataList.Count; i++)
			{
				if (_themesDataList[i].Status == DailyCompetitionService.ThemeStatus.Active)
					return (_themesDataList[i], i);
			}

			return (default, -1);
		}

		private void Awake()
		{
			_layoutGroup.padding = Screen.IsTablet() ? new RectOffset(150, 150, 0, 48) : new RectOffset(75, 75, 0, 48);
		}
	}
}
