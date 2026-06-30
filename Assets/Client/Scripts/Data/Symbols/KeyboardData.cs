using System.Collections.Generic;
using Client.Localizations;
using Severex.Core.Localizations;

namespace ClientMigration.Scripts
{
	public static class KeyboardData
	{
		public const char CENTER_SYMBOL = '-';

		public static readonly Dictionary<char, object> SPECIAL_SYMBOLS_DICT = new Dictionary<char, object>
		{
			{ '`', default },
			{ '’', default },
			{ ',', default },
			{ ':', default },
			{ '-', default },
			{ '\'', default }
		};

		public static readonly Dictionary<SystemLanguageSeverex, List<KeyboardType>> LANGUAGES_KEYBOARD_TYPE_MAPPING =
			new()
			{
				{
					SystemLanguageSeverex.French,
					new List<KeyboardType>()
					{
						KeyboardType.Azerty,
						KeyboardType.Qwerty,
						KeyboardType.Qwertz,
					}
				},
				{
					SystemLanguageSeverex.German,
					new List<KeyboardType>()
					{
						KeyboardType.Qwertz,
						KeyboardType.Qwerty,
						KeyboardType.Azerty,
					}
				},

				{
					SystemLanguageSeverex.Polish,
					new List<KeyboardType>()
					{
						KeyboardType.Qwerty,
						KeyboardType.Azerty,
						KeyboardType.Qwertz,
					}
				}
			};

