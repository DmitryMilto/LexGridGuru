using System.Collections.Generic;
using Client.Protobuf;
using Severex.Core.Localizations;

namespace Client.Scripts.Data
{
	public static class ChangeFontHelper
	{
		public static readonly Dictionary<SystemLanguageSeverex, ThemeLevelWord> WORDS_BY_LANGUAGE =
			new()
			{
				{
					SystemLanguageSeverex.English,
					new ThemeLevelWord { Question = "In ___ diagnostics", Word = "vitro" }
				},
				{
					SystemLanguageSeverex.French,
					new ThemeLevelWord { Question = "Temps fixé par contrat", Word = "délai" }
				},
				{
					SystemLanguageSeverex.Spanish,
					new ThemeLevelWord { Question = "El Sol o ___ rey", Word = "astro" }
				},
				{ SystemLanguageSeverex.Russian, new ThemeLevelWord { Question = "Крупа из проса", Word = "пшено" } },
				{
					SystemLanguageSeverex.German,
					new ThemeLevelWord { Question = "Himmlisches Wesen mit Flügeln", Word = "engel" }
				},
				{
					SystemLanguageSeverex.Polish,
					new ThemeLevelWord { Question = "Trasa z punktu A do B", Word = "droga" }
				}
			};

		public static readonly Dictionary<FontSize, int> FONT_SIZE_MAPPING =
			new()
			{
				{ FontSize.Default, 46 },
				{ FontSize.Middle, 54 },
				{ FontSize.Large, 57 }
			};
	}
}
