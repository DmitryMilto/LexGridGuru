#if CHEATS
using Client.Managers;
using JetBrains.Annotations;
using Severex.Cheats;

namespace Client.Scripts.Cheats
{
	[UsedImplicitly]
	public class AdsCheats: IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly ClientAdsController _adsController;

		private const string TAB_NAME = "Ads";
		
		public AdsCheats(CheatsWindowController cheatsWindowController,
						 ClientAdsController adsController)
		{
			_cheatsWindowController = cheatsWindowController;
			_adsController = adsController;
		}
		
		public void Build()
		{
			InitAdsCheats();
		}
		
		private void InitAdsCheats()
		{
			var s = _cheatsWindowController.GetSection("Client Ads", TAB_NAME);

			s.AddToggle("Banner Enabled", toogle => _adsController.ChangeBannerActivation_Cheat(toogle),
				isOn: _adsController.IsBannerActivated_Cheat);
		}
	}
}
#endif
