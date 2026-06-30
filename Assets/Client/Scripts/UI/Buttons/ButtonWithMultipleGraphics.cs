using System.Collections.Generic;
using ClientMigration.Scripts.UI.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Buttons
{
	public class ButtonWithMultipleGraphics : AnimatedButton
	{
		[SerializeField]
		public List<Graphic> Graphics;

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			if (!gameObject.activeInHierarchy)
                return;
			
			Color tintColor;

			switch (state)
			{
				case SelectionState.Normal:
					tintColor = colors.normalColor;
					break;
				case SelectionState.Highlighted:
					tintColor = colors.highlightedColor;
					break;
				case SelectionState.Pressed:
					tintColor = colors.pressedColor;
					break;
				case SelectionState.Selected:
					tintColor = colors.selectedColor;
					break;
				case SelectionState.Disabled:
					tintColor = colors.disabledColor;
					break;
				default:
					tintColor = Color.white;
					break;
			}
			
			base.DoStateTransition(state, instant);
			SetColorAllGraphics(tintColor, instant);
			
		}

		private void SetColorAllGraphics(Color targetColor, bool instant)
		{
			if(Graphics == null || Graphics.Count == 0) return;
			foreach (var graphic in Graphics)
			{
				graphic.CrossFadeColor(targetColor, instant ? 0f : 0.1f, true, true);
			}
		}
	}
}
