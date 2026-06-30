using DG.Tweening;

namespace Client.UI
{
	public interface IAppearable
	{
		Tween GetAppearTween(float duration, float delay = 0f);
		void PrepareForAppearAnimation();
	}
}
