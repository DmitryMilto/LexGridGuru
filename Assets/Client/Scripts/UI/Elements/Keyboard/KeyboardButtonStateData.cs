namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public enum KeyboardButtonState
	{
		Default = 0,
		Used = 1,
		Blocked = 2
	}

	public class KeyboardButtonStateData
	{
		public KeyboardButtonStateData(LetterButton letterButton)
		{
			LetterButton = letterButton;
			State = KeyboardButtonState.Default;
		}

		public LetterButton LetterButton { get; }
		public KeyboardButtonState State { get; set; }
	}
}
