using System.Collections.Generic;
using Client.Scripts.Data;
using ClientMigration.Scripts;
using NUnit.Framework;
using Severex.Core.Tools;

namespace Client.Scripts.Gameplay
{
	public class LettersMapping
	{
		public const char EMPTY_SYMBOL = '\0';
		private Dictionary<char, int> _lettersMapping;

		public LettersMapping() { }

		public LettersMapping(int countOfLetters)
		{
			_lettersMapping = new Dictionary<char, int>(countOfLetters);
		}

		public bool TryAdd(char key, int value)
		{
			var baseSymbol = KeyboardData.GetBaseSymbol(key);

			return _lettersMapping.TryAdd(baseSymbol == key ? key : baseSymbol, value);
		}

		public int GetValueByKey(char key)
		{
			var symbol = KeyboardData.GetBaseSymbol(key);
			
			if (_lettersMapping.TryGetValue(symbol == key ? key : symbol, out var value))
				return value;
			
			DDebug.LogError("[LettersMapping] Key not found in mapping: " + key);

			return -1;
		}

		public char GetKeyByValue(int lettersIndex)
		{
			foreach (var keyValuePare in _lettersMapping)
			{
				if (lettersIndex == keyValuePare.Value)
					return keyValuePare.Key;
			}

			return EMPTY_SYMBOL;
		}
	}
}
