using System;
using UnityEngine;
using VContainer.Unity;

namespace ClientMigration.Scripts
{
	public class InputHandler : ITickable
	{
		public event Action<Vector2> OnMove;
		public event Action OnPointerUp;

		public void Tick()
		{
#if UNITY_EDITOR
			if (Input.GetMouseButton(0))
			{
				OnMove?.Invoke(Input.mousePosition);
			}

			if (Input.GetMouseButtonUp(0)) OnPointerUp?.Invoke();
#else
			if (Input.touchCount <= 0) return;

			var touch = Input.GetTouch(0);

			if (touch.phase is TouchPhase.Moved or TouchPhase.Stationary)
				OnMove?.Invoke(Input.GetTouch(0).position);

			if (touch.phase == TouchPhase.Ended)
				OnPointerUp?.Invoke();
#endif
		}
	}
}
