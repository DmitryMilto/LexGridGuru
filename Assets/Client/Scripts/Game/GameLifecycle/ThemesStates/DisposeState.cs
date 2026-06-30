using Client.GameLifecycle.Data;
using Severex.Core.GameLifecycle.Gameplay.Data;
using Severex.Core.GameLifecycle.Gameplay.States;

namespace Client.GameLifecycle
{
    public class DisposeState : ADisposeState<DisposeArgs>
    {
        public DisposeState(Scope scope) : base(scope)
        {
        }
    }
}
