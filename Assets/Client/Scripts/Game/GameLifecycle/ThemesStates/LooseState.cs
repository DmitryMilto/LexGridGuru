using System;
using Client.GameLifecycle.Data;
using Client.Windows;
using Severex.Analytics.Services;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;
using VContainer;

namespace Client.GameLifecycle
{
    public class LoseState : ALoseState<LoseArgs>
    {
        private LoseWindow _looseWindow;
        [Inject] public GameEconomyAnalytics GameEconomyAnalytics;
        [Inject] public MainGameplayStateMachine StateMachine;

        public LoseState(Scope scope) : base(scope)
        {
        }

        // protected override void ShowLooseWindow(LoseArgs payload)
        // {
        //     var livesRestorePrice = GetLivesRestorePrice();
        //     var isEnoughCoins = Currencies.CanUse(CurrencyType.Coin, livesRestorePrice);
        //     _looseWindow = WindowsManager.Open<LoseWindow>();
        //     _looseWindow.Initialize(livesRestorePrice, isEnoughCoins);
        //
        //     _looseWindow.BuyCoinsButton.onClick.AddListener(OnClickBuyByCoins);
        //     _looseWindow.RewardButton.onClick.AddListener(OnRewardBtnClick);
        //     _looseWindow.OnClose += () =>
        //     {
        //         OnResultLooseWindow(LooseWindow.CallbackType.Restart);
        //         _looseWindow?.BuyCoinsButton?.onClick.RemoveListener(OnClickBuyByCoins);
        //         _looseWindow?.RewardButton?.onClick.RemoveListener(OnRewardBtnClick);
        //     };
        // }

        // protected virtual void OnResultLooseWindow(LooseWindow.CallbackType result)
        // {
        //     var productSources = new BuyProductSource(nameof(CurrencyType.Life), nameof(CurrencyType.Life),
        //         currency: "unit");
        //     switch (result)
        //     {
        //         case LooseWindow.CallbackType.RestoreOneLife:
        //             productSources.Amount = 1;
        //             GameEconomyAnalytics.SendSSValueGet("loose_screen", productSources);
        //
        //             Scope.StateMachine.Enter(typeof(AGameLoopState<>), new GameLoopArgs
        //             {
        //                 ContinueGame = true,
        //                 LivesCount = 1
        //             });
        //             break;
        //         case LooseWindow.CallbackType.RestoreAllLives:
        //             productSources.Amount = GameConstants.Lives.MaxCount;
        //             GameEconomyAnalytics.SendSSValueGet("loose_screen", productSources);
        //
        //             StateMachine.Enter(typeof(AGameLoopState<>), new GameLoopArgs
        //             {
        //                 ContinueGame = true,
        //                 LivesCount = GameConstants.Lives.MaxCount,
        //                 RestoreLive = true
        //             });
        //             break;
        //         case LooseWindow.CallbackType.Restart:
        //             if (LivesController.IsActivate)
        //             {
        //                 LivesController.HasLiveOnDeposit = true;
        //                 LivesController.UpdateVisible();
        //             }
        //
        //             StateMachine.Enter(typeof(APrepareState<>), new StartArgs
        //             {
        //                 IsForceNewGame = true,
        //                 LevelId = StateMachine.StartArgs.LevelId
        //             });
        //             break;
        //         case LooseWindow.CallbackType.Menu:
        //             if (LivesController.IsActivate)
        //             {
        //                 LivesController.HasLiveOnDeposit = false;
        //                 LivesController.UpdateVisible();
        //             }
        //
        //             StateMachine.Enter(typeof(ALeaveState<>), new LeaveArgs());
        //             break;
        //         default:
        //             throw new ArgumentOutOfRangeException(nameof(result), result, null);
        //     }
        // }

        // private void OnClickBuyByCoins()
        // {
        //     var price = GetLivesRestorePrice();
        //
        //     if (!Currencies.CanUse(CurrencyType.Coin, price))
        //     {
        //         WindowsManager.Open<NotEnoughCoinsWindow>().Initialize(
        //             Severex.Core.GameConstants.AdsPlacement.OutOfLives, null,
        //             OnClickBuyByCoins, price);
        //         return;
        //     }
        //
        //     Currencies.Use(CurrencyType.Coin, price);
        //     var productSink
        //         = new BuyProductSink(nameof(CurrencyType.Life), nameof(CurrencyType.Life))
        //         {
        //             Amount = price,
        //             Currency = "unit"
        //         };
        //     GameEconomyAnalytics.SendSSValueSpend("loose_screen", productSink);
        //
        //     _looseWindow.BlockInput();
        //
        //     OnCompleted(LoseWindow.CallbackType.RestoreOneLife);
        // }

        // private void OnRewardBtnClick()
        // {
        //     _looseWindow.BlockInput();
        //
        //     AdsManager.ShowRewardedOrInter(Severex.Core.GameConstants.AdsPlacement.OutOfLives, result =>
        //     {
        //         _looseWindow.UnblockInput();
        //         if (result == RewardResult.Finished) OnCompleted(LoseWindow.CallbackType.RestoreAllLives);
        //     });
        // }

        // private void OnCompleted(LooseWindow.CallbackType callbackType)
        // {
        //     WindowsManager.Close(_looseWindow).OnComplete(() => { OnResultLooseWindow(callbackType); });
        // }

        // private int GetLivesRestorePrice()
        // {
        //     return RemoteConfigManager.GetInt(RemoteKey.lives_restore_price);
        // }

		protected override void ShowLoseWindow(LoseArgs payload)
		{
			throw new NotImplementedException();
		}
	}
}