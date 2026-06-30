using System.Threading;
using Cysharp.Threading.Tasks;
using Spine.Unity;
using UnityEngine;

namespace Client.Scripts.Animations
{
	public class HatAnimation : MonoBehaviour
	{
		private const string ANIMATION_KEY = "animation";
		[SerializeField] private SkeletonGraphic _confettiSpine;
		[SerializeField] private RectTransform _rectTransform;

		public async UniTask ShowAsync(CancellationToken token)
		{
			_confettiSpine.AnimationState.SetAnimation(0, ANIMATION_KEY, false);

			await UniTask.Delay(1300, cancellationToken: token);
		}
	}
}
