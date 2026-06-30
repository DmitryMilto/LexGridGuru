using UnityEngine;
using Screen = Severex.Core.Screen.Screen;

namespace Client.UI.Tools
{
	public class PopoverTabletRectTransformOffsetHelper : MonoBehaviour
	{
		private const float TABLET_SCALE_FACTOR = 2.5f;
		[SerializeField] private RectTransform _rectTransform;

		private void Awake()
		{
			if (!Screen.IsTablet()) return;

			var offsetMin = _rectTransform.offsetMin;
			offsetMin.x *= TABLET_SCALE_FACTOR;
			_rectTransform.offsetMin = offsetMin;

			var offsetMax = _rectTransform.offsetMax;
			offsetMax.x *= TABLET_SCALE_FACTOR;
			_rectTransform.offsetMax = offsetMax;
		}
	}
}
