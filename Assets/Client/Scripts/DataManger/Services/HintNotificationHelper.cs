namespace Client.Scripts.DataManger.Services
{
	public class HintNotificationHelper
	{
		public string Question { get; private set; }
		public char Letter { get; private set; }

		public void SetLetter(char letter) => Letter = letter;
		public void SetQuestion(string question) => Question = question;

		public void Clear()
		{
			Question = null;
			Letter = '\0';
		}

		public bool HasEmptyFields()
		{
			return string.IsNullOrEmpty(Question) || Letter == '\0';
		}
	}
}
