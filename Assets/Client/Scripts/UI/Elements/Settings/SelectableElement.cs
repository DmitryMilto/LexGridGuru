using System;
using Severex.Core.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Settings
{
	public abstract class SelectableElement<T> : MonoBehaviour
	{
		[SerializeField] TMP_Text _languageNameText;
		[SerializeField] private Button _button;
		[SerializeField] private Image _arrow;
		[SerializeField] private GameObject _line;

		private T _elementValue;
		public T ElementValue => _elementValue;

		public event Action<T> OnSelected;

		public void Init(T elementValue)
		{
			_elementValue = elementValue;
			_button.onClick.AddListener(Select);
		}

		public void SetTitle(string title) => _languageNameText.text = title;
		protected abstract string GetTextValue(T elementValue);

		public void DisableLine()=> _line.SetActive(false);
		
		public void Select()
		{
			if (_arrow.isActiveAndEnabled) return;
			_arrow.gameObject.SetActive(true);
			OnSelected?.Invoke(_elementValue);
		}

		public void Unselect()
		{
			if (_arrow.isActiveAndEnabled) _arrow.gameObject.SetActive(false);
		}

		private void OnDestroy()
		{
			_button.onClick.RemoveAllListeners();
			OnSelected = null;
		}
	}
}
