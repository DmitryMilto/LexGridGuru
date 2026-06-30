using System;
using Severex.Core.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Settings
{
	public class LanguageView : SelectableElement<SystemLanguageSeverex>
	{
		protected override string GetTextValue(SystemLanguageSeverex elementValue) => elementValue.ToString();
	}
}
