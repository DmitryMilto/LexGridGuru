using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics.Services;
using Severex.Core.Lives;
using Severex.Core.Purchasing.API;
using Severex.Modules.Base;

namespace Client.Loading
{
	[UsedImplicitly]
	public class TimeLivesAnalyticsLoadingStage : ALoadingStage
	{
		private readonly LivesController _livesController;
		private readonly GameEconomyAnalytics _gameEconomyAnalytics;
		private int _lastVisibleLives;
		private int _lastPositiveDelta;

		// Must subscribe before core InitializeLivesLoadingStage (AfterGdprAccepted = 1600).
		public override int Priority => LoadingPriorities.AfterGdprAccepted - 2;

		public TimeLivesAnalyticsLoadingStage(LivesController livesController, GameEconomyAnalytics gameEconomyAnalytics)
		{
			_livesController = livesController;
			_gameEconomyAnalytics = gameEconomyAnalytics;
		}

		public override UniTask LoadAsync(CancellationToken token)
		{
			_lastVisibleLives = _livesController.Count;
			_livesController.VisibleValueChanged += OnVisibleLivesChanged;
			_livesController.OnRestore += OnRestoreByTimer;

			return UniTask.CompletedTask;
		}

		private void OnVisibleLivesChanged(int livesCount)
		{
			var delta = livesCount - _lastVisibleLives;
			_lastPositiveDelta = delta > 0 ? delta : 0;
			_lastVisibleLives = livesCount;
		}

		private void OnRestoreByTimer()
		{
			var amount = _lastPositiveDelta > 0 ? _lastPositiveDelta : 1;
			if (amount <= 0) return;

			var source = new BuyProductSource("time_lives", GameConstants.Analytics.Params.Live, amount,
				GameConstants.Analytics.Params.UnitKey);
			_gameEconomyAnalytics.SendSSValueGet(GameConstants.Analytics.PlacementNames.MainScreen, source);

			_lastPositiveDelta = 0;
		}
	}
}
