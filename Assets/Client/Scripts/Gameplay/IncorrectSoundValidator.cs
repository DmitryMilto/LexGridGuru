using System.Collections.Generic;

namespace Client.Scripts.Gameplay
{
	public class IncorrectSoundValidator
	{
		private Dictionary<int, bool> _incorrectSoundTracker;
		
		public void Init(int countOfWords)
		{
			_incorrectSoundTracker = new Dictionary<int, bool>(countOfWords);
		}
		
		
		public bool ShouldPlayIncorrectSound(int wordIndex)
		{
			if (!_incorrectSoundTracker.ContainsKey(wordIndex))
			{
				_incorrectSoundTracker[wordIndex] = true;
				return true;
			}

			if (_incorrectSoundTracker[wordIndex])
			{
				return false;
			}
			else
			{
				_incorrectSoundTracker[wordIndex] = true;
				return true;
			}
		}
		
		public void DeletedLetterInWord(int wordIndex)
		{
			if (_incorrectSoundTracker.ContainsKey(wordIndex))
			{
				_incorrectSoundTracker[wordIndex] = false;
			}
		}
	}
}
