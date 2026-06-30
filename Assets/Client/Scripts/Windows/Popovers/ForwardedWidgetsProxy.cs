using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Windows.Popovers
{
	public class ForwardedWidgetsProxy : MonoBehaviour
	{
		private const int NoOwner = 0;

		private Canvas _canvas;
		private GraphicRaycaster _raycaster;
		private int _ownerId = NoOwner;

		public void Acquire(int ownerId, int sortingOrder)
		{
			if (ownerId == NoOwner) return;

			_ownerId = ownerId;

			if (_canvas == null)
			{
				_canvas = gameObject.AddComponent<Canvas>();
			}

			if (_raycaster == null)
			{
				_raycaster = gameObject.AddComponent<GraphicRaycaster>();
			}

			_canvas.overrideSorting = true;
			_canvas.enabled = true;
			_canvas.sortingOrder = sortingOrder;
			_raycaster.enabled = true;
		}

		public void Release(int ownerId)
		{
			if (ownerId == NoOwner) return;
			if (_ownerId != ownerId) return;

			_ownerId = NoOwner;

			if (_raycaster != null)
			{
				Destroy(_raycaster);
				_raycaster = null;
			}

			if (_canvas != null)
			{
				Destroy(_canvas);
				_canvas = null;
			}
		}
	}
}
