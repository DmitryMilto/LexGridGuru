using UnityEngine;
using UnityEngine.UI;
using Screen = Severex.Core.Screen.Screen;

namespace Client.UI.Tools
{
	public class PopoverTabletOffsetHelper : MonoBehaviour
	{
		private const float TABLET_SCALE_FACTOR = 2.5f;
		[SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;

		private void Awake()
		{
			if (!Screen.IsTablet()) return;
			_verticalLayoutGroup.padding.left = (int)(_verticalLayoutGroup.padding.left * TABLET_SCALE_FACTOR);
			_verticalLayoutGroup.padding.right = (int)(_verticalLayoutGroup.padding.right * TABLET_SCALE_FACTOR);
		}
	}
}
