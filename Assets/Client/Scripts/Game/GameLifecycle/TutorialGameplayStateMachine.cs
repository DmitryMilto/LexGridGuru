using Client.GameLifecycle.Data;
using Client.GameLifecycle.Tutorials;
using JetBrains.Annotations;
using Severex.Core.GameLifecycle.Gameplay;
using Severex.Core.StateMachine;
using Severex.Core.VContainer;
using VContainer;

namespace Client.GameLifecycle
{
	[UsedImplicitly]
	public class TutorialGameplayStateMachine : AGameplayStateMachine<StartArgs>
	{
		[Inject] public TutorialGameplayContext Context;

		public override void Start(StartArgs startArgs)
		{
			Context.StartArgs = startArgs;
			
			base.Start(startArgs);
		}

		// @formatter:off
		protected override IBaseState GetPrepareState() => InstantiateManager.NewAndInject(() => new PrepareStateTutorial(Scope));
		protected override IBaseState GetDisposeState() => InstantiateManager.NewAndInject(() => new DisposeStateTutorial(Scope));
		protected override IBaseState GetGameLoopState() => InstantiateManager.NewAndInject(() => new GameLoopStateTutorial(Scope));
		protected override IBaseState GetWinState() => InstantiateManager.NewAndInject(() => new WinStateTutorial(Scope));
		protected override IBaseState GetLoseState() => InstantiateManager.NewAndInject(() => new LoseStateTutorial(Scope));
		// @formatter:on
	}
}
