using Client.GameLifecycle.Data;
using JetBrains.Annotations;
using Severex.Core.GameLifecycle.Gameplay;
using Severex.Core.StateMachine;
using Severex.Core.Tools;
using Severex.Core.VContainer;
using VContainer;

namespace Client.GameLifecycle
{
	[UsedImplicitly]
	public class MainGameplayStateMachine : AGameplayStateMachine<StartArgs>
	{
		[Inject] public MainGameplayContext Context;

		public override void Start(StartArgs startArgs)
		{
			Context.StartArgs = startArgs;

			base.Start(startArgs);
		}

		// @formatter:off
		protected override IBaseState GetPrepareState() => InstantiateManager.NewAndInject(() => new PrepareState(Scope));
		protected override IBaseState GetDisposeState() => InstantiateManager.NewAndInject(() => new DisposeState(Scope));
		protected override IBaseState GetGameLoopState() => InstantiateManager.NewAndInject(() => new GameLoopState(Scope));
		protected override IBaseState GetWinState() => InstantiateManager.NewAndInject(() => new WinState(Scope));
		protected override IBaseState GetLoseState() => InstantiateManager.NewAndInject(() => new LoseState(Scope));
		// @formatter:on
	}
}
