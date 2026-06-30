using Severex.Core.Tools.Extensions;
using TMPro;
using UnityEngine;

namespace Client.UI.Tutorial
{
	public class SubTutorialPopup : MonoBehaviour
	{
		// @formatter:off
		[Header("Containers")]
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private TextMeshProUGUI _description;
		
		[Header("Letter/Number")]
		[SerializeField] private GameObject _letterContainer;
		[SerializeField] private TextMeshProUGUI _letter;
		[SerializeField] private TextMeshProUGUI _number;
		private Vector2 _defaultAnchoredPosition;
		private bool _isDefaultAnchoredPositionCached;
		
		// @formatter:on

		private void Awake()
		{
			CacheDefaultAnchoredPositionIfRequired();
		}

		public void SetDescription(string description)
		{
			_description.text = description;
		}
		
		public void SetLetterAndNumber(string letter, int number)
		{
			_letter.text = letter;
			_number.text = number.ToString();

			if (!_letterContainer.activeSelf)
				_letterContainer.SetActive(true);
		}

		public void HideAll()
		{
			_letterContainer.SetActive(false);
		}

		public void SetAnchoredPositionYFromDefault(float multiplier)
		{
			CacheDefaultAnchoredPositionIfRequired();

			if (!_isDefaultAnchoredPositionCached)
				return;

			((RectTransform)transform).SetAnchorPositionY(_defaultAnchoredPosition.y * multiplier);
		}

		public void RestoreDefaultAnchoredPositionY()
		{
			CacheDefaultAnchoredPositionIfRequired();

			if (!_isDefaultAnchoredPositionCached)
				return;

			((RectTransform)transform).SetAnchorPositionY(_defaultAnchoredPosition.y);
		}

		private void CacheDefaultAnchoredPositionIfRequired()
		{
			if (_isDefaultAnchoredPositionCached)
				return;

			_defaultAnchoredPosition = ((RectTransform)transform).anchoredPosition;
			_isDefaultAnchoredPositionCached = true;
		}
	}
}