		public static List<List<KeyboardLetterData>> GetKeyboardSymbols(string locale, KeyboardType? type = null)
		{
			var keyboardType = type ?? KeyboardType.Qwerty;

			switch (locale)
			{
				case "es":
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>
						{
							new("q"), new("w"),
							new("e", new List<string> { "e", "é" }),
							new("r"), new("t"), new("y"),
							new("u", new List<string> { "u", "ú" }),
							new("ü"),
							new("i", new List<string> { "i", "í" }),
							new("o", new List<string> { "o", "ó" }),
							new("p"),
						},
						new List<KeyboardLetterData>
						{
							new("a", new List<string> { "a", "á" }),
							new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("z"), new("x"), new("c"), new("v"), new("b"), new("n"), new("ñ"), new("m")
						}
					};
				case "ru":
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>
						{
							new("й"), new("ц"), new("у"), new("к"),
							new("е", new List<string> { "е", "ё" }),
							new("н"), new("г"), new("ш"), new("щ"), new("з"), new("х"),
						},
						new List<KeyboardLetterData>
						{
							new("ф"), new("ы"), new("в"), new("а"), new("п"), new("р"), new("о"), new("л"), new("д"),
							new("ж"), new("э")
						},
						new List<KeyboardLetterData>
						{
							new("я"), new("ч"), new("с"), new("м"), new("и"), new("т"),
							new("ь", new List<string> { "ь", "ъ" }),
							new("б"), new("ю"),
						}
					};
				case "fr":
					return GetFrenchKeyBoardByType(keyboardType);
				case "de":
					return GetGermanKeyBoardByType(keyboardType);
				case "pl":
					return GetPolishKeyBoardByType(keyboardType);
				default:
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"), new("y"), new("u"), new("i"), new("o"),
							new("p"),
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("z"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m"),
						}
					};
			}
		}

		private static List<List<KeyboardLetterData>> GetFrenchKeyBoardByType(KeyboardType type)
		{
			var extraSymbolsRow = new List<KeyboardLetterData>
			{
				new("â"), new("é"), new("è"), new("ê"), new("û"), new("ù"), new("î"), new("ï"), new("ô"), new("ç")
			};

			switch (type)
			{
				case KeyboardType.Azerty:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("a"), new("z"), new("e"), new("r"), new("t"),
							new("y"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("q"), new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"),
							new("l"), new("m")
						},
						new List<KeyboardLetterData>
						{
							new("w"), new("x"), new("c"), new("v"), new("b"), new("n")
						}
					};

				case KeyboardType.Qwertz:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"),
							new("z"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"),
							new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("y"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m"),
						}
					};

				case KeyboardType.Qwerty:
				default:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"),
							new("y"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"),
							new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("z"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m"),
						}
					};
			}
		}

		private static List<List<KeyboardLetterData>> GetGermanKeyBoardByType(KeyboardType type)
		{
			switch (type)
			{
				case KeyboardType.Azerty:
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>()
						{
							new("a"), new("z"), new("e"), new("r"), new("t"), new("y"), new("u"), new("i"), new("o"),
							new("p"), new("ü")
						},
						new List<KeyboardLetterData>()
						{
							new("q"), new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"), new("l"),
							new("ö"), new("ä")
						},
						new List<KeyboardLetterData>()
							{ new("w"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m") }
					};
				case KeyboardType.Qwertz:
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>()
						{
							new("q"), new("w"), new("e"), new("r"), new("t"), new("z"), new("u"), new("i"), new("o"),
							new("p"), new("ü")
						},
						new List<KeyboardLetterData>()
						{
							new("a"), new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"), new("l"),
							new("ö"), new("ä")
						},
						new List<KeyboardLetterData>()
							{ new("y"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m") }
					};
				case KeyboardType.Qwerty:
				default:
					return new List<List<KeyboardLetterData>>
					{
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"), new("y"), new("u"), new("i"), new("o"),
							new("p"), new("ü")
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"), new("h"), new("j"), new("k"), new("l"),
							new("ö"), new("ä")
						},
						new List<KeyboardLetterData>
							{ new("z"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m") }
					};
			}
		}

		private static List<List<KeyboardLetterData>> GetPolishKeyBoardByType(KeyboardType type)
		{
			var extraSymbolsRow = new List<KeyboardLetterData>
			{
				new("ą"), new("ę"), new("ć"), new("ł"), new("ń"), new("ó"), new("ś"), new("ż"), new("ź")
			};

			switch (type)
			{
				case KeyboardType.Azerty:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("a"), new("z"), new("e"), new("r"), new("t"),
							new("y"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("q"), new("s"), new("d"), new("f"), new("g"),
							new("h"), new("j"), new("k"), new("l"), new("m")
						},
						new List<KeyboardLetterData>
						{
							new("w"), new("x"), new("c"), new("v"), new("b"), new("n")
						}
					};

				case KeyboardType.Qwertz:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"),
							new("z"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"),
							new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("y"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m")
						}
					};

				case KeyboardType.Qwerty:
				default:
					return new List<List<KeyboardLetterData>>
					{
						extraSymbolsRow,
						new List<KeyboardLetterData>
						{
							new("q"), new("w"), new("e"), new("r"), new("t"),
							new("y"), new("u"), new("i"), new("o"), new("p")
						},
						new List<KeyboardLetterData>
						{
							new("a"), new("s"), new("d"), new("f"), new("g"),
							new("h"), new("j"), new("k"), new("l")
						},
						new List<KeyboardLetterData>
						{
							new("z"), new("x"), new("c"), new("v"), new("b"), new("n"), new("m")
						}
					};
			}
		}

		public static char GetBaseSymbol(char symbol)
		{
			var locale = AppLocalization.CurrentLanguage;

			var baseSymbols = locale switch
			{
				SystemLanguageSeverex.Spanish => SymbolsConstants.INTERCHANGEABLE_SYMBOL_ES,
				SystemLanguageSeverex.Russian => SymbolsConstants.INTERCHANGEABLE_SYMBOL_RU,
				_ => null
			};

			if (baseSymbols != null && baseSymbols.TryGetValue(symbol, out var baseSymbol))
				return baseSymbol;

			return symbol;
		}

		public static bool IsSymbolInterchangeable(char symbol)
		{
			var locale = AppLocalization.CurrentLanguage;

			var isInterchangeable = locale switch
			{
				SystemLanguageSeverex.Spanish => CheckContainsInValuesAndKeys(
					SymbolsConstants.INTERCHANGEABLE_SYMBOL_ES, symbol),
				SystemLanguageSeverex.Russian => CheckContainsInValuesAndKeys(
					SymbolsConstants.INTERCHANGEABLE_SYMBOL_RU, symbol),
				_ => false
			};

			return isInterchangeable;

			bool CheckContainsInValuesAndKeys(Dictionary<char, char> symbols, char currentSymbol)
			{
				return symbols.ContainsKey(currentSymbol) || symbols.ContainsValue(currentSymbol);
			}
		}

		public static bool AreSymbolsEqual(char symbol1, char symbol2) =>
			GetBaseSymbol(symbol1) == GetBaseSymbol(symbol2);

		public static string ToUpperCase(string word)
		{
			return word.ToUpper();
		}

		public static bool LanguageHasDifferentKeyboardTypes(SystemLanguageSeverex currentLanguage) =>
			LANGUAGES_KEYBOARD_TYPE_MAPPING.ContainsKey(currentLanguage);
	}

	public struct KeyboardLetterData
	{
		public string Letter;
		public List<string> Symbols;

		public KeyboardLetterData(string letter, List<string> symbols = null)
		{
			Letter = letter;
			Symbols = symbols;
		}
	}
}
