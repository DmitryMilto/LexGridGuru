using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class LevelPhraseRow : MonoBehaviour, IScaleCorrectable
	{
		[SerializeField] private List<PhraseWordViewContainer> _wordsContainers;
		[SerializeField] private RectTransform _content;
		// @formatter:off
		[Header("Resize Values")]
		[SerializeField] private LayoutElement _layoutElement;
		// @formatter:on
		public List<PhraseWordViewContainer> WordsContainers => _wordsContainers;
		public RectTransform Content => _content;

		public void CorrectSizeIfRequired(float scaleFactor)
		{
			if (scaleFactor <= 1) return;
			_layoutElement.minHeight *= scaleFactor;
		}
	}
}
