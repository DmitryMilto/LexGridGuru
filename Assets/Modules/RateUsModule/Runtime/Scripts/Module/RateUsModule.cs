using System;
using JetBrains.Annotations;
using Severex.Core.DataModel;
using Severex.Modules.Base;
using Severex.Core.Tools;
using Severex.RateUs.Analytics;

#if UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.Review;
using Cysharp.Threading.Tasks;
#elif UNITY_IOS
using DG.Tweening;
#endif

namespace Severex.RateUs
{
    [UsedImplicitly]
    public class RateUsModule : IModule
    {
        public string ModuleName => "RateUsModule";
        
        private readonly LevelsProvider _levelsProvider;
        private readonly ILevelsCompletedDataProvider _clientDataProvider;
		private readonly RateUsDataModel _dataModel;
		private readonly RateUsAnalytics _analytics;
		
#if UNITY_ANDROID && !UNITY_EDITOR
		private readonly ReviewManager _reviewManager;
#endif

		public RateUsModule(LevelsProvider levelsProvider, ILevelsCompletedDataProvider clientDataProvider,
							RateUsDataModel dataModel, RateUsAnalytics analytics)
		{
			_levelsProvider = levelsProvider;
			_clientDataProvider = clientDataProvider;
			_dataModel = dataModel;
			_analytics = analytics;

#if UNITY_ANDROID && !UNITY_EDITOR
			_reviewManager = new ReviewManager();
#endif
		}

		public bool TryShowRateUs(Action onComplete)
        {
            var isTimeForRateDialog = IsTimeForRateDialog();
            if (!isTimeForRateDialog)
            {
                return false;
            }
            
#if UNITY_EDITOR
			ShowEditorReview(onComplete);
#elif UNITY_ANDROID
            ShowNativeAndroidReview(onComplete);
#elif UNITY_IOS
            ShowNativeIOSReview(onComplete);
#endif
            return true;
        }
        
        public bool IsTimeForRateDialog()
        {
			if (!NetworkConnectionChecker.IsConnected)
			{
				DDebug.Log("[RateUs] No internet connection");
				return false;
			}

            var rateUsLevel = _levelsProvider.LevelForRateUs;
            var completedLevelsCount = _clientDataProvider.LevelsCompleted;
            var repeatInterval = _levelsProvider.RepeatInterval;
			
            if (completedLevelsCount < rateUsLevel)
            {
                DDebug.Log($"[RateUs] Not enough levels completed: {completedLevelsCount} < {rateUsLevel}");
                return false;
            }

            if (completedLevelsCount == rateUsLevel)
            {
                DDebug.Log($"[RateUs] First time rate us at level: {completedLevelsCount}");
                return true;
            }

            if (repeatInterval > 0 && completedLevelsCount > rateUsLevel)
            {
                if ((completedLevelsCount - rateUsLevel) % repeatInterval == 0)
                {
                    DDebug.Log($"[RateUs] Repeat interval match at level: {completedLevelsCount}");
                    return true;
                }
                else
                {
                    DDebug.Log($"[RateUs] Not a repeat interval: {completedLevelsCount}");
                    return false;
                }
            }

            DDebug.Log($"[RateUs] No rate us condition met at level: {completedLevelsCount}");
            return false;
        }

#if RT_DEV && CHEATS
		public void ForceShowRateUs()
		{
#if UNITY_EDITOR
			ShowEditorReview(null);
#elif UNITY_ANDROID
            ShowNativeAndroidReview(null);
#elif UNITY_IOS
            ShowNativeIOSReview(null);
#endif
		}
#endif
		
#if UNITY_EDITOR
		private void ShowEditorReview(Action onComplete)
		{
			DDebug.Log("[RateUs] Editor mode - simulating rate us window");
			_analytics.SendRateUsShow();
			_analytics.SendRateUsAction("next_time");
			onComplete?.Invoke();
		}
#elif UNITY_ANDROID
		private async UniTaskVoid ShowNativeAndroidReview(Action onComplete)
		{
			var requestFlowOperation = _reviewManager.RequestReviewFlow();
			await requestFlowOperation;

			if (requestFlowOperation.Error == ReviewErrorCode.NoError)
			{
				var launchResultOperation = _reviewManager.LaunchReviewFlow(requestFlowOperation.GetResult());
				await launchResultOperation;
				
				if (launchResultOperation.Error != ReviewErrorCode.NoError)
				{
					DDebug.LogWarning($"[RateUs] LaunchReviewFlow error: {launchResultOperation.Error}");
				}
				else
				{
					DDebug.Log("[RateUs] LaunchReviewFlow completed successfully");
				}
			}

			onComplete?.Invoke();
		}
#elif UNITY_IOS
		private void ShowNativeIOSReview(Action onComplete)
		{
			if (UnityEngine.iOS.Device.RequestStoreReview())
			{
				_dataModel.RateUsSubmitted = true;
				_analytics.SendRateUsAction("rate");

				DG.Tweening.DOTween.Sequence()
				  .AppendInterval(1f)
				  .AppendCallback(() => onComplete?.Invoke());
			}
			else
			{
				onComplete?.Invoke();
			}
		}
#endif
    }
}