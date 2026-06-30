#if CHEATS && !NO_LUNAR
using JetBrains.Annotations;
using Severex.Cheats;
using LunarConsolePlugin;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class LunarConsoleGlobalCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		
		public LunarConsoleGlobalCheats(CheatsWindowController cheatsWindowController)
		{
			_cheatsWindowController = cheatsWindowController;
		}
		
		public void Build()
		{
			var s = _cheatsWindowController.GetSection("Dev", "Dev");
			s.AddButton("Open Lunar Console", LunarConsole.Show);
		}
	}
}
#endif
