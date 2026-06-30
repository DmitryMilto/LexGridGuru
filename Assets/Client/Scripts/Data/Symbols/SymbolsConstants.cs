using System.Collections.Generic;

namespace ClientMigration.Scripts
{
	public static class SymbolsConstants
	{
		public static readonly Dictionary<char, char> INTERCHANGEABLE_SYMBOL_PT = new()
		{
			{ 'Ã', 'A' },
			{ 'Â', 'A' },
			{ 'À', 'A' },
			{ 'Á', 'A' },
			{ 'Ê', 'E' },
			{ 'É', 'E' },
			{ 'È', 'E' },
			{ 'Í', 'I' },
			{ 'Î', 'I' },
			{ 'Ì', 'I' },
			{ 'Ñ', 'N' },
			{ 'Õ', 'O' },
			{ 'Ô', 'O' },
			{ 'Ó', 'O' },
			{ 'Ò', 'O' },
			{ 'Ú', 'U' },
			{ 'Û', 'U' },
			{ 'Ù', 'U' },
		};

		public static readonly Dictionary<char, char> INTERCHANGEABLE_SYMBOL_ES = new()
		{
			{ 'Á', 'A' },
			{ 'É', 'E' },
			{ 'Í', 'I' },
			{ 'Ó', 'O' },
			{ 'Ú', 'U' },
		};

		public static readonly Dictionary<char, char> INTERCHANGEABLE_SYMBOL_RU = new()
		{
			{ 'Ё', 'Е' },
		};


		public static readonly Dictionary<char, char> INTERCHANGEABLE_SYMBOL_TR = new()
		{
			{ 'Â', 'A' },
			{ 'Û', 'U' },
			{ 'Î', 'I' },
		};

	}
}