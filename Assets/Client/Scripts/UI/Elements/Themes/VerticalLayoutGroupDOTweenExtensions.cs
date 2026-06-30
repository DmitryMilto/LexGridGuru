using DG.Tweening;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Themes
{
	public static class VerticalLayoutGroupDOTweenExtensions
	{
		public static Tween DOSpacing(this VerticalLayoutGroup layoutGroup, float endValue, float duration)
		{
			float startValue = layoutGroup.spacing;
			return DOTween.To(() => startValue, v => {
				layoutGroup.spacing = v;
				startValue = v; // keep updated
			}, endValue, duration);
		}
	}
}

