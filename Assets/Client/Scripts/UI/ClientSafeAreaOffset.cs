using Severex.Core.Screen.SafeArea;
using UnityEngine;

namespace Client.Scripts.UI
{
	public class ClientSafeAreaOffset : ASafeArea
	{
		[SerializeField] private bool _isTop;

		protected override void ApplySafeArea(float bottom, float top)
		{
			_rectTransform.offsetMin = new Vector2(0, bottom);
			if (_isTop) _rectTransform.offsetMax = new Vector2(0, -top);
		}
	}
}
