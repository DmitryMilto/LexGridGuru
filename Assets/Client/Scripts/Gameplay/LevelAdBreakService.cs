using System.Collections.Generic;
using Client.RemoteConfig;
using Client.Scripts.DataManger.Services;
using Client.Windows;
using Severex.Ads;
using Severex.Core.Windows;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.Gameplay
{
	public class LevelAdBreakService
	{
		private const int DEFAULT_COMPLETION_THRESHOLD_PERCENT = 70;

		private readonly DynamicInterstitialDelayService _dynamicInterstitialDelayService;
		private readonly WindowsManager _windowsManager;
		private IReadOnlyList<GameplayScrollElement> _scrollWordsContainers;
		private IReadOnlyList<PhraseWordViewContainer> _phraseWordsContainers;
		private int _completionThresholdPercent = DEFAULT_COMPLETION_THRESHOLD_PERCENT;
		private bool _isAdBreakFlowInProgress;
		private readonly IAdsController _adsController;

		public LevelAdBreakService(DynamicInterstitialDelayService dynamicInterstitialDelayService,
								   WindowsManager windowsManager,
								   IAdsController adsController)
		{
			_dynamicInterstitialDelayService = dynamicInterstitialDelayService;
			_windowsManager = windowsManager;
			_adsController = adsController;
			RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetchComplete;
		}

		public void ResetLevelSession(IReadOnlyList<GameplayScrollElement> scrollWordsContainers,
									  IReadOnlyList<PhraseWordViewContainer> phraseWordsContainers)
		{
			_scrollWordsContainers = scrollWordsContainers;
			_phraseWordsContainers = phraseWordsContainers;
			_isAdBreakFlowInProgress = false;
			_windowsManager.Close<AdBreakWindow>();
			RefreshSettingsFromRemote();
		}

		public void OnWordCompleted() => TryShowLevelAdBreak();

		public void OnLetterGroupCompleted() => TryShowLevelAdBreak();

		private void TryShowLevelAdBreak()
		{
			if (_scrollWordsContainers == null || _phraseWordsContainers == null) return;
			if (_isAdBreakFlowInProgress) return;
			if (IsThresholdReached()) return;
			if (!IsDelayElapsed()) return;

			if (!_adsController.IsInterstitialReady(GameConstants.AdsPlacement.LevelAdBreak)) return;
			_isAdBreakFlowInProgress = true;
			_windowsManager.Open<AdBreakWindow>().Initialize(ShowInterstitialAfterAdBreakWindowOpened);
		}

		private void ShowInterstitialAfterAdBreakWindowOpened()
		{
			_adsController.ShowInterstitial(GameConstants.AdsPlacement.LevelAdBreak, _ => FinishAdBreakFlow());
		}

		private void FinishAdBreakFlow()
		{
			_isAdBreakFlowInProgress = false;
			_windowsManager.Close<AdBreakWindow>();
		}

		private bool IsThresholdReached()
		{
			var scrollTotalLetters = 0;
			var scrollResolvedLetters = 0;
			var phraseTotalLetters = 0;
			var phraseResolvedLetters = 0;

			if (_scrollWordsContainers != null)
			{
				foreach (var scrollWordsContainer in _scrollWordsContainers)
				{
					if (scrollWordsContainer?.WordView == null) continue;

					CollectLettersProgress(scrollWordsContainer.WordView,
						ref scrollTotalLetters,
						ref scrollResolvedLetters);
				}
			}

			if (_phraseWordsContainers != null)
			{
				foreach (var phraseWordsContainer in _phraseWordsContainers)
				{
					if (phraseWordsContainer?.WordView == null) continue;

					CollectLettersProgress(phraseWordsContainer.WordView,
						ref phraseTotalLetters,
						ref phraseResolvedLetters);
				}
			}

			var isScrollThresholdReached = IsCompletionThresholdReached(scrollResolvedLetters, scrollTotalLetters);
			var isPhraseThresholdReached = IsCompletionThresholdReached(phraseResolvedLetters, phraseTotalLetters);

			return isScrollThresholdReached || isPhraseThresholdReached;
		}

		private bool IsCompletionThresholdReached(int resolvedLettersCount, int totalLettersCount)
		{
			if (totalLettersCount <= 0) return false;

			var completionPercent = resolvedLettersCount * 100f / totalLettersCount;

			return completionPercent >= _completionThresholdPercent;
		}

		private void CollectLettersProgress(WordView wordView, ref int totalLettersCount, ref int resolvedLettersCount)
		{
			foreach (var letterView in wordView.LetterViews)
			{
				if (letterView == null || letterView.IsSpecialSymbol) continue;

				totalLettersCount++;

				if (letterView.IsResolved)
					resolvedLettersCount++;
			}
		}

		private bool IsDelayElapsed()
		{
			return _dynamicInterstitialDelayService.IsDelayOnLevelElapsedFromLastInterstitialShow();
		}

		private void OnRemoteConfigFetchComplete(bool isFetched)
		{
			if (!isFetched) return;
			RefreshSettingsFromRemote();
		}

		private void RefreshSettingsFromRemote()
		{
			var configuredThreshold = RemoteConfigManager.GetInt(RemoteKey.levelAdBreakProgressThreshold);
			_completionThresholdPercent = Mathf.Clamp(configuredThreshold, 0, 100);
		}
	}
}
