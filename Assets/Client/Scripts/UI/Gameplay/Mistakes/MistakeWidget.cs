using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay.Mistakes
{
	public class MistakeWidget : MonoBehaviour
	{
		[SerializeField] private TMP_Text _text;
		[SerializeField] private List<Image> _crosses;

		[SerializeField] private Color _mistakeColor;
		[SerializeField] private Color _defaultColor;

		public void SetMistakesCount(int mistakesCount)
		{
			if (mistakesCount > _crosses.Count) return;

			for (var i = 0; i < _crosses.Count; i++)
			{
				_crosses[i].color = i < mistakesCount ? _mistakeColor : _defaultColor;
			}
		}

		public void Reset()
		{
			foreach (var t in _crosses)
			{
				t.color = _defaultColor;
			}
		}
	}
}
