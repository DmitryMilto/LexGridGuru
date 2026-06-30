#if RT_DEV && CHEATS
using JetBrains.Annotations;
using Severex.Cheats;

namespace Severex.RateUs
{
	[UsedImplicitly]
	public class RateUsCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly RateUsModule _rateUsModule;

		private const string NAME_TAB = "Rate Us";

		public RateUsCheats(CheatsWindowController cheatsWindowController, RateUsModule rateUsModule)
		{
			_cheatsWindowController = cheatsWindowController;
			_rateUsModule = rateUsModule;
		}

		public void Build()
		{
			InitCheats();
		}

		private void InitCheats()
		{
			var s = _cheatsWindowController.GetSection(NAME_TAB, NAME_TAB);
			s.AddButton("Show Rate Us Prompt", _rateUsModule.ForceShowRateUs);
		}
	}
}
#endif
