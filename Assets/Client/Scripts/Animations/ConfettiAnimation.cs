using System.Threading;
using Client.Tools.Cooldown;
using Cysharp.Threading.Tasks;
using Severex.Spine;
using UnityEngine;

namespace Client.Scripts.Animations
{
	public class ConfettiAnimation : MonoBehaviour
	{
		private const string ANIMATION_KEY = "Firework_1";
		[SerializeField] private SpineAnimator _confettiSpine;
		[SerializeField] private RectTransform _rectTransform;

		private readonly Cooldown _animFinishedTimer = new(2f);

		private void Awake()
		{
			_animFinishedTimer.Elapse();
			HideAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		public async UniTask ShowAsync(CancellationToken token)
		{
			gameObject.SetActive(true);
			_animFinishedTimer.Reset();
			if (_confettiSpine == null)
			{
				gameObject.SetActive(false);
				return;
			}

			_confettiSpine.gameObject.SetActive(true);
			if (_confettiSpine.SpineObject == null)
			{
				gameObject.SetActive(false);
				return;
			}

			_confettiSpine.SpineObject.enabled = true;
			_confettiSpine.SetAnimation(0, ANIMATION_KEY, false);

			await HideAsync(token);
		}

		private async UniTask HideAsync(CancellationToken token)
		{
			await UniTask.WaitUntil(() => _animFinishedTimer.Elapsed, cancellationToken: token);

			if (_confettiSpine == null)
			{
				gameObject.SetActive(false);
				return;
			}

			_confettiSpine.EndAnimations();
			_confettiSpine.DisposeAnimator();
			if (_confettiSpine.SpineObject != null)
				_confettiSpine.SpineObject.enabled = false;

			_confettiSpine.gameObject.SetActive(false);
			gameObject.SetActive(false);
		}
	}
}
