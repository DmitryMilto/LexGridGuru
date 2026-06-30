#if RT_DEV && CHEATS
using Severex.Cheats;

namespace Client.Scripts.Cheats
{
	public class CrashCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;

		public CrashCheats(CheatsWindowController cheatsWindowController)
		{
			_cheatsWindowController = cheatsWindowController;
		}

		private const string TAB_NAME = "Crash";

		public void Build()
		{
			InitCheats();
		}

		private void InitCheats()
		{
			var s = _cheatsWindowController.GetSection("Crash", TAB_NAME);

			s.AddButton("Crash App", TestCrash);
		}

		private void TestCrash()
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			UnityEngine.Diagnostics.Utils.ForceCrash(UnityEngine.Diagnostics.ForcedCrashCategory.AccessViolation);

			throw new System.Exception($"[{this}] Test exception, please ignore");
#endif
		}
	}
}
#endif
