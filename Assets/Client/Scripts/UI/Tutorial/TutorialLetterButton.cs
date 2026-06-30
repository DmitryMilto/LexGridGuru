using ClientMigration.Scripts;
using ClientMigration.Scripts.UI.Elements.Keyboard;
using Severex.Tutorials.UI;
using UnityEngine;

namespace Client.UI.Tutorial
{
	public class TutorialLetterButton : LetterButton
	{
		[SerializeField] private CanvasGroup _canvasGroup;

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = isActive ? 1f : 0f;
			SetRaycastTarget(isActive);
		}
		public override void Init(KeyboardLetterData letterData)
		{
			base.Init(letterData);
			_backgroundImage.raycastTarget = false;
		}
		public void SetRaycastTarget(bool isActive) => _backgroundImage.raycastTarget = isActive;
		
		public Vector3 GetPositionFrame() => _backgroundImage.gameObject.transform.position;
	}
}
