using Client.Scripts.Gameplay;

namespace Client.UI.Tutorial
{
	public class TutorialGameplayScrollElement : GameplayScrollElement
	{
		protected override void AddListener()
		{
			_wordView.OnLetterSelected += CallOnLetterSelected;
			_wordView.OnWordFilled += CallOnWordFilled;

			// _button.onClick.AddListener(Highlight);
		}
	}
}
