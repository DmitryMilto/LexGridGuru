#if CHEATS
using JetBrains.Annotations;
using Severex.Cheats;
using Severex.Core.Lives;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class LivesCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly LivesController _livesController;

		private const string TAB_NAME = "Lives";

		public LivesCheats(CheatsWindowController cheatsWindowController, LivesController livesController)
		{
			_cheatsWindowController = cheatsWindowController;
			_livesController = livesController;
		}

		public void Build()
		{
			var section = _cheatsWindowController.GetSection("Lives", TAB_NAME);
			section.AddDynamicLabel(() => $"Lives: {_livesController.Count}/{_livesController.MaxLives}");
			section.AddLineBreaker();

			section.AddButton("-1 life", RemoveOneLife);
			section.AddButton("Remove all lives", RemoveAllLives);
			section.AddLineBreaker();
			section.AddButton("+1 life", AddOneLife);
			section.AddButton("Add all lives", AddAllLives);
		}

		private void RemoveOneLife()
		{
			_livesController.TryUse(1);
		}

		private void RemoveAllLives()
		{
			if (_livesController.Count <= 0) return;
			_livesController.TryUse(_livesController.Count);
		}

		private void AddOneLife()
		{
			_livesController.Add(1);
		}

		private void AddAllLives()
		{
			var countToAdd = _livesController.MaxLives - _livesController.Count;
			if (countToAdd <= 0) return;
			_livesController.Add(countToAdd);
		}
	}
}
#endif
